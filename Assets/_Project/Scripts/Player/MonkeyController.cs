using UnityEngine;
using ZooChaos.AI;
using ZooChaos.Audio;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Pranks;
using ZooChaos.UI;
using ZooChaos.Utils;

namespace ZooChaos.Player
{
    /// <summary>
    /// CharacterController-based monkey: run, variable jump, crouch, climb,
    /// swing, hide, prank, and throw. Reads InputReader so keyboard, gamepad,
    /// and the virtual joystick all drive the same code path.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public sealed class MonkeyController : MonoBehaviour, IDetectable
    {
        [SerializeField] private PlayerConfig _config;

        private CharacterController _controller;
        private MonkeyVisual _visual;
        private InputReader _input;
        private Transform _cameraTransform;

        private Vector3 _velocity;
        private float _verticalSpeed;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private float _prankTimer;
        private float _stunTimer;
        private float _throwCooldown;
        private float _coinTimer;
        private bool _grounded;
        private bool _crouching;
        private bool _hidden;
        private bool _forcedHidden;
        private bool _climbing;
        private bool _swinging;
        private Climbable _climbable;
        private float _swingTimer;
        private Vector3 _swingDirection;
        private Vector3 _spawnPoint;
        private float _defaultHeight;
        private Vector3 _defaultCenter;
        private float _sneakVisibilityMultiplier = 1f;

        public PlayerConfig Config => _config;

        public MonkeyVisual Visual => _visual;

        public bool IsHidden => _hidden;

        public bool IsStunned => _stunTimer > 0f;

        /// <summary>0 just after a throw, 1 when the throw button is ready again.</summary>
        public float ThrowReady01
        {
            get
            {
                float total = _config != null ? _config.throwCooldown : 0f;
                if (total <= 0.01f)
                {
                    return 1f;
                }

                return Mathf.Clamp01(1f - _throwCooldown / total);
            }
        }

        public float Visibility => _hidden ? 0f : (_crouching ? 0.5f * _sneakVisibilityMultiplier : 1f);

        public Vector3 Position => transform.position;

        /// <summary>Current planar speed in metres per second.</summary>
        public float CurrentSpeed => _velocity.magnitude;

        /// <summary>Y position below which the monkey is considered off the level and will auto-respawn.</summary>
        public float deathZoneY = -10f;

        public Vector3 Checkpoint => _spawnPoint;

        public event System.Action<PrankType> PrankPerformed;
        public event System.Action<int> CoinsCollected;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _visual = GetComponent<MonkeyVisual>();
            _spawnPoint = transform.position;
        }

        private void OnEnable()
        {
            gameObject.layer = 9;
        }

        /// <summary>Applies tuning and prepares the controller for the level.</summary>
        public void Init(PlayerConfig config, Vector3 spawn)
        {
            _config = config != null ? config : Resources.Load<PlayerConfig>("ZooChaos/PlayerConfig");
            if (_config == null)
            {
                _config = ScriptableObject.CreateInstance<PlayerConfig>();
            }

            _spawnPoint = spawn;
            transform.position = spawn;

            _controller.height = _config.height;
            _controller.radius = _config.radius;
            _controller.center = new Vector3(0f, _config.height * 0.5f, 0f);
            _controller.slopeLimit = 52f;
            _controller.stepOffset = 0.35f;
            _controller.skinWidth = 0.04f;
            _controller.minMoveDistance = 0f;

            _defaultHeight = _config.height;
            _defaultCenter = _controller.center;

            if (_visual == null)
            {
                _visual = GetComponent<MonkeyVisual>();
            }

            _visual?.BuildIfNeeded();

            if (GameManager.Instance != null)
            {
                _visual?.ApplySkin(GameManager.Instance.Save.selectedSkin);
            }

            _input = InputReader.Instance;
            _cameraTransform = ThirdPersonCamera.Instance != null ? ThirdPersonCamera.Instance.transform : null;
        }

        private void Update()
        {
            if (_config == null)
            {
                return;
            }

            _input = _input != null ? _input : InputReader.Instance;
            if (_input == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                return;
            }

            UpdateTimers(deltaTime);

            if (_stunTimer > 0f)
            {
                ApplyGravity(deltaTime);
                _controller.Move(_velocity * deltaTime);
                Animate(0f);
                return;
            }

            if (_hidden && !_crouching && !_forcedHidden)
            {
                _hidden = false;
            }

            HandleInteraction();
            HandleClimb(deltaTime);
            HandleSwing(deltaTime);
            HandleCrouch();

            if (!_climbing && !_swinging)
            {
                HandleMovement(deltaTime);
            }

            CollectCoins(deltaTime);
            Animate(_velocity.magnitude);

            // Auto-respawn if the monkey falls off the level.
            if (transform.position.y < deathZoneY)
            {
                Respawn(Checkpoint);
            }
        }

        private void UpdateTimers(float deltaTime)
        {
            _prankTimer = Mathf.Max(0f, _prankTimer - deltaTime);
            _stunTimer = Mathf.Max(0f, _stunTimer - deltaTime);
            _throwCooldown = Mathf.Max(0f, _throwCooldown - deltaTime);
            _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - deltaTime);
            _swingTimer = Mathf.Max(0f, _swingTimer - deltaTime);

            if (_grounded)
            {
                _coyoteTimer = _config.coyoteTime;
            }
            else
            {
                _coyoteTimer = Mathf.Max(0f, _coyoteTimer - deltaTime);
            }

            if (_input.JumpPressed)
            {
                _jumpBufferTimer = _config.jumpBuffer;
            }
        }

        private void HandleMovement(float deltaTime)
        {
            bool wasGrounded = _grounded;
            float fallSpeed = -_verticalSpeed;
            _grounded = _controller.isGrounded;
            if (_grounded && _verticalSpeed < 0f)
            {
                _verticalSpeed = -2f;
            }

            Vector3 input = new Vector3(_input.Move.x, 0f, _input.Move.y);
            Vector3 forward = _cameraTransform != null
                ? Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized
                : Vector3.forward;

            if (forward.sqrMagnitude < 0.01f)
            {
                forward = Vector3.forward;
            }

            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 desiredDirection = forward * input.z + right * input.x;
            if (desiredDirection.sqrMagnitude > 1f)
            {
                desiredDirection.Normalize();
            }

            float targetSpeed = 0f;
            if (desiredDirection.sqrMagnitude > 0.01f)
            {
                targetSpeed = _crouching
                    ? _config.crouchSpeed
                    : (_input.SprintHeld ? _config.sprintSpeed : _config.walkSpeed);

                Quaternion targetRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                    Mathf.Clamp01(_config.turnSpeed * deltaTime));
            }

            Vector3 desiredVelocity = desiredDirection * targetSpeed;
            bool steering = desiredDirection.sqrMagnitude > 0.01f;
            if (_grounded || steering)
            {
                // Stopping uses its own rate so the monkey glides to a halt
                // instead of snapping, while air steering stays deliberately
                // softer than ground acceleration.
                float rate = _grounded
                    ? (steering ? _config.acceleration : _config.deceleration)
                    : _config.acceleration * _config.airControl;
                _velocity = Vector3.Lerp(_velocity, desiredVelocity,
                    Mathf.Clamp01(rate * deltaTime));
            }

            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
            {
                _verticalSpeed = Mathf.Sqrt(2f * _config.jumpHeight * Mathf.Abs(_config.gravity));
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
                _grounded = false;
                AudioManager.Instance?.Play("jump", 0.55f, Random.Range(0.95f, 1.08f));

                if (SwingPoint.TryFind(transform.position, out SwingPoint swingPoint))
                {
                    StartSwing(swingPoint);
                }
            }

            ApplyGravity(deltaTime);
            _controller.Move((_velocity + Vector3.up * _verticalSpeed) * deltaTime);

            if (_controller.isGrounded && _verticalSpeed <= 0f)
            {
                _grounded = true;

                if (!wasGrounded && fallSpeed > 4f)
                {
                    WorldVfx.Dust(transform.position, Mathf.InverseLerp(4f, 18f, fallSpeed));
                }
            }

            if (!_climbing && Climbable.TryFind(transform.position, 0.45f, out Climbable climbable) &&
                _input.Move.y > 0.35f && _input.JumpPressed)
            {
                StartClimb(climbable);
            }
        }

        private void ApplyGravity(float deltaTime)
        {
            if (_grounded && _verticalSpeed <= 0f)
            {
                _verticalSpeed = -2f;
                return;
            }

            _verticalSpeed += _config.gravity * deltaTime;
            _verticalSpeed = Mathf.Max(_verticalSpeed, -35f);
        }

        private void HandleClimb(float deltaTime)
        {
            if (!_climbing)
            {
                return;
            }

            if (_climbable == null)
            {
                EndClimb();
                return;
            }

            if (_input.JumpPressed)
            {
                EndClimb();
                Vector3 away = transform.position - _climbable.transform.position;
                away.y = 0f;
                _velocity = away.normalized * _config.walkSpeed;
                _verticalSpeed = Mathf.Sqrt(2f * _config.jumpHeight * Mathf.Abs(_config.gravity)) * 0.8f;
                return;
            }

            float vertical = _input.Move.y * _config.climbSpeed;
            float horizontal = _input.Move.x * _config.climbSpeed * 0.7f;

            Vector3 wallNormal = transform.position - _climbable.transform.position;
            wallNormal.y = 0f;
            if (wallNormal.sqrMagnitude < 0.01f)
            {
                wallNormal = -transform.forward;
            }

            Vector3 tangent = Vector3.Cross(Vector3.up, wallNormal.normalized);
            _verticalSpeed = 0f;
            _velocity = Vector3.zero;

            Vector3 motion = Vector3.up * vertical + tangent * horizontal;
            _controller.Move(motion * deltaTime);

            Vector3 face = -wallNormal.normalized;
            if (face.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(face, Vector3.up), Mathf.Clamp01(10f * deltaTime));
            }

            float top = _climbable.transform.position.y + _climbable.height;
            if (transform.position.y >= top - 0.15f)
            {
                Vector3 mantle = _climbable.ClimbPoint(transform.position) - wallNormal.normalized * 0.6f;
                mantle.y = top + 0.05f;
                _controller.enabled = false;
                transform.position = mantle;
                _controller.enabled = true;
                EndClimb();
                _verticalSpeed = 0f;
                _grounded = false;
            }
            else if (_grounded && vertical < 0f)
            {
                EndClimb();
            }

            _grounded = false;
        }

        private void StartClimb(Climbable climbable)
        {
            _climbing = true;
            _climbable = climbable;
            _verticalSpeed = 0f;
            _velocity = Vector3.zero;
            _hidden = false;
            _forcedHidden = false;
            _swinging = false;
            _jumpBufferTimer = 0f;
        }

        private void EndClimb()
        {
            _climbing = false;
            _climbable = null;
        }

        private void HandleSwing(float deltaTime)
        {
            if (!_swinging)
            {
                return;
            }

            if (_swingTimer <= 0f)
            {
                _swinging = false;
                _verticalSpeed = 4.5f;
                _velocity = _swingDirection * _config.walkSpeed * 1.1f;
                return;
            }

            _controller.Move(_swingDirection * (_config.walkSpeed * 1.4f) * deltaTime);
            _verticalSpeed = 0f;
        }

        private void StartSwing(SwingPoint swingPoint)
        {
            if (swingPoint == null)
            {
                return;
            }

            _swinging = true;
            _swingTimer = _config.swingDuration;
            _verticalSpeed = 3.5f;

            Vector3 forward = _cameraTransform != null
                ? Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized
                : transform.forward;
            _swingDirection = forward;
            _climbing = false;
        }

        private void HandleCrouch()
        {
            if (_forcedHidden)
            {
                return;
            }

            bool wantsCrouch = _input.CrouchHeld;
            if (wantsCrouch == _crouching)
            {
                return;
            }

            _crouching = wantsCrouch;

            if (_crouching)
            {
                _controller.height = _config.crouchHeight;
                _controller.center = new Vector3(0f, _config.crouchHeight * 0.5f, 0f);
                if (HideSpot.TryFind(transform.position, 0.25f, out HideSpot _))
                {
                    _hidden = true;
                }
            }
            else
            {
                _controller.height = _defaultHeight;
                _controller.center = _defaultCenter;
                _hidden = false;
            }
        }

        private void HandleInteraction()
        {
            if (_input.PrankPressed)
            {
                PrankNearby();
            }

            if (_input.InteractPressed)
            {
                if (PrankTarget.TryFindNearest(transform.position, _config.interactRange, out PrankTarget target))
                {
                    if (target.ExecutePrank(transform.position))
                    {
                        _prankTimer = 0.5f;
                    }
                }
            }

            if (_input.ThrowPressed && _throwCooldown <= 0f)
            {
                Throw();
            }
        }

        private void PrankNearby()
        {
            if (PrankTarget.TryFindNearest(transform.position, _config.interactRange, out PrankTarget target))
            {
                if (target.ExecutePrank(transform.position))
                {
                    _prankTimer = 0.5f;
                    PrankPerformed?.Invoke(target.PrankType);
                    AudioManager.Instance?.Play("monkey", 0.5f);
                }

                return;
            }

            // A prop in range but still cooling down is the common "nothing
            // happened" case; say so instead of telling the player to move closer.
            if (PrankTarget.TryFindNearest(transform.position, _config.interactRange, out _, false))
            {
                GameManager.Instance?.Toast("That prop is resting. Try another one!");
                return;
            }

            GameManager.Instance?.Toast("Move closer to a prank prop.");
        }

        private void Throw()
        {
            _throwCooldown = Mathf.Max(0.05f, _config.throwCooldown);
            Vector3 direction = _cameraTransform != null ? _cameraTransform.forward : transform.forward;
            Vector3 origin = transform.position + Vector3.up * 1.2f + direction * 0.4f;
            Throwable.Spawn(origin, direction, _config.throwForce, PrankType.WaterSplash,
                new Color(0.45f, 0.82f, 1f));
            _prankTimer = 0.35f;
        }

        private void CollectCoins(float deltaTime)
        {
            _coinTimer += deltaTime;
            if (_coinTimer < 0.15f)
            {
                return;
            }

            _coinTimer = 0f;
            int collected = CoinPickup.CollectNear(transform.position, _config.coinMagnetRange);
            if (collected > 0)
            {
                CoinsCollected?.Invoke(collected);
                LevelController.Instance?.AddCoins(collected);
                AudioManager.Instance?.Play("coin", 0.5f, Random.Range(0.98f, 1.08f));
                Haptics.Light();
                PropFactory.Burst(transform.position + Vector3.up * 1.1f, new Color(1f, 0.85f, 0.2f), 8, 3f, 0.08f);
            }

            GoldenBanana.CollectNear(transform.position, GoldenBananaPlacement.CollectRadius);
        }

        private void Animate(float speed)
        {
            if (_visual == null)
            {
                return;
            }

            _visual.Animate(speed, _grounded, _crouching, _climbing, _swinging, _prankTimer, _hidden,
                _stunTimer > 0f, _verticalSpeed);
        }

        /// <summary>Freezes input and plays the comedy stun.</summary>
        public void Stun(float seconds)
        {
            _stunTimer = Mathf.Max(_stunTimer, seconds);
            _climbing = false;
            _swinging = false;
            _climbable = null;
            _velocity = Vector3.zero;
            AudioManager.Instance?.Play("lose", 0.4f, 1.2f);
        }

        /// <summary>Teleports to a checkpoint and clears temporary states.</summary>
        public void Respawn(Vector3 position)
        {
            _controller.enabled = false;
            transform.position = position;
            _controller.enabled = true;
            _verticalSpeed = 0f;
            _velocity = Vector3.zero;
            _climbing = false;
            _swinging = false;
            _hidden = false;
            _forcedHidden = false;
            _crouching = false;
            _controller.height = _defaultHeight;
            _controller.center = _defaultCenter;
        }

        /// <summary>Updates the respawn point, usually when a new zone is reached.</summary>
        public void SetCheckpoint(Vector3 position)
        {
            _spawnPoint = position;
        }

        /// <summary>
        /// Scales how visible a crouching monkey is to keepers. Level setup sets
        /// this from the Sneak Detection upgrade.
        /// </summary>
        public void SetSneakVisibilityMultiplier(float multiplier)
        {
            _sneakVisibilityMultiplier = Mathf.Clamp(multiplier, 0.1f, 1f);
        }

        /// <summary>
        /// Forces the hidden state and the matching crouched controller shape.
        /// Hiding spots and tests use this so the regular Update pass cannot
        /// immediately clear the flag.
        /// </summary>
        public void SetHidden(bool hidden)
        {
            _hidden = hidden;
            _forcedHidden = hidden;
            if (!hidden || _controller == null)
            {
                return;
            }

            _crouching = true;
            _controller.height = _config.crouchHeight;
            _controller.center = new Vector3(0f, _config.crouchHeight * 0.5f, 0f);
        }
    }
}

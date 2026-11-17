using UnityEngine;
using UnityEngine.InputSystem;
using ZooChaos.Core;

namespace ZooChaos.Player
{
    /// <summary>
    /// Combines the Input System asset with on-screen touch controls. Touch
    /// values are merged into the same properties the keyboard path uses, so the
    /// player controller never needs to know which device is active.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    [DisallowMultipleComponent]
    public sealed class InputReader : MonoBehaviour
    {
        public static InputReader Instance { get; private set; }

        public Vector2 Move { get; private set; }
        public Vector2 LookDelta { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool PrankPressed { get; private set; }
        public bool ThrowPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool PausePressed { get; private set; }
        public bool CrouchHeld { get; private set; }
        public bool SprintHeld { get; private set; }

        private InputActionAsset _asset;
        private InputActionMap _map;
        private InputAction _moveAction;
        private InputAction _lookAction;
        private InputAction _jumpAction;
        private InputAction _sprintAction;
        private InputAction _crouchAction;
        private InputAction _interactAction;
        private InputAction _prankAction;
        private InputAction _throwAction;
        private InputAction _pauseAction;

        private Vector2 _virtualMove;
        private bool _virtualJump;
        private bool _virtualPrank;
        private bool _virtualThrow;
        private bool _virtualInteract;
        private bool _virtualPause;
        private bool _virtualCrouch;
        private bool _virtualSprint;

        private int _lookTouchId = -1;

        private void Awake()
        {
            Instance = this;
            _asset = Resources.Load<InputActionAsset>("Input/ZooChaosControls");
            if (_asset != null)
            {
                _map = _asset.FindActionMap("Gameplay", false);
                if (_map != null)
                {
                    _moveAction = _map.FindAction("Move");
                    _lookAction = _map.FindAction("Look");
                    _jumpAction = _map.FindAction("Jump");
                    _sprintAction = _map.FindAction("Sprint");
                    _crouchAction = _map.FindAction("Crouch");
                    _interactAction = _map.FindAction("Interact");
                    _prankAction = _map.FindAction("Prank");
                    _throwAction = _map.FindAction("Throw");
                    _pauseAction = _map.FindAction("Pause");
                }
            }

            if (_map == null)
            {
                BuildRuntimeActions();
            }
        }

        private void OnEnable()
        {
            _map?.Enable();
        }

        private void OnDisable()
        {
            _map?.Disable();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            bool canPlay = GameManager.Instance == null || GameManager.Instance.IsPlaying;

            Vector2 keyboardMove = _moveAction != null && canPlay ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
            Move = Vector2.ClampMagnitude(keyboardMove + _virtualMove, 1f);

            JumpPressed = canPlay && ((_jumpAction != null && _jumpAction.WasPressedThisFrame()) || _virtualJump);
            PrankPressed = canPlay && ((_prankAction != null && _prankAction.WasPressedThisFrame()) || _virtualPrank);
            ThrowPressed = canPlay && ((_throwAction != null && _throwAction.WasPressedThisFrame()) || _virtualThrow);
            InteractPressed = canPlay && ((_interactAction != null && _interactAction.WasPressedThisFrame()) || _virtualInteract);
            PausePressed = (_pauseAction != null && _pauseAction.WasPressedThisFrame()) || _virtualPause;

            CrouchHeld = canPlay && ((_crouchAction != null && _crouchAction.IsPressed()) || _virtualCrouch);
            SprintHeld = canPlay && ((_sprintAction != null && _sprintAction.IsPressed()) || _virtualSprint);

            LookDelta = ReadLook(canPlay);

            // One-shot virtual presses are queued by UI pointer events, which
            // EventSystem dispatches after Update. Fold them into the public
            // properties above, then clear the latch. Clearing in LateUpdate
            // would swallow a press queued by the same frame's touch handler.
            _virtualJump = false;
            _virtualPrank = false;
            _virtualThrow = false;
            _virtualInteract = false;
            _virtualPause = false;
        }

        private void LateUpdate()
        {
            LookDelta = Vector2.zero;
        }

        private Vector2 ReadLook(bool canPlay)
        {
            if (!canPlay)
            {
                return Vector2.zero;
            }

            Vector2 look = Vector2.zero;

            if (_lookAction != null)
            {
                look += _lookAction.ReadValue<Vector2>() * 0.08f;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
            {
                look += mouse.delta.ReadValue() * 0.08f;
            }

            Touchscreen touch = Touchscreen.current;
            if (touch != null)
            {
                UnityEngine.InputSystem.Controls.TouchControl primary = touch.primaryTouch;
                if (primary.press.wasPressedThisFrame)
                {
                    _lookTouchId = primary.position.ReadValue().x > Screen.width * 0.45f ? primary.touchId.ReadValue() : -1;
                }

                if (_lookTouchId >= 0 && primary.press.isPressed && primary.touchId.ReadValue() == _lookTouchId)
                {
                    look += primary.delta.ReadValue() * 0.06f;
                }

                if (!primary.press.isPressed)
                {
                    _lookTouchId = -1;
                }
            }

            return look;
        }

        public void SetVirtualMove(Vector2 move)
        {
            _virtualMove = Vector2.ClampMagnitude(move, 1f);
        }

        public void QueueJump()
        {
            _virtualJump = true;
        }

        public void QueuePrank()
        {
            _virtualPrank = true;
        }

        public void QueueThrow()
        {
            _virtualThrow = true;
        }

        public void QueueInteract()
        {
            _virtualInteract = true;
        }

        public void QueuePause()
        {
            _virtualPause = true;
        }

        public void SetVirtualCrouch(bool held)
        {
            _virtualCrouch = held;
        }

        public void SetVirtualSprint(bool held)
        {
            _virtualSprint = held;
        }

        public void ClearVirtualInput()
        {
            _virtualMove = Vector2.zero;
            _virtualCrouch = false;
            _virtualSprint = false;
        }

        private void BuildRuntimeActions()
        {
            _map = new InputActionMap("Gameplay");

            _moveAction = _map.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            _moveAction.AddBinding("<Gamepad>/leftStick");

            _lookAction = _map.AddAction("Look", InputActionType.Value, expectedControlLayout: "Vector2");
            _lookAction.AddBinding("<Gamepad>/rightStick");

            _jumpAction = _map.AddAction("Jump", InputActionType.Button);
            _jumpAction.AddBinding("<Keyboard>/space");
            _jumpAction.AddBinding("<Gamepad>/buttonSouth");

            _sprintAction = _map.AddAction("Sprint", InputActionType.Button);
            _sprintAction.AddBinding("<Keyboard>/leftShift");
            _sprintAction.AddBinding("<Gamepad>/leftStickPress");

            _crouchAction = _map.AddAction("Crouch", InputActionType.Button);
            _crouchAction.AddBinding("<Keyboard>/c");
            _crouchAction.AddBinding("<Keyboard>/leftCtrl");
            _crouchAction.AddBinding("<Gamepad>/buttonEast");

            _interactAction = _map.AddAction("Interact", InputActionType.Button);
            _interactAction.AddBinding("<Keyboard>/e");
            _interactAction.AddBinding("<Gamepad>/buttonWest");

            _prankAction = _map.AddAction("Prank", InputActionType.Button);
            _prankAction.AddBinding("<Keyboard>/q");
            _prankAction.AddBinding("<Keyboard>/f");
            _prankAction.AddBinding("<Gamepad>/buttonNorth");

            _throwAction = _map.AddAction("Throw", InputActionType.Button);
            _throwAction.AddBinding("<Keyboard>/r");
            _throwAction.AddBinding("<Gamepad>/rightTrigger");

            _pauseAction = _map.AddAction("Pause", InputActionType.Button);
            _pauseAction.AddBinding("<Keyboard>/escape");
            _pauseAction.AddBinding("<Gamepad>/start");

            _map.Enable();
        }
    }
}

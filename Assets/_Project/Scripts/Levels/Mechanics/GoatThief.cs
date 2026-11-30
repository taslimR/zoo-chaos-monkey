using System.Collections.Generic;
using UnityEngine;
using ZooChaos.Audio;
using ZooChaos.Core;
using ZooChaos.Player;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Levels.Mechanics
{
    /// <summary>
    /// Petting Zoo signature enemy. The goat wanders near its pen, walks over to a
    /// visible monkey, snatches up to eight coins at contact range, then flees.
    /// Stolen coins become a <see cref="StolenCoinPile"/> that the player can
    /// recover by pranking the goat or by collecting the pile it drops.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GoatThief : MonoBehaviour
    {
        private enum State
        {
            Wander,
            Approach,
            Flee
        }

        private static readonly List<GoatThief> Registry = new List<GoatThief>();

        [SerializeField] private Vector3[] _wanderPoints = new Vector3[0];
        [SerializeField] private bool _tutorial;

        private MonkeyController _player;
        private State _state = State.Wander;
        private int _wanderIndex;
        private float _wanderPause;
        private float _elapsed;
        private float _cooldown;
        private float _fleeTimer;
        private float _markerHold;
        private bool _warned;
        private StolenCoinPile _pile;

        public static IReadOnlyList<GoatThief> Active => Registry;

        public int CarriedCoins => _pile != null ? _pile.Value : 0;

        public float ElapsedSeconds => _elapsed;

        public float CooldownRemaining => _cooldown;

        public bool IsApproaching => _state == State.Approach;

        public bool IsFleeing => _state == State.Flee;

        public bool IsTutorial => _tutorial;

        private static HudController Hud =>
            LevelController.Instance != null ? LevelController.Instance.Hud : null;

        /// <summary>Configures the patrol points and tutorial gate from the builder.</summary>
        public void Configure(Vector3[] wanderPoints, bool tutorial)
        {
            _tutorial = tutorial;
            _wanderPoints = wanderPoints != null && wanderPoints.Length > 0
                ? wanderPoints
                : BuildDefaultWanderPoints(transform.position);
        }

        /// <summary>Binds the monkey once the level has spawned it.</summary>
        public void BindPlayer(MonkeyController player)
        {
            _player = player;
        }

        /// <summary>Drops the registry between tests.</summary>
        public static void ClearRegistry()
        {
            Registry.Clear();
        }

        private void OnEnable()
        {
            if (!Registry.Contains(this))
            {
                Registry.Add(this);
            }

            PrankEvents.PrankExecuted += HandlePrank;
        }

        private void OnDisable()
        {
            Registry.Remove(this);
            PrankEvents.PrankExecuted -= HandlePrank;
        }

        private void Update()
        {
            LevelController level = LevelController.Instance;
            if (level != null && level.IsOver)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            if (manager != null && !manager.IsPlaying)
            {
                return;
            }

            Tick(Time.deltaTime);
        }

        /// <summary>
        /// Advances the goat by a fixed step. Exposed so tests can drive the
        /// state machine without waiting on frame timing.
        /// </summary>
        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            _elapsed += deltaTime;
            _cooldown = Mathf.Max(0f, _cooldown - deltaTime);

            if (_player == null)
            {
                BindPlayer(LevelController.Instance != null ? LevelController.Instance.Player : null);
            }

            if (_player == null)
            {
                Wander(deltaTime);
                UpdateMarker(deltaTime);
                return;
            }

            float distance = GoatThiefRules.PlanarDistance(transform.position, _player.transform.position);
            bool hidden = _player.IsHidden;

            switch (_state)
            {
                case State.Wander:
                    if (GoatThiefRules.CanNoticePlayer(hidden, _tutorial, _elapsed, _cooldown, distance))
                    {
                        EnterApproach();
                    }
                    else
                    {
                        Wander(deltaTime);
                    }

                    break;

                case State.Approach:
                    if (hidden || distance > GoatThiefRules.NoticeRadius || _cooldown > 0f)
                    {
                        ReturnToWander();
                        break;
                    }

                    MoveToward(_player.transform.position, GoatThiefRules.ApproachSpeed, deltaTime);
                    if (GoatThiefRules.CanSteal(hidden, _tutorial, _elapsed, _cooldown, distance,
                            CurrentCoins()))
                    {
                        Steal();
                    }

                    break;

                case State.Flee:
                    Flee(deltaTime);
                    break;
            }

            UpdateMarker(deltaTime);
        }

        private void EnterApproach()
        {
            _state = State.Approach;
            if (_warned)
            {
                return;
            }

            _warned = true;
            Hud?.ShowGoatWarning();
        }

        private void ReturnToWander()
        {
            _state = State.Wander;
            _warned = false;
        }

        private void Wander(float deltaTime)
        {
            if (_wanderPoints == null || _wanderPoints.Length == 0)
            {
                return;
            }

            if (_wanderPause > 0f)
            {
                _wanderPause -= deltaTime;
                return;
            }

            Vector3 target = _wanderPoints[_wanderIndex];
            if (GoatThiefRules.PlanarDistance(transform.position, target) <= 0.3f)
            {
                _wanderIndex = (_wanderIndex + 1) % _wanderPoints.Length;
                _wanderPause = 0.7f + Random.value * 0.8f;
                return;
            }

            MoveToward(target, GoatThiefRules.WanderSpeed, deltaTime);
        }

        private void Flee(float deltaTime)
        {
            Vector3 away = transform.position - _player.transform.position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.001f)
            {
                away = transform.forward;
            }

            Move(away.normalized * (GoatThiefRules.WanderSpeed * GoatThiefRules.FleeSpeedMultiplier) * deltaTime);

            _fleeTimer -= deltaTime;
            if (_fleeTimer > 0f)
            {
                return;
            }

            DropCoins();
            ReturnToWander();
        }

        private void Steal()
        {
            int amount = GoatThiefRules.StealAmount(CurrentCoins());
            if (amount <= 0)
            {
                ReturnToWander();
                return;
            }

            GameManager.Instance?.AddCoins(-amount);

            if (_pile != null)
            {
                _pile.Add(amount);
            }
            else
            {
                GameObject pileObject = PropFactory.CoinPile(transform, "StolenCoins",
                    new Vector3(0f, 0.25f, 0f));
                _pile = pileObject.AddComponent<StolenCoinPile>();
                _pile.Configure(amount);
            }

            _cooldown = GoatThiefRules.StealCooldownSeconds;
            _state = State.Flee;
            _fleeTimer = GoatThiefRules.FleeSeconds;
            _markerHold = 1.2f;
            _warned = false;

            Hud?.ShowGoatTheft(amount);
            AudioManager.Instance?.Play("scream", 0.45f, 1.35f);
        }

        private void HandlePrank(PrankType type, Vector3 position, float chaos)
        {
            if (_pile == null || _pile.IsDropped)
            {
                return;
            }

            if (!GoatThiefRules.CanDropCoins(
                    GoatThiefRules.PlanarDistance(position, transform.position)))
            {
                return;
            }

            DropCoins();
            _state = State.Flee;
            _fleeTimer = GoatThiefRules.FleeSeconds;
        }

        private void DropCoins()
        {
            if (_pile == null)
            {
                return;
            }

            int value = _pile.Value;
            _pile.Drop();
            _pile = null;
            _markerHold = 0f;
            Hud?.ShowGoatDrop(value);
            Hud?.SetGoatMarker(MarkerPosition(), false);
        }

        private int CurrentCoins()
        {
            GameManager manager = GameManager.Instance;
            return manager != null ? manager.Coins : 0;
        }

        private void UpdateMarker(float deltaTime)
        {
            if (_markerHold > 0f)
            {
                _markerHold -= deltaTime;
                Hud?.SetGoatMarker(MarkerPosition(), true);
                return;
            }

            Hud?.SetGoatMarker(MarkerPosition(), _state == State.Approach);
        }

        private Vector3 MarkerPosition()
        {
            return transform.position + Vector3.up * 2.05f;
        }

        private void MoveToward(Vector3 target, float speed, float deltaTime)
        {
            Vector3 flatTarget = new Vector3(target.x, transform.position.y, target.z);
            Move(Vector3.MoveTowards(transform.position, flatTarget, speed * deltaTime) - transform.position);
        }

        private void Move(Vector3 delta)
        {
            if (delta.sqrMagnitude <= 0.000001f)
            {
                return;
            }

            transform.position += delta;

            Vector3 direction = delta;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
            {
                // The procedural goat faces +X, so rotate an extra -90 degrees.
                Quaternion look = Quaternion.LookRotation(direction.normalized) *
                                  Quaternion.Euler(0f, -90f, 0f);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 0.25f);
            }
        }

        private static Vector3[] BuildDefaultWanderPoints(Vector3 origin)
        {
            Vector3[] points = new Vector3[4];
            for (int i = 0; i < points.Length; i++)
            {
                float angle = (i * 90f + 25f) * Mathf.Deg2Rad;
                points[i] = origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 3.5f;
                points[i].y = origin.y;
            }

            return points;
        }
    }
}

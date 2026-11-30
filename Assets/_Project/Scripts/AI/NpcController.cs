using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using ZooChaos.Audio;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Pranks;

namespace ZooChaos.AI
{
    /// <summary>
    /// Zookeeper and visitor behaviour. Detection runs on a slow tick for mobile
    /// cost, movement uses a NavMeshAgent when a baked surface exists and falls
    /// back to direct steering in sandbox scenes without one.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    [DisallowMultipleComponent]
    public sealed class NpcController : MonoBehaviour
    {
        private static readonly List<NpcController> Registry = new List<NpcController>();

        /// <summary>All live NPCs, used by the prank system to trigger reactions.</summary>
        public static IReadOnlyList<NpcController> Active => Registry;

        [SerializeField] private AIConfig _config;
        [SerializeField] private NpcRole _role = NpcRole.Keeper;
        [SerializeField] private Color _shirt = new Color(0.35f, 0.55f, 0.8f);
        [SerializeField] private Color _hair = new Color(0.2f, 0.14f, 0.1f);

        private NavMeshAgent _agent;
        private NpcVisual _visual;
        private NpcBrain _brain;
        private IDetectable _target;
        private Transform _targetTransform;
        private Vector3[] _route = new Vector3[0];
        private int _routeIndex;
        private float _waitTimer;
        private float _senseTimer;
        private float _noiseTimer;
        private float _fleeTimer;
        private Vector3 _noisePosition;
        private Vector3 _lastSeen;
        private bool _canSee;
        private bool _navReady;
        private bool _initialized;
        private float _repathTimer;
        private int _obstacleMask;
        private float _visionRange;
        private float _patrolSpeed;
        private float _whistleCooldown;
        private NpcState _lastBrainState = NpcState.Patrol;

        public NpcRole Role => _role;

        public bool IsKeeper => _role == NpcRole.Keeper || _role == NpcRole.HeadKeeper;

        public NpcState State => _brain != null ? _brain.State : NpcState.Patrol;

        public NpcBrain Brain => _brain;

        public bool CanSeeTarget => _canSee;

        public AIConfig Config => _config;

        /// <summary>Effective sense range after the Head Keeper multiplier.</summary>
        public float VisionRange => _visionRange;

        /// <summary>Sets the procedural shirt and hair colours before Init.</summary>
        public void ConfigureAppearance(Color shirt, Color hair)
        {
            _shirt = shirt;
            _hair = hair;
        }

        /// <summary>Builds visuals and starts the AI loop.</summary>
        public void Init(NpcRole role, AIConfig config, Vector3[] route, IDetectable target, Transform targetTransform)
        {
            _role = role;
            _config = config;
            _target = target;
            _targetTransform = targetTransform;
            _route = route ?? new Vector3[0];
            _routeIndex = 0;
            _lastBrainState = NpcState.Patrol;
            _visionRange = config != null ? EliteKeeperRules.VisionRange(role, config.visionRange) : 0f;
            _patrolSpeed = config != null ? EliteKeeperRules.PatrolSpeed(role, config.patrolSpeed) : 0f;

            _agent = GetComponent<NavMeshAgent>();
            _agent.enabled = false;
            _agent.radius = 0.32f;
            _agent.height = 1.8f;
            _agent.acceleration = 16f;
            _agent.angularSpeed = 360f;
            _agent.stoppingDistance = 0.35f;
            _agent.autoBraking = true;
            _agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;

            _visual = gameObject.GetComponent<NpcVisual>();
            if (_visual == null)
            {
                _visual = gameObject.AddComponent<NpcVisual>();
            }

            _visual.Build(role, _shirt, _hair);

            _brain = new NpcBrain(role);
            if (config != null)
            {
                _brain.SuspicionGain = config.suspicionGainPerSecond;
                _brain.SuspicionDecay = config.suspicionDecayPerSecond;
                _brain.LoseSightSeconds = config.loseSightSeconds;
                _brain.ReactionSeconds = config.reactionSeconds;
                _brain.CatchDistance = config.catchDistance;
            }

            // Head Keepers always carry a flashlight cone so the elite role is
            // readable even when the optional keeper debug cones are off.
            if (config != null && IsKeeper && (role == NpcRole.HeadKeeper || config.showVisionCones))
            {
                Color color = role == NpcRole.HeadKeeper
                    ? new Color(1f, 0.86f, 0.36f, 0.22f)
                    : new Color(1f, 0.9f, 0.2f, 0.16f);
                VisionCone cone = gameObject.AddComponent<VisionCone>();
                cone.Build(_visionRange, config.visionAngle, color);
            }

            _obstacleMask = ~((1 << 9) | (1 << 10) | (1 << 2));
            _initialized = true;

            TryEnableAgent();
        }

        private void TryEnableAgent()
        {
            if (_agent == null)
            {
                return;
            }

            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2.5f, NavMesh.AllAreas))
            {
                _agent.enabled = true;
                _agent.Warp(hit.position);
                _navReady = _agent.isOnNavMesh;
            }
            else
            {
                _navReady = false;
            }
        }

        private void OnEnable()
        {
            if (!Registry.Contains(this))
            {
                Registry.Add(this);
            }
        }

        private void OnDisable()
        {
            Registry.Remove(this);
        }

        private void Update()
        {
            if (!_initialized || _target == null || _config == null)
            {
                return;
            }

            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                return;
            }

            _senseTimer += deltaTime;
            if (_senseTimer >= _config.slowTickSeconds)
            {
                Sense();
                _senseTimer = 0f;
            }

            bool heard = _noiseTimer > 0f;
            _noiseTimer -= deltaTime;

            float distance = FlatDistance(transform.position, _target.Position);
            _brain.Tick(deltaTime, _canSee, heard, distance);
            UpdateElite(deltaTime);

            if (_brain.ConsumeCatch())
            {
                LevelController.Instance?.OnCaught(this);
                _brain.React(NpcReactionType.Dizzy, 1.1f);
                _visual.React(NpcReactionType.Dizzy, _target.Position);
            }

            Move(deltaTime, distance);
            _visual.Animate(CurrentSpeed(), _brain.State);
            _visual.SetAlert(_brain.State);
        }

        /// <summary>
        /// Elite-only presentation and callouts: the persistent HUD warning
        /// while the monkey is in sight, plus a whistle on entering Suspicious.
        /// </summary>
        private void UpdateElite(float deltaTime)
        {
            if (_role != NpcRole.HeadKeeper)
            {
                return;
            }

            LevelController.Instance?.Hud?.SetEliteWarning(_canSee);

            _whistleCooldown = Mathf.Max(0f, _whistleCooldown - deltaTime);
            bool enteredSuspicious = _brain.State == NpcState.Suspicious &&
                                    _lastBrainState != NpcState.Suspicious;
            if (enteredSuspicious && _whistleCooldown <= 0f)
            {
                _whistleCooldown = EliteKeeperRules.WhistleCooldownSeconds;
                Whistle();
            }

            _lastBrainState = _brain.State;
        }

        private void Whistle()
        {
            AudioManager.Instance?.Play("whistle", 0.75f, 1f);

            for (int i = 0; i < Registry.Count; i++)
            {
                NpcController other = Registry[i];
                if (other == null || other == this || !other.IsKeeper || other._brain == null)
                {
                    continue;
                }

                if (FlatDistance(transform.position, other.transform.position) >
                    EliteKeeperRules.WhistleAlertRadius)
                {
                    continue;
                }

                other._brain.Alert(EliteKeeperRules.WhistleSuspicion);
            }
        }

        private void Sense()
        {
            Vector3 targetPosition = _target.Position;
            float visibility = Mathf.Clamp01(_target.Visibility);

            if (_target.IsHidden || visibility <= 0.001f)
            {
                _canSee = false;
                return;
            }

            float range = _visionRange * Mathf.Lerp(0.45f, 1f, visibility);
            Vector3 eye = transform.position + Vector3.up * 1.35f;
            Vector3 chest = targetPosition + Vector3.up * 0.9f;

            if (!VisionCone.InView(transform.position, transform.forward, targetPosition, range, _config.visionAngle))
            {
                _canSee = false;
                return;
            }

            _canSee = VisionCone.HasLineOfSight(eye, chest, _obstacleMask);
            if (_canSee)
            {
                _lastSeen = targetPosition;
            }
        }

        private void Move(float deltaTime, float distance)
        {
            switch (_brain.State)
            {
                case NpcState.Chase:
                    ChasePlayer(deltaTime);
                    break;
                case NpcState.Flee:
                    FleePlayer(deltaTime);
                    break;
                case NpcState.Suspicious:
                    LookAt(_noiseTimer > 0f ? _noisePosition : _target.Position, deltaTime);
                    Stop();
                    break;
                case NpcState.Reacting:
                    Stop();
                    break;
                case NpcState.Return:
                    ReturnToRoute(deltaTime);
                    break;
                default:
                    Patrol(deltaTime);
                    break;
            }
        }

        private void Patrol(float deltaTime)
        {
            if (_route.Length == 0)
            {
                Stop();
                return;
            }

            if (_waitTimer > 0f)
            {
                _waitTimer -= deltaTime;
                Stop();
                return;
            }

            Vector3 waypoint = _route[_routeIndex];
            if (FlatDistance(transform.position, waypoint) <= _config.waypointTolerance)
            {
                _waitTimer = _config.idleAtWaypointSeconds;
                _routeIndex = (_routeIndex + 1) % _route.Length;
                return;
            }

            TravelTo(waypoint, _patrolSpeed);
        }

        private void ReturnToRoute(float deltaTime)
        {
            if (_route.Length == 0)
            {
                _brain.ArrivedAtRoutePoint();
                return;
            }

            Vector3 waypoint = _route[0];
            if (FlatDistance(transform.position, waypoint) <= _config.waypointTolerance + 0.4f)
            {
                _brain.ArrivedAtRoutePoint();
                Stop();
                return;
            }

            TravelTo(waypoint, _patrolSpeed * 1.15f);
        }

        private void ChasePlayer(float deltaTime)
        {
            TravelTo(_target.Position, _config.chaseSpeed);
        }

        private void FleePlayer(float deltaTime)
        {
            _fleeTimer += deltaTime;
            Vector3 away = transform.position - _target.Position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f)
            {
                away = -transform.forward;
            }

            Vector3 destination = transform.position + away.normalized * 8f;
            TravelTo(destination, _config.chaseSpeed * 0.8f);
        }

        private void TravelTo(Vector3 destination, float speed)
        {
            if (_navReady && _agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.isStopped = false;
                _agent.speed = speed;
                _repathTimer -= Time.deltaTime;
                if (_repathTimer <= 0f)
                {
                    _agent.SetDestination(destination);
                    _repathTimer = 0.2f;
                }

                return;
            }

            Vector3 flat = destination - transform.position;
            flat.y = 0f;
            float step = speed * Time.deltaTime;
            if (flat.magnitude <= step || flat.magnitude < 0.01f)
            {
                return;
            }

            Vector3 next = transform.position + flat.normalized * step;
            next.y = transform.position.y;
            transform.position = next;
            LookAt(destination, Time.deltaTime, 10f);
        }

        private void Stop()
        {
            if (_navReady && _agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.isStopped = true;
                _agent.velocity = Vector3.zero;
            }
        }

        private float CurrentSpeed()
        {
            if (_navReady && _agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                return _agent.velocity.magnitude;
            }

            return _brain.State == NpcState.Chase || _brain.State == NpcState.Flee ? _config.chaseSpeed * 0.8f : 0f;
        }

        private void LookAt(Vector3 position, float deltaTime, float speed = 6f)
        {
            Vector3 direction = position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
            {
                return;
            }

            Quaternion rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Mathf.Clamp01(speed * deltaTime));
        }

        private static float FlatDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }

        /// <summary>
        /// Propagates a prank to nearby NPCs. NPCs standing in the effect react,
        /// others hear the noise and investigate.
        /// </summary>
        public static void NotifyPrank(Vector3 position, float radius, NpcReactionType reaction, PrankType type)
        {
            if (Registry.Count == 0)
            {
                return;
            }

            bool reacted = false;
            NpcController nearest = null;
            float nearestDistance = float.MaxValue;

            for (int i = 0; i < Registry.Count; i++)
            {
                NpcController npc = Registry[i];
                if (npc == null || npc._brain == null || npc._config == null)
                {
                    continue;
                }

                float distance = Vector3.Distance(npc.transform.position, position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = npc;
                }

                if (distance <= radius * 0.95f)
                {
                    npc.React(reaction, position);
                    reacted = true;
                }
                else if (distance <= npc._config.hearingRadius)
                {
                    npc.HearNoise(position);
                }
            }

            if (!reacted && nearest != null && nearestDistance <= radius + 7f && nearest.IsKeeper)
            {
                nearest.React(reaction, position);
            }
        }

        /// <summary>Forces a reaction beat and makes the NPC investigate the spot.</summary>
        public void React(NpcReactionType reaction, Vector3 source)
        {
            if (_brain == null || _config == null)
            {
                return;
            }

            _noisePosition = source;
            _noiseTimer = 1.5f;
            _brain.React(reaction, _config.reactionSeconds);
            _visual?.React(reaction, source);

            if (reaction == NpcReactionType.Scream && IsKeeper)
            {
                _brain.HearNoise();
            }
        }

        /// <summary>
        /// Stuns a landed-throwable's Head Keeper. The pure brain transition
        /// clears suspicion so the distraction also creates an escape window.
        /// </summary>
        public void Distract(float seconds)
        {
            if (_brain == null)
            {
                return;
            }

            _brain.Distract(seconds);
            _canSee = false;
            Stop();
            _visual?.React(NpcReactionType.Dizzy, transform.position + transform.forward * 2f);
        }

        /// <summary>
        /// Finds every Head Keeper within <paramref name="radius"/> of a landed
        /// throwable and stuns them. Returns how many were distracted.
        /// </summary>
        public static int Distract(Vector3 position, float radius, float seconds)
        {
            int distracted = 0;
            for (int i = 0; i < Registry.Count; i++)
            {
                NpcController npc = Registry[i];
                if (npc == null || npc._role != NpcRole.HeadKeeper || npc._brain == null)
                {
                    continue;
                }

                if (FlatDistance(npc.transform.position, position) > radius)
                {
                    continue;
                }

                npc.Distract(seconds);
                distracted += 1;
            }

            return distracted;
        }

        /// <summary>Makes the NPC walk toward a heard noise.</summary>
        public void HearNoise(Vector3 position)
        {
            _noisePosition = position;
            _noiseTimer = 1.5f;
            _brain?.HearNoise();
        }

        /// <summary>Name shown in HUD reaction lines.</summary>
        public string DisplayName
        {
            get
            {
                switch (_role)
                {
                    case NpcRole.HeadKeeper:
                        return "Head Keeper";
                    case NpcRole.Keeper:
                        return "Zookeeper";
                    default:
                        return "Visitor";
                }
            }
        }

        /// <summary>Clears the registry. PlayMode tests call this between scenes.</summary>
        public static void ClearRegistry()
        {
            Registry.Clear();
        }
    }
}

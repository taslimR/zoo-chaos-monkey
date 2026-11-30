using UnityEngine;
using ZooChaos.Pranks;

namespace ZooChaos.AI
{
    /// <summary>Who the NPC is and therefore how it reacts to chaos.</summary>
    public enum NpcRole
    {
        Keeper,
        Visitor,
        HeadKeeper
    }

    /// <summary>AI states shared by keepers and visitors.</summary>
    public enum NpcState
    {
        Patrol,
        Suspicious,
        Chase,
        Reacting,
        Return,
        Wander,
        Flee
    }

    /// <summary>
    /// Pure state machine for NPC behaviour. Keeping this free of MonoBehaviour
    /// makes suspicion curve and state transitions unit-testable.
    /// </summary>
    public sealed class NpcBrain
    {
        public NpcRole Role { get; set; }

        /// <summary>Head Keepers share keeper rules but add elite behaviour.</summary>
        public bool IsKeeper => Role == NpcRole.Keeper || Role == NpcRole.HeadKeeper;

        public NpcState State { get; private set; } = NpcState.Patrol;
        public float Suspicion { get; private set; }
        public float StateTime { get; private set; }
        public bool CanSee { get; private set; }
        public float Distance { get; private set; }

        public float SuspicionGain { get; set; } = 1.35f;
        public float SuspicionDecay { get; set; } = 0.55f;
        public float LoseSightSeconds { get; set; } = 2.5f;
        public float ReactionSeconds { get; set; } = 1.6f;
        public float CatchDistance { get; set; } = 1.25f;

        private float _lostTimer;
        private float _reactionTimer;
        private float _fleeTimer;
        private bool _wantsCatch;

        public NpcBrain(NpcRole role)
        {
            Role = role;
        }

        /// <summary>Set once when the monkey is caught; the controller consumes it.</summary>
        public bool ConsumeCatch()
        {
            if (!_wantsCatch)
            {
                return false;
            }

            _wantsCatch = false;
            return true;
        }

        /// <summary>Forces the reaction state after a prank or scare.</summary>
        public void React(NpcReactionType reaction, float seconds)
        {
            State = NpcState.Reacting;
            StateTime = 0f;
            _reactionTimer = Mathf.Max(0.2f, seconds);
            _fleeTimer = 0f;
            if (reaction == NpcReactionType.Dizzy || reaction == NpcReactionType.Slip)
            {
                Suspicion = 0f;
            }
        }

        /// <summary>Reacts to a noise the NPC heard but did not see.</summary>
        public void HearNoise()
        {
            if (State == NpcState.Chase || State == NpcState.Reacting)
            {
                return;
            }

            Suspicion = Mathf.Max(Suspicion, 0.6f);
            if (State == NpcState.Patrol || State == NpcState.Return || State == NpcState.Wander)
            {
                Enter(NpcState.Suspicious);
            }
        }

        /// <summary>
        /// Raises suspicion after another keeper whistles. Chasing NPCs keep
        /// chasing; patrolling allies turn suspicious.
        /// </summary>
        public void Alert(float suspicion)
        {
            Suspicion = Mathf.Clamp01(Mathf.Max(Suspicion, suspicion));
            if (State == NpcState.Patrol || State == NpcState.Return || State == NpcState.Wander)
            {
                Enter(NpcState.Suspicious);
            }
        }

        /// <summary>
        /// Stuns the NPC and clears suspicion so the monkey can escape. Used when
        /// a throwable lands close enough to startle the Head Keeper.
        /// </summary>
        public void Distract(float seconds)
        {
            State = NpcState.Reacting;
            StateTime = 0f;
            _reactionTimer = Mathf.Max(0.2f, seconds);
            _fleeTimer = 0f;
            _lostTimer = 0f;
            _wantsCatch = false;
            Suspicion = 0f;
        }

        public void ArrivedAtRoutePoint()
        {
            if (State == NpcState.Return)
            {
                Enter(NpcState.Patrol);
            }
        }

        public void Reset()
        {
            State = NpcState.Patrol;
            Suspicion = 0f;
            StateTime = 0f;
            _lostTimer = 0f;
            _reactionTimer = 0f;
            _fleeTimer = 0f;
            _wantsCatch = false;
        }

        /// <summary>Advances one AI tick. Detection is done by the controller.</summary>
        public void Tick(float deltaTime, bool canSee, bool heard, float distance)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            StateTime += deltaTime;
            CanSee = canSee;
            Distance = distance;

            if (heard)
            {
                HearNoise();
            }

            float gain = canSee ? SuspicionGain : -SuspicionDecay;
            if (canSee)
            {
                _lostTimer = 0f;
                Suspicion = Mathf.Clamp01(Suspicion + gain * deltaTime);
            }
            else
            {
                _lostTimer += deltaTime;
                Suspicion = Mathf.Clamp01(Suspicion + gain * deltaTime);
            }

            switch (State)
            {
                case NpcState.Patrol:
                case NpcState.Wander:
                    if (Role == NpcRole.Visitor)
                    {
                        if (canSee && distance < 7f)
                        {
                            Enter(NpcState.Flee);
                        }
                    }
                    else if (Suspicion >= 1f)
                    {
                        Enter(NpcState.Chase);
                    }
                    else if (Suspicion >= 0.35f)
                    {
                        Enter(NpcState.Suspicious);
                    }

                    break;

                case NpcState.Suspicious:
                    if (Role == NpcRole.Visitor && canSee && distance < 6f)
                    {
                        Enter(NpcState.Flee);
                    }
                    else if (Suspicion >= 1f && IsKeeper)
                    {
                        Enter(NpcState.Chase);
                    }
                    else if (Suspicion <= 0.04f)
                    {
                        Enter(NpcState.Return);
                    }

                    break;

                case NpcState.Chase:
                    if (distance <= CatchDistance)
                    {
                        _wantsCatch = true;
                    }
                    else if (_lostTimer > LoseSightSeconds)
                    {
                        Enter(NpcState.Suspicious);
                    }

                    break;

                case NpcState.Reacting:
                    _reactionTimer -= deltaTime;
                    if (_reactionTimer <= 0f)
                    {
                        if (IsKeeper)
                        {
                            Enter(Suspicion >= 0.4f && _lostTimer < LoseSightSeconds ? NpcState.Chase : NpcState.Return);
                        }
                        else
                        {
                            Enter(NpcState.Return);
                        }
                    }

                    break;

                case NpcState.Flee:
                    _fleeTimer += deltaTime;
                    if (!canSee && _fleeTimer > 2f)
                    {
                        Enter(NpcState.Return);
                    }

                    break;

                case NpcState.Return:
                    if (Suspicion >= 1f && IsKeeper)
                    {
                        Enter(NpcState.Chase);
                    }
                    else if (canSee && Suspicion > 0.5f)
                    {
                        Enter(NpcState.Suspicious);
                    }

                    break;
            }
        }

        private void Enter(NpcState next)
        {
            State = next;
            StateTime = 0f;
            if (next != NpcState.Flee)
            {
                _fleeTimer = 0f;
            }

            if (next != NpcState.Reacting)
            {
                _reactionTimer = 0f;
            }
        }
    }
}

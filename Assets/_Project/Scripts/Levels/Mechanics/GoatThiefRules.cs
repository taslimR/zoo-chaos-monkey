using UnityEngine;

namespace ZooChaos.Levels.Mechanics
{
    /// <summary>
    /// Pure tuning and gating rules for the Petting Zoo goat thief. Keeping the
    /// distances, timers, and steal clamp here lets EditMode tests verify the
    /// mechanic without a scene or a running GameObject.
    /// </summary>
    public static class GoatThiefRules
    {
        /// <summary>The goat notices a visible player inside this radius.</summary>
        public const float NoticeRadius = 8f;

        /// <summary>Contact range at which the goat can take coins.</summary>
        public const float StealRadius = 1.2f;

        /// <summary>How long the goat runs after a theft.</summary>
        public const float FleeSeconds = 4f;

        /// <summary>Flee speed relative to the goat's normal wander speed.</summary>
        public const float FleeSpeedMultiplier = 1.6f;

        /// <summary>Time before the goat may steal again.</summary>
        public const float StealCooldownSeconds = 12f;

        /// <summary>Theft is disabled for this long after the level starts.</summary>
        public const float StartupDelaySeconds = 5f;

        /// <summary>A single theft never takes more than this many coins.</summary>
        public const int MaxStealCoins = 8;

        /// <summary>A prank inside this radius makes the goat drop its loot.</summary>
        public const float DropRadius = 4f;

        /// <summary>Normal wander pace in metres per second.</summary>
        public const float WanderSpeed = 1.4f;

        /// <summary>Pace used while walking over to a visible player.</summary>
        public const float ApproachSpeed = 2.4f;

        /// <summary>
        /// True when the goat should notice and walk toward the player. Hidden
        /// players, tutorials, the opening grace period, and an active theft
        /// cooldown all suppress the chase.
        /// </summary>
        public static bool CanNoticePlayer(
            bool hidden,
            bool tutorial,
            float elapsedSeconds,
            float cooldownRemaining,
            float distance)
        {
            return !hidden
                && !tutorial
                && elapsedSeconds >= StartupDelaySeconds
                && cooldownRemaining <= 0f
                && distance <= NoticeRadius;
        }

        /// <summary>
        /// True when the goat is in contact range, allowed to steal, and the
        /// player actually has coins to take.
        /// </summary>
        public static bool CanSteal(
            bool hidden,
            bool tutorial,
            float elapsedSeconds,
            float cooldownRemaining,
            float distance,
            int availableCoins)
        {
            return availableCoins > 0
                && distance <= StealRadius
                && CanNoticePlayer(hidden, tutorial, elapsedSeconds, cooldownRemaining, distance);
        }

        /// <summary>Clamps a theft to the wallet balance and the eight-coin cap.</summary>
        public static int StealAmount(int availableCoins)
        {
            return Mathf.Clamp(availableCoins, 0, MaxStealCoins);
        }

        /// <summary>True when a prank landed close enough to startle the goat.</summary>
        public static bool CanDropCoins(float distance)
        {
            return distance <= DropRadius;
        }

        /// <summary>Flat distance used for all goat checks so height never matters.</summary>
        public static float PlanarDistance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}

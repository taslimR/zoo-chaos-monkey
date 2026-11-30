using UnityEngine;

namespace ZooChaos.AI
{
    /// <summary>
    /// Tuning for the zone-finale Head Keeper. Multipliers and reaction radii live
    /// here so the runtime controller and EditMode tests share one source of truth.
    /// </summary>
    public static class EliteKeeperRules
    {
        /// <summary>Head Keepers see further than a regular zookeeper.</summary>
        public const float VisionRangeMultiplier = 1.35f;

        /// <summary>Head Keepers patrol deliberately, at 80% of the normal pace.</summary>
        public const float PatrolSpeedMultiplier = 0.8f;

        /// <summary>Keepers within this radius hear the Head Keeper's whistle.</summary>
        public const float WhistleAlertRadius = 12f;

        /// <summary>Suspicion injected into keepers that hear the whistle.</summary>
        public const float WhistleSuspicion = 0.65f;

        /// <summary>Minimum gap between whistle calls.</summary>
        public const float WhistleCooldownSeconds = 4f;

        /// <summary>A throwable landing inside this radius startles the Head Keeper.</summary>
        public const float DistractRadius = 3f;

        /// <summary>How long a startled Head Keeper stays stunned.</summary>
        public const float DistractSeconds = 4f;

        public static bool IsElite(NpcRole role)
        {
            return role == NpcRole.HeadKeeper;
        }

        public static float VisionRange(NpcRole role, float baseRange)
        {
            return IsElite(role) ? baseRange * VisionRangeMultiplier : baseRange;
        }

        public static float PatrolSpeed(NpcRole role, float baseSpeed)
        {
            return IsElite(role) ? baseSpeed * PatrolSpeedMultiplier : baseSpeed;
        }
    }
}

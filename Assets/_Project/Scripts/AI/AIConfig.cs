using UnityEngine;

namespace ZooChaos.AI
{
    /// <summary>Shared NPC tuning. Per-role multipliers keep keepers sharper than visitors.</summary>
    [CreateAssetMenu(fileName = "AIConfig", menuName = "Monkey Prank/AI Config")]
    public sealed class AIConfig : ScriptableObject
    {
        [Header("Patrol")]
        public float patrolSpeed = 1.8f;
        public float chaseSpeed = 4.6f;
        public float waypointTolerance = 0.5f;
        public float idleAtWaypointSeconds = 1.2f;

        [Header("Senses")]
        public float visionRange = 9f;
        public float visionAngle = 68f;
        public float hearingRadius = 8f;
        public float suspicionGainPerSecond = 1.35f;
        public float suspicionDecayPerSecond = 0.55f;
        public float catchDistance = 1.25f;
        public float loseSightSeconds = 2.5f;

        [Header("Reactions")]
        public float reactionSeconds = 1.6f;
        public float stunSeconds = 2.2f;
        public float staggerSeconds = 0.18f;

        [Header("Mobile cost")]
        public float slowTickSeconds = 0.1f;

        [Header("Debug")]
        public bool showVisionCones;
    }
}

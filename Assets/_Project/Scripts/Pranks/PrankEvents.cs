using System;
using UnityEngine;

namespace ZooChaos.Pranks
{
    /// <summary>
    /// Lightweight global signal for "a prank landed here". LevelController,
    /// NPCs, and the HUD subscribe; targets never need direct references to them.
    /// </summary>
    public static class PrankEvents
    {
        /// <summary>Raised with (prank type, world position, chaos points).</summary>
        public static event Action<PrankType, Vector3, float> PrankExecuted;

        /// <summary>Raised when a prank affects an NPC so the HUD can show a reaction line.</summary>
        public static event Action<string> ReactionShown;

        public static void Raise(PrankType type, Vector3 position, float chaos)
        {
            PrankExecuted?.Invoke(type, position, chaos);
        }

        public static void ShowReaction(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                ReactionShown?.Invoke(message);
            }
        }

        /// <summary>Drops all listeners. Tests call this between cases.</summary>
        public static void Clear()
        {
            PrankExecuted = null;
            ReactionShown = null;
        }
    }
}

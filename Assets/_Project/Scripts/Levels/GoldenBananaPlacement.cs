using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Where a hidden Golden Banana can sit in a level.</summary>
    public enum GoldenBananaAnchorKind
    {
        ClimbRoute,
        HideSpot,
        Booth
    }

    /// <summary>
    /// Pure Golden Banana placement maths. The level builder gathers real
    /// anchors from the built geometry and this class picks one deterministically
    /// from the level seed, so a replay always hides the banana in the same spot.
    /// Kept free of scene objects so EditMode tests can cover the selection rules.
    /// </summary>
    public static class GoldenBananaPlacement
    {
        /// <summary>Distance at which the monkey collects the banana.</summary>
        public const float CollectRadius = 1.2f;

        /// <summary>Root height that keeps the fruit inside the pickup radius.</summary>
        public const float SpawnHeight = 0.55f;

        /// <summary>A candidate anchor discovered while the level is being built.</summary>
        public readonly struct Candidate
        {
            public Candidate(GoldenBananaAnchorKind kind, Vector3 position)
            {
                Kind = kind;
                Position = position;
            }

            public GoldenBananaAnchorKind Kind { get; }

            public Vector3 Position { get; }
        }

        /// <summary>
        /// Maps a level seed onto a candidate slot. Uses its own stable mixing so
        /// the result does not depend on how many random values the rest of the
        /// layout consumed.
        /// </summary>
        public static int SelectIndex(int seed, int count)
        {
            if (count <= 0)
            {
                return -1;
            }

            uint value = unchecked((uint)seed * 2654435761u + 0x9E3779B9u);
            value ^= value >> 16;
            value *= 0x85EBCA6Bu;
            value ^= value >> 13;
            return (int)(value % (uint)count);
        }

        /// <summary>Picks one candidate from the seed. Returns false when there are none.</summary>
        public static bool TrySelect(
            int seed,
            IReadOnlyList<Candidate> candidates,
            out Candidate selected)
        {
            selected = default;
            int index = SelectIndex(seed, candidates != null ? candidates.Count : 0);
            if (index < 0)
            {
                return false;
            }

            selected = candidates[index];
            return true;
        }

        /// <summary>
        /// Moves an anchor behind the feature it belongs to, flattened onto the
        /// pickup height. <paramref name="outward"/> points away from the feature
        /// so the banana hides on the side facing away from the plaza.
        /// </summary>
        public static Vector3 Behind(Vector3 anchor, Vector3 outward, float clearance)
        {
            Vector3 flat = new Vector3(outward.x, 0f, outward.z);
            if (flat.sqrMagnitude < 0.0001f)
            {
                flat = Vector3.forward;
            }

            Vector3 point = anchor + flat.normalized * Mathf.Max(0f, clearance);
            point.y = SpawnHeight;
            return point;
        }

        /// <summary>True when a pickup at <paramref name="banana"/> is in reach.</summary>
        public static bool IsInRange(Vector3 player, Vector3 banana, float radius = CollectRadius)
        {
            return (banana - player).sqrMagnitude <= radius * radius;
        }
    }
}

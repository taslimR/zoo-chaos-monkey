using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Pranks
{
    /// <summary>
    /// Pure rules for prank chain reactions: which nearby props may join a
    /// burst, how far a chain may hop, and the per-hop chaos bonus. Kept free of
    /// scene objects so the selection logic is covered by EditMode tests.
    /// </summary>
    public static class PrankChainRules
    {
        public const int MaxDepth = 2;
        public const float Radius = 4.5f;
        public const int MaxTargetsPerHop = 2;
        public const float ChaosBonus = 0.25f;
        public const float BurstResetSeconds = 1f;
        public const float DelaySeconds = 0.2f;

        /// <summary>A prop considered for a chain hop.</summary>
        public readonly struct Candidate
        {
            public Candidate(int instanceId, Vector3 position, bool canBePranked)
            {
                InstanceId = instanceId;
                Position = position;
                CanBePranked = canBePranked;
            }

            public int InstanceId { get; }

            public Vector3 Position { get; }

            public bool CanBePranked { get; }
        }

        /// <summary>
        /// Depth 1 is the first chained hop; depth 2 is the one extra hop a
        /// chained prank may trigger. Anything beyond that stops.
        /// </summary>
        public static bool CanChain(int depth)
        {
            return depth >= 1 && depth <= MaxDepth;
        }

        /// <summary>
        /// Selects the nearest ready candidates inside <see cref="Radius"/>,
        /// marking them in <paramref name="used"/> so no prop fires twice in a
        /// burst. Returns how many targets were added to <paramref name="results"/>.
        /// </summary>
        public static int SelectTargets(
            Vector3 origin,
            int depth,
            IReadOnlyList<Candidate> candidates,
            ISet<int> used,
            IList<int> results)
        {
            if (results == null)
            {
                return 0;
            }

            results.Clear();

            if (!CanChain(depth) || candidates == null || used == null)
            {
                return 0;
            }

            float radiusSqr = Radius * Radius;
            while (results.Count < MaxTargetsPerHop)
            {
                int bestIndex = -1;
                float bestDistance = radiusSqr;

                for (int i = 0; i < candidates.Count; i++)
                {
                    Candidate candidate = candidates[i];
                    if (!candidate.CanBePranked || used.Contains(candidate.InstanceId))
                    {
                        continue;
                    }

                    float distance = (candidate.Position - origin).sqrMagnitude;
                    if (distance <= bestDistance)
                    {
                        bestDistance = distance;
                        bestIndex = i;
                    }
                }

                if (bestIndex < 0)
                {
                    break;
                }

                int selectedId = candidates[bestIndex].InstanceId;
                results.Add(selectedId);
                used.Add(selectedId);
            }

            return results.Count;
        }
    }
}

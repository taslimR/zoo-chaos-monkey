using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Bush, barrel, or tree the monkey can duck into to break line of sight.</summary>
    [DisallowMultipleComponent]
    public sealed class HideSpot : MonoBehaviour
    {
        private static readonly List<HideSpot> Registry = new List<HideSpot>();

        public float radius = 1.8f;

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

        public static bool TryFind(Vector3 position, float extraRange, out HideSpot spot)
        {
            spot = null;
            float best = float.MaxValue;
            for (int i = 0; i < Registry.Count; i++)
            {
                HideSpot candidate = Registry[i];
                if (candidate == null)
                {
                    continue;
                }

                float distance = Vector3.Distance(position, candidate.transform.position);
                if (distance <= candidate.radius + extraRange && distance < best)
                {
                    best = distance;
                    spot = candidate;
                }
            }

            return spot != null;
        }
    }
}

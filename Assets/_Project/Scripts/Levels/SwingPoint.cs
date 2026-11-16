using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Beam or branch the monkey can grab and swing from.</summary>
    [DisallowMultipleComponent]
    public sealed class SwingPoint : MonoBehaviour
    {
        private static readonly List<SwingPoint> Registry = new List<SwingPoint>();

        public float radius = 2.3f;
        public float arcHeight = 3.4f;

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

        public static bool TryFind(Vector3 position, out SwingPoint point)
        {
            point = null;
            float best = float.MaxValue;
            for (int i = 0; i < Registry.Count; i++)
            {
                SwingPoint candidate = Registry[i];
                if (candidate == null)
                {
                    continue;
                }

                float distance = Vector3.Distance(position, candidate.transform.position);
                if (distance <= candidate.radius && distance < best)
                {
                    best = distance;
                    point = candidate;
                }
            }

            return point != null;
        }
    }
}

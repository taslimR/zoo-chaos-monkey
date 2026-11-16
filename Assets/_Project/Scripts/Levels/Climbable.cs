using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Marks a surface the monkey can climb. Registered objects avoid physics queries per frame.</summary>
    [DisallowMultipleComponent]
    public sealed class Climbable : MonoBehaviour
    {
        private static readonly List<Climbable> Registry = new List<Climbable>();

        public float radius = 0.85f;
        public float height = 4f;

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

        public static bool TryFind(Vector3 position, float extraRange, out Climbable climbable)
        {
            climbable = null;
            float best = float.MaxValue;
            for (int i = 0; i < Registry.Count; i++)
            {
                Climbable candidate = Registry[i];
                if (candidate == null)
                {
                    continue;
                }

                Vector3 point = candidate.transform.position;
                float vertical = Mathf.Abs(position.y - point.y);
                if (vertical > candidate.height + 1f)
                {
                    continue;
                }

                float distance = Vector3.Distance(
                    new Vector3(position.x, 0f, position.z),
                    new Vector3(point.x, 0f, point.z));

                float range = candidate.radius + extraRange;
                if (distance <= range && distance < best)
                {
                    best = distance;
                    climbable = candidate;
                }
            }

            return climbable != null;
        }

        public Vector3 ClimbPoint(Vector3 from)
        {
            Vector3 direction = from - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
            {
                direction = -transform.forward;
            }

            return transform.position + direction.normalized * (radius + 0.15f);
        }
    }
}

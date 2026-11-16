using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Spinning coin. A distance check is cheaper than a trigger collider on mobile.</summary>
    [DisallowMultipleComponent]
    public sealed class CoinPickup : MonoBehaviour
    {
        private static readonly List<CoinPickup> Registry = new List<CoinPickup>();

        public int value = 1;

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

        private void Update()
        {
            transform.Rotate(0f, 140f * Time.deltaTime, 0f, Space.World);
        }

        public static int CollectNear(Vector3 position, float radius, int maxCoins = 2)
        {
            int collected = 0;
            float sqrRadius = radius * radius;
            for (int i = Registry.Count - 1; i >= 0 && collected < maxCoins; i--)
            {
                CoinPickup coin = Registry[i];
                if (coin == null)
                {
                    continue;
                }

                if ((coin.transform.position - position).sqrMagnitude <= sqrRadius)
                {
                    collected += coin.value;
                    Destroy(coin.gameObject);
                }
            }

            return collected;
        }
    }
}

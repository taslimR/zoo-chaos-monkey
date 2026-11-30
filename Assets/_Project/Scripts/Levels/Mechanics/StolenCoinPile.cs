using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Levels.Mechanics
{
    /// <summary>
    /// The pile of coins a goat thief is carrying. While attached to the goat it
    /// is only a visual; <see cref="Drop"/> makes it collectible by adding a
    /// <see cref="CoinPickup"/>. Uncollected piles are refunded when the level
    /// ends so stolen coins can never be lost permanently.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StolenCoinPile : MonoBehaviour
    {
        private static readonly List<StolenCoinPile> Registry = new List<StolenCoinPile>();

        private CoinPickup _pickup;
        private bool _dropped;

        public int Value { get; private set; }

        public bool IsDropped => _dropped;

        public static IReadOnlyList<StolenCoinPile> Active => Registry;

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

        /// <summary>Sets how many coins this pile is worth.</summary>
        public void Configure(int value)
        {
            Value = Mathf.Max(1, value);
        }

        /// <summary>Adds more stolen coins to the same pile.</summary>
        public void Add(int amount)
        {
            Value = Mathf.Max(1, Value + amount);
        }

        /// <summary>
        /// Detaches the pile from the goat and makes it collectible. The world
        /// position is preserved so the drop happens exactly where the goat was.
        /// </summary>
        public void Drop()
        {
            if (_dropped)
            {
                return;
            }

            _dropped = true;
            transform.SetParent(null, true);

            Vector3 position = transform.position;
            position.y = 0.9f;
            transform.position = position;

            _pickup = gameObject.AddComponent<CoinPickup>();
            _pickup.value = Value;
        }

        /// <summary>
        /// Returns every pile that is still on the ground to the player's wallet
        /// and removes it from the scene. Called when a level finishes.
        /// </summary>
        public static int RecoverUncollected()
        {
            int total = 0;
            for (int i = Registry.Count - 1; i >= 0; i--)
            {
                StolenCoinPile pile = Registry[i];
                if (pile == null)
                {
                    continue;
                }

                total += pile.Value;
                Destroy(pile.gameObject);
            }

            Registry.Clear();
            return total;
        }

        /// <summary>Drops the registry between tests.</summary>
        public static void ClearRegistry()
        {
            Registry.Clear();
        }
    }
}

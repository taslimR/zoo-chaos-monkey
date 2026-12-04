using System.Collections.Generic;
using UnityEngine;
using ZooChaos.Audio;
using ZooChaos.Core;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Hidden Golden Banana collectible. Mirrors <see cref="CoinPickup"/>: a
    /// static registry plus a distance check is cheaper than a trigger collider
    /// on mobile, and the pickup persists to the profile through GameManager.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GoldenBanana : MonoBehaviour
    {
        private static readonly List<GoldenBanana> Registry = new List<GoldenBanana>();

        private Vector3 _basePosition;
        private float _bobTime;
        private bool _collected;

        /// <summary>Level select index this banana belongs to. Set by the builder.</summary>
        public int LevelIndex { get; private set; } = -1;

        /// <summary>True once this pickup has been taken; the object is then destroyed.</summary>
        public bool Collected => _collected;

        /// <summary>Live bananas in the current scene.</summary>
        public static IReadOnlyList<GoldenBanana> Active => Registry;

        /// <summary>Pins the save slot this pickup writes to.</summary>
        public void Configure(int levelIndex)
        {
            LevelIndex = levelIndex;
        }

        private void OnEnable()
        {
            if (!Registry.Contains(this))
            {
                Registry.Add(this);
            }

            _basePosition = transform.position;
        }

        private void OnDisable()
        {
            Registry.Remove(this);
        }

        private void Update()
        {
            _bobTime += Time.deltaTime;
            transform.Rotate(0f, 115f * Time.deltaTime, 0f, Space.World);
            Vector3 position = _basePosition;
            position.y += Mathf.Sin(_bobTime * 2.6f) * 0.07f;
            transform.position = position;
        }

        /// <summary>
        /// Collects the first banana inside <paramref name="radius"/> and returns
        /// how many were taken. The monkey calls this on its pickup tick.
        /// </summary>
        public static int CollectNear(Vector3 position, float radius = GoldenBananaPlacement.CollectRadius)
        {
            float sqrRadius = radius * radius;
            for (int i = Registry.Count - 1; i >= 0; i--)
            {
                GoldenBanana banana = Registry[i];
                if (banana == null)
                {
                    continue;
                }

                if ((banana.transform.position - position).sqrMagnitude <= sqrRadius)
                {
                    banana.Collect();
                    return 1;
                }
            }

            return 0;
        }

        /// <summary>Drops the static list. Used between scenes and by tests.</summary>
        public static void ClearRegistry()
        {
            Registry.Clear();
        }

        private void Collect()
        {
            if (_collected)
            {
                return;
            }

            _collected = true;
            Vector3 position = transform.position;
            Color gold = new Color(1f, 0.84f, 0.2f);

            PropFactory.Burst(position + Vector3.up * 0.25f, gold, 34, 6.5f, 0.15f);
            PropFactory.Burst(position + Vector3.up * 0.3f, Color.white, 18, 4.5f, 0.1f);
            AudioManager.Instance?.Play("golden", 0.7f, 1.05f);

            GameManager manager = GameManager.Instance;
            if (manager != null && LevelIndex >= 0)
            {
                manager.CollectGoldenBanana(LevelIndex);
            }

            manager?.Toast("Golden Banana found!");
            LevelController.Instance?.Hud?.ShowGoldenBanana();

            Registry.Remove(this);
            if (Application.isPlaying)
            {
                Destroy(gameObject);
            }
            else
            {
                DestroyImmediate(gameObject);
            }
        }
    }
}

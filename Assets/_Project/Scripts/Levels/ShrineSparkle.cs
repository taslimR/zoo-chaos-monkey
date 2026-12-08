using UnityEngine;
using ZooChaos.UI;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Slow presentation animation for the Golden Banana shrine. The halo turns,
    /// the warm spotlight breathes, and a few pooled sparkles pop on a cadence.
    /// Purely cosmetic; it never touches the pickup or its trigger radius.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShrineSparkle : MonoBehaviour
    {
        private Transform _halo;
        private Light _light;
        private Vector3 _sparklePoint;
        private float _baseIntensity;
        private float _sparkleTimer;

        /// <summary>Wires the animated halo, light, and sparkle emission point.</summary>
        public void Configure(Transform halo, Light light, Vector3 sparklePoint)
        {
            _halo = halo;
            _light = light;
            _sparklePoint = sparklePoint;
            _baseIntensity = light != null ? light.intensity : 0f;
            _sparkleTimer = 0.8f;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                return;
            }

            if (_halo != null)
            {
                _halo.Rotate(0f, 32f * deltaTime, 0f, Space.World);
            }

            if (_light != null)
            {
                _light.intensity = _baseIntensity + Mathf.Sin(Time.time * 2.2f) * 0.18f;
            }

            _sparkleTimer -= deltaTime;
            if (_sparkleTimer > 0f)
            {
                return;
            }

            _sparkleTimer = 1.15f;
            WorldVfx.Sparkle(_sparklePoint);
        }
    }
}

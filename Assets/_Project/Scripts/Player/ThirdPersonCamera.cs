using UnityEngine;
using ZooChaos.Core;
using ZooChaos.Levels;

namespace ZooChaos.Player
{
    /// <summary>
    /// Follow camera with touch/mouse orbit and a sphere-cast collision pull-in.
    /// Menu mode slowly orbits a diorama so the main menu has motion without a
    /// separate Cinemachine rig.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [DisallowMultipleComponent]
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        public static ThirdPersonCamera Instance { get; private set; }

        public Transform Target { get; private set; }

        public Camera Camera => _camera;

        private Camera _camera;
        private PlayerConfig _config;
        private InputReader _input;
        private float _yaw;
        private float _pitch;
        private Vector3 _menuCenter;
        private bool _menuMode;
        private Vector3 _smoothVelocity;
        private float _trauma;

        /// <summary>Slow menu orbit, 20% calmer than the original 4 degrees/second.</summary>
        public const float MenuOrbitDegreesPerSecond = 3.2f;

        /// <summary>How quickly camera trauma drains per second.</summary>
        public const float TraumaDecayPerSecond = 1.6f;

        public float Trauma => _trauma;

        private void Awake()
        {
            Instance = this;
            _camera = GetComponent<Camera>();
            if (GetComponent<AudioListener>() == null)
            {
                gameObject.AddComponent<AudioListener>();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Configure(PlayerConfig config)
        {
            _config = config;
            _pitch = config != null ? config.cameraPitch : 16f;
            _camera.fieldOfView = 60f;
            _camera.nearClipPlane = 0.08f;
            _camera.farClipPlane = 160f;
        }

        public void SetTarget(Transform target, bool snap = true)
        {
            Target = target;
            _menuMode = false;
            if (snap)
            {
                _yaw = target != null ? target.eulerAngles.y : 0f;
                Snap();
            }
        }

        public void EnterMenuMode(Vector3 center)
        {
            Target = null;
            _menuMode = true;
            _menuCenter = center;
            _yaw = 25f;
            _pitch = 14f;
            Snap();
        }

        public void AddLook(Vector2 delta)
        {
            float sensitivity = CombineSensitivity(
                _config != null ? _config.cameraSensitivity : 1f,
                ProfileSensitivity());
            _yaw += delta.x * sensitivity;
            _pitch = Mathf.Clamp(_pitch - delta.y * sensitivity, -25f, 62f);
        }

        /// <summary>
        /// Combines the per-level camera tuning with the player's live sensitivity
        /// setting. Kept pure so the settings maths is testable without a scene.
        /// </summary>
        public static float CombineSensitivity(float configSensitivity, float profileSensitivity)
        {
            float config = configSensitivity > 0f ? configSensitivity : 1f;
            float profile = profileSensitivity > 0f ? profileSensitivity : 1f;
            return Mathf.Clamp(config * profile, 0.1f, 6f);
        }

        /// <summary>Reads the profile each frame so changing it applies immediately.</summary>
        private static float ProfileSensitivity()
        {
            GameManager manager = GameManager.Instance;
            return manager != null && manager.Save != null ? manager.Save.sensitivity : 1f;
        }

        /// <summary>
        /// Adds camera trauma in the 0..1 range. Shake strength is quadratic so
        /// small hits stay subtle while combo hits really rattle the frame.
        /// </summary>
        public void AddTrauma(float amount)
        {
            _trauma = AccumulateTrauma(_trauma, amount);
        }

        /// <summary>Pure accumulation helper, clamped to a full shake at 1.</summary>
        public static float AccumulateTrauma(float current, float amount)
        {
            return Mathf.Clamp01(Mathf.Max(0f, current) + Mathf.Max(0f, amount));
        }

        /// <summary>Drains trauma and never returns a negative value.</summary>
        public static float DecayTrauma(float current, float deltaTime, float decayPerSecond = TraumaDecayPerSecond)
        {
            float remaining = Mathf.Max(0f, current);
            float drain = Mathf.Max(0f, deltaTime) * Mathf.Max(0f, decayPerSecond);
            return Mathf.Max(0f, remaining - drain);
        }

        /// <summary>Quadratic response curve applied to the trauma value.</summary>
        public static float ShakeStrength(float trauma)
        {
            float clamped = Mathf.Clamp01(trauma);
            return clamped * clamped;
        }

        public void ApplyZone(ZonePalette palette)
        {
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = palette.Sky;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = palette.Fog;
            RenderSettings.fogStartDistance = 34f;
            RenderSettings.fogEndDistance = 105f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(palette.Sky, Color.white, 0.12f) * 0.92f;
            RenderSettings.ambientEquatorColor = Color.Lerp(palette.Sky, palette.Ground, 0.5f) * 0.78f;
            RenderSettings.ambientGroundColor = palette.Ground * 0.62f;
        }

        public void Snap()
        {
            if (_menuMode)
            {
                Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
                Vector3 position = _menuCenter - rotation * Vector3.forward * 19f + Vector3.up * 7.5f;
                transform.position = position;
                transform.rotation = Quaternion.LookRotation((_menuCenter + Vector3.up * 1.6f) - position);
                return;
            }

            if (Target == null)
            {
                return;
            }

            Quaternion orbit = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 pivot = Pivot();
            Vector3 desired = pivot - orbit * Vector3.forward * Distance() + orbit * Vector3.up * 0.15f;
            transform.position = ResolveCollision(pivot, desired);
            transform.rotation = Quaternion.LookRotation(pivot - transform.position, Vector3.up);
        }

        private void LateUpdate()
        {
            if (_config == null)
            {
                return;
            }

            if (_menuMode)
            {
                _trauma = 0f;
                _yaw += MenuOrbitDegreesPerSecond * Time.unscaledDeltaTime;
                Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
                Vector3 position = _menuCenter - rotation * Vector3.forward * 19f + Vector3.up * 7.5f;
                transform.position = Vector3.SmoothDamp(transform.position, position, ref _smoothVelocity, 0.4f, Mathf.Infinity, Time.unscaledDeltaTime);
                transform.rotation = Quaternion.LookRotation((_menuCenter + Vector3.up * 1.6f) - transform.position);
                return;
            }

            if (Target == null)
            {
                return;
            }

            _input = _input != null ? _input : InputReader.Instance;
            if (_input != null)
            {
                AddLook(_input.ConsumeLook() * 60f * Time.deltaTime);
            }

            Quaternion orbit = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 pivot = Pivot();
            Vector3 desired = pivot - orbit * Vector3.forward * Distance() + orbit * Vector3.up * 0.15f;
            Vector3 resolved = ResolveCollision(pivot, desired);

            float smoothing = 1f - Mathf.Exp(-12f * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, resolved, smoothing);
            transform.rotation = Quaternion.LookRotation(pivot - transform.position, Vector3.up);

            ApplyTrauma();
        }

        /// <summary>
        /// Post-solve shake layered on top of the normal camera. The profile's
        /// reduce-motion flag removes the effect entirely, including any trauma
        /// that was queued before the setting was turned on.
        /// </summary>
        private void ApplyTrauma()
        {
            if (IsReduceMotion())
            {
                _trauma = 0f;
                return;
            }

            _trauma = DecayTrauma(_trauma, Time.unscaledDeltaTime);
            if (_trauma <= 0f)
            {
                return;
            }

            float strength = ShakeStrength(_trauma);
            float time = Time.unscaledTime;

            float yaw = (Mathf.PerlinNoise(time * 26f, 0.13f) * 2f - 1f) * 2.6f * strength;
            float pitch = (Mathf.PerlinNoise(0.71f, time * 31f) * 2f - 1f) * 1.8f * strength;
            float roll = (Mathf.PerlinNoise(time * 22f, 7.3f) * 2f - 1f) * 2.2f * strength;
            transform.rotation *= Quaternion.Euler(pitch, yaw, roll);

            float sway = (Mathf.PerlinNoise(time * 31f, 3.1f) * 2f - 1f) * 0.16f * strength;
            float bob = (Mathf.PerlinNoise(4.7f, time * 29f) * 2f - 1f) * 0.12f * strength;
            transform.position += transform.right * sway + transform.up * bob;
        }

        private static bool IsReduceMotion()
        {
            GameManager manager = GameManager.Instance;
            return manager != null && manager.Save != null && manager.Save.reduceMotion;
        }

        private Vector3 Pivot()
        {
            float height = _config != null ? _config.cameraHeight : 1.55f;
            return Target.position + Vector3.up * height;
        }

        private float Distance()
        {
            return _config != null ? _config.cameraDistance : 5.4f;
        }

        private Vector3 ResolveCollision(Vector3 pivot, Vector3 desired)
        {
            Vector3 direction = desired - pivot;
            float distance = direction.magnitude;
            if (distance < 0.01f)
            {
                return desired;
            }

            float radius = _config != null ? _config.cameraCollisionRadius : 0.28f;
            int mask = ~((1 << 9) | (1 << 10) | (1 << 2));
            if (Physics.SphereCast(pivot, radius, direction.normalized, out RaycastHit hit, distance, mask, QueryTriggerInteraction.Ignore))
            {
                return pivot + direction.normalized * Mathf.Max(0.4f, hit.distance - 0.05f);
            }

            return desired;
        }
    }
}

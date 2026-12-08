using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Central place for the level's physical look: the per-world sun and fog,
    /// the shared URP post stack, and the monkey's warm rim light. Keeping the
    /// values here means every procedurally built level gets the same baseline
    /// grade while the palette and <see cref="WorldSpec"/> still drive the mood.
    /// </summary>
    public static class ZooLighting
    {
        public const float BloomIntensity = 0.35f;
        public const float BloomThreshold = 1.05f;
        public const float Saturation = 8f;
        public const float Contrast = 6f;
        public const float VignetteIntensity = 0.22f;
        public const float VignetteSmoothness = 0.42f;
        public const string PostVolumeName = "ZooChaosPostVolume";

        private static Volume _volume;
        private static VolumeProfile _profile;

        /// <summary>Applies the world's sun, ambient tint, and fog, then the shared grade.</summary>
        public static void ApplyEnvironment(Transform root, ZonePalette palette, WorldSpec world)
        {
            GameObject rig = PropFactory.Root(root, "Lighting");
            Light sun = FindSun(root);
            Light fill = null;

            if (sun == null)
            {
                GameObject sunGo = new GameObject("Sun");
                sunGo.transform.SetParent(rig.transform, false);
                sunGo.transform.rotation = Quaternion.Euler(48f, -34f, 0f);
                sun = sunGo.AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.66f;
                sun.shadowBias = 0.045f;
                RenderSettings.sun = sun;

                // A single shadowless bounce keeps the shaded sides readable
                // without paying for a second shadow-casting light.
                GameObject fillGo = new GameObject("SkyFill");
                fillGo.transform.SetParent(rig.transform, false);
                fillGo.transform.rotation = Quaternion.Euler(30f, 148f, 0f);
                Light bounce = fillGo.AddComponent<Light>();
                bounce.type = LightType.Directional;
                bounce.shadows = LightShadows.None;
                bounce.intensity = 0.42f;
                fill = bounce;
            }

            sun.color = world.SunColor;
            sun.intensity = Mathf.Max(0f, world.SunIntensity);

            if (fill != null)
            {
                fill.color = Color.Lerp(palette.Sky, Color.white, 0.35f);
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(palette.Sky, Color.white, 0.12f) * 0.92f;
            RenderSettings.ambientEquatorColor = Color.Lerp(palette.Sky, palette.Ground, 0.5f) * 0.78f;
            RenderSettings.ambientGroundColor = palette.Ground * 0.62f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = palette.Fog;
            RenderSettings.fogStartDistance = world.FogStart;
            RenderSettings.fogEndDistance = world.FogEnd;

            EnsurePostVolume(rig.transform);
        }

        /// <summary>
        /// Adds a warm, shadowless point light to the monkey so the character
        /// keeps a visible edge against every zone palette.
        /// </summary>
        public static Light AttachRimLight(Transform monkey, Color accent)
        {
            if (monkey == null)
            {
                return null;
            }

            Transform existing = monkey.Find("RimLight");
            if (existing != null)
            {
                return existing.GetComponent<Light>();
            }

            GameObject go = new GameObject("RimLight");
            go.transform.SetParent(monkey, false);
            go.transform.localPosition = new Vector3(0.35f, 1.85f, -0.7f);
            Light rim = go.AddComponent<Light>();
            rim.type = LightType.Point;
            rim.color = Color.Lerp(accent, new Color(1f, 0.72f, 0.36f), 0.55f);
            rim.intensity = 1.05f;
            rim.range = 3.2f;
            rim.shadows = LightShadows.None;
            return rim;
        }

        private static Light FindSun(Transform root)
        {
            Light[] lights = root.GetComponentsInChildren<Light>(true);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null && lights[i].type == LightType.Directional)
                {
                    return lights[i];
                }
            }

            Light[] sceneLights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < sceneLights.Length; i++)
            {
                if (sceneLights[i] != null && sceneLights[i].type == LightType.Directional)
                {
                    return sceneLights[i];
                }
            }

            return null;
        }

        private static void EnsurePostVolume(Transform parent)
        {
            if (_volume == null)
            {
                Volume[] volumes = Object.FindObjectsByType<Volume>(FindObjectsSortMode.None);
                for (int i = 0; i < volumes.Length; i++)
                {
                    if (volumes[i] != null && volumes[i].name == PostVolumeName)
                    {
                        _volume = volumes[i];
                        break;
                    }
                }
            }

            if (_volume == null)
            {
                GameObject go = new GameObject(PostVolumeName);
                go.transform.SetParent(parent, false);
                _volume = go.AddComponent<Volume>();
                _volume.isGlobal = true;
                _volume.priority = 250f;
            }

            if (_profile == null)
            {
                _profile = BuildProfile();
            }

            _volume.sharedProfile = _profile;
        }

        private static VolumeProfile BuildProfile()
        {
            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "ZooChaosPostProfile";
            profile.hideFlags = HideFlags.DontSave;

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(BloomIntensity);
            bloom.threshold.Override(BloomThreshold);
            bloom.scatter.Override(0.62f);

            Tonemapping tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.Override(TonemappingMode.ACES);

            ColorAdjustments color = profile.Add<ColorAdjustments>(true);
            color.saturation.Override(Saturation);
            color.contrast.Override(Contrast);

            Vignette vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(VignetteIntensity);
            vignette.smoothness.Override(VignetteSmoothness);

            FilmGrain grain = profile.Add<FilmGrain>(true);
            grain.intensity.Override(0f);
            grain.active = false;

            return profile;
        }
    }
}

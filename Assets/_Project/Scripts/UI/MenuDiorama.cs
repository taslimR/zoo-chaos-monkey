using UnityEngine;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Player;

namespace ZooChaos.UI
{
    /// <summary>
    /// Small animated zoo diorama behind the main menu. The persistent camera
    /// orbits it so the menu has motion without a dedicated scene rig.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MenuDiorama : MonoBehaviour
    {
        private Transform _monkey;
        private MonkeyVisual _monkeyVisual;

        /// <summary>Builds the menu diorama under this transform.</summary>
        public void Build()
        {
            ZonePalette palette = ZonePalette.For(ZoneTheme.Entrance);

            GameObject sun = new GameObject("MenuSun");
            sun.transform.SetParent(transform, false);
            sun.transform.rotation = Quaternion.Euler(46f, -28f, 0f);
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.86f);
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;

            PropFactory.Box(transform, "MenuGround", new Vector3(0f, -0.3f, 0f),
                new Vector3(70f, 0.6f, 70f), palette.Ground).isStatic = true;

            PropFactory.Cylinder(transform, "MenuPath", new Vector3(0f, 0.02f, 0f),
                new Vector3(8f, 0.02f, 8f), palette.Path, false);
            PropFactory.Fountain(transform, "MenuFountain", new Vector3(0f, 0f, 0f),
                palette.Structure, palette.Secondary);

            PropFactory.Sign(transform, "MenuSign", new Vector3(0f, 0f, -7.5f), "ZOO CHAOS",
                palette.Accent, palette.Structure, 0f);

            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f * Mathf.Deg2Rad;
                Vector3 position = new Vector3(Mathf.Cos(angle) * 12f, 0f, Mathf.Sin(angle) * 12f);
                if (i % 2 == 0)
                {
                    PropFactory.Tree(transform, "MenuTree" + i, position, 1.15f, palette.Foliage, palette.Structure);
                }
                else
                {
                    PropFactory.Palm(transform, "MenuPalm" + i, position, 1f, palette.Foliage, palette.Structure);
                }
            }

            PropFactory.Bench(transform, "MenuBenchA", new Vector3(-4.6f, 0f, 4.2f), palette.Structure)
                .transform.localRotation = Quaternion.Euler(0f, 35f, 0f);
            PropFactory.Bench(transform, "MenuBenchB", new Vector3(4.6f, 0f, 4.2f), palette.Structure)
                .transform.localRotation = Quaternion.Euler(0f, -35f, 0f);
            PropFactory.BalloonStand(transform, "MenuBalloons", new Vector3(-6.5f, 0f, 1.5f),
                palette.Structure, new[] { palette.Accent, palette.Secondary, new Color(0.95f, 0.4f, 0.5f) });
            PropFactory.Animal(transform, "MenuElephant", new Vector3(-8f, 0f, 6f), "elephant",
                new Color(0.62f, 0.6f, 0.58f), palette.Structure);
            PropFactory.Animal(transform, "MenuGiraffe", new Vector3(8.5f, 0f, 6.5f), "giraffe",
                new Color(0.94f, 0.78f, 0.42f), palette.Accent);

            GameObject monkeyObject = new GameObject("MenuMonkey");
            monkeyObject.transform.SetParent(transform, false);
            monkeyObject.transform.localPosition = new Vector3(0f, 0.1f, 2.6f);
            _monkey = monkeyObject.transform;
            _monkeyVisual = monkeyObject.AddComponent<MonkeyVisual>();
            _monkeyVisual.ApplySkin(GameManager.Instance != null ? GameManager.Instance.Save.selectedSkin : "Classic");

            for (int i = 0; i < 3; i++)
            {
                float angle = (i * 120f + 30f) * Mathf.Deg2Rad;
                PropFactory.Coin(transform, "MenuCoin" + i,
                    new Vector3(Mathf.Cos(angle) * 3.4f, 1.1f + i * 0.25f, Mathf.Sin(angle) * 3.4f));
            }

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = palette.Sky * 0.7f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = palette.Fog;
            RenderSettings.fogStartDistance = 26f;
            RenderSettings.fogEndDistance = 70f;
        }

        private void Update()
        {
            if (_monkey == null || _monkeyVisual == null)
            {
                return;
            }

            float time = Time.unscaledTime;
            _monkey.localRotation = Quaternion.Euler(0f, Mathf.Sin(time * 0.5f) * 22f, 0f);
            float prankPulse = Mathf.Max(0f, Mathf.Sin(time * 1.6f));
            _monkeyVisual.Animate(1.3f, true, false, false, false,
                prankPulse > 0.86f ? 0.45f : 0f, false, false);
        }
    }
}

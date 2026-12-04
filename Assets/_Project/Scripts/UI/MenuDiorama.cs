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
            sun.transform.rotation = Quaternion.Euler(44f, -34f, 0f);
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.93f, 0.8f);
            light.intensity = 1.28f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.6f;

            GameObject fill = new GameObject("MenuFill");
            fill.transform.SetParent(transform, false);
            fill.transform.rotation = Quaternion.Euler(28f, 150f, 0f);
            Light bounce = fill.AddComponent<Light>();
            bounce.type = LightType.Directional;
            bounce.color = new Color(0.6f, 0.76f, 1f);
            bounce.intensity = 0.4f;
            bounce.shadows = LightShadows.None;

            PropFactory.Box(transform, "MenuGround", new Vector3(0f, -0.3f, 0f),
                new Vector3(70f, 0.6f, 70f), palette.Ground).isStatic = true;

            PropFactory.Cylinder(transform, "MenuPath", new Vector3(0f, 0.02f, 0f),
                new Vector3(8f, 0.02f, 8f), palette.Path, false);
            PropFactory.Fountain(transform, "MenuFountain", new Vector3(0f, 0f, 0f),
                palette.Structure, palette.Secondary);

            PropFactory.Sign(transform, "MenuSign", new Vector3(0f, 0f, -7.5f), "MONKEY PRANK",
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

            PropFactory.Topiary(transform, "MenuTopiaryA", new Vector3(-3.2f, 0f, -6.4f), 1f, palette.Foliage);
            PropFactory.Topiary(transform, "MenuTopiaryB", new Vector3(3.2f, 0f, -6.4f), 1f, palette.Foliage);

            // Low greenery closes the back of the diorama so the orbit always
            // ends on foliage instead of the ground plane edge.
            for (int i = 0; i < 10; i++)
            {
                float angle = i * 36f + 8f;
                float radius = 17f + (i % 3) * 1.6f;
                ShapeKit.Blob(transform, "MenuBackdrop" + i,
                    new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * radius, 2.6f + (i % 2) * 0.7f,
                        Mathf.Sin(angle * Mathf.Deg2Rad) * radius),
                    new Vector3(7f, 5.4f, 6.5f) * (0.85f + (i % 3) * 0.08f),
                    palette.Foliage * (0.84f + (i % 2) * 0.08f), i, false, 0.1f);
            }

            PropFactory.Bench(transform, "MenuBenchA", new Vector3(-4.6f, 0f, 4.2f), palette.Structure)
                .transform.localRotation = Quaternion.Euler(0f, 35f, 0f);
            PropFactory.Bench(transform, "MenuBenchB", new Vector3(4.6f, 0f, 4.2f), palette.Structure)
                .transform.localRotation = Quaternion.Euler(0f, -35f, 0f);

            PropFactory.Planter(transform, "MenuPlanterA", new Vector3(-5.6f, 0f, -1.4f), 2.1f,
                palette.Structure, palette.Foliage, new Color(1f, 0.52f, 0.7f))
                .transform.localRotation = Quaternion.Euler(0f, 28f, 0f);
            PropFactory.Planter(transform, "MenuPlanterB", new Vector3(5.6f, 0f, -1.4f), 2.1f,
                palette.Structure, palette.Foliage, new Color(1f, 0.8f, 0.32f))
                .transform.localRotation = Quaternion.Euler(0f, -28f, 0f);
            PropFactory.LitterBin(transform, "MenuBin", new Vector3(4.4f, 0f, 6.2f),
                palette.Secondary, palette.Structure);

            for (int i = 0; i < 10; i++)
            {
                float angle = i * 36f + 12f;
                Vector3 point = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * 4.9f, 0.05f,
                    Mathf.Sin(angle * Mathf.Deg2Rad) * 4.9f);
                PropFactory.PathStone(transform, "MenuStone" + i, point,
                    Color.Lerp(palette.Path, palette.Structure, 0.5f));
            }

            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72f + 40f;
                Vector3 point = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * 9.5f, 0f,
                    Mathf.Sin(angle * Mathf.Deg2Rad) * 9.5f);
                PropFactory.FlowerPatch(transform, "MenuFlowers" + i, point,
                    palette.Foliage, i % 2 == 0 ? new Color(1f, 0.6f, 0.75f) : new Color(1f, 0.86f, 0.34f));
            }
            PropFactory.BalloonStand(transform, "MenuBalloons", new Vector3(-6.5f, 0f, 1.5f),
                palette.Structure, new[] { palette.Accent, palette.Secondary, new Color(0.95f, 0.4f, 0.5f) });
            PropFactory.Animal(transform, "MenuElephant", new Vector3(-8f, 0f, 6f), "elephant",
                new Color(0.62f, 0.6f, 0.58f), palette.Structure);
            PropFactory.Animal(transform, "MenuGiraffe", new Vector3(8.5f, 0f, 6.5f), "giraffe",
                new Color(0.94f, 0.78f, 0.42f), palette.Accent);

            GameObject monkeyObject = new GameObject("MenuMonkey");
            monkeyObject.transform.SetParent(transform, false);
            // Stand the hero on the near rim of the fountain so the opening
            // camera sees the face instead of the fountain blocking the model.
            monkeyObject.transform.localPosition = new Vector3(0f, 0.1f, -3.6f);
            _monkey = monkeyObject.transform;
            _monkeyVisual = monkeyObject.AddComponent<MonkeyVisual>();
            _monkeyVisual.ApplySkin(GameManager.Instance != null ? GameManager.Instance.Save.selectedSkin : "Classic");

            for (int i = 0; i < 3; i++)
            {
                float angle = (i * 120f + 15f) * Mathf.Deg2Rad;
                PropFactory.Coin(transform, "MenuCoin" + i,
                    new Vector3(Mathf.Cos(angle) * 3.2f, 1.1f + i * 0.25f, Mathf.Sin(angle) * 3.2f));
            }

            RenderSettings.sun = light;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(palette.Sky, Color.white, 0.12f) * 0.95f;
            RenderSettings.ambientEquatorColor = Color.Lerp(palette.Sky, palette.Ground, 0.5f) * 0.8f;
            RenderSettings.ambientGroundColor = palette.Ground * 0.62f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = palette.Fog;
            RenderSettings.fogStartDistance = 24f;
            RenderSettings.fogEndDistance = 64f;
        }

        private void Update()
        {
            if (_monkey == null || _monkeyVisual == null)
            {
                return;
            }

            float time = Time.unscaledTime;
            _monkey.localRotation = Quaternion.Euler(0f, 155f + Mathf.Sin(time * 0.5f) * 22f, 0f);
            float prankPulse = Mathf.Max(0f, Mathf.Sin(time * 1.6f));
            _monkeyVisual.Animate(1.3f, true, false, false, false,
                prankPulse > 0.86f ? 0.45f : 0f, false, false);
        }
    }
}

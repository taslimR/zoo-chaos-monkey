using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ZooChaos.AI;
using ZooChaos.Levels;
using ZooChaos.Player;
using ZooChaos.UI;

namespace ZooChaos.EditorTools
{
    /// <summary>
    /// Renders the loading-screen fallback key art from the menu diorama. The
    /// generated PNG is a one-off asset; run this only when the painted key art
    /// is unavailable.
    /// </summary>
    public static class LoadingKeyArtBuilder
    {
        private const string OutputPath = "Assets/_Project/Resources/ZooChaos/UI/LoadingKeyArt.png";
        private const int Width = 1920;
        private const int Height = 1080;

        [MenuItem("Tools/Monkey Prank/Render Loading Key Art", priority = 44)]
        public static void Render()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject dioramaObject = new GameObject("LoadingDiorama");
            MenuDiorama diorama = dioramaObject.AddComponent<MenuDiorama>();
            diorama.Build();

            GameObject sign = GameObject.Find("MenuSign");
            if (sign != null)
            {
                Object.DestroyImmediate(sign);
            }

            StageSky();
            StageMonkey();
            StageGiraffe();
            StageElephant();
            StageKeeper();

            ConfigureDuskLighting();

            GameObject cameraObject = new GameObject("LoadingKeyArtCamera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 45f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 120f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.98f, 0.56f, 0.3f);
            camera.allowHDR = true;
            camera.allowMSAA = true;
            cameraObject.transform.position = new Vector3(0f, 2.7f, -8.5f);
            cameraObject.transform.LookAt(new Vector3(0f, 1.5f, 1.5f));

            RenderTexture target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 4,
                name = "LoadingKeyArtTarget"
            };
            target.Create();

            RenderTexture previous = RenderTexture.active;
            camera.targetTexture = target;
            camera.Render();

            RenderTexture.active = target;
            Texture2D texture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0f, 0f, Width, Height), 0, 0);
            texture.Apply();

            RenderTexture.active = previous;
            camera.targetTexture = null;
            target.Release();

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath) ?? "Assets");
            File.WriteAllBytes(OutputPath, texture.EncodeToPNG());

            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(cameraObject);
            Object.DestroyImmediate(dioramaObject);

            AssetDatabase.ImportAsset(OutputPath, ImportAssetOptions.ForceUpdate);
            ConfigureImporter();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity");
            Debug.Log("ZooChaos: rendered loading key art to " + OutputPath);
        }

        private static void StageSky()
        {
            GameObject skyObject = new GameObject("KeyArtSky");
            SpriteRenderer sky = skyObject.AddComponent<SpriteRenderer>();
            sky.sprite = BuildSkySprite();
            sky.sortingOrder = -100;
            skyObject.transform.position = new Vector3(0f, 9f, 38f);
            // The gradient texture is 4 px wide, so a small scale leaves a
            // narrow strip instead of a full backdrop. 2600 x 0.04 = 104 world
            // units, which comfortably covers the camera frustum at z = 38.
            skyObject.transform.localScale = new Vector3(2600f, 44f, 1f);
            skyObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            GameObject sun = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sun.name = "KeyArtSun";
            sun.transform.position = new Vector3(-8f, 8.5f, 34f);
            sun.transform.localScale = Vector3.one * 6.5f;
            Object.DestroyImmediate(sun.GetComponent<Collider>());
            Material sunMaterial = new Material(Shader.Find("Unlit/Color"))
            {
                color = new Color(1f, 0.88f, 0.5f)
            };
            sun.GetComponent<Renderer>().sharedMaterial = sunMaterial;
        }

        private static Sprite BuildSkySprite()
        {
            const int width = 4;
            const int height = 256;
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color bottom = new Color(1f, 0.62f, 0.32f);
            Color middle = new Color(0.96f, 0.44f, 0.3f);
            Color top = new Color(0.34f, 0.16f, 0.32f);
            for (int y = 0; y < height; y++)
            {
                float t = y / (float)(height - 1);
                Color color = t < 0.55f
                    ? Color.Lerp(bottom, middle, t / 0.55f)
                    : Color.Lerp(middle, top, (t - 0.55f) / 0.45f);
                for (int x = 0; x < width; x++)
                {
                    texture.SetPixel(x, y, color);
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        }

        private static void StageMonkey()
        {
            GameObject monkey = GameObject.Find("MenuMonkey");
            if (monkey == null)
            {
                return;
            }

            monkey.transform.localPosition = new Vector3(1.6f, 0.1f, -4.3f);
            monkey.transform.localRotation = Quaternion.Euler(0f, 165f, 0f);
            monkey.transform.localScale = Vector3.one * 1.4f;

            MonkeyVisual visual = monkey.GetComponent<MonkeyVisual>();
            if (visual == null)
            {
                return;
            }

            visual.BuildIfNeeded();
            Transform arm = visual.ArmRight;
            if (arm == null)
            {
                return;
            }

            // Raise the right arm into a "ta-da" banana pose. The banana is
            // parented to the elbow so it follows the hand without inheriting
            // the palm's non-uniform scale.
            arm.localRotation = Quaternion.Euler(-48f, 0f, -28f);
            Transform elbow = arm.Find("Elbow1");
            Transform parent = elbow != null ? elbow : monkey.transform;
            GameObject banana = PropFactory.GoldenBananaPickup(parent, "KeyArtBanana",
                new Vector3(0f, -0.32f, 0.13f));
            banana.transform.localScale = Vector3.one * 0.55f;
            banana.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            Transform halo = banana.transform.Find("Halo");
            if (halo != null)
            {
                Object.DestroyImmediate(halo.gameObject);
            }
        }

        private static void StageGiraffe()
        {
            GameObject giraffe = GameObject.Find("MenuGiraffe");
            if (giraffe == null)
            {
                return;
            }

            giraffe.transform.localPosition = new Vector3(-6.2f, 0f, 7.5f);
            giraffe.transform.localRotation = Quaternion.Euler(0f, 18f, 0f);
            giraffe.transform.localScale = Vector3.one * 1.05f;
        }

        private static void StageElephant()
        {
            GameObject elephant = GameObject.Find("MenuElephant");
            if (elephant == null)
            {
                return;
            }

            elephant.transform.localPosition = new Vector3(7.4f, 0f, 8.2f);
            elephant.transform.localRotation = Quaternion.Euler(0f, -24f, 0f);
            elephant.transform.localScale = Vector3.one * 0.9f;
        }

        private static void StageKeeper()
        {
            GameObject keeperObject = new GameObject("KeyArtKeeper");
            keeperObject.transform.position = new Vector3(-3.4f, 0f, 2.2f);
            keeperObject.transform.LookAt(new Vector3(1.6f, 0f, -4.3f));

            NpcVisual keeper = keeperObject.AddComponent<NpcVisual>();
            keeper.Build(NpcRole.Keeper, new Color(0.72f, 0.66f, 0.42f), new Color(0.22f, 0.14f, 0.09f));

            GameObject body = PropFactory.Cylinder(keeperObject.transform, "FlashlightBody",
                new Vector3(0.32f, 1.05f, 0.28f), new Vector3(0.12f, 0.32f, 0.12f),
                new Color(0.12f, 0.13f, 0.15f), false);
            body.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            PropFactory.Sphere(keeperObject.transform, "FlashlightLens",
                new Vector3(0.32f, 1.05f, 0.62f), Vector3.one * 0.13f,
                new Color(1f, 0.9f, 0.62f), false);

            GameObject lightObject = new GameObject("FlashlightSpot");
            lightObject.transform.SetParent(keeperObject.transform, false);
            lightObject.transform.localPosition = new Vector3(0.32f, 1.05f, 0.68f);
            lightObject.transform.LookAt(new Vector3(1.6f, 1.1f, -4.3f));
            Light spot = lightObject.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.color = new Color(1f, 0.9f, 0.65f);
            spot.intensity = 6f;
            spot.range = 24f;
            spot.spotAngle = 38f;
            spot.shadows = LightShadows.Soft;
        }

        private static void ConfigureDuskLighting()
        {
            Light sun = GameObject.Find("MenuSun")?.GetComponent<Light>();
            if (sun != null)
            {
                sun.color = new Color(1f, 0.72f, 0.46f);
                sun.intensity = 1.45f;
                sun.transform.rotation = Quaternion.Euler(18f, -32f, 0f);
            }

            RenderSettings.sun = sun;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.98f, 0.6f, 0.36f);
            RenderSettings.fogStartDistance = 14f;
            RenderSettings.fogEndDistance = 44f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(1f, 0.76f, 0.52f);
            RenderSettings.ambientEquatorColor = new Color(0.8f, 0.54f, 0.36f);
            RenderSettings.ambientGroundColor = new Color(0.24f, 0.18f, 0.12f);
        }

        private static void ConfigureImporter()
        {
            TextureImporter importer = AssetImporter.GetAtPath(OutputPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 2048;
            importer.alphaIsTransparency = true;
            importer.isReadable = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.spritePixelsPerUnit = 100f;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;

            TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
            android.overridden = true;
            android.maxTextureSize = 2048;
            android.format = TextureImporterFormat.ASTC_6x6;
            android.textureCompression = TextureImporterCompression.Compressed;
            android.compressionQuality = 50;
            importer.SetPlatformTextureSettings(android);

            importer.SaveAndReimport();
        }
    }
}

using TMPro;
using UnityEngine;
using ZooChaos.Utils;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Builds the low-poly placeholder kit from Unity primitives. The same calls
    /// run in the editor scene builder and at runtime for sandbox scenes, so
    /// layout code never forks between edit and play mode.
    /// </summary>
    public static class PropFactory
    {
        public static GameObject Root(Transform parent, string name, Vector3 position = default)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            return root;
        }

        public static GameObject Primitive(
            Transform parent,
            string name,
            PrimitiveType type,
            Vector3 position,
            Vector3 scale,
            Color color,
            bool collider = true,
            bool emissive = false)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = scale;
            Paint(go, color, emissive);

            if (!collider)
            {
                RemoveCollider(go);
            }

            return go;
        }

        public static GameObject Box(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Primitive(parent, name, PrimitiveType.Cube, position, scale, color, collider);
        }

        public static GameObject Cylinder(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Primitive(parent, name, PrimitiveType.Cylinder, position, scale, color, collider);
        }

        public static GameObject Sphere(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Primitive(parent, name, PrimitiveType.Sphere, position, scale, color, collider);
        }

        public static GameObject Capsule(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Primitive(parent, name, PrimitiveType.Capsule, position, scale, color, collider);
        }

        public static GameObject Quad(Transform parent, string name, Vector3 position, Vector3 scale, Quaternion rotation, Color color)
        {
            GameObject go = Primitive(parent, name, PrimitiveType.Quad, position, scale, color, false);
            go.transform.localRotation = rotation;
            return go;
        }

        public static void Paint(GameObject go, Color color, bool emissive = false)
        {
            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer == null)
            {
                return;
            }

            renderer.sharedMaterial = emissive
                ? MaterialLibrary.Instance.GetEmissive(color)
                : MaterialLibrary.Instance.Get(color);
        }

        public static void RemoveCollider(GameObject go)
        {
            Collider collider = go.GetComponent<Collider>();
            if (collider == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(collider);
            }
            else
            {
                Object.DestroyImmediate(collider);
            }
        }

        public static void SetLayerRecursive(GameObject go, int layer)
        {
            go.layer = layer;
            for (int i = 0; i < go.transform.childCount; i++)
            {
                SetLayerRecursive(go.transform.GetChild(i).gameObject, layer);
            }
        }

        public static GameObject Text3D(
            Transform parent,
            string name,
            string text,
            Vector3 position,
            float size,
            Color color,
            Quaternion rotation)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = rotation;

            TextMeshPro tmp = go.AddComponent<TextMeshPro>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.rectTransform.sizeDelta = new Vector2(8f, 2f);
            if (TMP_Settings.defaultFontAsset != null)
            {
                tmp.font = TMP_Settings.defaultFontAsset;
            }

            return go;
        }

        public static GameObject Tree(Transform parent, string name, Vector3 position, float scale, Color foliage, Color trunk)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Trunk", new Vector3(0f, 1.2f * scale, 0f),
                new Vector3(0.34f * scale, 1.2f * scale, 0.34f * scale), trunk);
            Sphere(root.transform, "CanopyA", new Vector3(0f, 3.1f * scale, 0f),
                Vector3.one * 2.3f * scale, foliage, false);
            Sphere(root.transform, "CanopyB", new Vector3(0.75f * scale, 2.7f * scale, 0.25f * scale),
                Vector3.one * 1.5f * scale, foliage * 1.08f, false);
            Sphere(root.transform, "CanopyC", new Vector3(-0.7f * scale, 2.9f * scale, -0.2f * scale),
                Vector3.one * 1.4f * scale, foliage * 0.94f, false);
            Climbable climbable = root.AddComponent<Climbable>();
            climbable.radius = 0.55f * scale;
            climbable.height = 3.6f * scale;
            return root;
        }

        public static GameObject Palm(Transform parent, string name, Vector3 position, float scale, Color foliage, Color trunk)
        {
            GameObject root = Root(parent, name, position);
            GameObject stem = Cylinder(root.transform, "Stem", new Vector3(0f, 1.8f * scale, 0f),
                new Vector3(0.22f * scale, 1.9f * scale, 0.22f * scale), trunk);
            stem.transform.localRotation = Quaternion.Euler(0f, 0f, 7f);

            for (int i = 0; i < 6; i++)
            {
                float angle = i * 60f;
                GameObject leaf = Box(root.transform, "Leaf" + i,
                    new Vector3(0f, 3.5f * scale, 0f),
                    new Vector3(2.4f * scale, 0.08f * scale, 0.5f * scale), foliage, false);
                leaf.transform.localRotation = Quaternion.Euler(0f, angle, 18f);
                leaf.transform.localPosition += leaf.transform.right * (0.9f * scale);
            }

            Climbable climbable = root.AddComponent<Climbable>();
            climbable.radius = 0.45f * scale;
            climbable.height = 3.8f * scale;
            return root;
        }

        public static GameObject Bush(Transform parent, string name, Vector3 position, float scale, Color foliage)
        {
            GameObject root = Root(parent, name, position);
            Sphere(root.transform, "BushA", new Vector3(0f, 0.55f * scale, 0f),
                new Vector3(1.6f, 1.1f, 1.4f) * scale, foliage, false);
            Sphere(root.transform, "BushB", new Vector3(0.6f * scale, 0.45f * scale, 0.15f * scale),
                new Vector3(1.1f, 0.9f, 1.05f) * scale, foliage * 0.92f, false);
            Sphere(root.transform, "BushC", new Vector3(-0.55f * scale, 0.4f * scale, -0.1f * scale),
                new Vector3(1.0f, 0.8f, 1.0f) * scale, foliage * 1.08f, false);
            HideSpot spot = root.AddComponent<HideSpot>();
            spot.radius = 1.5f * scale;
            return root;
        }

        public static GameObject Barrel(Transform parent, string name, Vector3 position, Color color)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Body", new Vector3(0f, 0.65f, 0f),
                new Vector3(0.9f, 0.65f, 0.9f), color, true);
            Cylinder(root.transform, "Band", new Vector3(0f, 0.9f, 0f),
                new Vector3(0.95f, 0.05f, 0.95f), color * 0.75f, false);
            HideSpot spot = root.AddComponent<HideSpot>();
            spot.radius = 1.2f;
            return root;
        }

        public static GameObject Fence(Transform parent, string name, Vector3 start, Vector3 end, Color color)
        {
            Vector3 delta = end - start;
            float length = delta.magnitude;
            if (length < 0.1f)
            {
                length = 0.1f;
            }

            GameObject root = Root(parent, name, (start + end) * 0.5f);
            root.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);

            int posts = Mathf.Max(2, Mathf.RoundToInt(length / 1.8f) + 1);
            for (int i = 0; i < posts; i++)
            {
                float t = i / (float)(posts - 1);
                Box(root.transform, "Post" + i,
                    new Vector3(0f, 0.7f, Mathf.Lerp(-length * 0.5f, length * 0.5f, t)),
                    new Vector3(0.14f, 1.4f, 0.14f), color);
            }

            Box(root.transform, "RailTop", new Vector3(0f, 1.1f, 0f),
                new Vector3(0.09f, 0.12f, length), color);
            Box(root.transform, "RailBottom", new Vector3(0f, 0.55f, 0f),
                new Vector3(0.09f, 0.09f, length), color * 0.9f);
            return root;
        }

        public static GameObject Cage(Transform parent, string name, Vector3 position, Color frame, Color bar)
        {
            GameObject root = Root(parent, name, position);
            Box(root.transform, "Floor", new Vector3(0f, 0.08f, 0f), new Vector3(4f, 0.16f, 4f), frame);
            Box(root.transform, "Roof", new Vector3(0f, 3.2f, 0f), new Vector3(4f, 0.2f, 4f), frame);

            float[] offsets = { -1.85f, 1.85f };
            for (int i = 0; i < 2; i++)
            {
                Box(root.transform, "PostA" + i, new Vector3(offsets[i], 1.65f, offsets[0]),
                    new Vector3(0.2f, 3.2f, 0.2f), frame);
                Box(root.transform, "PostB" + i, new Vector3(offsets[i], 1.65f, offsets[1]),
                    new Vector3(0.2f, 3.2f, 0.2f), frame);
            }

            for (int i = 0; i < 7; i++)
            {
                float offset = -1.5f + i * 0.5f;
                Box(root.transform, "BarBack" + i, new Vector3(offset, 1.6f, -1.85f),
                    new Vector3(0.06f, 3f, 0.06f), bar, false);
                Box(root.transform, "BarSide" + i, new Vector3(-1.85f, 1.6f, offset),
                    new Vector3(0.06f, 3f, 0.06f), bar, false);
            }

            GameObject door = Box(root.transform, "Door", new Vector3(1.85f, 1.6f, 0f),
                new Vector3(0.12f, 2.9f, 3.6f), bar, false);
            door.transform.localRotation = Quaternion.identity;

            Climbable climbable = root.AddComponent<Climbable>();
            climbable.radius = 2.2f;
            climbable.height = 3.4f;
            return root;
        }

        public static GameObject Bench(Transform parent, string name, Vector3 position, Color color)
        {
            GameObject root = Root(parent, name, position);
            Box(root.transform, "Seat", new Vector3(0f, 0.55f, 0f), new Vector3(2.2f, 0.14f, 0.6f), color);
            Box(root.transform, "Back", new Vector3(0f, 0.95f, -0.24f), new Vector3(2.2f, 0.65f, 0.12f), color * 0.9f);
            Box(root.transform, "LegA", new Vector3(-0.85f, 0.27f, 0f), new Vector3(0.15f, 0.55f, 0.5f), color * 0.7f);
            Box(root.transform, "LegB", new Vector3(0.85f, 0.27f, 0f), new Vector3(0.15f, 0.55f, 0.5f), color * 0.7f);
            return root;
        }

        public static GameObject Table(Transform parent, string name, Vector3 position, Color top, Color legs)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Top", new Vector3(0f, 0.85f, 0f), new Vector3(1.5f, 0.08f, 1.5f), top);
            Cylinder(root.transform, "Leg", new Vector3(0f, 0.42f, 0f), new Vector3(0.12f, 0.42f, 0.12f), legs);
            return root;
        }

        public static GameObject Umbrella(Transform parent, string name, Vector3 position, Color canopy, Color pole)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Pole", new Vector3(0f, 1.25f, 0f), new Vector3(0.07f, 1.25f, 0.07f), pole);
            Cylinder(root.transform, "Canopy", new Vector3(0f, 2.55f, 0f), new Vector3(2.4f, 0.1f, 2.4f), canopy, false);
            Cylinder(root.transform, "CanopyTip", new Vector3(0f, 2.72f, 0f), new Vector3(0.45f, 0.12f, 0.45f), canopy * 1.1f, false);
            return root;
        }

        public static GameObject Sign(
            Transform parent,
            string name,
            Vector3 position,
            string text,
            Color board,
            Color post,
            float yaw = 0f)
        {
            GameObject root = Root(parent, name, position);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Box(root.transform, "Post", new Vector3(0f, 1f, 0f), new Vector3(0.16f, 2f, 0.16f), post);
            GameObject boardGo = Box(root.transform, "Board", new Vector3(0f, 2.15f, 0f),
                new Vector3(2.1f, 1.05f, 0.12f), board);
            Text3D(boardGo.transform, "Label", text, new Vector3(0f, 0f, -0.08f), 0.9f,
                Color.white, Quaternion.Euler(0f, 180f, 0f));
            return root;
        }

        public static GameObject FoodCart(Transform parent, string name, Vector3 position, Color body, Color accent)
        {
            GameObject root = Root(parent, name, position);
            Box(root.transform, "Cart", new Vector3(0f, 0.75f, 0f), new Vector3(2.1f, 0.9f, 1.1f), body);
            Box(root.transform, "Counter", new Vector3(0f, 1.22f, 0f), new Vector3(2.25f, 0.1f, 1.25f), accent);
            Cylinder(root.transform, "WheelA", new Vector3(-0.75f, 0.32f, 0.62f),
                new Vector3(0.32f, 0.1f, 0.32f), Color.black).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Cylinder(root.transform, "WheelB", new Vector3(0.75f, 0.32f, 0.62f),
                new Vector3(0.32f, 0.1f, 0.32f), Color.black).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            for (int i = 0; i < 4; i++)
            {
                Sphere(root.transform, "Fruit" + i, new Vector3(-0.6f + i * 0.4f, 1.38f, 0f),
                    Vector3.one * 0.28f, i % 2 == 0 ? accent : new Color(1f, 0.85f, 0.2f), false);
            }

            Umbrella(root.transform, "CartUmbrella", new Vector3(0f, 1.25f, 0f), accent, Color.gray);
            return root;
        }

        public static GameObject Sprinkler(Transform parent, string name, Vector3 position, Color body)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Base", new Vector3(0f, 0.12f, 0f), new Vector3(0.35f, 0.12f, 0.35f), body);
            Cylinder(root.transform, "Stem", new Vector3(0f, 0.45f, 0f), new Vector3(0.1f, 0.35f, 0.1f), body * 0.8f);
            Sphere(root.transform, "Head", new Vector3(0f, 0.72f, 0f), new Vector3(0.25f, 0.18f, 0.25f), body * 1.1f, false);
            return root;
        }

        public static GameObject Rock(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject rock = Sphere(parent, name, position, scale, color);
            rock.transform.localRotation = Quaternion.Euler(12f, 33f, 7f);
            return rock;
        }

        public static GameObject HayBale(Transform parent, string name, Vector3 position, Color color)
        {
            GameObject root = Root(parent, name, position);
            Box(root.transform, "Bale", new Vector3(0f, 0.45f, 0f), new Vector3(1.4f, 0.9f, 1.1f), color);
            Box(root.transform, "Strap", new Vector3(0f, 0.45f, 0f), new Vector3(1.45f, 0.12f, 0.12f), color * 0.7f, false);
            return root;
        }

        public static GameObject TicketBooth(Transform parent, string name, Vector3 position, Color wood, Color roof)
        {
            GameObject root = Root(parent, name, position);
            Box(root.transform, "Base", new Vector3(0f, 1.1f, 0f), new Vector3(3f, 2.2f, 2.2f), wood);
            Box(root.transform, "Window", new Vector3(0f, 1.55f, -1.12f), new Vector3(1.4f, 0.8f, 0.05f),
                new Color(0.65f, 0.85f, 0.95f), false);
            Box(root.transform, "Roof", new Vector3(0f, 2.35f, 0f), new Vector3(3.6f, 0.25f, 2.8f), roof);
            Sign(root.transform, "BoothSign", new Vector3(0f, 2.75f, 0f), "TICKETS", roof * 1.1f, wood);
            return root;
        }

        public static GameObject GlassTank(
            Transform parent,
            string name,
            Vector3 position,
            Vector3 size,
            Color frame,
            Color glass,
            Color water)
        {
            GameObject root = Root(parent, name, position);
            float halfX = size.x * 0.5f;
            float halfY = size.y * 0.5f;
            float halfZ = size.z * 0.5f;

            Box(root.transform, "Base", new Vector3(0f, 0.12f, 0f), new Vector3(size.x, 0.24f, size.z), frame);
            Box(root.transform, "Top", new Vector3(0f, size.y, 0f), new Vector3(size.x, 0.18f, size.z), frame);
            Box(root.transform, "Glass", new Vector3(0f, halfY, -halfZ), new Vector3(size.x, size.y, 0.06f),
                glass, false);
            PaintTransparent(root.transform.GetChild(root.transform.childCount - 1).gameObject, glass);
            Box(root.transform, "Water", new Vector3(0f, halfY * 0.55f, 0f),
                new Vector3(size.x * 0.88f, size.y * 0.55f, size.z * 0.86f), water, false);

            for (int i = 0; i < 4; i++)
            {
                float x = -halfX + 0.15f + (i % 2) * (size.x - 0.3f);
                float z = -halfZ + 0.15f + (i / 2) * (size.z - 0.3f);
                Box(root.transform, "Frame" + i, new Vector3(x, halfY, z), new Vector3(0.16f, size.y, 0.16f), frame);
            }

            return root;
        }

        public static GameObject Animal(Transform parent, string name, Vector3 position, string kind, Color body, Color accent)
        {
            GameObject root = Root(parent, name, position);
            switch (kind)
            {
                case "elephant":
                    Sphere(root.transform, "Body", new Vector3(0f, 1f, 0f), new Vector3(2.2f, 1.6f, 1.5f), body);
                    Sphere(root.transform, "Head", new Vector3(1.2f, 1.35f, 0f), new Vector3(1f, 0.95f, 0.9f), body * 1.04f);
                    Cylinder(root.transform, "Trunk", new Vector3(1.7f, 0.8f, 0f), new Vector3(0.2f, 0.7f, 0.2f), body);
                    Box(root.transform, "EarA", new Vector3(1.1f, 1.55f, 0.45f), new Vector3(0.65f, 0.85f, 0.1f), accent);
                    Box(root.transform, "EarB", new Vector3(1.1f, 1.55f, -0.45f), new Vector3(0.65f, 0.85f, 0.1f), accent);
                    break;
                case "giraffe":
                    Capsule(root.transform, "Body", new Vector3(0f, 1.1f, 0f), new Vector3(1.3f, 1.1f, 1.1f), body);
                    Cylinder(root.transform, "Neck", new Vector3(0.45f, 2.2f, 0f), new Vector3(0.32f, 1.2f, 0.32f), body);
                    Sphere(root.transform, "Head", new Vector3(0.55f, 3.45f, 0f), new Vector3(0.55f, 0.55f, 0.55f), body * 1.05f);
                    for (int i = 0; i < 4; i++)
                    {
                        Sphere(root.transform, "Spot" + i, new Vector3(-0.5f + i * 0.32f, 1.15f + (i % 2) * 0.25f, 0.52f),
                            new Vector3(0.28f, 0.28f, 0.08f), accent, false);
                    }
                    break;
                default:
                    Sphere(root.transform, "Body", new Vector3(0f, 0.65f, 0f), new Vector3(1.15f, 0.8f, 0.9f), body);
                    Sphere(root.transform, "Head", new Vector3(0.65f, 0.9f, 0f), new Vector3(0.55f, 0.55f, 0.55f), body * 1.05f);
                    Box(root.transform, "HornA", new Vector3(0.7f, 1.2f, 0.16f), new Vector3(0.08f, 0.25f, 0.08f), accent);
                    Box(root.transform, "HornB", new Vector3(0.7f, 1.2f, -0.16f), new Vector3(0.08f, 0.25f, 0.08f), accent);
                    break;
            }

            return root;
        }

        public static GameObject Coin(Transform parent, string name, Vector3 position)
        {
            GameObject coin = Cylinder(parent, name, position, new Vector3(0.38f, 0.05f, 0.38f),
                new Color(1f, 0.82f, 0.16f), false);
            coin.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Paint(coin, new Color(1f, 0.82f, 0.16f), true);
            coin.AddComponent<CoinPickup>();
            return coin;
        }

        public static GameObject SwingBeam(Transform parent, string name, Vector3 position, Color color)
        {
            GameObject root = Root(parent, name, position);
            GameObject beam = Cylinder(root.transform, "Beam", Vector3.zero,
                new Vector3(0.1f, 1.7f, 0.1f), color);
            beam.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            root.AddComponent<SwingPoint>();
            return root;
        }

        public static GameObject Fountain(Transform parent, string name, Vector3 position, Color stone, Color water)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Basin", new Vector3(0f, 0.28f, 0f),
                new Vector3(2.4f, 0.28f, 2.4f), stone);
            Cylinder(root.transform, "Water", new Vector3(0f, 0.5f, 0f),
                new Vector3(2.1f, 0.04f, 2.1f), water, false);
            Cylinder(root.transform, "Column", new Vector3(0f, 1.1f, 0f),
                new Vector3(0.28f, 0.7f, 0.28f), stone);
            Cylinder(root.transform, "Bowl", new Vector3(0f, 1.85f, 0f),
                new Vector3(0.85f, 0.1f, 0.85f), stone);
            Cylinder(root.transform, "Spout", new Vector3(0f, 2.1f, 0f),
                new Vector3(0.1f, 0.2f, 0.1f), water, false);
            return root;
        }

        public static GameObject BalloonStand(Transform parent, string name, Vector3 position, Color stand, Color[] balloons)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Pole", new Vector3(0f, 1.1f, 0f),
                new Vector3(0.08f, 1.1f, 0.08f), stand);
            Box(root.transform, "Base", new Vector3(0f, 0.06f, 0f),
                new Vector3(0.7f, 0.12f, 0.7f), stand * 0.85f);

            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72f * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(Mathf.Cos(angle) * 0.55f, 1.85f + (i % 2) * 0.35f, Mathf.Sin(angle) * 0.55f);
                Sphere(root.transform, "Balloon" + i, offset, Vector3.one * 0.34f,
                    balloons[i % balloons.Length], false);
                Cylinder(root.transform, "String" + i, new Vector3(offset.x * 0.5f, 1.1f, offset.z * 0.5f),
                    new Vector3(0.012f, 0.75f, 0.012f), Color.gray, false);
            }

            return root;
        }

        public static GameObject SpeakerPost(Transform parent, string name, Vector3 position, Color wood, Color speaker)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Post", new Vector3(0f, 0.9f, 0f),
                new Vector3(0.1f, 0.9f, 0.1f), wood);
            Box(root.transform, "Speaker", new Vector3(0f, 1.95f, 0f),
                new Vector3(0.65f, 0.65f, 0.4f), speaker);
            Cylinder(root.transform, "Cone", new Vector3(0f, 1.95f, 0.22f),
                new Vector3(0.22f, 0.05f, 0.22f), speaker * 0.7f, false)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            return root;
        }

        public static GameObject Pen(Transform parent, string name, Vector3 position, float size, Color fence, Color hay)
        {
            GameObject root = Root(parent, name, position);
            float half = size * 0.5f;
            Fence(root.transform, "SideN", new Vector3(-half, 0f, half), new Vector3(half, 0f, half), fence);
            Fence(root.transform, "SideS", new Vector3(-half, 0f, -half), new Vector3(half, 0f, -half), fence);
            Fence(root.transform, "SideW", new Vector3(-half, 0f, -half), new Vector3(-half, 0f, half), fence);
            Fence(root.transform, "SideE", new Vector3(half, 0f, -half), new Vector3(half, 0f, 0.6f), fence);
            HayBale(root.transform, "HayA", new Vector3(-half * 0.4f, 0f, -half * 0.3f), hay);
            HayBale(root.transform, "HayB", new Vector3(half * 0.35f, 0f, half * 0.25f), hay * 0.94f);
            return root;
        }

        public static GameObject Lamp(Transform parent, string name, Vector3 position, Color pole, Color glow)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Pole", new Vector3(0f, 1.4f, 0f),
                new Vector3(0.08f, 1.4f, 0.08f), pole);
            Sphere(root.transform, "Bulb", new Vector3(0f, 2.9f, 0f),
                Vector3.one * 0.28f, glow, false);
            return root;
        }

        public static GameObject Topiary(Transform parent, string name, Vector3 position, float scale, Color foliage)
        {
            GameObject root = Root(parent, name, position);
            Cylinder(root.transform, "Trunk", new Vector3(0f, 0.35f * scale, 0f),
                new Vector3(0.18f, 0.35f * scale, 0.18f), new Color(0.45f, 0.32f, 0.2f));
            Sphere(root.transform, "BallA", new Vector3(0f, 1.1f * scale, 0f),
                Vector3.one * 0.95f * scale, foliage, false);
            Sphere(root.transform, "BallB", new Vector3(0f, 1.95f * scale, 0f),
                Vector3.one * 0.66f * scale, foliage * 1.05f, false);
            return root;
        }

        public static ParticleSystem Burst(Vector3 position, Color color, int count = 18, float speed = 4f, float size = 0.16f)
        {
            GameObject go = new GameObject("Burst");
            go.transform.position = position;
            ParticleSystem ps = go.AddComponent<ParticleSystem>();

            // A freshly added system auto-plays; duration can only be set while stopped.
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.duration = 0.15f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.85f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.45f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.startColor = color;
            main.maxParticles = count * 2;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.Destroy;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.2f;

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = MaterialLibrary.Instance.GetParticle(color);
            ps.Play();
            return ps;
        }

        private static void PaintTransparent(GameObject go, Color color)
        {
            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = MaterialLibrary.Instance.GetTransparent(color);
            }
        }
    }
}

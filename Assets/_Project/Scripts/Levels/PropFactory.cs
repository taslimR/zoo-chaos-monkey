using TMPro;
using UnityEngine;
using ZooChaos.Utils;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Builds the cartoon zoo kit. Shapes come from <see cref="ShapeKit"/> so the
    /// silhouettes are rounded and lathed instead of raw blocks and capsules,
    /// while a shared material cache keeps the SRP batcher effective. The same
    /// calls run in the editor scene builder and at runtime for sandbox scenes.
    /// </summary>
    public static class PropFactory
    {
        private static readonly Color DarkMetal = new Color(0.24f, 0.25f, 0.27f);
        private static readonly Color LightMetal = new Color(0.72f, 0.73f, 0.74f);
        private static readonly Color DarkWood = new Color(0.3f, 0.21f, 0.14f);

        /// <summary>Creates an empty group transform at a local position.</summary>
        public static GameObject Root(Transform parent, string name, Vector3 position = default)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            return root;
        }

        /// <summary>Creates a painted Unity primitive.</summary>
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

        /// <summary>Creates a painted box primitive.</summary>
        public static GameObject Box(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Primitive(parent, name, PrimitiveType.Cube, position, scale, color, collider);
        }

        /// <summary>Creates a painted cylinder primitive.</summary>
        public static GameObject Cylinder(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Primitive(parent, name, PrimitiveType.Cylinder, position, scale, color, collider);
        }

        /// <summary>Creates a painted sphere primitive.</summary>
        public static GameObject Sphere(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Primitive(parent, name, PrimitiveType.Sphere, position, scale, color, collider);
        }

        /// <summary>Creates a painted capsule primitive.</summary>
        public static GameObject Capsule(Transform parent, string name, Vector3 position, Vector3 scale, Color color, bool collider = true)
        {
            return Primitive(parent, name, PrimitiveType.Capsule, position, scale, color, collider);
        }

        /// <summary>Creates a painted quad primitive.</summary>
        public static GameObject Quad(Transform parent, string name, Vector3 position, Vector3 scale, Quaternion rotation, Color color)
        {
            GameObject go = Primitive(parent, name, PrimitiveType.Quad, position, scale, color, false);
            go.transform.localRotation = rotation;
            return go;
        }

        /// <summary>Assigns the shared lit or emissive material for a colour.</summary>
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

        /// <summary>Destroys a primitive collider in play or edit mode.</summary>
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

        /// <summary>Applies a layer to the object and every child.</summary>
        public static void SetLayerRecursive(GameObject go, int layer)
        {
            go.layer = layer;
            for (int i = 0; i < go.transform.childCount; i++)
            {
                SetLayerRecursive(go.transform.GetChild(i).gameObject, layer);
            }
        }

        /// <summary>Creates a world-space TextMeshPro label.</summary>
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

        /// <summary>Builds a layered broadleaf tree with a climbable trunk.</summary>
        public static GameObject Tree(Transform parent, string name, Vector3 position, float scale, Color foliage, Color trunk)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Lathe(root.transform, "Trunk", Vector3.zero, trunk,
                TrunkProfile(0.28f * scale, 0.17f * scale, 2.7f * scale), 10, true, 0.14f);

            int variant = Variant(position);
            ShapeKit.Blob(root.transform, "CanopyA", new Vector3(0f, 3.25f * scale, 0f),
                new Vector3(2.5f, 2.1f, 2.4f) * scale, foliage, variant, false);
            ShapeKit.Blob(root.transform, "CanopyB", new Vector3(0.85f * scale, 2.9f * scale, 0.3f * scale),
                new Vector3(1.75f, 1.55f, 1.7f) * scale, foliage * 1.1f, variant + 1, false);
            ShapeKit.Blob(root.transform, "CanopyC", new Vector3(-0.8f * scale, 3.05f * scale, -0.25f * scale),
                new Vector3(1.65f, 1.45f, 1.6f) * scale, foliage * 0.9f, variant + 2, false);
            ShapeKit.Blob(root.transform, "CanopyD", new Vector3(0.1f * scale, 4.1f * scale, -0.1f * scale),
                new Vector3(1.35f, 1.15f, 1.3f) * scale, foliage * 1.05f, variant + 3, false);

            Climbable climbable = root.AddComponent<Climbable>();
            climbable.radius = 0.6f * scale;
            climbable.height = 3.8f * scale;
            return root;
        }

        /// <summary>Builds a leaning palm with drooping fronds and coconuts.</summary>
        public static GameObject Palm(Transform parent, string name, Vector3 position, float scale, Color foliage, Color trunk)
        {
            GameObject root = Root(parent, name, position);
            Vector3 cursor = Vector3.zero;
            float tilt = 0f;
            for (int i = 0; i < 4; i++)
            {
                float height = 0.95f * scale;
                float radius = Mathf.Lerp(0.22f, 0.14f, i / 3f) * scale;
                Quaternion rotation = Quaternion.Euler(0f, i * 22f, tilt);
                GameObject segment = ShapeKit.Lathe(root.transform, "Trunk" + i, cursor, trunk,
                    ColumnProfile(radius * 1.15f, radius, height), 9, true, 0.16f);
                segment.transform.localRotation = rotation;
                cursor += rotation * new Vector3(0f, height * 0.96f, 0f);
                tilt -= 6f;
            }

            GameObject crown = Root(root.transform, "Crown", cursor);
            int variant = Variant(position);
            for (int i = 0; i < 7; i++)
            {
                GameObject frond = Root(crown.transform, "Frond" + i, Vector3.zero);
                frond.transform.localRotation = Quaternion.Euler(0f, i * (360f / 7f) + 12f, 0f);
                for (int j = 0; j < 3; j++)
                {
                    float length = (1.15f - j * 0.14f) * scale;
                    float droop = 12f + j * 20f;
                    float offset = (0.55f + j * 0.72f) * scale;
                    GameObject blade = ShapeKit.RoundedBox(frond.transform, "Blade" + j,
                        new Vector3(offset, -j * 0.1f * scale, 0f),
                        new Vector3(length, 0.05f * scale, (0.34f - j * 0.07f) * scale),
                        j == 0 ? foliage : foliage * (j == 1 ? 1.06f : 0.94f), 0.015f, false, 0.1f);
                    blade.transform.localRotation = Quaternion.Euler(0f, 0f, -droop);
                }
            }

            for (int i = 0; i < 2; i++)
            {
                float angle = (i * 140f + 30f) * Mathf.Deg2Rad;
                ShapeKit.Sphere(crown.transform, "Coconut" + i,
                    new Vector3(Mathf.Cos(angle) * 0.22f * scale, -0.12f * scale, Mathf.Sin(angle) * 0.22f * scale),
                    Vector3.one * 0.2f * scale, new Color(0.42f, 0.3f, 0.17f), false);
            }

            Climbable climbable = root.AddComponent<Climbable>();
            climbable.radius = 0.5f * scale;
            climbable.height = 3.9f * scale;
            return root;
        }

        /// <summary>Builds a clustered bush that doubles as a hiding spot.</summary>
        public static GameObject Bush(Transform parent, string name, Vector3 position, float scale, Color foliage)
        {
            GameObject root = Root(parent, name, position);
            int variant = Variant(position);
            ShapeKit.Blob(root.transform, "BushA", new Vector3(0f, 0.55f * scale, 0f),
                new Vector3(1.75f, 1.15f, 1.5f) * scale, foliage, variant, false);
            ShapeKit.Blob(root.transform, "BushB", new Vector3(0.62f * scale, 0.46f * scale, 0.18f * scale),
                new Vector3(1.15f, 0.92f, 1.05f) * scale, foliage * 0.9f, variant + 2, false);
            ShapeKit.Blob(root.transform, "BushC", new Vector3(-0.58f * scale, 0.42f * scale, -0.12f * scale),
                new Vector3(1.05f, 0.85f, 1.0f) * scale, foliage * 1.08f, variant + 4, false);

            HideSpot spot = root.AddComponent<HideSpot>();
            spot.radius = 1.5f * scale;
            return root;
        }

        /// <summary>Builds a staved barrel with metal hoops.</summary>
        public static GameObject Barrel(Transform parent, string name, Vector3 position, Color color)
        {
            GameObject root = Root(parent, name, position);
            Vector2[] profile =
            {
                new Vector2(0f, 0f),
                new Vector2(0.36f, 0f),
                new Vector2(0.47f, 0.3f),
                new Vector2(0.49f, 0.65f),
                new Vector2(0.45f, 1f),
                new Vector2(0.37f, 1.3f),
                new Vector2(0f, 1.3f)
            };
            ShapeKit.Lathe(root.transform, "Body", Vector3.zero, color, profile, 14, true, 0.24f);
            ShapeKit.Lathe(root.transform, "HoopLow", new Vector3(0f, 0.24f, 0f),
                Color.Lerp(color, DarkMetal, 0.65f), HoopProfile(0.462f, 0.055f), 14, false, 0.38f, 0.35f);
            ShapeKit.Lathe(root.transform, "HoopHigh", new Vector3(0f, 0.93f, 0f),
                Color.Lerp(color, DarkMetal, 0.65f), HoopProfile(0.464f, 0.055f), 14, false, 0.38f, 0.35f);
            ShapeKit.Disc(root.transform, "Lid", new Vector3(0f, 1.3f, 0f), 0.36f, 0.06f,
                color * 0.9f, 14, false, 0.24f);

            HideSpot spot = root.AddComponent<HideSpot>();
            spot.radius = 1.2f;
            return root;
        }

        /// <summary>Builds a post-and-rail fence with capped posts.</summary>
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

            Color rail = color * 0.92f;
            int posts = Mathf.Max(2, Mathf.RoundToInt(length / 1.8f) + 1);
            for (int i = 0; i < posts; i++)
            {
                float z = Mathf.Lerp(-length * 0.5f, length * 0.5f, i / (float)(posts - 1));
                ShapeKit.RoundedBox(root.transform, "Post" + i, new Vector3(0f, 0.7f, z),
                    new Vector3(0.16f, 1.4f, 0.16f), color, 0.035f, true, 0.22f);
                ShapeKit.RoundedBox(root.transform, "Cap" + i, new Vector3(0f, 1.42f, z),
                    new Vector3(0.22f, 0.08f, 0.22f), rail, 0.025f, false, 0.28f);
            }

            ShapeKit.RoundedBox(root.transform, "RailTop", new Vector3(0f, 1.08f, 0f),
                new Vector3(0.09f, 0.13f, length), rail, 0.02f, true, 0.24f);
            ShapeKit.RoundedBox(root.transform, "RailMid", new Vector3(0f, 0.72f, 0f),
                new Vector3(0.07f, 0.09f, length), rail * 0.96f, 0.02f, false, 0.24f);
            ShapeKit.RoundedBox(root.transform, "RailLow", new Vector3(0f, 0.38f, 0f),
                new Vector3(0.07f, 0.09f, length), rail * 0.9f, 0.02f, false, 0.24f);
            return root;
        }

        /// <summary>Builds a climbable animal cage with a hinged door frame.</summary>
        public static GameObject Cage(Transform parent, string name, Vector3 position, Color frame, Color bar)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.RoundedBox(root.transform, "Floor", new Vector3(0f, 0.08f, 0f),
                new Vector3(4f, 0.16f, 4f), frame, 0.04f, true, 0.24f);
            ShapeKit.RoundedBox(root.transform, "Roof", new Vector3(0f, 3.2f, 0f),
                new Vector3(4.1f, 0.2f, 4.1f), frame * 1.04f, 0.05f, true, 0.26f);
            ShapeKit.RoundedBox(root.transform, "RoofTrim", new Vector3(0f, 3.34f, 0f),
                new Vector3(4.2f, 0.08f, 4.2f), Color.Lerp(frame, DarkMetal, 0.35f), 0.025f, false, 0.3f);

            float[] offsets = { -1.85f, 1.85f };
            for (int i = 0; i < 2; i++)
            {
                ShapeKit.RoundedBox(root.transform, "PostA" + i, new Vector3(offsets[i], 1.65f, offsets[0]),
                    new Vector3(0.2f, 3.2f, 0.2f), frame, 0.04f, true, 0.26f);
                ShapeKit.RoundedBox(root.transform, "PostB" + i, new Vector3(offsets[i], 1.65f, offsets[1]),
                    new Vector3(0.2f, 3.2f, 0.2f), frame, 0.04f, true, 0.26f);
            }

            for (int i = 0; i < 7; i++)
            {
                float offset = -1.5f + i * 0.5f;
                ShapeKit.RoundedBox(root.transform, "BarBack" + i, new Vector3(offset, 1.6f, -1.85f),
                    new Vector3(0.07f, 3f, 0.07f), bar, 0.02f, false, 0.32f, 0.2f);
                ShapeKit.RoundedBox(root.transform, "BarSide" + i, new Vector3(-1.85f, 1.6f, offset),
                    new Vector3(0.07f, 3f, 0.07f), bar, 0.02f, false, 0.32f, 0.2f);
            }

            ShapeKit.RoundedBox(root.transform, "DoorFrame", new Vector3(1.85f, 1.6f, 0f),
                new Vector3(0.14f, 2.9f, 3.7f), Color.Lerp(bar, DarkMetal, 0.3f), 0.03f, true, 0.32f, 0.2f);
            ShapeKit.RoundedBox(root.transform, "DoorHandle", new Vector3(1.78f, 1.45f, 0.35f),
                new Vector3(0.08f, 0.2f, 0.3f), LightMetal, 0.02f, false, 0.45f, 0.5f);

            Climbable climbable = root.AddComponent<Climbable>();
            climbable.radius = 2.2f;
            climbable.height = 3.4f;
            return root;
        }

        /// <summary>Builds a slatted park bench with a metal frame.</summary>
        public static GameObject Bench(Transform parent, string name, Vector3 position, Color color)
        {
            GameObject root = Root(parent, name, position);
            Color frame = Color.Lerp(color, DarkMetal, 0.6f);
            Color wood = color;

            for (int i = 0; i < 3; i++)
            {
                ShapeKit.RoundedBox(root.transform, "SeatSlat" + i, new Vector3(0f, 0.56f, -0.2f + i * 0.2f),
                    new Vector3(2.2f, 0.07f, 0.17f), wood, 0.02f, i == 1, 0.26f);
            }

            for (int i = 0; i < 2; i++)
            {
                ShapeKit.RoundedBox(root.transform, "BackSlat" + i, new Vector3(0f, 0.85f + i * 0.19f, -0.31f),
                    new Vector3(2.2f, 0.15f, 0.07f), wood * (i == 0 ? 0.94f : 0.88f), 0.02f, false, 0.26f);
            }

            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 0.92f;
                ShapeKit.RoundedBox(root.transform, "LegFront" + side, new Vector3(x, 0.3f, 0.2f),
                    new Vector3(0.08f, 0.6f, 0.09f), frame, 0.02f, false, 0.42f, 0.3f);
                ShapeKit.RoundedBox(root.transform, "LegBack" + side, new Vector3(x, 0.45f, -0.3f),
                    new Vector3(0.08f, 0.9f, 0.09f), frame, 0.02f, false, 0.42f, 0.3f);
                ShapeKit.RoundedBox(root.transform, "Armrest" + side, new Vector3(x, 0.78f, -0.02f),
                    new Vector3(0.075f, 0.06f, 0.66f), frame, 0.02f, false, 0.42f, 0.3f);
                ShapeKit.Sphere(root.transform, "ArmCap" + side, new Vector3(x, 0.78f, 0.3f),
                    Vector3.one * 0.13f, frame, false, 0.42f);
            }

            ShapeKit.RoundedBox(root.transform, "Brace", new Vector3(0f, 0.22f, -0.04f),
                new Vector3(1.8f, 0.06f, 0.07f), frame, 0.02f, false, 0.42f, 0.3f);
            return root;
        }

        /// <summary>Builds a round cafe table with a pedestal base.</summary>
        public static GameObject Table(Transform parent, string name, Vector3 position, Color top, Color legs)
        {
            GameObject root = Root(parent, name, position);
            GameObject topDisc = ShapeKit.Disc(root.transform, "Top", new Vector3(0f, 0.85f, 0f),
                0.78f, 0.1f, top, 20, false, 0.3f);
            ShapeKit.AddBoxCollider(topDisc, new Vector3(1.56f, 0.12f, 1.56f), Vector3.zero);
            ShapeKit.Disc(root.transform, "Lip", new Vector3(0f, 0.79f, 0f),
                0.8f, 0.05f, top * 0.86f, 20, false, 0.28f);
            ShapeKit.Lathe(root.transform, "Pedestal", new Vector3(0f, 0.06f, 0f),
                Color.Lerp(legs, DarkMetal, 0.25f), ColumnProfile(0.14f, 0.1f, 0.75f), 12, true, 0.35f, 0.25f);
            ShapeKit.Disc(root.transform, "Foot", new Vector3(0f, 0.05f, 0f),
                0.42f, 0.1f, Color.Lerp(legs, DarkMetal, 0.35f), 16, false, 0.35f, 0.2f);
            return root;
        }

        /// <summary>Builds a scalloped parasol with a weighted base.</summary>
        public static GameObject Umbrella(Transform parent, string name, Vector3 position, Color canopy, Color pole)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Disc(root.transform, "Base", new Vector3(0f, 0.05f, 0f), 0.38f, 0.1f,
                Color.Lerp(pole, DarkMetal, 0.4f), 14, false, 0.35f, 0.2f);
            ShapeKit.Lathe(root.transform, "Pole", Vector3.zero, pole,
                ColumnProfile(0.065f, 0.055f, 2.5f), 10, true, 0.35f, 0.25f);

            Vector2[] profile =
            {
                new Vector2(0f, 0f),
                new Vector2(2.32f, 0.02f),
                new Vector2(2.42f, 0.13f),
                new Vector2(1.3f, 0.6f),
                new Vector2(0f, 0.82f)
            };
            ShapeKit.Lathe(root.transform, "Canopy", new Vector3(0f, 2.42f, 0f), canopy, profile, 12, false, 0.2f);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 2f / 8f;
                ShapeKit.Sphere(root.transform, "Scallop" + i,
                    new Vector3(Mathf.Cos(angle) * 2.26f, 2.44f, Mathf.Sin(angle) * 2.26f),
                    new Vector3(0.34f, 0.13f, 0.34f), i % 2 == 0 ? canopy * 1.08f : canopy * 0.92f,
                    false, 0.22f);
            }

            ShapeKit.Disc(root.transform, "Finial", new Vector3(0f, 3.28f, 0f), 0.1f, 0.16f,
                canopy * 1.15f, 10, false, 0.3f);
            return root;
        }

        /// <summary>Builds a framed zoo sign with raised lettering.</summary>
        public static GameObject Sign(
            Transform parent,
            string name,
            Vector3 position,
            string text,
            Color board,
            Color post,
            float yaw = 0f,
            bool withPost = true,
            float textYaw = 180f,
            float labelSize = 0.9f)
        {
            GameObject root = Root(parent, name, position);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            if (withPost)
            {
                ShapeKit.RoundedBox(root.transform, "Post", new Vector3(0f, 1f, 0f),
                    new Vector3(0.16f, 2f, 0.16f), post, 0.035f, true, 0.26f);
                ShapeKit.RoundedBox(root.transform, "PostFoot", new Vector3(0f, 0.08f, 0f),
                    new Vector3(0.34f, 0.16f, 0.34f), post * 0.85f, 0.03f, false, 0.3f);
            }

            GameObject boardGo = ShapeKit.RoundedBox(root.transform, "Board", new Vector3(0f, 2.15f, 0f),
                new Vector3(2.1f, 1.05f, 0.13f), board, 0.06f, true, 0.24f);
            Color frame = Color.Lerp(post, board, 0.5f);
            ShapeKit.RoundedBox(root.transform, "FrameTop", new Vector3(0f, 2.63f, 0f),
                new Vector3(2.24f, 0.09f, 0.18f), frame, 0.025f, false, 0.28f);
            ShapeKit.RoundedBox(root.transform, "FrameBottom", new Vector3(0f, 1.67f, 0f),
                new Vector3(2.24f, 0.09f, 0.18f), frame, 0.025f, false, 0.28f);
            ShapeKit.RoundedBox(root.transform, "FrameLeft", new Vector3(-1.08f, 2.15f, 0f),
                new Vector3(0.09f, 1.05f, 0.18f), frame, 0.025f, false, 0.28f);
            ShapeKit.RoundedBox(root.transform, "FrameRight", new Vector3(1.08f, 2.15f, 0f),
                new Vector3(0.09f, 1.05f, 0.18f), frame, 0.025f, false, 0.28f);
            Text3D(boardGo.transform, "Label", text, new Vector3(0f, 0f, -0.08f), labelSize,
                Color.white, Quaternion.Euler(0f, textYaw, 0f));
            return root;
        }

        /// <summary>Builds a fruit cart with a striped canopy and spoked wheels.</summary>
        public static GameObject FoodCart(Transform parent, string name, Vector3 position, Color body, Color accent)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.RoundedBox(root.transform, "Cart", new Vector3(0f, 0.78f, 0f),
                new Vector3(2.1f, 0.92f, 1.1f), body, 0.06f, true, 0.24f);
            ShapeKit.RoundedBox(root.transform, "Trim", new Vector3(0f, 0.36f, 0f),
                new Vector3(2.14f, 0.1f, 1.14f), body * 0.8f, 0.03f, false, 0.28f);
            ShapeKit.RoundedBox(root.transform, "Counter", new Vector3(0f, 1.3f, 0f),
                new Vector3(2.3f, 0.09f, 1.28f), accent, 0.03f, false, 0.3f);
            ShapeKit.RoundedBox(root.transform, "CounterLip", new Vector3(0f, 1.24f, -0.66f),
                new Vector3(2.3f, 0.16f, 0.06f), accent * 0.88f, 0.02f, false, 0.3f);

            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    GameObject wheel = Cylinder(root.transform, "Wheel" + x + "_" + z,
                        new Vector3(x * 0.78f, 0.34f, z * 0.52f),
                        new Vector3(0.32f, 0.09f, 0.32f), DarkMetal, false);
                    wheel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    GameObject hub = Cylinder(root.transform, "Hub" + x + "_" + z,
                        new Vector3(x * 0.78f, 0.34f, z * 0.52f),
                        new Vector3(0.12f, 0.035f, 0.12f), LightMetal, false);
                    hub.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                }
            }

            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    ShapeKit.RoundedBox(root.transform, "CanopyPole" + x + "_" + z,
                        new Vector3(x * 0.95f, 1.95f, z * 0.48f),
                        new Vector3(0.055f, 1.32f, 0.055f), accent * 0.85f, 0.015f, false, 0.3f);
                }
            }

            ShapeKit.RoundedBox(root.transform, "Canopy", new Vector3(0f, 2.66f, 0f),
                new Vector3(2.6f, 0.1f, 1.5f), accent, 0.05f, false, 0.22f);
            ShapeKit.RoundedBox(root.transform, "CanopyRidge", new Vector3(0f, 2.76f, 0f),
                new Vector3(2.2f, 0.12f, 0.5f), accent * 1.08f, 0.04f, false, 0.22f);
            for (int i = 0; i < 3; i++)
            {
                ShapeKit.RoundedBox(root.transform, "CanopyStripe" + i,
                    new Vector3(-0.9f + i * 0.9f, 2.72f, 0f),
                    new Vector3(0.22f, 0.03f, 1.52f), Color.Lerp(accent, Color.white, 0.72f), 0.01f, false, 0.22f);
            }

            for (int i = 0; i < 5; i++)
            {
                float x = -0.72f + i * 0.36f;
                Color fruit = i % 2 == 0 ? accent : new Color(1f, 0.82f, 0.18f);
                ShapeKit.Sphere(root.transform, "Fruit" + i, new Vector3(x, 1.42f, 0.08f),
                    new Vector3(0.3f, 0.3f, 0.3f), fruit, false, 0.35f);
                ShapeKit.Sphere(root.transform, "FruitTip" + i, new Vector3(x, 1.59f, 0.08f),
                    Vector3.one * 0.09f, new Color(0.35f, 0.55f, 0.2f), false, 0.2f);
            }

            ShapeKit.RoundedBox(root.transform, "FruitCrate", new Vector3(-0.2f, 1.42f, -0.3f),
                new Vector3(0.95f, 0.2f, 0.55f), DarkWood, 0.02f, false, 0.2f);
            return root;
        }

        /// <summary>Builds a lawn sprinkler with a brass head.</summary>
        public static GameObject Sprinkler(Transform parent, string name, Vector3 position, Color body)
        {
            GameObject root = Root(parent, name, position);
            GameObject baseDisc = ShapeKit.Disc(root.transform, "Base", new Vector3(0f, 0.06f, 0f),
                0.36f, 0.12f, Color.Lerp(body, DarkMetal, 0.35f), 14, false, 0.35f, 0.25f);
            ShapeKit.AddBoxCollider(baseDisc, new Vector3(0.7f, 0.14f, 0.7f), Vector3.zero);
            ShapeKit.Lathe(root.transform, "Stem", new Vector3(0f, 0.12f, 0f), body,
                ColumnProfile(0.09f, 0.06f, 0.52f), 10, false, 0.3f, 0.3f);
            ShapeKit.Sphere(root.transform, "Head", new Vector3(0f, 0.7f, 0f),
                new Vector3(0.3f, 0.2f, 0.3f), body * 1.12f, false, 0.35f);

            for (int i = 0; i < 3; i++)
            {
                float angle = i * 120f;
                Vector3 offset = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, 0.1f);
                GameObject nozzle = Cylinder(root.transform, "Nozzle" + i,
                    new Vector3(offset.x, 0.7f, offset.z), new Vector3(0.045f, 0.12f, 0.045f), LightMetal, false);
                nozzle.transform.localRotation = Quaternion.Euler(0f, angle, 90f);
            }

            return root;
        }

        /// <summary>Builds a cluster of weathered boulders.</summary>
        public static GameObject Rock(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject root = Root(parent, name, position);
            int variant = Variant(position);
            GameObject main = ShapeKit.Blob(root.transform, "RockA", Vector3.zero, scale, color, variant, false, 0.14f);
            ShapeKit.AddBoxCollider(main, scale * 0.86f, Vector3.zero);
            ShapeKit.Blob(root.transform, "RockB", new Vector3(scale.x * 0.42f, -scale.y * 0.16f, scale.z * 0.18f),
                scale * 0.52f, color * 1.08f, variant + 2, false, 0.14f);
            ShapeKit.Blob(root.transform, "RockC", new Vector3(-scale.x * 0.38f, -scale.y * 0.22f, -scale.z * 0.12f),
                scale * 0.38f, color * 0.9f, variant + 3, false, 0.14f);
            root.transform.localRotation = Quaternion.Euler(0f, (position.x * 37f + position.z * 19f) % 360f, 0f);
            return root;
        }

        /// <summary>Builds a strapped hay bale with loose straw.</summary>
        public static GameObject HayBale(Transform parent, string name, Vector3 position, Color color)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.RoundedBox(root.transform, "Bale", new Vector3(0f, 0.45f, 0f),
                new Vector3(1.4f, 0.9f, 1.1f), color, 0.07f, true, 0.16f);
            ShapeKit.RoundedBox(root.transform, "StrapA", new Vector3(-0.36f, 0.45f, 0f),
                new Vector3(0.12f, 0.94f, 1.16f), color * 0.68f, 0.02f, false, 0.2f);
            ShapeKit.RoundedBox(root.transform, "StrapB", new Vector3(0.36f, 0.45f, 0f),
                new Vector3(0.12f, 0.94f, 1.16f), color * 0.68f, 0.02f, false, 0.2f);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72f;
                GameObject straw = Cylinder(root.transform, "Straw" + i,
                    new Vector3(Mathf.Cos(angle) * 0.55f, 0.95f, Mathf.Sin(angle) * 0.42f),
                    new Vector3(0.02f, 0.18f, 0.02f), color * 1.08f, false);
                straw.transform.localRotation = Quaternion.Euler(Mathf.Sin(angle) * 22f, angle, Mathf.Cos(angle) * 22f);
            }

            return root;
        }

        /// <summary>Builds the staffed ticket booth at the zoo entrance.</summary>
        public static GameObject TicketBooth(Transform parent, string name, Vector3 position, Color wood, Color roof)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.RoundedBox(root.transform, "Base", new Vector3(0f, 1.1f, 0f),
                new Vector3(3f, 2.2f, 2.2f), wood, 0.07f, true, 0.22f);
            ShapeKit.RoundedBox(root.transform, "BaseTrim", new Vector3(0f, 0.12f, 0f),
                new Vector3(3.14f, 0.22f, 2.34f), wood * 0.78f, 0.03f, false, 0.26f);

            ShapeKit.RoundedBox(root.transform, "WindowFrame", new Vector3(0f, 1.58f, -1.12f),
                new Vector3(1.7f, 1f, 0.1f), roof * 0.82f, 0.04f, false, 0.26f);
            GameObject window = ShapeKit.RoundedBox(root.transform, "Window", new Vector3(0f, 1.58f, -1.19f),
                new Vector3(1.42f, 0.76f, 0.03f), new Color(0.62f, 0.84f, 0.94f, 0.55f), 0.02f, false, 0.5f);
            PaintTransparent(window, new Color(0.62f, 0.84f, 0.94f, 0.55f));
            ShapeKit.RoundedBox(root.transform, "WindowBarV", new Vector3(0f, 1.58f, -1.21f),
                new Vector3(0.055f, 0.76f, 0.04f), wood * 0.7f, 0.015f, false, 0.3f);
            ShapeKit.RoundedBox(root.transform, "WindowBarH", new Vector3(0f, 1.58f, -1.21f),
                new Vector3(1.42f, 0.055f, 0.04f), wood * 0.7f, 0.015f, false, 0.3f);
            ShapeKit.RoundedBox(root.transform, "Counter", new Vector3(0f, 1.02f, -1.18f),
                new Vector3(2.3f, 0.1f, 0.34f), wood * 0.9f, 0.03f, false, 0.28f);
            ShapeKit.RoundedBox(root.transform, "CounterLip", new Vector3(0f, 0.94f, -1.36f),
                new Vector3(2.3f, 0.18f, 0.06f), roof * 0.75f, 0.02f, false, 0.3f);

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject slab = ShapeKit.RoundedBox(root.transform, "Roof" + side,
                    new Vector3(0f, 2.5f, side * 0.5f),
                    new Vector3(3.75f, 0.17f, 1.55f), roof, 0.05f, false, 0.22f);
                slab.transform.localRotation = Quaternion.Euler(side * 22f, 0f, 0f);
            }

            ShapeKit.RoundedBox(root.transform, "Ridge", new Vector3(0f, 2.85f, 0f),
                new Vector3(3.85f, 0.12f, 0.22f), roof * 1.1f, 0.04f, false, 0.24f);
            ShapeKit.RoundedBox(root.transform, "RoofTrim", new Vector3(0f, 2.22f, 0f),
                new Vector3(3.3f, 0.08f, 2.5f), roof * 0.85f, 0.02f, false, 0.24f);

            ShapeKit.RoundedBox(root.transform, "BoothSign", new Vector3(0f, 3.18f, 0f),
                new Vector3(2.2f, 0.55f, 0.1f), roof * 0.95f, 0.04f, false, 0.24f);
            GameObject boothSign = root.transform.GetChild(root.transform.childCount - 1).gameObject;
            Text3D(boothSign.transform, "BoothLabel", "TICKETS",
                new Vector3(0f, 0f, -0.07f), 0.62f, Color.white, Quaternion.Euler(0f, 180f, 0f));

            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.RoundedBox(root.transform, "Poster" + side, new Vector3(side * 1.48f, 1.6f, -0.2f),
                    new Vector3(0.06f, 0.8f, 0.55f), side > 0 ? roof * 0.9f : wood * 1.1f, 0.02f, false, 0.26f);
            }

            return root;
        }

        /// <summary>Builds a framed glass exhibit tank with water and planting.</summary>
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

            ShapeKit.RoundedBox(root.transform, "Base", new Vector3(0f, 0.15f, 0f),
                new Vector3(size.x + 0.2f, 0.3f, size.z + 0.2f), frame, 0.05f, true, 0.26f);
            ShapeKit.RoundedBox(root.transform, "Top", new Vector3(0f, size.y + 0.05f, 0f),
                new Vector3(size.x + 0.16f, 0.2f, size.z + 0.16f), frame * 1.04f, 0.05f, true, 0.28f);

            Color transparentGlass = new Color(glass.r, glass.g, glass.b, 0.32f);
            for (int i = 0; i < 4; i++)
            {
                bool alongX = i < 2;
                float sign = i % 2 == 0 ? -1f : 1f;
                Vector3 panelSize = alongX
                    ? new Vector3(size.x, size.y, 0.05f)
                    : new Vector3(0.05f, size.y, size.z);
                Vector3 panelPosition = alongX
                    ? new Vector3(0f, halfY, sign * halfZ)
                    : new Vector3(sign * halfX, halfY, 0f);
                GameObject panel = ShapeKit.RoundedBox(root.transform, "Glass" + i, panelPosition,
                    panelSize, transparentGlass, 0.015f, false, 0.55f);
                PaintTransparent(panel, transparentGlass);
            }

            Color transparentWater = new Color(water.r, water.g, water.b, 0.72f);
            GameObject waterBox = ShapeKit.RoundedBox(root.transform, "Water", new Vector3(0f, halfY * 0.58f, 0f),
                new Vector3(size.x * 0.9f, size.y * 0.55f, size.z * 0.9f), transparentWater, 0.03f, false, 0.35f);
            PaintTransparent(waterBox, transparentWater);
            ShapeKit.Disc(root.transform, "WaterSurface", new Vector3(0f, size.y * 0.3f, 0f),
                Mathf.Min(size.x, size.z) * 0.44f, 0.02f, new Color(0.72f, 0.95f, 1f, 0.4f), 18, false, 0.6f);
            PaintTransparent(root.transform.GetChild(root.transform.childCount - 1).gameObject,
                new Color(0.72f, 0.95f, 1f, 0.4f));

            for (int i = 0; i < 4; i++)
            {
                float x = -halfX + 0.18f + (i % 2) * (size.x - 0.36f);
                float z = -halfZ + 0.18f + (i / 2) * (size.z - 0.36f);
                ShapeKit.RoundedBox(root.transform, "Frame" + i, new Vector3(x, halfY, z),
                    new Vector3(0.16f, size.y, 0.16f), frame, 0.035f, false, 0.3f, 0.15f);
            }

            for (int i = 0; i < 3; i++)
            {
                float x = -halfX * 0.5f + i * halfX * 0.5f;
                ShapeKit.Blob(root.transform, "TankRock" + i,
                    new Vector3(x, 0.34f, halfZ * 0.3f - i * 0.12f),
                    new Vector3(0.55f, 0.3f, 0.45f), frame * 0.9f, i + 1, false, 0.14f);
            }

            for (int i = 0; i < 3; i++)
            {
                float x = -halfX * 0.55f + i * halfX * 0.5f;
                GameObject stem = ShapeKit.Lathe(root.transform, "PlantStem" + i,
                    new Vector3(x, 0.4f, -halfZ * 0.35f), new Color(0.24f, 0.5f, 0.3f),
                    ColumnProfile(0.035f, 0.025f, 0.7f + i * 0.12f), 6, false, 0.2f);
                ShapeKit.Blob(stem.transform, "PlantLeaf" + i, new Vector3(0f, 0.74f + i * 0.12f, 0f),
                    new Vector3(0.34f, 0.5f, 0.3f), new Color(0.28f, 0.62f, 0.34f), i, false, 0.12f);
            }

            return root;
        }

        /// <summary>Builds a stylised exhibit animal (goat, elephant or giraffe).</summary>
        public static GameObject Animal(Transform parent, string name, Vector3 position, string kind, Color body, Color accent)
        {
            GameObject root = Root(parent, name, position);
            switch (kind)
            {
                case "elephant":
                    BuildElephant(root.transform, body, accent);
                    break;
                case "giraffe":
                    BuildGiraffe(root.transform, body, accent);
                    break;
                default:
                    BuildGoat(root.transform, body, accent);
                    break;
            }

            return root;
        }

        /// <summary>Builds a spinning coin pickup.</summary>
        public static GameObject Coin(Transform parent, string name, Vector3 position)
        {
            GameObject root = Root(parent, name, position);
            root.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            GameObject rim = ShapeKit.Disc(root.transform, "Rim", Vector3.zero, 0.19f, 0.07f,
                new Color(1f, 0.76f, 0.1f), 18, false, 0.55f, 0.45f);
            GameObject faceGo = ShapeKit.Disc(root.transform, "Face", new Vector3(0f, 0.04f, 0f), 0.145f, 0.02f,
                new Color(1f, 0.88f, 0.28f), 18, false, 0.6f, 0.35f);
            ShapeKit.RoundedBox(root.transform, "Emboss", new Vector3(0f, 0.055f, 0f),
                new Vector3(0.12f, 0.02f, 0.12f), new Color(0.86f, 0.62f, 0.08f), 0.015f, false, 0.5f, 0.4f);
            faceGo.GetComponent<Renderer>().sharedMaterial =
                MaterialLibrary.Instance.GetEmissive(new Color(1f, 0.88f, 0.28f), 0.55f);
            rim.GetComponent<Renderer>().sharedMaterial =
                MaterialLibrary.Instance.GetEmissive(new Color(1f, 0.76f, 0.1f), 0.35f);
            root.AddComponent<CoinPickup>();
            return root;
        }

        /// <summary>
        /// Builds a recoverable pile of coins. A goat thief adds a
        /// <see cref="Mechanics.StolenCoinPile"/> and only enables collection when
        /// the pile is dropped.
        /// </summary>
        public static GameObject CoinPile(Transform parent, string name, Vector3 position)
        {
            GameObject root = Root(parent, name, position);
            Color rimColor = new Color(1f, 0.76f, 0.1f);
            Color faceColor = new Color(1f, 0.88f, 0.28f);
            Vector3[] offsets =
            {
                new Vector3(0f, 0.03f, 0f),
                new Vector3(0.14f, 0.04f, 0.07f),
                new Vector3(-0.13f, 0.04f, 0.05f),
                new Vector3(0.02f, 0.09f, -0.12f),
                new Vector3(0f, 0.14f, 0f)
            };

            for (int i = 0; i < offsets.Length; i++)
            {
                Color color = i % 2 == 0 ? rimColor : faceColor;
                GameObject disc = ShapeKit.Disc(root.transform, "Coin" + i, offsets[i], 0.18f, 0.055f,
                    color, 16, false, 0.55f, 0.45f);
                disc.transform.localRotation = Quaternion.Euler(0f, i * 31f, 0f);
                Renderer renderer = disc.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.sharedMaterial = MaterialLibrary.Instance.GetEmissive(color, 0.45f);
                }
            }

            return root;
        }

        /// <summary>Builds the hidden Golden Banana pickup from procedural kit pieces.</summary>
        public static GameObject GoldenBananaPickup(Transform parent, string name, Vector3 position)
        {
            GameObject root = Root(parent, name, position);
            Color gold = new Color(1f, 0.82f, 0.16f);
            Color light = new Color(1f, 0.93f, 0.5f);
            Color stem = new Color(0.38f, 0.25f, 0.08f);

            const int segments = 6;
            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)(segments - 1);
                float bend = Mathf.Lerp(-0.22f, 0.22f, t);
                float lift = 0.22f + Mathf.Sin(t * Mathf.PI) * 0.14f;
                float thickness = 0.09f + Mathf.Sin(t * Mathf.PI) * 0.06f;
                Color color = i % 2 == 0 ? gold : light;

                GameObject piece = ShapeKit.Sphere(root.transform, "Fruit" + i,
                    new Vector3(bend, lift, 0f),
                    new Vector3(thickness * 2f, thickness * 2f, thickness * 1.7f),
                    color, false, 0.42f);
                Renderer renderer = piece.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.sharedMaterial = MaterialLibrary.Instance.GetEmissive(color, 0.8f);
                }
            }

            ShapeKit.Sphere(root.transform, "Stem", new Vector3(0.22f, 0.38f, 0f),
                new Vector3(0.07f, 0.11f, 0.07f), stem, false, 0.2f);

            GameObject halo = ShapeKit.Disc(root.transform, "Halo", new Vector3(0f, -0.5f, 0f),
                0.44f, 0.03f, gold, 18, false, 0.35f);
            Renderer haloRenderer = halo.GetComponent<Renderer>();
            if (haloRenderer != null)
            {
                haloRenderer.sharedMaterial = MaterialLibrary.Instance.GetEmissive(gold * 0.8f, 0.55f);
            }

            root.AddComponent<GoldenBanana>();
            return root;
        }

        /// <summary>Builds a swing frame with a hanging beam.</summary>
        public static GameObject SwingBeam(Transform parent, string name, Vector3 position, Color color)
        {
            GameObject root = Root(parent, name, position);
            Color frame = Color.Lerp(color, DarkMetal, 0.25f);
            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.Lathe(root.transform, "Post" + side, new Vector3(side * 1.85f, -position.y, 0f),
                    frame, ColumnProfile(0.12f, 0.09f, position.y), 10, true, 0.3f, 0.25f);
                ShapeKit.RoundedBox(root.transform, "Foot" + side, new Vector3(side * 1.85f, -position.y + 0.05f, 0f),
                    new Vector3(0.55f, 0.12f, 0.55f), frame * 0.85f, 0.03f, true, 0.3f);
            }

            Rod(root.transform, "Beam", new Vector3(-1.85f, 0f, 0f), new Vector3(1.85f, 0f, 0f), 0.1f, color);
            for (int i = -1; i <= 1; i += 2)
            {
                ShapeKit.RoundedBox(root.transform, "Rope" + i, new Vector3(i * 1.1f, -0.75f, 0f),
                    new Vector3(0.045f, 1.5f, 0.045f), new Color(0.72f, 0.62f, 0.4f), 0.015f, false, 0.15f);
                ShapeKit.Sphere(root.transform, "Grip" + i, new Vector3(i * 1.1f, -1.52f, 0f),
                    new Vector3(0.18f, 0.12f, 0.18f), DarkWood, false, 0.3f);
            }

            root.AddComponent<SwingPoint>();
            return root;
        }

        /// <summary>Builds a tiered stone fountain with a transparent water surface.</summary>
        public static GameObject Fountain(Transform parent, string name, Vector3 position, Color stone, Color water)
        {
            GameObject root = Root(parent, name, position);
            Vector2[] basin =
            {
                new Vector2(0f, 0f),
                new Vector2(2.32f, 0f),
                new Vector2(2.46f, 0.24f),
                new Vector2(2.5f, 0.55f),
                new Vector2(2.28f, 0.62f),
                new Vector2(2.16f, 0.5f),
                new Vector2(0f, 0.5f)
            };
            ShapeKit.Lathe(root.transform, "Basin", Vector3.zero, stone, basin, 20, false, 0.26f);
            ShapeKit.AddBoxCollider(root, new Vector3(4.9f, 0.68f, 4.9f), new Vector3(0f, 0.34f, 0f));

            Color pond = new Color(water.r, water.g, water.b, 0.72f);
            GameObject pondGo = ShapeKit.Disc(root.transform, "Pond", new Vector3(0f, 0.51f, 0f), 2.1f, 0.03f,
                pond, 20, false, 0.7f);
            PaintTransparent(pondGo, pond);

            ShapeKit.Lathe(root.transform, "Column", new Vector3(0f, 0.5f, 0f), stone * 0.96f,
                ColumnProfile(0.3f, 0.22f, 1.2f), 14, true, 0.28f);
            ShapeKit.Lathe(root.transform, "Bowl", new Vector3(0f, 1.64f, 0f), stone,
                ColumnProfile(0.72f, 0.05f, 0.34f), 16, false, 0.3f);
            ShapeKit.Disc(root.transform, "BowlWater", new Vector3(0f, 1.96f, 0f), 0.62f, 0.03f,
                pond, 16, false, 0.7f);
            ShapeKit.Lathe(root.transform, "Spout", new Vector3(0f, 1.95f, 0f), water,
                ColumnProfile(0.08f, 0.05f, 0.3f), 10, false, 0.5f);

            GameObject jet = Cylinder(root.transform, "Jet", new Vector3(0f, 2.3f, 0f),
                new Vector3(0.06f, 0.2f, 0.06f), new Color(water.r, water.g, water.b, 0.55f), false);
            PaintTransparent(jet, new Color(water.r, water.g, water.b, 0.55f));
            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 30f;
                ShapeKit.Sphere(root.transform, "Droplet" + i,
                    new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * 0.22f, 2.42f, Mathf.Sin(angle * Mathf.Deg2Rad) * 0.22f),
                    new Vector3(0.12f, 0.18f, 0.12f), new Color(water.r, water.g, water.b, 0.65f), false, 0.6f);
            }

            return root;
        }

        /// <summary>Builds a balloon stand with tied strings.</summary>
        public static GameObject BalloonStand(Transform parent, string name, Vector3 position, Color stand, Color[] balloons)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Disc(root.transform, "Base", new Vector3(0f, 0.06f, 0f), 0.42f, 0.12f,
                Color.Lerp(stand, DarkMetal, 0.35f), 14, false, 0.35f, 0.2f);
            ShapeKit.Lathe(root.transform, "Pole", Vector3.zero, stand,
                ColumnProfile(0.075f, 0.055f, 2.05f), 10, true, 0.32f, 0.25f);
            ShapeKit.Sphere(root.transform, "PoleCap", new Vector3(0f, 2.06f, 0f), Vector3.one * 0.14f,
                stand * 1.1f, false, 0.35f);

            int count = balloons != null && balloons.Length > 0 ? 5 : 0;
            for (int i = 0; i < count; i++)
            {
                float angle = i * 72f * Mathf.Deg2Rad;
                float height = 2.25f + (i % 2) * 0.35f;
                Vector3 offset = new Vector3(Mathf.Cos(angle) * 0.6f, height, Mathf.Sin(angle) * 0.6f);
                Color color = balloons[i % balloons.Length];
                ShapeKit.Sphere(root.transform, "Balloon" + i, offset,
                    new Vector3(0.38f, 0.45f, 0.38f), color, false, 0.42f);
                ShapeKit.Cone(root.transform, "Knot" + i,
                    offset + new Vector3(0f, -0.24f, 0f), 0.06f, 0.1f, color * 0.9f, 8, false, 0.3f);
                Rod(root.transform, "String" + i, new Vector3(0f, 2.06f, 0f),
                    offset + new Vector3(0f, -0.28f, 0f), 0.012f, new Color(0.85f, 0.85f, 0.85f));
            }

            return root;
        }

        /// <summary>Builds a wooden PA speaker post.</summary>
        public static GameObject SpeakerPost(Transform parent, string name, Vector3 position, Color wood, Color speaker)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Disc(root.transform, "Base", new Vector3(0f, 0.06f, 0f), 0.32f, 0.12f,
                wood * 0.8f, 12, false, 0.3f);
            ShapeKit.Lathe(root.transform, "Post", Vector3.zero, wood,
                ColumnProfile(0.1f, 0.08f, 1.7f), 10, true, 0.26f);
            ShapeKit.RoundedBox(root.transform, "Speaker", new Vector3(0f, 1.95f, 0f),
                new Vector3(0.7f, 0.7f, 0.42f), speaker, 0.05f, true, 0.28f);
            GameObject cone = ShapeKit.Cone(root.transform, "Cone", new Vector3(0f, 1.95f, 0.2f),
                0.24f, 0.18f, speaker * 0.7f, 14, false, 0.35f);
            cone.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            ShapeKit.RoundedBox(root.transform, "Bracket", new Vector3(0f, 1.55f, 0f),
                new Vector3(0.18f, 0.3f, 0.18f), DarkMetal, 0.02f, false, 0.4f, 0.3f);
            return root;
        }

        /// <summary>Builds a fenced pen with hay and a water trough.</summary>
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

            ShapeKit.RoundedBox(root.transform, "Trough", new Vector3(half * 0.45f, 0.32f, -half * 0.42f),
                new Vector3(1.6f, 0.48f, 0.72f), Color.Lerp(fence, DarkMetal, 0.2f), 0.04f, true, 0.3f);
            GameObject troughWater = ShapeKit.RoundedBox(root.transform, "TroughWater",
                new Vector3(half * 0.45f, 0.52f, -half * 0.42f),
                new Vector3(1.44f, 0.05f, 0.58f), new Color(0.48f, 0.78f, 0.94f, 0.7f), 0.01f, false, 0.6f);
            PaintTransparent(troughWater, new Color(0.48f, 0.78f, 0.94f, 0.7f));
            return root;
        }

        /// <summary>Builds a park lamp with a lantern and emissive bulb.</summary>
        public static GameObject Lamp(Transform parent, string name, Vector3 position, Color pole, Color glow)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Disc(root.transform, "Base", new Vector3(0f, 0.08f, 0f), 0.3f, 0.16f,
                Color.Lerp(pole, DarkMetal, 0.4f), 14, false, 0.35f, 0.25f);
            ShapeKit.Lathe(root.transform, "Pole", Vector3.zero, pole,
                ColumnProfile(0.085f, 0.055f, 2.7f), 12, true, 0.34f, 0.3f);
            ShapeKit.Disc(root.transform, "Collar", new Vector3(0f, 2.68f, 0f), 0.15f, 0.08f,
                Color.Lerp(pole, DarkMetal, 0.4f), 12, false, 0.35f, 0.3f);

            GameObject bulb = ShapeKit.Sphere(root.transform, "Bulb", new Vector3(0f, 2.98f, 0f),
                Vector3.one * 0.34f, glow, false, 0.4f);
            Paint(bulb, glow, true);

            GameObject lantern = ShapeKit.RoundedBox(root.transform, "Lantern", new Vector3(0f, 2.98f, 0f),
                new Vector3(0.44f, 0.56f, 0.44f), new Color(0.98f, 0.9f, 0.7f, 0.28f), 0.06f, false, 0.5f);
            PaintTransparent(lantern, new Color(0.98f, 0.9f, 0.7f, 0.28f));

            for (int i = 0; i < 4; i++)
            {
                float x = i < 2 ? -0.21f : 0.21f;
                float z = i % 2 == 0 ? -0.21f : 0.21f;
                ShapeKit.RoundedBox(root.transform, "LanternBar" + i, new Vector3(x, 2.98f, z),
                    new Vector3(0.035f, 0.58f, 0.035f), DarkMetal, 0.01f, false, 0.42f, 0.35f);
            }

            GameObject cap = ShapeKit.Cone(root.transform, "Cap", new Vector3(0f, 3.26f, 0f),
                0.3f, 0.22f, Color.Lerp(pole, DarkMetal, 0.35f), 12, false, 0.35f);
            cap.transform.localRotation = Quaternion.identity;
            return root;
        }

        /// <summary>Builds a clipped topiary in a stone pot.</summary>
        public static GameObject Topiary(Transform parent, string name, Vector3 position, float scale, Color foliage)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Lathe(root.transform, "Pot", Vector3.zero, new Color(0.58f, 0.46f, 0.36f),
                ColumnProfile(0.42f * scale, 0.5f * scale, 0.6f * scale), 12, true, 0.22f);
            ShapeKit.Disc(root.transform, "Soil", new Vector3(0f, 0.58f * scale, 0f),
                0.46f * scale, 0.06f * scale, new Color(0.3f, 0.22f, 0.15f), 12, false, 0.12f);
            ShapeKit.Lathe(root.transform, "Trunk", new Vector3(0f, 0.5f * scale, 0f),
                new Color(0.45f, 0.32f, 0.2f), ColumnProfile(0.1f * scale, 0.08f * scale, 1.5f * scale),
                8, true, 0.16f);

            int variant = Variant(position);
            ShapeKit.Blob(root.transform, "BallA", new Vector3(0f, 1.35f * scale, 0f),
                Vector3.one * 1.05f * scale, foliage, variant, false);
            ShapeKit.Blob(root.transform, "BallB", new Vector3(0f, 2.18f * scale, 0f),
                Vector3.one * 0.72f * scale, foliage * 1.06f, variant + 2, false);
            ShapeKit.Blob(root.transform, "BallC", new Vector3(0f, 2.75f * scale, 0f),
                Vector3.one * 0.4f * scale, foliage * 0.94f, variant + 4, false);
            return root;
        }

        /// <summary>Builds a raised planter box with flowers.</summary>
        public static GameObject Planter(
            Transform parent,
            string name,
            Vector3 position,
            float length,
            Color boxColor,
            Color foliage,
            Color flower)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.RoundedBox(root.transform, "Box", new Vector3(0f, 0.3f, 0f),
                new Vector3(length, 0.6f, 0.9f), boxColor, 0.06f, true, 0.24f);
            ShapeKit.RoundedBox(root.transform, "Rim", new Vector3(0f, 0.58f, 0f),
                new Vector3(length + 0.1f, 0.1f, 1f), boxColor * 0.88f, 0.03f, false, 0.3f);
            ShapeKit.RoundedBox(root.transform, "Soil", new Vector3(0f, 0.62f, 0f),
                new Vector3(length - 0.16f, 0.06f, 0.74f), new Color(0.3f, 0.22f, 0.15f), 0.02f, false, 0.12f);

            int tufts = Mathf.Max(2, Mathf.RoundToInt(length / 0.8f));
            for (int i = 0; i < tufts; i++)
            {
                float x = Mathf.Lerp(-length * 0.36f, length * 0.36f, tufts == 1 ? 0.5f : i / (float)(tufts - 1));
                ShapeKit.Blob(root.transform, "Leaf" + i, new Vector3(x, 0.78f, 0.1f),
                    new Vector3(0.55f, 0.4f, 0.5f), foliage * (i % 2 == 0 ? 1f : 0.9f), i, false, 0.12f);
                Flower(root.transform, "Flower" + i, new Vector3(x, 0.7f, 0.12f), flower, foliage);
            }

            return root;
        }

        /// <summary>Builds a small litter bin.</summary>
        public static GameObject LitterBin(Transform parent, string name, Vector3 position, Color body, Color lid)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Lathe(root.transform, "Bin", Vector3.zero, body,
                new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(0.3f, 0f),
                    new Vector2(0.34f, 0.82f),
                    new Vector2(0f, 0.82f)
                }, 14, true, 0.28f);
            ShapeKit.Lathe(root.transform, "Rim", new Vector3(0f, 0.82f, 0f), lid,
                HoopProfile(0.37f, 0.12f), 14, false, 0.35f, 0.25f);
            ShapeKit.Disc(root.transform, "Lid", new Vector3(0f, 0.95f, 0f), 0.33f, 0.08f, lid * 0.9f, 14, false, 0.35f, 0.25f);
            ShapeKit.RoundedBox(root.transform, "Slot", new Vector3(0f, 0.98f, -0.18f),
                new Vector3(0.34f, 0.08f, 0.16f), DarkMetal, 0.02f, false, 0.3f);
            return root;
        }

        /// <summary>Builds a cluster of wildflowers for path dressing.</summary>
        public static GameObject FlowerPatch(Transform parent, string name, Vector3 position, Color foliage, Color flower)
        {
            GameObject root = Root(parent, name, position);
            for (int i = 0; i < 3; i++)
            {
                float angle = (i * 125f + 25f) * Mathf.Deg2Rad;
                float radius = 0.22f + i * 0.08f;
                Flower(root.transform, "Flower" + i,
                    new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius), flower, foliage);
            }

            ShapeKit.Blob(root.transform, "Leaves", new Vector3(0f, 0.12f, 0f),
                new Vector3(0.7f, 0.24f, 0.6f), foliage, Variant(position), false, 0.12f);
            return root;
        }

        /// <summary>Builds a flat, irregular path edging stone.</summary>
        public static GameObject PathStone(Transform parent, string name, Vector3 position, Color color)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Blob(root.transform, "Stone", Vector3.zero,
                new Vector3(0.62f, 0.09f, 0.5f), color, Variant(position), false, 0.2f);
            return root;
        }

        /// <summary>Builds a welcome banner on two posts.</summary>
        public static GameObject Banner(
            Transform parent,
            string name,
            Vector3 position,
            string text,
            Color cloth,
            Color pole,
            float yaw = 0f,
            float textYaw = 180f,
            float textSize = 0.72f)
        {
            GameObject root = Root(parent, name, position);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.Lathe(root.transform, "Pole" + side, new Vector3(side * 1.7f, 0f, 0f), pole,
                    ColumnProfile(0.1f, 0.075f, 3.1f), 10, true, 0.3f);
                ShapeKit.Sphere(root.transform, "PoleCap" + side, new Vector3(side * 1.7f, 3.12f, 0f),
                    Vector3.one * 0.18f, pole * 1.12f, false, 0.35f);
            }

            GameObject clothGo = ShapeKit.RoundedBox(root.transform, "Cloth", new Vector3(0f, 2.52f, 0f),
                new Vector3(3.3f, 0.82f, 0.06f), cloth, 0.05f, false, 0.18f);
            ShapeKit.RoundedBox(root.transform, "ClothTrim", new Vector3(0f, 2.9f, 0f),
                new Vector3(3.35f, 0.08f, 0.1f), cloth * 1.1f, 0.02f, false, 0.2f);
            Text3D(clothGo.transform, "BannerText", text, new Vector3(0f, 0f, -0.05f), textSize,
                Color.white, Quaternion.Euler(0f, textYaw, 0f));
            return root;
        }

        /// <summary>
        /// Builds the daily challenge banner from the welcome banner kit and adds
        /// a high-contrast header plaque. The cloth carries the authored world
        /// challenge line while the header always reads "TODAY'S CHALLENGE".
        /// </summary>
        public static GameObject TodaysChallengeBanner(
            Transform parent,
            string name,
            Vector3 position,
            string challengeText,
            Color cloth,
            Color pole,
            Color header,
            float yaw = 0f)
        {
            GameObject root = Banner(parent, name, position, challengeText, cloth, pole, yaw, 0f, 0.86f);

            GameObject plaque = ShapeKit.RoundedBox(root.transform, "ChallengeHeader",
                new Vector3(0f, 3.42f, 0f), new Vector3(3.55f, 0.62f, 0.14f),
                header, 0.015f, false, 0.24f);
            ShapeKit.RoundedBox(plaque.transform, "ChallengeHeaderTrim",
                new Vector3(0f, 0f, 0.02f), new Vector3(3.62f, 0.08f, 0.16f),
                Color.Lerp(header, Color.white, 0.45f), 0.004f, false, 0.24f);
            Text3D(plaque.transform, "ChallengeHeaderText", WorldPresentation.ChallengeLabel,
                new Vector3(0f, 0f, -0.09f), 0.92f, Color.white, Quaternion.identity);
            return root;
        }

        /// <summary>
        /// Builds a chunky zoo entrance arch with a level-name sign. The sign
        /// reuses <see cref="Sign"/> so the lettering matches every other board in
        /// the zoo; only its stand is hidden because the arch carries it.
        /// </summary>
        public static GameObject EntranceArch(
            Transform parent,
            string name,
            Vector3 position,
            string title,
            Color structure,
            Color accent,
            Color board,
            float yaw = 0f)
        {
            GameObject root = Root(parent, name, position);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Color dark = Color.Lerp(structure, Color.black, 0.22f);

            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 3.2f;
                ShapeKit.RoundedBox(root.transform, "PillarFoot" + side,
                    new Vector3(x, 0.2f, 0f), new Vector3(0.95f, 0.4f, 0.95f),
                    dark, 0.02f, true, 0.28f);
                ShapeKit.Lathe(root.transform, "Pillar" + side, new Vector3(x, 0.4f, 0f),
                    structure, ColumnProfile(0.4f, 0.3f, 3.55f), 12, true, 0.28f);
                GameObject cap = Cylinder(root.transform, "PillarCap" + side,
                    new Vector3(x, 3.98f, 0f), new Vector3(0.66f, 0.12f, 0.66f), accent, false);
                GameObject lamp = Cylinder(root.transform, "Lantern" + side,
                    new Vector3(x, 3.28f, -0.38f), new Vector3(0.18f, 0.06f, 0.18f), accent, false);
                lamp.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                Paint(lamp, accent, true);
            }

            ShapeKit.RoundedBox(root.transform, "ArchBeam", new Vector3(0f, 4.24f, 0f),
                new Vector3(7.3f, 0.5f, 0.58f), accent, 0.025f, false, 0.22f);
            ShapeKit.RoundedBox(root.transform, "ArchBeamTrim", new Vector3(0f, 4.53f, 0f),
                new Vector3(7.5f, 0.1f, 0.66f), board, 0.004f, false, 0.24f);
            ShapeKit.RoundedBox(root.transform, "NameBackboard", new Vector3(0f, 3.64f, 0.06f),
                new Vector3(4.5f, 0.98f, 0.12f), dark, 0.006f, false, 0.24f);

            Sign(root.transform, "LevelNameSign", new Vector3(0f, 1.49f, 0f),
                title, board, structure, 0f, false, 0f, 1.05f);

            return root;
        }

        /// <summary>
        /// Builds a cosmetic photo frame with a camera icon. The middle is left
        /// empty so players can stand inside it for a screenshot; it never adds a
        /// prank target or an interaction.
        /// </summary>
        public static GameObject PhotoSpotFrame(
            Transform parent,
            string name,
            Vector3 position,
            Color frame,
            Color accent,
            Color post,
            Color text,
            float yaw = 0f)
        {
            GameObject root = Root(parent, name, position);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.RoundedBox(root.transform, "Post" + side,
                    new Vector3(side * 1.42f, 0.78f, 0f), new Vector3(0.18f, 1.56f, 0.18f),
                    post, 0.008f, true, 0.28f);
            }

            ShapeKit.RoundedBox(root.transform, "FrameLeft", new Vector3(-1.42f, 2.18f, 0f),
                new Vector3(0.2f, 1.3f, 0.2f), frame, 0.008f, false, 0.26f);
            ShapeKit.RoundedBox(root.transform, "FrameRight", new Vector3(1.42f, 2.18f, 0f),
                new Vector3(0.2f, 1.3f, 0.2f), frame, 0.008f, false, 0.26f);
            ShapeKit.RoundedBox(root.transform, "FrameTop", new Vector3(0f, 2.86f, 0f),
                new Vector3(3.04f, 0.22f, 0.2f), frame, 0.008f, false, 0.26f);
            ShapeKit.RoundedBox(root.transform, "FrameBottom", new Vector3(0f, 1.5f, 0f),
                new Vector3(3.04f, 0.22f, 0.2f), frame, 0.008f, false, 0.26f);

            GameObject camera = Root(root.transform, "CameraIcon", new Vector3(0f, 3.34f, 0f));
            ShapeKit.RoundedBox(camera.transform, "CameraBody", Vector3.zero,
                new Vector3(0.72f, 0.46f, 0.18f), accent, 0.008f, false, 0.3f);
            GameObject lens = Cylinder(camera.transform, "CameraLens", new Vector3(0.1f, 0f, -0.13f),
                new Vector3(0.18f, 0.07f, 0.18f), Color.Lerp(accent, Color.black, 0.55f), false);
            lens.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            ShapeKit.RoundedBox(camera.transform, "CameraFinder", new Vector3(-0.22f, 0.13f, -0.1f),
                new Vector3(0.2f, 0.1f, 0.08f), Color.Lerp(accent, Color.white, 0.4f),
                0.004f, false, 0.3f);

            GameObject label = ShapeKit.RoundedBox(root.transform, "PhotoSpotLabel",
                new Vector3(0f, 0.94f, 0f), new Vector3(3f, 0.68f, 0.12f),
                Color.Lerp(frame, Color.black, 0.18f), 0.006f, false, 0.26f);
            Text3D(label.transform, "PhotoSpotText", WorldPresentation.PhotoSpotLabel,
                new Vector3(0f, 0f, -0.08f), 0.9f, text, Quaternion.identity);
            return root;
        }

        /// <summary>
        /// Builds a red staff warning sign with a crossed badge icon and a short
        /// label. Used where the player is not meant to wander.
        /// </summary>
        public static GameObject WarningSign(
            Transform parent,
            string name,
            Vector3 position,
            string text,
            Color board,
            Color post,
            Color icon,
            float yaw = 0f)
        {
            GameObject root = Root(parent, name, position);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            ShapeKit.RoundedBox(root.transform, "Post", new Vector3(0f, 1f, 0f),
                new Vector3(0.15f, 2f, 0.15f), post, 0.008f, true, 0.26f);
            ShapeKit.RoundedBox(root.transform, "Board", new Vector3(0f, 2.08f, 0f),
                new Vector3(2.25f, 0.88f, 0.13f), board, 0.006f, true, 0.23f);
            ShapeKit.RoundedBox(root.transform, "BoardTrim", new Vector3(0f, 2.08f, 0.02f),
                new Vector3(2.33f, 0.1f, 0.15f), Color.Lerp(board, Color.white, 0.45f),
                0.004f, false, 0.25f);

            GameObject badge = ShapeKit.Disc(root.transform, "Badge", new Vector3(-0.7f, 2.08f, -0.09f),
                0.27f, 0.04f, icon, 18, false, 0.4f);
            badge.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            GameObject slash = ShapeKit.RoundedBox(root.transform, "BadgeSlash",
                new Vector3(-0.7f, 2.08f, -0.13f), new Vector3(0.46f, 0.08f, 0.04f),
                board, 0.002f, false, 0.3f);
            slash.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            Text3D(root.transform, "Label", text, new Vector3(0.32f, 2.08f, -0.1f),
                0.36f, Color.white, Quaternion.identity);
            return root;
        }

        /// <summary>
        /// Builds a first-objective sign with an arrow icon and label. The arrow
        /// points left or right on the board so the sign can stay camera-facing
        /// while it directs the player toward the nearest prank.
        /// </summary>
        public static GameObject DirectionSign(
            Transform parent,
            string name,
            Vector3 position,
            string text,
            bool pointRight,
            Color board,
            Color post,
            Color icon,
            float yaw = 0f)
        {
            GameObject root = Root(parent, name, position);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            ShapeKit.RoundedBox(root.transform, "Post", new Vector3(0f, 1f, 0f),
                new Vector3(0.15f, 2f, 0.15f), post, 0.008f, true, 0.26f);
            ShapeKit.RoundedBox(root.transform, "Board", new Vector3(0f, 2.08f, 0f),
                new Vector3(2.35f, 0.88f, 0.13f), board, 0.006f, true, 0.23f);
            ShapeKit.RoundedBox(root.transform, "BoardTrim", new Vector3(0f, 2.08f, 0.02f),
                new Vector3(2.43f, 0.1f, 0.15f), Color.Lerp(board, Color.white, 0.45f),
                0.004f, false, 0.25f);

            float dir = pointRight ? 1f : -1f;
            GameObject arrow = Root(root.transform, "ArrowIcon", new Vector3(-0.72f, 2.08f, -0.1f));
            ShapeKit.RoundedBox(arrow.transform, "ArrowShaft", new Vector3(-0.08f * dir, 0f, 0f),
                new Vector3(0.44f, 0.1f, 0.04f), icon, 0.002f, false, 0.3f);
            GameObject head = ShapeKit.Cone(arrow.transform, "ArrowHead",
                new Vector3(0.3f * dir, 0f, 0f), 0.18f, 0.3f, icon, 10, false, 0.3f);
            head.transform.localRotation = Quaternion.Euler(0f, 0f, dir > 0f ? -90f : 90f);

            Text3D(root.transform, "Label", text, new Vector3(0.35f, 2.08f, -0.1f),
                0.34f, Color.white, Quaternion.identity);
            return root;
        }

        /// <summary>Builds a flat, collider-free ground arrow.</summary>
        public static GameObject DirectionArrow(
            Transform parent,
            string name,
            Vector3 position,
            float yaw,
            Color color)
        {
            GameObject root = Root(parent, name, position);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Box(root.transform, "Shaft", new Vector3(0f, 0.02f, 0f),
                new Vector3(0.26f, 0.05f, 0.7f), color, false);
            GameObject head = ShapeKit.Cone(root.transform, "Head", new Vector3(0f, 0.02f, 0.34f),
                0.34f, 0.46f, color, 10, false, 0.3f);
            head.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Paint(head, color, true);
            return root;
        }

        /// <summary>
        /// Builds a golden banana shrine at the authored pickup point: a dais,
        /// emissive orbs, a warm spotlight, and a small rotating halo. The pickup
        /// itself is created separately and is never moved by this prop.
        /// </summary>
        public static GameObject GoldenBananaShrine(
            Transform parent,
            string name,
            Vector3 position,
            Color gold,
            Color stone)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Disc(root.transform, "Dais", new Vector3(0f, 0.07f, 0f),
                0.96f, 0.14f, stone, 20, false, 0.3f);
            ShapeKit.Disc(root.transform, "DaisTop", new Vector3(0f, 0.15f, 0f),
                0.76f, 0.04f, gold * 0.72f, 20, false, 0.45f);

            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f * Mathf.Deg2Rad;
                GameObject orb = Cylinder(root.transform, "Orb" + i,
                    new Vector3(Mathf.Cos(angle) * 0.8f, 0.26f, Mathf.Sin(angle) * 0.8f),
                    new Vector3(0.2f, 0.06f, 0.2f), gold, false);
                Paint(orb, gold, true);
            }

            GameObject halo = ShapeKit.Disc(root.transform, "Halo", new Vector3(0f, 0.32f, 0f),
                0.55f, 0.025f, gold, 22, false, 0.5f);
            Renderer haloRenderer = halo.GetComponent<Renderer>();
            if (haloRenderer != null)
            {
                haloRenderer.sharedMaterial = MaterialLibrary.Instance.GetEmissive(gold, 0.75f);
            }

            GameObject lightGo = Root(root.transform, "Spotlight", new Vector3(0f, 2.4f, 0f));
            Light spotlight = lightGo.AddComponent<Light>();
            spotlight.type = LightType.Point;
            spotlight.color = gold;
            spotlight.intensity = 1.5f;
            spotlight.range = 4.5f;
            spotlight.shadows = LightShadows.None;

            ShrineSparkle sparkle = root.AddComponent<ShrineSparkle>();
            sparkle.Configure(halo.transform, spotlight, position + Vector3.up * 0.7f);
            return root;
        }

        /// <summary>Spawns a short-lived round particle burst.</summary>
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

        private static void BuildGoat(Transform parent, Color body, Color accent)
        {
            int variant = Variant(parent.position);
            ShapeKit.Blob(parent, "Body", new Vector3(0f, 0.78f, 0f),
                new Vector3(1.08f, 0.78f, 0.84f), body, variant, false, 0.16f);
            ShapeKit.Blob(parent, "Chest", new Vector3(0.24f, 0.76f, 0f),
                new Vector3(0.72f, 0.66f, 0.72f), body * 1.04f, variant + 2, false, 0.16f);
            GameObject head = ShapeKit.Blob(parent, "Head", new Vector3(0.66f, 1.02f, 0f),
                new Vector3(0.52f, 0.5f, 0.46f), body * 1.05f, variant + 1, false, 0.18f);
            ShapeKit.Sphere(head.transform, "Snout", new Vector3(0.12f, -0.06f, 0f),
                new Vector3(0.34f, 0.24f, 0.28f), Color.Lerp(body, Color.white, 0.35f), false, 0.2f);
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject ear = ShapeKit.Blob(head.transform, "Ear" + side, new Vector3(-0.06f, 0.17f, side * 0.22f),
                    new Vector3(0.26f, 0.12f, 0.2f), body * 0.92f, variant + 3, false, 0.16f);
                ear.transform.localRotation = Quaternion.Euler(side * 28f, 0f, -18f);
                ShapeKit.Cone(head.transform, "Horn" + side, new Vector3(-0.02f, 0.24f, side * 0.1f),
                    0.07f, 0.25f, accent, 8, false, 0.25f).transform.localRotation = Quaternion.Euler(side * 18f, 0f, -18f);
                ShapeKit.Sphere(head.transform, "Eye" + side, new Vector3(0.12f, 0.06f, side * 0.16f),
                    Vector3.one * 0.075f, Color.black, false, 0.4f);
            }

            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    ShapeKit.Limb(parent, "Leg" + x + "_" + z, new Vector3(x * 0.34f, 0.62f, z * 0.24f),
                        0.62f, 0.11f, 0.09f, body * 0.94f, 8);
                    ShapeKit.RoundedBox(parent, "Hoof" + x + "_" + z,
                        new Vector3(x * 0.34f, 0.05f, z * 0.24f),
                        new Vector3(0.19f, 0.12f, 0.22f), accent * 0.8f, 0.03f, false, 0.3f);
                }
            }

            ShapeKit.Blob(parent, "Tail", new Vector3(-0.56f, 0.86f, 0f),
                new Vector3(0.3f, 0.2f, 0.18f), body * 0.92f, variant + 4, false, 0.14f);
            ShapeKit.AddBoxCollider(parent.gameObject, new Vector3(1.5f, 1.2f, 0.9f), new Vector3(0f, 0.7f, 0f));
        }

        private static void BuildElephant(Transform parent, Color body, Color accent)
        {
            int variant = Variant(parent.position);
            ShapeKit.Blob(parent, "Body", new Vector3(0f, 1.15f, 0f),
                new Vector3(2.25f, 1.65f, 1.55f), body, variant, false, 0.18f);
            ShapeKit.Blob(parent, "Head", new Vector3(1.25f, 1.52f, 0f),
                new Vector3(1.1f, 1.05f, 1f), body * 1.04f, variant + 1, false, 0.18f);
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject ear = ShapeKit.Blob(parent, "Ear" + side, new Vector3(1.1f, 1.66f, side * 0.56f),
                    new Vector3(0.4f, 0.9f, 0.78f), accent, variant + 2, false, 0.16f);
                ear.transform.localRotation = Quaternion.Euler(0f, side * 20f, 0f);
                ShapeKit.Sphere(parent, "Eye" + side, new Vector3(1.68f, 1.72f, side * 0.3f),
                    Vector3.one * 0.1f, Color.black, false, 0.4f);
            }

            Vector3 cursor = new Vector3(1.7f, 1.32f, 0f);
            for (int i = 0; i < 3; i++)
            {
                float radius = 0.17f - i * 0.025f;
                GameObject segment = ShapeKit.Lathe(parent, "Trunk" + i, cursor, body * (1f - i * 0.03f),
                    ColumnProfile(radius, radius * 0.85f, 0.46f), 10, false, 0.2f);
                segment.transform.localRotation = Quaternion.Euler(25f + i * 8f, 0f, 0f);
                cursor += new Vector3(0.16f, -0.26f, 0f);
            }

            ShapeKit.Cone(parent, "TuskL", new Vector3(1.6f, 1.06f, 0.2f), 0.055f, 0.42f,
                new Color(0.96f, 0.94f, 0.85f), 8, false, 0.4f).transform.localRotation = Quaternion.Euler(78f, 0f, -12f);
            ShapeKit.Cone(parent, "TuskR", new Vector3(1.6f, 1.06f, -0.2f), 0.055f, 0.42f,
                new Color(0.96f, 0.94f, 0.85f), 8, false, 0.4f).transform.localRotation = Quaternion.Euler(-78f, 0f, -12f);

            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    ShapeKit.Limb(parent, "Leg" + x + "_" + z, new Vector3(x * 0.72f, 0.9f, z * 0.46f),
                        0.9f, 0.25f, 0.22f, body * 0.96f, 9);
                    ShapeKit.Lathe(parent, "Foot" + x + "_" + z, new Vector3(x * 0.72f, 0f, z * 0.46f),
                        body * 0.9f, ColumnProfile(0.27f, 0.24f, 0.1f), 10, false, 0.18f);
                }
            }

            ShapeKit.Blob(parent, "Tail", new Vector3(-1.05f, 1.1f, 0f),
                new Vector3(0.18f, 0.62f, 0.16f), body * 0.9f, variant + 3, false, 0.14f);
            ShapeKit.AddBoxCollider(parent.gameObject, new Vector3(3.1f, 2.4f, 1.9f), new Vector3(0f, 1.25f, 0f));
        }

        private static void BuildGiraffe(Transform parent, Color body, Color accent)
        {
            int variant = Variant(parent.position);
            ShapeKit.Blob(parent, "Body", new Vector3(0f, 1.4f, 0f),
                new Vector3(1.55f, 1.05f, 1.15f), body, variant, false, 0.18f);
            ShapeKit.Lathe(parent, "Neck", new Vector3(0.42f, 1.72f, 0f), body,
                ColumnProfile(0.32f, 0.22f, 1.65f), 12, false, 0.2f).transform.localRotation = Quaternion.Euler(0f, 0f, -8f);
            ShapeKit.Blob(parent, "Head", new Vector3(0.68f, 3.44f, 0f),
                new Vector3(0.62f, 0.54f, 0.52f), body * 1.04f, variant + 1, false, 0.18f);
            ShapeKit.Blob(parent, "Snout", new Vector3(0.94f, 3.36f, 0f),
                new Vector3(0.34f, 0.3f, 0.34f), Color.Lerp(body, Color.white, 0.2f), variant + 2, false, 0.18f);

            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.Cone(parent, "Horn" + side, new Vector3(0.64f, 3.7f, side * 0.16f),
                    0.055f, 0.26f, accent, 8, false, 0.3f);
                ShapeKit.Sphere(parent, "HornTip" + side, new Vector3(0.64f, 3.96f, side * 0.16f),
                    Vector3.one * 0.09f, accent * 1.15f, false, 0.3f);
                ShapeKit.Blob(parent, "Ear" + side, new Vector3(0.58f, 3.58f, side * 0.3f),
                    new Vector3(0.24f, 0.12f, 0.2f), body * 0.94f, variant + 3, false, 0.16f);
                ShapeKit.Sphere(parent, "Eye" + side, new Vector3(0.86f, 3.58f, side * 0.19f),
                    Vector3.one * 0.075f, Color.black, false, 0.4f);
            }

            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    ShapeKit.Limb(parent, "Leg" + x + "_" + z, new Vector3(x * 0.48f, 1.25f, z * 0.32f),
                        1.25f, 0.13f, 0.1f, body * 0.94f, 8);
                    ShapeKit.RoundedBox(parent, "Hoof" + x + "_" + z,
                        new Vector3(x * 0.48f, 0.05f, z * 0.32f),
                        new Vector3(0.2f, 0.12f, 0.24f), accent * 0.8f, 0.03f, false, 0.3f);
                }
            }

            for (int i = 0; i < 7; i++)
            {
                float x = -0.42f + (i % 4) * 0.34f;
                float y = 1.2f + (i / 2) * 0.22f + (i % 2) * 0.1f;
                float z = (i % 2 == 0 ? 1f : -1f) * 0.56f;
                ShapeKit.Sphere(parent, "Spot" + i, new Vector3(x, y, z),
                    new Vector3(0.3f, 0.26f, 0.06f), accent, false, 0.2f);
            }

            for (int i = 0; i < 3; i++)
            {
                ShapeKit.Sphere(parent, "NeckSpot" + i,
                    new Vector3(0.48f + i * 0.03f, 2.35f + i * 0.42f, 0.2f - i * 0.04f),
                    new Vector3(0.18f, 0.2f, 0.05f), accent, false, 0.2f);
            }

            ShapeKit.Blob(parent, "Tail", new Vector3(-0.72f, 1.52f, 0f),
                new Vector3(0.16f, 0.72f, 0.14f), body * 0.9f, variant + 4, false, 0.14f);
            ShapeKit.AddBoxCollider(parent.gameObject, new Vector3(2.2f, 3.9f, 1.3f), new Vector3(0f, 1.95f, 0f));
        }

        private static void Flower(Transform parent, string name, Vector3 position, Color petal, Color foliage)
        {
            GameObject root = Root(parent, name, position);
            ShapeKit.Lathe(root.transform, "Stem", Vector3.zero, foliage * 0.8f,
                ColumnProfile(0.022f, 0.016f, 0.34f), 6, false, 0.12f);
            ShapeKit.Sphere(root.transform, "Centre", new Vector3(0f, 0.36f, 0f),
                Vector3.one * 0.09f, new Color(1f, 0.85f, 0.25f), false, 0.28f);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72f * Mathf.Deg2Rad;
                ShapeKit.Sphere(root.transform, "Petal" + i,
                    new Vector3(Mathf.Cos(angle) * 0.11f, 0.36f, Mathf.Sin(angle) * 0.11f),
                    new Vector3(0.12f, 0.055f, 0.09f), petal, false, 0.28f);
            }

            ShapeKit.Blob(root.transform, "Leaf", new Vector3(0.06f, 0.16f, 0f),
                new Vector3(0.2f, 0.1f, 0.1f), foliage, 1, false, 0.12f);
        }

        private static GameObject Rod(
            Transform parent,
            string name,
            Vector3 start,
            Vector3 end,
            float thickness,
            Color color)
        {
            Vector3 delta = end - start;
            float length = Mathf.Max(0.02f, delta.magnitude);
            GameObject rod = Cylinder(parent, name, (start + end) * 0.5f,
                new Vector3(thickness, length * 0.5f, thickness), color, false);
            rod.transform.localRotation = Quaternion.FromToRotation(Vector3.up, delta.normalized);
            return rod;
        }

        private static void PaintTransparent(GameObject go, Color color)
        {
            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = MaterialLibrary.Instance.GetTransparent(color);
            }
        }

        private static int Variant(Vector3 position)
        {
            return Mathf.Abs(Mathf.RoundToInt(position.x * 13f + position.y * 5f + position.z * 7f)) % 5;
        }

        private static int Variant(Color color)
        {
            return Mathf.Abs(Mathf.RoundToInt(color.r * 31f + color.g * 17f + color.b * 23f)) % 5;
        }

        private static Vector2[] ColumnProfile(float bottomRadius, float topRadius, float height)
        {
            return new[]
            {
                new Vector2(0f, 0f),
                new Vector2(bottomRadius, 0f),
                new Vector2(topRadius, height),
                new Vector2(0f, height)
            };
        }

        private static Vector2[] TrunkProfile(float bottomRadius, float topRadius, float height)
        {
            return new[]
            {
                new Vector2(0f, 0f),
                new Vector2(bottomRadius * 1.3f, 0f),
                new Vector2(bottomRadius, height * 0.18f),
                new Vector2(topRadius, height),
                new Vector2(0f, height)
            };
        }

        private static Vector2[] HoopProfile(float radius, float height, bool solid = false)
        {
            if (solid)
            {
                return new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(radius, 0f),
                    new Vector2(radius, height),
                    new Vector2(0f, height)
                };
            }

            return new[]
            {
                new Vector2(radius * 0.94f, 0f),
                new Vector2(radius, height * 0.25f),
                new Vector2(radius, height * 0.75f),
                new Vector2(radius * 0.94f, height)
            };
        }
    }
}

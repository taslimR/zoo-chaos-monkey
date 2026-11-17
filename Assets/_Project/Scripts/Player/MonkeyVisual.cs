using System.Collections.Generic;
using UnityEngine;
using ZooChaos.Levels;

namespace ZooChaos.Player
{
    /// <summary>
    /// Procedural watercolour-style baby monkey. The silhouette follows the
    /// reference art: an oversized head with huge ears, a pale peach face mask,
    /// big brown eyes, rosy cheeks, fuzzy chestnut fur, a golden chest patch,
    /// pale hands and feet, and a long curling tail. Limbs are animated in code
    /// so the controller stays testable before a final rigged model exists.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MonkeyVisual : MonoBehaviour
    {
        public Transform Body { get; private set; }
        public Transform Head { get; private set; }
        public Transform ArmLeft { get; private set; }
        public Transform ArmRight { get; private set; }
        public Transform LegLeft { get; private set; }
        public Transform LegRight { get; private set; }
        public Transform Tail { get; private set; }

        private const float BodyHeight = 0.63f;
        private const float HeadHeight = 0.66f;
        private const float TailSpacing = 0.062f;

        private readonly List<Renderer> _fur = new List<Renderer>();
        private readonly List<Renderer> _skin = new List<Renderer>();
        private readonly List<Renderer> _chest = new List<Renderer>();
        private readonly Dictionary<string, GameObject> _accessories = new Dictionary<string, GameObject>();
        private readonly List<Transform> _tailJoints = new List<Transform>();
        private readonly List<Quaternion> _tailRest = new List<Quaternion>();

        private Transform _elbowLeft;
        private Transform _elbowRight;
        private Transform _kneeLeft;
        private Transform _kneeRight;
        private Transform _earLeft;
        private Transform _earRight;
        private Transform _eyelidLeft;
        private Transform _eyelidRight;
        private Quaternion _earLeftRest;
        private Quaternion _earRightRest;
        private Quaternion _tailRootRest;

        private Vector3 _bodyBase;
        private Vector3 _headBase;
        private bool _built;
        private bool _wasGrounded = true;
        private float _gaitPhase;
        private float _landSquash;
        private string _skinName = "Classic";

        private static readonly Color DefaultFur = new Color(0.44f, 0.29f, 0.18f);
        private static readonly Color FurLight = new Color(0.56f, 0.39f, 0.25f);
        private static readonly Color FurDark = new Color(0.34f, 0.22f, 0.14f);
        private static readonly Color DefaultFace = new Color(0.99f, 0.84f, 0.68f);
        private static readonly Color ChestGold = new Color(0.97f, 0.84f, 0.6f);
        private static readonly Color Blush = new Color(0.97f, 0.55f, 0.52f);
        private static readonly Color EarPink = new Color(0.95f, 0.7f, 0.64f);
        private static readonly Color NoseRose = new Color(0.72f, 0.47f, 0.42f);
        private static readonly Color EyeBrown = new Color(0.48f, 0.28f, 0.14f);
        private static readonly Color EyeRim = new Color(0.36f, 0.23f, 0.14f);
        private static readonly Color Pupil = new Color(0.08f, 0.06f, 0.05f);
        private static readonly Color MouthInk = new Color(0.34f, 0.19f, 0.14f);
        private static readonly Color White = new Color(0.99f, 0.98f, 0.95f);

        private void Awake()
        {
            BuildIfNeeded();
        }

        /// <summary>Builds the default monkey the first time it is requested.</summary>
        public void BuildIfNeeded()
        {
            if (_built)
            {
                return;
            }

            BuildDefault();
            ApplySkin(_skinName);
        }

        /// <summary>Rebuilds the monkey hierarchy from scratch.</summary>
        public void BuildDefault()
        {
            Clear();
            _built = true;

            // The hips sit at 0.63 so the feet touch the ground and the crown of
            // the head finishes at the 1.65 m CharacterController height.
            Body = new GameObject("Body").transform;
            Body.SetParent(transform, false);
            Body.localPosition = new Vector3(0f, BodyHeight, 0f);

            BuildTorso();
            BuildHead();

            ArmLeft = BuildArm("ArmL", -1f);
            ArmRight = BuildArm("ArmR", 1f);
            LegLeft = BuildLeg("LegL", -1f, out _kneeLeft);
            LegRight = BuildLeg("LegR", 1f, out _kneeRight);
            BuildTail();

            BuildAccessories();
            _bodyBase = Body.localPosition;
            _headBase = Head.localPosition;
        }

        private void BuildTorso()
        {
            // Narrower than the head so the big baby head reads as a separate
            // shape instead of merging into one round peanut.
            GameObject hips = ShapeKit.Sphere(Body, "Hips", new Vector3(0f, 0.02f, 0f),
                new Vector3(0.64f, 0.5f, 0.58f), DefaultFur, false, 0.2f);
            Mark(hips, _fur);

            GameObject torso = ShapeKit.Sphere(Body, "Torso", new Vector3(0f, 0.22f, 0.01f),
                new Vector3(0.64f, 0.72f, 0.6f), DefaultFur, false, 0.2f);
            Mark(torso, _fur);

            // Golden cream chest, the warm splash at the centre of the reference.
            GameObject chest = ShapeKit.Sphere(Body, "ChestPatch", new Vector3(0f, 0.22f, 0.28f),
                new Vector3(0.36f, 0.52f, 0.21f), ChestGold, false, 0.24f);
            Mark(chest, _chest);

            for (int side = -1; side <= 1; side += 2)
            {
                // Shoulder sphere overlaps the upper arm base by 0.02 units
                GameObject shoulder = ShapeKit.Sphere(Body, "Shoulder" + side,
                    new Vector3(side * 0.3f, 0.46f, 0.01f),
                    new Vector3(0.28f, 0.27f, 0.28f), DefaultFur, false, 0.2f);
                Mark(shoulder, _fur);
            }
        }

        private void BuildHead()
        {
            Head = new GameObject("Head").transform;
            Head.SetParent(Body, false);
            Head.localPosition = new Vector3(0f, HeadHeight, 0.02f);

            GameObject skull = ShapeKit.Sphere(Head, "Skull", new Vector3(0f, 0.06f, 0f),
                new Vector3(0.74f, 0.62f, 0.6f), DefaultFur, false, 0.22f);
            Mark(skull, _fur);

            GameObject face = ShapeKit.Sphere(Head, "FaceMask", new Vector3(0f, 0.015f, 0.18f),
                new Vector3(0.6f, 0.52f, 0.29f), DefaultFace, false, 0.26f);
            Mark(face, _skin);

            GameObject muzzle = ShapeKit.Sphere(Head, "Muzzle", new Vector3(0f, -0.085f, 0.3f),
                new Vector3(0.33f, 0.27f, 0.22f), DefaultFace, false, 0.28f);
            Mark(muzzle, _skin);

            // Neck bridge: small cylinder that overlaps both head and body
            // to hide the seam where the two separate meshes meet.
            GameObject neck = ShapeKit.Tube(Body, "NeckBridge",
                new[] {
                    new Vector3(0f, 0.44f, 0f),     // bottom at body top
                    new Vector3(0f, 0.58f, 0f)      // top under head
                },
                new[] { 0.25f, 0.22f },            // tapering radii
                DefaultFur, 6, false);
            neck.transform.localPosition = new Vector3(0f, 0.51f, 0f);
            Mark(neck, _fur);

            BuildEyes();
            BuildNoseAndSmile();
            BuildEars();
            BuildHairAndCheeks();

            _eyelidLeft = BuildEyelid("EyelidL", -1f);
            _eyelidRight = BuildEyelid("EyelidR", 1f);
        }

        private void BuildEyes()
        {
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 0.15f;

                GameObject rim = ShapeKit.Sphere(Head, "EyeRim" + side,
                    new Vector3(x, 0.095f, 0.3f),
                    new Vector3(0.205f, 0.225f, 0.06f), EyeRim, false, 0.45f);
                rim.transform.localRotation = Quaternion.Euler(0f, side * 6f, 0f);

                GameObject iris = ShapeKit.Sphere(Head, "Iris" + side,
                    new Vector3(x, 0.095f, 0.31f),
                    new Vector3(0.185f, 0.207f, 0.09f), EyeBrown, false, 0.62f);
                iris.transform.localRotation = Quaternion.Euler(0f, side * 6f, 0f);

                GameObject pupil = ShapeKit.Sphere(Head, "Pupil" + side,
                    new Vector3(x, 0.095f, 0.355f),
                    new Vector3(0.085f, 0.105f, 0.045f), Pupil, false, 0.7f);
                pupil.transform.localRotation = Quaternion.Euler(0f, side * 6f, 0f);

                GameObject shine = ShapeKit.Sphere(Head, "Glint" + side,
                    new Vector3(x - 0.033f, 0.14f, 0.383f),
                    Vector3.one * 0.05f, White, false, 0.75f);
                shine.GetComponent<Renderer>().sharedMaterial =
                    MaterialLibrary.Instance.GetEmissive(new Color(1f, 0.99f, 0.95f), 0.4f);

                GameObject sparkle = ShapeKit.Sphere(Head, "GlintSmall" + side,
                    new Vector3(x + 0.042f, 0.062f, 0.38f),
                    Vector3.one * 0.022f, White, false, 0.75f);
                sparkle.GetComponent<Renderer>().sharedMaterial =
                    MaterialLibrary.Instance.GetEmissive(new Color(1f, 0.99f, 0.95f), 0.25f);

                // A small glint of fur sits above the eye, but the thick brows
                // from the first pass made the baby look angry.
                GameObject brow = ShapeKit.RoundedBox(Head, "Brow" + side,
                    new Vector3(x, 0.25f, 0.285f),
                    new Vector3(0.12f, 0.028f, 0.045f), DefaultFur, 0.012f, false, 0.22f);
                brow.transform.localRotation = Quaternion.Euler(0f, 0f, side * -8f);
                Mark(brow, _fur);
            }
        }

        private void BuildNoseAndSmile()
        {
            GameObject nose = ShapeKit.Sphere(Head, "Nose", new Vector3(0f, -0.055f, 0.408f),
                new Vector3(0.08f, 0.055f, 0.05f), NoseRose, false, 0.34f);
            nose.transform.localRotation = Quaternion.Euler(-8f, 0f, 0f);

            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.Sphere(Head, "Nostril" + side,
                    new Vector3(side * 0.021f, -0.068f, 0.432f),
                    new Vector3(0.017f, 0.013f, 0.011f), Pupil, false, 0.4f);
            }

            // Overlapping dots read as one soft watercolour smile at gameplay
            // distance, without needing a curved-texture asset.
            for (int i = 0; i < 11; i++)
            {
                float u = (i - 5f) / 5f;
                float x = u * 0.105f;
                float y = -0.158f + u * u * 0.038f;
                GameObject dot = ShapeKit.Sphere(Head, "Smile" + i,
                    new Vector3(x, y, 0.412f),
                    Vector3.one * (0.018f - Mathf.Abs(u) * 0.003f), MouthInk, false, 0.32f);
                dot.transform.localRotation = Quaternion.Euler(0f, 0f, u * -18f);
            }
        }

        private void BuildEars()
        {
            for (int side = -1; side <= 1; side += 2)
            {
                // A scale-1 pivot keeps the inner ear and fluff from being
                // squashed by the outer ear's non-uniform mesh scale.
                GameObject pivot = new GameObject("Ear" + side);
                pivot.transform.SetParent(Head, false);
                pivot.transform.localPosition = new Vector3(side * 0.43f, 0.08f, 0.02f);
                pivot.transform.localRotation = Quaternion.Euler(-4f, side * 4f, side * -10f);

                GameObject ear = ShapeKit.Sphere(pivot.transform, "Outer" + side, Vector3.zero,
                    new Vector3(0.33f, 0.42f, 0.13f), DefaultFur, false, 0.22f);
                Mark(ear, _fur);

                GameObject inner = ShapeKit.Sphere(pivot.transform, "Inner" + side,
                    new Vector3(0f, -0.01f, 0.08f),
                    new Vector3(0.19f, 0.27f, 0.075f), DefaultFace, false, 0.26f);
                Mark(inner, _skin);

                ShapeKit.Sphere(pivot.transform, "InnerPink" + side,
                    new Vector3(0f, -0.015f, 0.1f),
                    new Vector3(0.11f, 0.15f, 0.045f), EarPink, false, 0.28f);

                GameObject fluff = ShapeKit.Blob(pivot.transform, "EarFluff" + side,
                    new Vector3(side * 0.06f, 0.17f, -0.02f),
                    new Vector3(0.14f, 0.12f, 0.1f), FurLight, side + 3, false, 0.16f);
                Mark(fluff, _fur);

                if (side < 0)
                {
                    _earLeft = pivot.transform;
                    _earLeftRest = pivot.transform.localRotation;
                }
                else
                {
                    _earRight = pivot.transform;
                    _earRightRest = pivot.transform.localRotation;
                }
            }
        }

        private void BuildHairAndCheeks()
        {
            for (int i = 0; i < 5; i++)
            {
                float x = -0.14f + i * 0.07f;
                GameObject tuft = ShapeKit.Cone(Head, "Tuft" + i,
                    new Vector3(x, 0.34f + Mathf.Sin(i * 1.7f) * 0.012f, 0.015f),
                    0.028f, 0.08f, i % 2 == 0 ? FurLight : DefaultFur, 7, false, 0.18f);
                tuft.transform.localRotation = Quaternion.Euler(-16f + i * 3f, 0f, (i - 2f) * 9f);
                Mark(tuft, _fur);
            }

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject cheekFur = ShapeKit.Blob(Head, "CheekFur" + side,
                    new Vector3(side * 0.3f, -0.035f, 0.16f),
                    new Vector3(0.14f, 0.17f, 0.12f), FurLight, side + 2, false, 0.18f);
                Mark(cheekFur, _fur);

                GameObject blush = ShapeKit.Sphere(Head, "Blush" + side,
                    new Vector3(side * 0.21f, -0.035f, 0.315f),
                    new Vector3(0.145f, 0.11f, 0.065f), Blush, false, 0.3f);
                blush.transform.localRotation = Quaternion.Euler(0f, side * -8f, 0f);
            }
        }

        private Transform BuildEyelid(string name, float side)
        {
            GameObject lid = ShapeKit.Sphere(Head, name, new Vector3(side * 0.15f, 0.218f, 0.315f),
                new Vector3(0.208f, 0.022f, 0.1f), FurDark, false, 0.24f);
            Mark(lid, _fur);
            return lid.transform;
        }

        private Transform BuildArm(string name, float side)
        {
            Transform shoulder = new GameObject(name).transform;
            shoulder.SetParent(Body, false);
            shoulder.localPosition = new Vector3(side * 0.32f, 0.44f, 0.01f);
            shoulder.localRotation = Quaternion.Euler(0f, 0f, side * 10f);

            GameObject upper = ShapeKit.Limb(shoulder, "Upper" + name, Vector3.zero,
                0.3f, 0.11f, 0.095f, DefaultFur, 10);
            Mark(upper, _fur);

            Transform elbow = new GameObject("Elbow" + side).transform;
            elbow.SetParent(shoulder, false);
            elbow.localPosition = new Vector3(0f, -0.3f, 0f);
            elbow.localRotation = Quaternion.Euler(-16f, 0f, 0f);
            if (side < 0)
            {
                _elbowLeft = elbow;
            }
            else
            {
                _elbowRight = elbow;
            }

            // Elbow sphere slightly overlaps the fore limb base
            GameObject elbowCap = ShapeKit.Sphere(shoulder, "ElbowCap" + side,
                new Vector3(0f, -0.32f, 0f),
                new Vector3(0.12f, 0.12f, 0.12f), DefaultFur, false, 0.2f);
            Mark(elbowCap, _fur);

            GameObject fore = ShapeKit.Limb(elbow, "Fore" + name, Vector3.zero,
                0.27f, 0.095f, 0.08f, DefaultFur, 10);
            Mark(fore, _fur);

            GameObject palm = ShapeKit.Sphere(elbow, "Hand" + side, new Vector3(0f, -0.28f, 0.015f),
                new Vector3(0.18f, 0.15f, 0.19f), DefaultFace, false, 0.26f);
            Mark(palm, _skin);

            // Attach digits to the unscaled elbow so their local sizes are not
            // multiplied by the palm's non-uniform mesh scale.
            for (int i = -1; i <= 1; i++)
            {
                GameObject finger = ShapeKit.Sphere(elbow, "Finger" + side + "_" + i,
                    new Vector3(i * 0.048f, -0.335f, 0.065f),
                    new Vector3(0.045f, 0.085f, 0.06f), DefaultFace, false, 0.26f);
                Mark(finger, _skin);
            }

            GameObject thumb = ShapeKit.Sphere(elbow, "Thumb" + side,
                new Vector3(side * 0.095f, -0.295f, 0.07f),
                new Vector3(0.05f, 0.09f, 0.055f), DefaultFace, false, 0.26f);
            thumb.transform.localRotation = Quaternion.Euler(0f, 0f, side * -28f);
            Mark(thumb, _skin);
            return shoulder;
        }

        private Transform BuildLeg(string name, float side, out Transform knee)
        {
            Transform hip = new GameObject(name).transform;
            hip.SetParent(transform, false);
            hip.localPosition = new Vector3(side * 0.17f, BodyHeight, 0f);

            GameObject thigh = ShapeKit.Limb(hip, "Thigh" + name, Vector3.zero,
                0.3f, 0.15f, 0.115f, DefaultFur, 10);
            Mark(thigh, _fur);

            // Thigh sphere slightly overlaps the knee joint base
            GameObject kneeCap = ShapeKit.Sphere(hip, "KneeCap" + side,
                new Vector3(0f, -0.32f, 0f),
                new Vector3(0.13f, 0.13f, 0.13f), DefaultFur, false, 0.2f);
            Mark(kneeCap, _fur);

            knee = new GameObject("Knee" + side).transform;
            knee.SetParent(hip, false);
            knee.localPosition = new Vector3(0f, -0.3f, 0f);
            knee.localRotation = Quaternion.Euler(8f, 0f, 0f);

            GameObject shin = ShapeKit.Limb(knee, "Shin" + name, Vector3.zero,
                0.24f, 0.11f, 0.085f, DefaultFur * 0.97f, 9);
            Mark(shin, _fur);

            GameObject foot = ShapeKit.Sphere(knee, "Foot" + side, new Vector3(0f, -0.25f, 0.09f),
                new Vector3(0.22f, 0.13f, 0.33f), DefaultFace, false, 0.26f);
            Mark(foot, _skin);

            // Toes are siblings in unscaled knee space for the same reason as
            // the fingers: children of the scaled foot would shrink to dots.
            for (int i = -1; i <= 1; i++)
            {
                GameObject toe = ShapeKit.Sphere(knee, "Toe" + side + "_" + i,
                    new Vector3(i * 0.055f, -0.245f, 0.205f),
                    new Vector3(0.05f, 0.06f, 0.1f), DefaultFace, false, 0.26f);
                Mark(toe, _skin);
            }

            return hip;
        }

        private void BuildTail()
        {
            Tail = new GameObject("Tail").transform;
            Tail.SetParent(Body, false);
            Tail.localPosition = new Vector3(0f, -0.06f, -0.26f);
            Tail.localRotation = Quaternion.Euler(0f, 26f, 0f);
            _tailRootRest = Tail.localRotation;

            // One smooth tube: starts behind the hips, sweeps out to one side,
            // and curls upward with a tapered tip.
            const int rings = 14;
            Vector3[] points = new Vector3[rings];
            float[] radii = new float[rings];
            Vector3 cursor = Vector3.zero;
            float angle = -96f;
            for (int i = 0; i < rings; i++)
            {
                points[i] = cursor;
                radii[i] = Mathf.Lerp(0.048f, 0.02f, i / (float)(rings - 1));

                if (i < rings - 1)
                {
                    float radians = angle * Mathf.Deg2Rad;
                    Vector3 step = new Vector3(0.012f, Mathf.Cos(radians), Mathf.Sin(radians)).normalized *
                                   TailSpacing;
                    cursor += step;
                    angle += 13.5f;
                }
            }

            GameObject tail = ShapeKit.Tube(Tail, "TailMesh", points, radii, DefaultFur, 9);
            Mark(tail, _fur);
        }

        private static void Mark(GameObject go, List<Renderer> list)
        {
            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                list.Add(renderer);
            }
        }

        private void BuildAccessories()
        {
            _accessories.Clear();
            _accessories["Banana"] = BuildBananaHat();
            _accessories["Ninja"] = BuildNinjaBand();
            _accessories["Royal"] = BuildCrown();
            _accessories["Robot"] = BuildAntenna();
            _accessories["Party"] = BuildPartyHat();
        }

        private GameObject Accessory(string name)
        {
            GameObject root = new GameObject("Accessory_" + name);
            root.transform.SetParent(Head, false);
            root.SetActive(false);
            return root;
        }

        private GameObject BuildBananaHat()
        {
            GameObject root = Accessory("Banana");
            for (int i = 0; i < 3; i++)
            {
                GameObject part = ShapeKit.Sphere(root.transform, "AccessoryBanana" + i,
                    new Vector3(-0.16f + i * 0.16f, 0.4f + Mathf.Sin(i) * 0.04f, 0f),
                    new Vector3(0.16f, 0.32f, 0.14f), new Color(1f, 0.85f, 0.14f), false, 0.36f);
                part.transform.localRotation = Quaternion.Euler(0f, 0f, 18f - i * 18f);
            }

            return root;
        }

        private GameObject BuildNinjaBand()
        {
            GameObject root = Accessory("Ninja");
            ShapeKit.RoundedBox(root.transform, "AccessoryBand", new Vector3(0f, 0.225f, 0f),
                new Vector3(0.7f, 0.12f, 0.64f), new Color(0.12f, 0.12f, 0.14f), 0.03f, false, 0.2f);
            ShapeKit.RoundedBox(root.transform, "AccessoryKnot", new Vector3(0f, 0.205f, -0.37f),
                new Vector3(0.13f, 0.13f, 0.28f), new Color(0.8f, 0.12f, 0.12f), 0.02f, false, 0.2f);
            ShapeKit.Blob(root.transform, "AccessoryTailA", new Vector3(0.1f, 0.14f, -0.49f),
                new Vector3(0.1f, 0.26f, 0.08f), new Color(0.75f, 0.1f, 0.1f), 1, false, 0.16f);
            return root;
        }

        private GameObject BuildCrown()
        {
            GameObject root = Accessory("Royal");
            ShapeKit.Lathe(root.transform, "AccessoryCrownBase", new Vector3(0f, 0.34f, 0f),
                new Color(1f, 0.8f, 0.14f),
                new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(0.26f, 0f),
                    new Vector2(0.26f, 0.1f),
                    new Vector2(0.24f, 0.1f),
                    new Vector2(0.24f, 0f),
                    new Vector2(0f, 0f)
                }, 12, false, 0.52f, 0.4f);
            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f;
                Vector3 offset = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, 0.22f);
                ShapeKit.Cone(root.transform, "AccessoryCrownSpike" + i,
                    new Vector3(offset.x, 0.44f, offset.z), 0.07f, 0.18f,
                    new Color(1f, 0.82f, 0.16f), 8, false, 0.5f);
            }

            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 45f;
                Vector3 offset = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, 0.22f);
                ShapeKit.Sphere(root.transform, "AccessoryJewel" + i,
                    new Vector3(offset.x, 0.38f, offset.z), Vector3.one * 0.06f,
                    new Color(0.85f, 0.2f, 0.3f), false, 0.55f);
            }

            return root;
        }

        private GameObject BuildAntenna()
        {
            GameObject root = Accessory("Robot");
            ShapeKit.Lathe(root.transform, "AccessoryAntenna", new Vector3(0f, 0.36f, 0f),
                Color.gray, new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(0.03f, 0f),
                    new Vector2(0.025f, 0.28f),
                    new Vector2(0f, 0.28f)
                }, 8, false, 0.5f, 0.5f);
            ShapeKit.Sphere(root.transform, "AccessoryAntennaTip", new Vector3(0f, 0.68f, 0f),
                Vector3.one * 0.11f, new Color(1f, 0.2f, 0.2f), false, 0.4f)
                .GetComponent<Renderer>().sharedMaterial =
                MaterialLibrary.Instance.GetEmissive(new Color(1f, 0.2f, 0.2f), 0.8f);
            return root;
        }

        private GameObject BuildPartyHat()
        {
            GameObject root = Accessory("Party");
            GameObject hat = ShapeKit.Cone(root.transform, "AccessoryPartyHat", new Vector3(0f, 0.35f, 0f),
                0.22f, 0.42f, new Color(0.95f, 0.3f, 0.55f), 12, false, 0.32f);
            hat.transform.localRotation = Quaternion.Euler(0f, 0f, 7f);
            ShapeKit.Sphere(root.transform, "AccessoryPartyPom", new Vector3(0.02f, 0.79f, 0f),
                Vector3.one * 0.11f, new Color(1f, 0.9f, 0.2f), false, 0.34f);
            return root;
        }

        /// <summary>Applies a shop skin to the fur, face, chest and accessory set.</summary>
        public void ApplySkin(string skin)
        {
            _skinName = string.IsNullOrWhiteSpace(skin) ? "Classic" : skin;

            Color fur = DefaultFur;
            Color face = DefaultFace;
            Color chest = ChestGold;
            float smoothness = 0.2f;
            switch (_skinName)
            {
                case "Banana":
                    fur = new Color(0.95f, 0.78f, 0.2f);
                    face = new Color(1f, 0.93f, 0.68f);
                    chest = new Color(1f, 0.89f, 0.52f);
                    break;
                case "Ninja":
                    fur = new Color(0.15f, 0.16f, 0.2f);
                    face = new Color(0.72f, 0.6f, 0.45f);
                    chest = new Color(0.32f, 0.3f, 0.27f);
                    break;
                case "Royal":
                    fur = new Color(0.48f, 0.2f, 0.62f);
                    face = new Color(0.96f, 0.82f, 0.62f);
                    chest = new Color(0.99f, 0.84f, 0.6f);
                    break;
                case "Robot":
                    fur = new Color(0.55f, 0.6f, 0.66f);
                    face = new Color(0.72f, 0.8f, 0.86f);
                    chest = new Color(0.84f, 0.9f, 0.95f);
                    smoothness = 0.62f;
                    break;
                case "Party":
                    fur = new Color(0.9f, 0.35f, 0.55f);
                    face = new Color(1f, 0.85f, 0.72f);
                    chest = new Color(1f, 0.9f, 0.74f);
                    break;
            }

            ApplyMaterial(_fur, fur, smoothness, _skinName == "Robot" ? 0.55f : 0f);
            ApplyMaterial(_skin, face, 0.24f, 0f);
            ApplyMaterial(_chest, chest, 0.24f, 0f);

            foreach (KeyValuePair<string, GameObject> pair in _accessories)
            {
                if (pair.Value != null)
                {
                    pair.Value.SetActive(pair.Key == _skinName);
                }
            }
        }

        private static void ApplyMaterial(List<Renderer> renderers, Color color, float smoothness, float metallic)
        {
            for (int i = 0; i < renderers.Count; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].sharedMaterial = MaterialLibrary.Instance.Get(color, smoothness, metallic);
                }
            }
        }

        /// <summary>
        /// Per-frame procedural locomotion: distance-driven gait, softer idle
        /// breathing, landing squash, blink, ear twitch and a loose tail curl.
        /// </summary>
        public void Animate(float speed, bool grounded, bool crouching, bool climbing, bool swinging,
            float prankTimer, bool hidden, bool stunned, float verticalSpeed = 0f)
        {
            if (!_built)
            {
                return;
            }

            float dt = Time.deltaTime;
            float t = Time.time;
            float gait = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(speed / 6.5f));
            _gaitPhase = MonkeyMotion.AdvanceGait(_gaitPhase, Mathf.Abs(speed), dt);

            float step = Mathf.Sin(_gaitPhase);
            float bounce = Mathf.Abs(Mathf.Cos(_gaitPhase));
            float breathe = Mathf.Sin(t * MonkeyMotion.BreathSpeed);
            float blink = MonkeyMotion.Blink(t);
            float idle = 1f - gait;
            float stride = 10f + 34f * gait;
            float vertical = Mathf.Clamp(verticalSpeed, -14f, 14f);

            if (grounded && !_wasGrounded)
            {
                _landSquash = 1f;
            }

            _wasGrounded = grounded;
            _landSquash = Mathf.MoveTowards(_landSquash, 0f, dt * 5.5f);
            float land = _landSquash * _landSquash;

            transform.localScale = hidden ? Vector3.one * 0.55f : Vector3.one;

            float bodyLift = grounded
                ? MonkeyMotion.BodyBob(_gaitPhase, gait) + breathe * 0.008f * idle
                : Mathf.Clamp(vertical * 0.006f, -0.03f, 0.03f);
            bodyLift -= land * 0.07f;

            float bodyPitch = gait * (7f + 4f * Mathf.Sin(_gaitPhase));
            if (!grounded && !climbing && !swinging)
            {
                bodyPitch = 4f - Mathf.Clamp(vertical * 0.8f, -8f, 10f);
            }

            Body.localPosition = _bodyBase + Vector3.up * bodyLift;
            Body.localRotation = Quaternion.Euler(
                bodyPitch,
                Mathf.Sin(t * 0.5f) * 2f * idle,
                Mathf.Sin(_gaitPhase) * 3f * gait);
            Body.localScale = new Vector3(
                1f + land * 0.06f + breathe * 0.006f * idle,
                1f - land * 0.1f - breathe * 0.004f * idle,
                1f + land * 0.06f + breathe * 0.006f * idle);

            Head.localPosition = _headBase + Vector3.up *
                (Mathf.Sin(t * 1.9f + 0.4f) * 0.012f * idle - land * 0.02f);
            Head.localRotation = Quaternion.Euler(
                -bodyPitch * 0.35f + Mathf.Sin(t * 1.8f) * 2f * idle,
                Mathf.Sin(t * 0.55f) * 6f * idle,
                Mathf.Sin(t * 0.9f) * 2f * idle);
            Head.localScale = new Vector3(
                1f + breathe * 0.004f,
                1f + breathe * 0.006f - land * 0.03f,
                1f + breathe * 0.004f);

            float armSwing = stride * step;
            SetArm(ArmLeft, _elbowLeft, armSwing, -12f - gait * 4f, -14f - gait * 8f);
            SetArm(ArmRight, _elbowRight, -armSwing, 12f + gait * 4f, -14f - gait * 8f);

            float legSwing = 30f * gait * step;
            SetLeg(LegLeft, _kneeLeft, -legSwing, 8f + Mathf.Max(0f, step) * 18f * gait);
            SetLeg(LegRight, _kneeRight, legSwing, 8f + Mathf.Max(0f, -step) * 18f * gait);

            if (!grounded && !climbing && !swinging)
            {
                if (vertical > 0.4f)
                {
                    // Reaching hop: arms up, knees tucked.
                    SetArm(ArmLeft, _elbowLeft, -125f, -26f, -32f);
                    SetArm(ArmRight, _elbowRight, -125f, 26f, -32f);
                    SetLeg(LegLeft, _kneeLeft, -26f, 58f);
                    SetLeg(LegRight, _kneeRight, -18f, 50f);
                }
                else
                {
                    // Falling: arms and legs spread for balance.
                    SetArm(ArmLeft, _elbowLeft, -38f, -46f, -20f);
                    SetArm(ArmRight, _elbowRight, -38f, 46f, -20f);
                    SetLeg(LegLeft, _kneeLeft, 12f, 30f);
                    SetLeg(LegRight, _kneeRight, 18f, 26f);
                }
            }

            if (crouching)
            {
                Body.localPosition = _bodyBase + Vector3.up * (-0.24f + breathe * 0.004f);
                Body.localRotation = Quaternion.Euler(20f, 0f, 0f);
                Head.localRotation = Quaternion.Euler(6f, 0f, 0f);
                SetArm(ArmLeft, _elbowLeft, -25f, -18f, -45f);
                SetArm(ArmRight, _elbowRight, -25f, 18f, -45f);
                SetLeg(LegLeft, _kneeLeft, 36f, 64f);
                SetLeg(LegRight, _kneeRight, 36f, 64f);
            }

            if (climbing)
            {
                float reach = Mathf.Sin(t * 8f);
                SetArm(ArmLeft, _elbowLeft, -150f + reach * 18f, -10f, -24f);
                SetArm(ArmRight, _elbowRight, -150f - reach * 18f, 10f, -24f);
                SetLeg(LegLeft, _kneeLeft, 30f - reach * 14f, 48f);
                SetLeg(LegRight, _kneeRight, 30f + reach * 14f, 48f);
                Body.localPosition = _bodyBase + Vector3.up * 0.04f;
                Body.localRotation = Quaternion.Euler(4f, 0f, reach * 3f);
                Head.localRotation = Quaternion.Euler(-10f, 0f, 0f);
            }

            if (swinging)
            {
                SetArm(ArmLeft, _elbowLeft, -170f, -8f, -16f);
                SetArm(ArmRight, _elbowRight, -170f, 8f, -16f);
                SetLeg(LegLeft, _kneeLeft, -34f, 72f);
                SetLeg(LegRight, _kneeRight, -28f, 66f);
                Body.localRotation = Quaternion.Euler(18f, 0f, Mathf.Sin(t * 3f) * 4f);
            }

            if (prankTimer > 0f)
            {
                float punch = Mathf.Sin(prankTimer * 22f);
                SetArm(ArmLeft, _elbowLeft, -30f, -24f, -42f);
                SetArm(ArmRight, _elbowRight, -100f + punch * 35f, 14f, -20f);
                Body.localRotation = Quaternion.Euler(
                    6f, Mathf.Sin(prankTimer * 16f) * 10f, Mathf.Sin(prankTimer * 22f) * 6f);
            }

            if (stunned)
            {
                Body.localRotation = Quaternion.Euler(0f, 0f, 70f + Mathf.Sin(t * 9f) * 10f);
                Head.localRotation = Quaternion.Euler(0f, 0f, 28f);
                SetArm(ArmLeft, _elbowLeft, 8f, -42f, -22f);
                SetArm(ArmRight, _elbowRight, 8f, 42f, -22f);
                SetLeg(LegLeft, _kneeLeft, 18f, 22f);
                SetLeg(LegRight, _kneeRight, 12f, 18f);
            }

            AnimateFace(t, blink, vertical, grounded, gait);
            AnimateTail(t, gait);
        }

        private void AnimateFace(float t, float blink, float vertical, bool grounded, float gait)
        {
            SetEyelid(_eyelidLeft, blink);
            SetEyelid(_eyelidRight, blink);

            if (_earLeft != null && _earRight != null)
            {
                float lift = grounded ? Mathf.Sin(_gaitPhase) * gait * 5f : -vertical * 0.9f;
                float twitch = MonkeyMotion.EarTwitch(t, blink) + lift;
                _earLeft.localRotation = _earLeftRest * Quaternion.Euler(0f, 0f, twitch);
                _earRight.localRotation = _earRightRest * Quaternion.Euler(0f, 0f, -twitch);
            }
        }

        private static void SetEyelid(Transform lid, float blink)
        {
            if (lid == null)
            {
                return;
            }

            lid.localScale = new Vector3(0.208f, Mathf.Lerp(0.022f, 0.2f, blink), 0.1f);
            Vector3 position = lid.localPosition;
            position.y = Mathf.Lerp(0.218f, 0.115f, blink);
            lid.localPosition = position;
        }

        private void AnimateTail(float t, float gait)
        {
            if (Tail == null)
            {
                return;
            }

            float looseness = 0.75f + gait * 0.35f;
            Tail.localRotation = _tailRootRest * Quaternion.Euler(
                -4f + Mathf.Sin(t * 1.5f) * 5f,
                Mathf.Sin(t * 0.9f) * 10f * looseness,
                Mathf.Sin(t * 1.3f) * 8f * looseness);

            for (int i = 0; i < _tailJoints.Count; i++)
            {
                float wave = MonkeyMotion.TailSway(t, i, gait);
                _tailJoints[i].localRotation = _tailRest[i] *
                    Quaternion.Euler(wave * 0.35f, wave * 0.5f, wave);
            }
        }

        private static void SetArm(Transform shoulder, Transform elbow, float x, float z, float bend)
        {
            if (shoulder != null)
            {
                shoulder.localRotation = Quaternion.Euler(x, 0f, z);
            }

            if (elbow != null)
            {
                elbow.localRotation = Quaternion.Euler(bend, 0f, 0f);
            }
        }

        private static void SetLeg(Transform hip, Transform knee, float x, float bend)
        {
            if (hip != null)
            {
                hip.localRotation = Quaternion.Euler(x, 0f, 0f);
            }

            if (knee != null)
            {
                knee.localRotation = Quaternion.Euler(bend, 0f, 0f);
            }
        }

        private void Clear()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = transform.GetChild(i).gameObject;
                if (Application.isPlaying)
                {
                    Destroy(child);
                }
                else
                {
                    DestroyImmediate(child);
                }
            }

            _fur.Clear();
            _skin.Clear();
            _chest.Clear();
            _tailJoints.Clear();
            _tailRest.Clear();
            _accessories.Clear();
            _built = false;
            _wasGrounded = true;
            _gaitPhase = 0f;
            _landSquash = 0f;
        }
    }
}

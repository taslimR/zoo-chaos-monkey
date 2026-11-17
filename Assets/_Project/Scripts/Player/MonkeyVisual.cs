using System.Collections.Generic;
using UnityEngine;
using ZooChaos.Levels;

namespace ZooChaos.Player
{
    /// <summary>
    /// Procedural monkey built from the shared rounded mesh kit: egg-shaped torso
    /// with a light chest patch, a layered face with brows, muzzle, cheeks and
    /// eyelids, bent arms and legs, and a curling tail. Limbs are animated in code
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

        private readonly List<Renderer> _fur = new List<Renderer>();
        private readonly List<Renderer> _skin = new List<Renderer>();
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

        private Vector3 _bodyBase;
        private Vector3 _headBase;
        private bool _built;
        private string _skinName = "Classic";

        private static readonly Color DefaultFur = new Color(0.45f, 0.28f, 0.16f);
        private static readonly Color DefaultFace = new Color(0.93f, 0.78f, 0.58f);
        private static readonly Color Dark = new Color(0.14f, 0.1f, 0.08f);
        private static readonly Color White = new Color(0.98f, 0.97f, 0.94f);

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

            // Body pivot sits at the hips so crouching and bobbing move the torso,
            // head and arms together without lifting the feet off the ground.
            Body = new GameObject("Body").transform;
            Body.SetParent(transform, false);
            Body.localPosition = new Vector3(0f, 0.72f, 0f);

            GameObject torso = ShapeKit.Sphere(Body, "Torso", new Vector3(0f, 0.36f, 0f),
                new Vector3(0.82f, 1f, 0.72f), DefaultFur, false, 0.24f);
            Mark(torso, _fur);
            GameObject hips = ShapeKit.Sphere(Body, "Hips", new Vector3(0f, 0f, 0f),
                new Vector3(0.66f, 0.5f, 0.6f), DefaultFur * 0.96f, false, 0.24f);
            Mark(hips, _fur);
            GameObject chest = ShapeKit.Sphere(Body, "Chest", new Vector3(0f, 0.52f, 0.18f),
                new Vector3(0.56f, 0.52f, 0.3f), DefaultFace, false, 0.22f);
            Mark(chest, _skin);
            GameObject belly = ShapeKit.Sphere(Body, "Belly", new Vector3(0f, 0.18f, 0.24f),
                new Vector3(0.58f, 0.54f, 0.26f), DefaultFace, false, 0.22f);
            Mark(belly, _skin);

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject shoulder = ShapeKit.Sphere(Body, "Shoulder" + side,
                    new Vector3(side * 0.33f, 0.62f, 0f),
                    Vector3.one * 0.3f, DefaultFur, false, 0.24f);
                Mark(shoulder, _fur);
            }

            Head = new GameObject("Head").transform;
            Head.SetParent(Body, false);
            Head.localPosition = new Vector3(0f, 0.92f, 0.02f);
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

        private void BuildHead()
        {
            GameObject skull = ShapeKit.Sphere(Head, "Skull", new Vector3(0f, 0.12f, 0f),
                new Vector3(0.62f, 0.58f, 0.58f), DefaultFur, false, 0.22f);
            Mark(skull, _fur);

            GameObject face = ShapeKit.Sphere(Head, "FaceMask", new Vector3(0f, 0.07f, 0.19f),
                new Vector3(0.5f, 0.46f, 0.24f), DefaultFace, false, 0.24f);
            Mark(face, _skin);
            GameObject muzzle = ShapeKit.Sphere(Head, "Muzzle", new Vector3(0f, -0.04f, 0.3f),
                new Vector3(0.34f, 0.27f, 0.24f), DefaultFace * 1.02f, false, 0.26f);
            Mark(muzzle, _skin);

            ShapeKit.RoundedBox(Head, "Mouth", new Vector3(0f, -0.13f, 0.42f),
                new Vector3(0.17f, 0.035f, 0.035f), Dark, 0.012f, false, 0.2f);
            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.Sphere(Head, "Nostril" + side, new Vector3(side * 0.055f, -0.02f, 0.43f),
                    Vector3.one * 0.045f, Dark, false, 0.3f);
                GameObject cheek = ShapeKit.Blob(Head, "Cheek" + side,
                    new Vector3(side * 0.25f, 0.02f, 0.08f),
                    new Vector3(0.22f, 0.26f, 0.2f), DefaultFur, side + 2, false, 0.2f);
                Mark(cheek, _fur);

                GameObject brow = ShapeKit.RoundedBox(Head, "Brow" + side,
                    new Vector3(side * 0.14f, 0.235f, 0.26f),
                    new Vector3(0.17f, 0.06f, 0.1f), DefaultFur * 0.9f, 0.02f, false, 0.22f);
                brow.transform.localRotation = Quaternion.Euler(0f, 0f, side * -9f);
                Mark(brow, _fur);

                GameObject eyeWhite = ShapeKit.Sphere(Head, "Eye" + side,
                    new Vector3(side * 0.13f, 0.17f, 0.29f),
                    new Vector3(0.145f, 0.16f, 0.1f), White, false, 0.5f);
                eyeWhite.transform.localRotation = Quaternion.Euler(0f, side * 8f, 0f);
                GameObject pupil = ShapeKit.Sphere(Head, "Pupil" + side,
                    new Vector3(side * 0.13f, 0.17f, 0.355f),
                    new Vector3(0.075f, 0.09f, 0.05f), Dark, false, 0.55f);
                pupil.transform.localRotation = Quaternion.Euler(0f, side * 8f, 0f);
                ShapeKit.Sphere(Head, "Glint" + side,
                    new Vector3(side * 0.11f, 0.2f, 0.385f), Vector3.one * 0.025f,
                    Color.white, false, 0.6f);

                GameObject ear = ShapeKit.Sphere(Head, "Ear" + side,
                    new Vector3(side * 0.33f, 0.17f, 0f),
                    new Vector3(0.25f, 0.31f, 0.14f), DefaultFur, false, 0.24f);
                ear.transform.localRotation = Quaternion.Euler(0f, side * -16f, side * 8f);
                GameObject inner = ShapeKit.Sphere(ear.transform, "Inner" + side, new Vector3(0f, 0f, 0.05f),
                    new Vector3(0.62f, 0.64f, 0.4f), DefaultFace, false, 0.26f);
                Mark(inner, _skin);
                Mark(ear, _fur);
                if (side < 0)
                {
                    _earLeft = ear.transform;
                    _earLeftRest = ear.transform.localRotation;
                }
                else
                {
                    _earRight = ear.transform;
                    _earRightRest = ear.transform.localRotation;
                }
            }

            for (int i = 0; i < 3; i++)
            {
                GameObject tuft = ShapeKit.Cone(Head, "Tuft" + i,
                    new Vector3(-0.1f + i * 0.1f, 0.36f, 0.02f), 0.07f, 0.14f,
                    DefaultFur * 0.92f, 7, false, 0.2f);
                tuft.transform.localRotation = Quaternion.Euler(-16f, 0f, (i - 1) * 24f);
                Mark(tuft, _fur);
            }

            _eyelidLeft = BuildEyelid("EyelidL", -1f);
            _eyelidRight = BuildEyelid("EyelidR", 1f);
        }

        private Transform BuildEyelid(string name, float side)
        {
            GameObject lid = ShapeKit.Sphere(Head, name, new Vector3(side * 0.13f, 0.245f, 0.3f),
                new Vector3(0.17f, 0.025f, 0.11f), DefaultFur * 0.94f, false, 0.24f);
            Mark(lid, _fur);
            return lid.transform;
        }

        private Transform BuildArm(string name, float side)
        {
            Transform shoulder = new GameObject(name).transform;
            shoulder.SetParent(Body, false);
            shoulder.localPosition = new Vector3(side * 0.38f, 0.62f, 0f);
            shoulder.localRotation = Quaternion.Euler(0f, 0f, side * -12f);

            GameObject upper = ShapeKit.Limb(shoulder, "Upper" + name, Vector3.zero,
                0.34f, 0.13f, 0.115f, DefaultFur, 10);
            Mark(upper, _fur);

            Transform elbow = new GameObject("Elbow" + side).transform;
            elbow.SetParent(shoulder, false);
            elbow.localPosition = new Vector3(0f, -0.34f, 0f);
            elbow.localRotation = Quaternion.Euler(-14f, 0f, 0f);
            if (side < 0)
            {
                _elbowLeft = elbow;
            }
            else
            {
                _elbowRight = elbow;
            }

            GameObject fore = ShapeKit.Limb(elbow, "Fore" + name, Vector3.zero,
                0.3f, 0.115f, 0.09f, DefaultFur, 10);
            Mark(fore, _fur);

            GameObject palm = ShapeKit.Sphere(elbow, "Hand" + side, new Vector3(0f, -0.33f, 0.012f),
                new Vector3(0.22f, 0.18f, 0.24f), DefaultFace, false, 0.24f);
            Mark(palm, _skin);
            for (int i = -1; i <= 1; i++)
            {
                GameObject finger = ShapeKit.Sphere(palm.transform, "Finger" + side + "_" + i,
                    new Vector3(i * 0.055f, -0.075f, 0.05f),
                    new Vector3(0.055f, 0.11f, 0.07f), DefaultFace, false, 0.24f);
                Mark(finger, _skin);
            }

            GameObject thumb = ShapeKit.Sphere(palm.transform, "Thumb" + side,
                new Vector3(side * 0.1f, -0.02f, 0.06f),
                new Vector3(0.065f, 0.11f, 0.07f), DefaultFace, false, 0.24f);
            thumb.transform.localRotation = Quaternion.Euler(0f, 0f, side * -28f);
            Mark(thumb, _skin);
            return shoulder;
        }

        private Transform BuildLeg(string name, float side, out Transform knee)
        {
            Transform hip = new GameObject(name).transform;
            hip.SetParent(transform, false);
            hip.localPosition = new Vector3(side * 0.2f, 0.72f, 0f);

            GameObject thigh = ShapeKit.Limb(hip, "Thigh" + name, Vector3.zero,
                0.34f, 0.17f, 0.14f, DefaultFur, 10);
            Mark(thigh, _fur);

            knee = new GameObject("Knee" + side).transform;
            knee.SetParent(hip, false);
            knee.localPosition = new Vector3(0f, -0.34f, 0f);
            knee.localRotation = Quaternion.Euler(9f, 0f, 0f);

            GameObject shin = ShapeKit.Limb(knee, "Shin" + name, Vector3.zero,
                0.29f, 0.13f, 0.1f, DefaultFur * 0.97f, 9);
            Mark(shin, _fur);

            GameObject foot = ShapeKit.Sphere(knee, "Foot" + side, new Vector3(0f, -0.29f, 0.09f),
                new Vector3(0.27f, 0.15f, 0.4f), DefaultFace, false, 0.24f);
            Mark(foot, _skin);
            for (int i = -1; i <= 1; i++)
            {
                GameObject toe = ShapeKit.Sphere(foot.transform, "Toe" + side + "_" + i,
                    new Vector3(i * 0.07f, 0.02f, 0.16f),
                    new Vector3(0.07f, 0.08f, 0.12f), DefaultFace, false, 0.24f);
                Mark(toe, _skin);
            }

            return hip;
        }

        private void BuildTail()
        {
            Tail = new GameObject("Tail").transform;
            Tail.SetParent(Body, false);
            Tail.localPosition = new Vector3(0f, -0.02f, -0.3f);

            Transform current = Tail;
            float length = 0.17f;
            for (int i = 0; i < 5; i++)
            {
                Transform joint = new GameObject("TailJoint" + i).transform;
                joint.SetParent(current, false);
                joint.localPosition = i == 0 ? Vector3.zero : new Vector3(0f, length, 0f);
                joint.localRotation = Quaternion.Euler(i == 0 ? -58f : 26f, 0f, 0f);
                _tailJoints.Add(joint);
                _tailRest.Add(joint.localRotation);

                float baseRadius = 0.11f - i * 0.016f;
                GameObject segment = ShapeKit.Limb(joint, "TailSegment" + i, Vector3.zero,
                    length, baseRadius, Mathf.Max(0.03f, baseRadius - 0.018f), DefaultFur, 8);
                segment.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);
                Mark(segment, _fur);
                current = joint;
            }

            ShapeKit.Sphere(current, "TailTip", new Vector3(0f, length, 0f), Vector3.one * 0.07f,
                DefaultFur * 0.9f, false, 0.2f);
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
                    new Vector3(-0.16f + i * 0.16f, 0.49f + Mathf.Sin(i) * 0.04f, 0f),
                    new Vector3(0.16f, 0.32f, 0.14f), new Color(1f, 0.85f, 0.14f), false, 0.36f);
                part.transform.localRotation = Quaternion.Euler(0f, 0f, 18f - i * 18f);
            }

            return root;
        }

        private GameObject BuildNinjaBand()
        {
            GameObject root = Accessory("Ninja");
            ShapeKit.RoundedBox(root.transform, "AccessoryBand", new Vector3(0f, 0.29f, 0f),
                new Vector3(0.68f, 0.12f, 0.62f), new Color(0.12f, 0.12f, 0.14f), 0.03f, false, 0.2f);
            ShapeKit.RoundedBox(root.transform, "AccessoryKnot", new Vector3(0f, 0.27f, -0.36f),
                new Vector3(0.13f, 0.13f, 0.28f), new Color(0.8f, 0.12f, 0.12f), 0.02f, false, 0.2f);
            ShapeKit.Blob(root.transform, "AccessoryTailA", new Vector3(0.1f, 0.2f, -0.48f),
                new Vector3(0.1f, 0.26f, 0.08f), new Color(0.75f, 0.1f, 0.1f), 1, false, 0.16f);
            return root;
        }

        private GameObject BuildCrown()
        {
            GameObject root = Accessory("Royal");
            ShapeKit.Lathe(root.transform, "AccessoryCrownBase", new Vector3(0f, 0.42f, 0f),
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
                    new Vector3(offset.x, 0.52f, offset.z), 0.07f, 0.18f,
                    new Color(1f, 0.82f, 0.16f), 8, false, 0.5f);
            }

            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 45f;
                Vector3 offset = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, 0.22f);
                ShapeKit.Sphere(root.transform, "AccessoryJewel" + i,
                    new Vector3(offset.x, 0.46f, offset.z), Vector3.one * 0.06f,
                    new Color(0.85f, 0.2f, 0.3f), false, 0.55f);
            }

            return root;
        }

        private GameObject BuildAntenna()
        {
            GameObject root = Accessory("Robot");
            ShapeKit.Lathe(root.transform, "AccessoryAntenna", new Vector3(0f, 0.44f, 0f),
                Color.gray, new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(0.03f, 0f),
                    new Vector2(0.025f, 0.28f),
                    new Vector2(0f, 0.28f)
                }, 8, false, 0.5f, 0.5f);
            ShapeKit.Sphere(root.transform, "AccessoryAntennaTip", new Vector3(0f, 0.76f, 0f),
                Vector3.one * 0.11f, new Color(1f, 0.2f, 0.2f), false, 0.4f)
                .GetComponent<Renderer>().sharedMaterial =
                MaterialLibrary.Instance.GetEmissive(new Color(1f, 0.2f, 0.2f), 0.8f);
            return root;
        }

        private GameObject BuildPartyHat()
        {
            GameObject root = Accessory("Party");
            GameObject hat = ShapeKit.Cone(root.transform, "AccessoryPartyHat", new Vector3(0f, 0.42f, 0f),
                0.22f, 0.42f, new Color(0.95f, 0.3f, 0.55f), 12, false, 0.32f);
            hat.transform.localRotation = Quaternion.Euler(0f, 0f, 7f);
            ShapeKit.Sphere(root.transform, "AccessoryPartyPom", new Vector3(0.02f, 0.86f, 0f),
                Vector3.one * 0.11f, new Color(1f, 0.9f, 0.2f), false, 0.34f);
            return root;
        }

        /// <summary>Applies a shop skin to the fur, face and accessory set.</summary>
        public void ApplySkin(string skin)
        {
            _skinName = string.IsNullOrWhiteSpace(skin) ? "Classic" : skin;

            Color fur = DefaultFur;
            Color face = DefaultFace;
            float smoothness = 0.24f;
            switch (_skinName)
            {
                case "Banana":
                    fur = new Color(0.95f, 0.78f, 0.2f);
                    face = new Color(1f, 0.93f, 0.68f);
                    break;
                case "Ninja":
                    fur = new Color(0.15f, 0.16f, 0.2f);
                    face = new Color(0.72f, 0.6f, 0.45f);
                    break;
                case "Royal":
                    fur = new Color(0.48f, 0.2f, 0.62f);
                    face = new Color(0.96f, 0.82f, 0.62f);
                    break;
                case "Robot":
                    fur = new Color(0.55f, 0.6f, 0.66f);
                    face = new Color(0.72f, 0.8f, 0.86f);
                    smoothness = 0.62f;
                    break;
                case "Party":
                    fur = new Color(0.9f, 0.35f, 0.55f);
                    face = new Color(1f, 0.85f, 0.72f);
                    break;
            }

            ApplyMaterial(_fur, fur, smoothness, _skinName == "Robot" ? 0.55f : 0f);
            ApplyMaterial(_skin, face, 0.22f, 0f);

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

        /// <summary>Per-frame procedural locomotion, idle breathing, blinking and tail sway.</summary>
        public void Animate(float speed, bool grounded, bool crouching, bool climbing, bool swinging,
            float prankTimer, bool hidden, bool stunned)
        {
            if (!_built)
            {
                return;
            }

            float t = Time.time;
            float gait = Mathf.Clamp01(speed / 6f);
            float step = Mathf.Sin(t * (7f + gait * 6f));
            float swing = step * (8f + 32f * gait);
            float breathe = Mathf.Sin(t * 2.4f);

            transform.localScale = hidden ? Vector3.one * 0.55f : Vector3.one;
            Body.localPosition = _bodyBase + Vector3.up *
                (crouching ? -0.2f : Mathf.Abs(step) * 0.04f * gait + breathe * 0.006f);
            Body.localRotation = Quaternion.Euler(
                crouching ? 14f : gait * 7f + (swinging ? 20f : 0f), 0f, 0f);
            Body.localScale = new Vector3(1f + breathe * 0.008f, 1f - breathe * 0.006f, 1f + breathe * 0.008f);

            Head.localPosition = _headBase + Vector3.up *
                (crouching ? -0.03f : Mathf.Sin(t * 2.1f) * 0.008f);
            Head.localRotation = Quaternion.Euler(
                Mathf.Sin(t * 1.7f) * 2f - (crouching ? 8f : 0f),
                Mathf.Sin(t * 0.8f) * 5f,
                0f);

            SetArm(ArmLeft, _elbowLeft, swing, 12f, -14f - gait * 10f);
            SetArm(ArmRight, _elbowRight, -swing, -12f, -14f - gait * 10f);
            SetLeg(LegLeft, _kneeLeft, -swing * 0.9f, 9f + Mathf.Max(0f, step) * 16f * gait);
            SetLeg(LegRight, _kneeRight, swing * 0.9f, 9f + Mathf.Max(0f, -step) * 16f * gait);

            if (!grounded && !climbing && !swinging)
            {
                SetArm(ArmLeft, _elbowLeft, -45f, 28f, -55f);
                SetArm(ArmRight, _elbowRight, -45f, -28f, -55f);
                SetLeg(LegLeft, _kneeLeft, 30f, 48f);
                SetLeg(LegRight, _kneeRight, 22f, 38f);
            }

            if (crouching)
            {
                SetArm(ArmLeft, _elbowLeft, 18f, 18f, -38f);
                SetArm(ArmRight, _elbowRight, 18f, -18f, -38f);
                SetLeg(LegLeft, _kneeLeft, 42f, 62f);
                SetLeg(LegRight, _kneeRight, 42f, 62f);
            }

            if (climbing)
            {
                SetArm(ArmLeft, _elbowLeft, -152f, 22f, -28f);
                SetArm(ArmRight, _elbowRight, -152f, -22f, -28f);
                SetLeg(LegLeft, _kneeLeft, 36f, 52f);
                SetLeg(LegRight, _kneeRight, 28f, 44f);
                Body.localPosition = _bodyBase + Vector3.up * 0.06f;
                Head.localRotation = Quaternion.Euler(-12f, 0f, 0f);
            }

            if (swinging)
            {
                SetArm(ArmLeft, _elbowLeft, -174f, 9f, -14f);
                SetArm(ArmRight, _elbowRight, -174f, -9f, -14f);
                SetLeg(LegLeft, _kneeLeft, 48f, 34f);
                SetLeg(LegRight, _kneeRight, 40f, 28f);
            }

            if (prankTimer > 0f)
            {
                float punch = Mathf.Sin(prankTimer * 22f) * 45f;
                SetArm(ArmLeft, _elbowLeft, -60f, 18f, -35f);
                SetArm(ArmRight, _elbowRight, -92f + punch, -16f, -18f);
                Body.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(prankTimer * 22f) * 7f);
            }

            if (stunned)
            {
                Body.localRotation = Quaternion.Euler(0f, 0f, 78f);
                Head.localRotation = Quaternion.Euler(0f, 0f, 30f);
                SetArm(ArmLeft, _elbowLeft, 8f, 42f, -22f);
                SetArm(ArmRight, _elbowRight, 8f, -42f, -22f);
                SetLeg(LegLeft, _kneeLeft, 18f, 22f);
                SetLeg(LegRight, _kneeRight, 12f, 18f);
            }

            AnimateFace(t, breathe);
            AnimateTail(t, gait);
        }

        private void AnimateFace(float t, float breathe)
        {
            // A short deterministic blink every few seconds sells the character
            // without allocating timers or coroutines.
            float cycle = Mathf.Repeat(t + 1.3f, 4.6f);
            float blink = cycle < 0.14f ? Mathf.Sin(cycle / 0.14f * Mathf.PI) : 0f;
            SetEyelid(_eyelidLeft, blink);
            SetEyelid(_eyelidRight, blink);

            if (_earLeft != null && _earRight != null)
            {
                float twitch = Mathf.Sin(t * 1.1f) * 3f + blink * 7f;
                _earLeft.localRotation = _earLeftRest * Quaternion.Euler(0f, 0f, twitch);
                _earRight.localRotation = _earRightRest * Quaternion.Euler(0f, 0f, -twitch);
            }

            Head.localScale = new Vector3(
                1f + breathe * 0.004f,
                1f + breathe * 0.006f,
                1f + breathe * 0.004f);
        }

        private static void SetEyelid(Transform lid, float blink)
        {
            if (lid == null)
            {
                return;
            }

            lid.localScale = new Vector3(0.17f, Mathf.Lerp(0.02f, 0.17f, blink), 0.11f);
            Vector3 position = lid.localPosition;
            position.y = Mathf.Lerp(0.245f, 0.17f, blink);
            lid.localPosition = position;
        }

        private void AnimateTail(float t, float gait)
        {
            if (Tail == null)
            {
                return;
            }

            Tail.localRotation = Quaternion.Euler(
                -4f + Mathf.Sin(t * 1.6f) * 4f,
                Mathf.Sin(t * 1.1f) * 12f,
                Mathf.Sin(t * 1.4f) * 10f);

            for (int i = 0; i < _tailJoints.Count; i++)
            {
                float wave = Mathf.Sin(t * (2.2f + gait * 2f) - i * 0.45f) * (5f + i * 1.6f);
                _tailJoints[i].localRotation = _tailRest[i] *
                    Quaternion.Euler(wave * 0.6f, 0f, wave);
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
            _tailJoints.Clear();
            _tailRest.Clear();
            _accessories.Clear();
            _built = false;
        }
    }
}

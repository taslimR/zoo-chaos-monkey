using System.Collections.Generic;
using UnityEngine;
using ZooChaos.Levels;

namespace ZooChaos.Player
{
    /// <summary>
    /// Procedural placeholder monkey assembled from primitives. Limbs are driven
    /// by code so the controller is testable before final rigged models exist;
    /// an Animator is still attached to the prefab for that hand-off.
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
        private readonly List<Renderer> _face = new List<Renderer>();
        private readonly Dictionary<string, GameObject> _accessories = new Dictionary<string, GameObject>();

        private Vector3 _bodyBase;
        private Vector3 _headBase;
        private bool _built;
        private string _skin = "Classic";

        private static readonly Color DefaultFur = new Color(0.45f, 0.28f, 0.16f);
        private static readonly Color DefaultFace = new Color(0.93f, 0.78f, 0.58f);

        private void Awake()
        {
            BuildIfNeeded();
        }

        public void BuildIfNeeded()
        {
            if (_built)
            {
                return;
            }

            BuildDefault();
            ApplySkin(_skin);
        }

        public void BuildDefault()
        {
            Clear();
            _built = true;

            Body = PropFactory.Capsule(transform, "Body", new Vector3(0f, 0.98f, 0f),
                new Vector3(0.78f, 0.62f, 0.68f), DefaultFur, false).transform;
            Head = PropFactory.Sphere(transform, "Head", new Vector3(0f, 1.62f, 0f),
                Vector3.one * 0.72f, DefaultFur, false).transform;
            PropFactory.Sphere(transform, "Muzzle", new Vector3(0f, 1.55f, 0.32f),
                new Vector3(0.46f, 0.34f, 0.34f), DefaultFace, false);

            Transform earLeft = PropFactory.Sphere(transform, "EarL", new Vector3(-0.36f, 1.72f, 0f),
                new Vector3(0.24f, 0.3f, 0.12f), DefaultFur, false).transform;
            Transform earRight = PropFactory.Sphere(transform, "EarR", new Vector3(0.36f, 1.72f, 0f),
                new Vector3(0.24f, 0.3f, 0.12f), DefaultFur, false).transform;
            PropFactory.Sphere(earLeft, "Inner", Vector3.zero, new Vector3(0.55f, 0.55f, 0.4f), DefaultFace, false);
            PropFactory.Sphere(earRight, "Inner", Vector3.zero, new Vector3(0.55f, 0.55f, 0.4f), DefaultFace, false);

            PropFactory.Sphere(transform, "EyeL", new Vector3(-0.15f, 1.7f, 0.3f), Vector3.one * 0.16f, Color.white, false);
            PropFactory.Sphere(transform, "EyeR", new Vector3(0.15f, 1.7f, 0.3f), Vector3.one * 0.16f, Color.white, false);
            PropFactory.Sphere(transform, "PupilL", new Vector3(-0.15f, 1.7f, 0.38f), Vector3.one * 0.07f, Color.black, false);
            PropFactory.Sphere(transform, "PupilR", new Vector3(0.15f, 1.7f, 0.38f), Vector3.one * 0.07f, Color.black, false);
            PropFactory.Sphere(transform, "Nose", new Vector3(0f, 1.55f, 0.5f), new Vector3(0.12f, 0.08f, 0.08f), Color.black, false);

            ArmLeft = BuildLimb("ArmL", new Vector3(-0.46f, 1.22f, 0f), 0.76f, 0.2f, 18f, DefaultFur);
            ArmRight = BuildLimb("ArmR", new Vector3(0.46f, 1.22f, 0f), 0.76f, 0.2f, -18f, DefaultFur);
            LegLeft = BuildLimb("LegL", new Vector3(-0.23f, 0.5f, 0f), 0.7f, 0.22f, 0f, DefaultFur);
            LegRight = BuildLimb("LegR", new Vector3(0.23f, 0.5f, 0f), 0.7f, 0.22f, 0f, DefaultFur);

            PropFactory.Sphere(ArmLeft, "Hand", new Vector3(0f, -0.5f, 0f), new Vector3(0.32f, 0.28f, 0.32f), DefaultFace, false);
            PropFactory.Sphere(ArmRight, "Hand", new Vector3(0f, -0.5f, 0f), new Vector3(0.32f, 0.28f, 0.32f), DefaultFace, false);
            PropFactory.Sphere(LegLeft, "Foot", new Vector3(0f, -0.5f, 0.08f), new Vector3(0.36f, 0.24f, 0.42f), DefaultFace, false);
            PropFactory.Sphere(LegRight, "Foot", new Vector3(0f, -0.5f, 0.08f), new Vector3(0.36f, 0.24f, 0.42f), DefaultFace, false);

            Tail = new GameObject("Tail").transform;
            Tail.SetParent(transform, false);
            Tail.localPosition = new Vector3(0f, 0.9f, -0.45f);
            for (int i = 0; i < 3; i++)
            {
                PropFactory.Sphere(Tail, "Tail" + i, new Vector3(0f, i * 0.22f, -i * 0.22f),
                    new Vector3(0.2f - i * 0.03f, 0.24f, 0.2f - i * 0.03f), DefaultFur, false);
            }

            CacheRenderers();
            BuildAccessories();
            _bodyBase = Body.localPosition;
            _headBase = Head.localPosition;
        }

        private Transform BuildLimb(string name, Vector3 position, float length, float thickness, float zRotation, Color color)
        {
            GameObject limb = PropFactory.Capsule(transform, name, position,
                new Vector3(thickness, length * 0.5f, thickness), color, false);
            limb.transform.localRotation = Quaternion.Euler(0f, 0f, zRotation);
            return limb.transform;
        }

        private void CacheRenderers()
        {
            _fur.Clear();
            _face.Clear();
            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                string name = renderer.gameObject.name;
                if (name.Contains("Muzzle") || name.Contains("Inner") || name.Contains("Hand") ||
                    name.Contains("Foot") || name.Contains("Eye") || name.Contains("Pupil") ||
                    name.Contains("Nose"))
                {
                    if (name.Contains("Eye") || name.Contains("Pupil") || name.Contains("Nose"))
                    {
                        continue;
                    }

                    _face.Add(renderer);
                }
                else if (!name.Contains("Accessory"))
                {
                    _fur.Add(renderer);
                }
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
            root.transform.SetParent(transform, false);
            root.SetActive(false);
            return root;
        }

        private GameObject BuildBananaHat()
        {
            GameObject root = Accessory("Banana");
            for (int i = 0; i < 3; i++)
            {
                GameObject part = PropFactory.Sphere(root.transform, "AccessoryBanana" + i,
                    new Vector3(-0.18f + i * 0.18f, 1.98f + Mathf.Sin(i) * 0.06f, 0f),
                    new Vector3(0.18f, 0.3f, 0.16f), new Color(1f, 0.86f, 0.16f), false);
                part.transform.localRotation = Quaternion.Euler(0f, 0f, 18f - i * 18f);
            }

            return root;
        }

        private GameObject BuildNinjaBand()
        {
            GameObject root = Accessory("Ninja");
            PropFactory.Box(root.transform, "AccessoryBand", new Vector3(0f, 1.78f, 0f),
                new Vector3(0.78f, 0.12f, 0.74f), new Color(0.12f, 0.12f, 0.14f), false);
            PropFactory.Box(root.transform, "AccessoryKnot", new Vector3(0f, 1.78f, -0.42f),
                new Vector3(0.16f, 0.16f, 0.3f), new Color(0.8f, 0.12f, 0.12f), false);
            return root;
        }

        private GameObject BuildCrown()
        {
            GameObject root = Accessory("Royal");
            PropFactory.Cylinder(root.transform, "AccessoryCrownBase", new Vector3(0f, 1.95f, 0f),
                new Vector3(0.5f, 0.1f, 0.5f), new Color(1f, 0.82f, 0.16f), false);
            for (int i = 0; i < 3; i++)
            {
                float angle = i * 120f;
                Vector3 offset = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, 0.28f);
                PropFactory.Cylinder(root.transform, "AccessoryCrownSpike" + i,
                    new Vector3(offset.x, 2.12f, offset.z), new Vector3(0.1f, 0.16f, 0.1f),
                    new Color(1f, 0.82f, 0.16f), false);
            }

            return root;
        }

        private GameObject BuildAntenna()
        {
            GameObject root = Accessory("Robot");
            PropFactory.Cylinder(root.transform, "AccessoryAntenna", new Vector3(0f, 2.05f, 0f),
                new Vector3(0.04f, 0.2f, 0.04f), Color.gray, false);
            PropFactory.Sphere(root.transform, "AccessoryAntennaTip", new Vector3(0f, 2.28f, 0f),
                Vector3.one * 0.12f, new Color(1f, 0.2f, 0.2f), false);
            return root;
        }

        private GameObject BuildPartyHat()
        {
            GameObject root = Accessory("Party");
            GameObject hat = PropFactory.Cylinder(root.transform, "AccessoryPartyHat", new Vector3(0f, 2.1f, 0f),
                new Vector3(0.3f, 0.24f, 0.3f), new Color(0.95f, 0.3f, 0.55f), false);
            hat.transform.localScale = new Vector3(0.3f, 0.24f, 0.3f);
            PropFactory.Sphere(root.transform, "AccessoryPartyPom", new Vector3(0f, 2.4f, 0f),
                Vector3.one * 0.12f, new Color(1f, 0.9f, 0.2f), false);
            return root;
        }

        public void ApplySkin(string skin)
        {
            _skin = string.IsNullOrWhiteSpace(skin) ? "Classic" : skin;

            Color fur = DefaultFur;
            Color face = DefaultFace;
            switch (_skin)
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
                    break;
                case "Party":
                    fur = new Color(0.9f, 0.35f, 0.55f);
                    face = new Color(1f, 0.85f, 0.72f);
                    break;
            }

            for (int i = 0; i < _fur.Count; i++)
            {
                if (_fur[i] != null)
                {
                    _fur[i].sharedMaterial = MaterialLibrary.Instance.Get(fur, 0.25f, _skin == "Robot" ? 0.6f : 0f);
                }
            }

            for (int i = 0; i < _face.Count; i++)
            {
                if (_face[i] != null)
                {
                    _face[i].sharedMaterial = MaterialLibrary.Instance.Get(face, 0.2f);
                }
            }

            foreach (KeyValuePair<string, GameObject> pair in _accessories)
            {
                if (pair.Value != null)
                {
                    pair.Value.SetActive(pair.Key == _skin);
                }
            }
        }

        public void Animate(float speed, bool grounded, bool crouching, bool climbing, bool swinging,
            float prankTimer, bool hidden, bool stunned)
        {
            if (!_built)
            {
                return;
            }

            float t = Time.time;
            float gait = Mathf.Clamp01(speed / 6f);
            float swing = Mathf.Sin(t * (7f + gait * 6f)) * (8f + 32f * gait);

            transform.localScale = hidden ? Vector3.one * 0.55f : Vector3.one;
            Body.localPosition = _bodyBase + Vector3.up * (crouching ? -0.22f : Mathf.Abs(Mathf.Sin(t * 7f)) * 0.045f * gait);
            Body.localRotation = Quaternion.Euler(swinging ? 20f : 0f, 0f, 0f);
            Head.localPosition = _headBase + Vector3.up * (crouching ? -0.18f : 0f);
            Head.localRotation = Quaternion.Euler(Mathf.Sin(t * 2.2f) * 3f, 0f, 0f);

            SetLimb(ArmLeft, swing, 0f, 12f);
            SetLimb(ArmRight, -swing, 0f, -12f);
            SetLimb(LegLeft, -swing * 0.85f, 0f, 0f);
            SetLimb(LegRight, swing * 0.85f, 0f, 0f);

            if (!grounded && !climbing && !swinging)
            {
                SetLimb(ArmLeft, -40f, 0f, 22f);
                SetLimb(ArmRight, -40f, 0f, -22f);
                SetLimb(LegLeft, 28f, 0f, 0f);
                SetLimb(LegRight, 18f, 0f, 0f);
            }

            if (crouching)
            {
                SetLimb(LegLeft, 55f, 0f, 0f);
                SetLimb(LegRight, 55f, 0f, 0f);
            }

            if (climbing)
            {
                SetLimb(ArmLeft, -155f, 0f, 18f);
                SetLimb(ArmRight, -155f, 0f, -18f);
                SetLimb(LegLeft, 35f, 0f, 10f);
                SetLimb(LegRight, 35f, 0f, -10f);
                Body.localPosition = _bodyBase + Vector3.up * 0.08f;
            }

            if (swinging)
            {
                SetLimb(ArmLeft, -175f, 0f, 8f);
                SetLimb(ArmRight, -175f, 0f, -8f);
                SetLimb(LegLeft, 55f, 0f, 0f);
                SetLimb(LegRight, 45f, 0f, 0f);
            }

            if (prankTimer > 0f)
            {
                float punch = Mathf.Sin(prankTimer * 22f) * 55f;
                SetLimb(ArmRight, -95f - punch, 0f, -12f);
                Body.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(prankTimer * 22f) * 8f);
            }

            if (stunned)
            {
                Body.localRotation = Quaternion.Euler(0f, 0f, 78f);
                Head.localRotation = Quaternion.Euler(0f, 0f, 30f);
                SetLimb(ArmLeft, 10f, 0f, 40f);
                SetLimb(ArmRight, 10f, 0f, -40f);
            }

            Tail.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 3f) * 20f, Mathf.Sin(t * 2f) * 14f);
        }

        private static void SetLimb(Transform limb, float x, float y, float z)
        {
            if (limb != null)
            {
                limb.localRotation = Quaternion.Euler(x, y, z);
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

            _accessories.Clear();
        }
    }
}

using System.Collections;
using TMPro;
using UnityEngine;
using ZooChaos.Levels;
using ZooChaos.Pranks;
using ZooChaos.Utils;

namespace ZooChaos.AI
{
    /// <summary>
    /// Procedural zookeeper and visitor bodies with readable uniforms, faces,
    /// headwear and comedic reactions. Every shape comes from the shared mesh kit
    /// so the models can later be replaced by rigged characters without touching
    /// AI code.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class NpcVisual : MonoBehaviour
    {
        private Transform _torso;
        private Transform _head;
        private Transform _armLeft;
        private Transform _armRight;
        private Transform _elbowLeft;
        private Transform _elbowRight;
        private Transform _legLeft;
        private Transform _legRight;
        private Transform _kneeLeft;
        private Transform _kneeRight;
        private Transform _visual;
        private TextMeshPro _alert;
        private float _phase;
        private bool _reacting;
        private Vector3 _torsoBase;

        private static readonly Color Khaki = new Color(0.72f, 0.66f, 0.42f);
        private static readonly Color KhakiDark = new Color(0.48f, 0.43f, 0.26f);
        private static readonly Color Belt = new Color(0.27f, 0.2f, 0.14f);
        private static readonly Color EliteRed = new Color(0.78f, 0.16f, 0.14f);
        private static readonly Color Denim = new Color(0.22f, 0.3f, 0.46f);
        private static readonly Color Shoe = new Color(0.22f, 0.2f, 0.18f);
        private static readonly Color White = new Color(0.96f, 0.95f, 0.91f);

        /// <summary>Builds the body. Called once by the NPC factory.</summary>
        public void Build(NpcRole role, Color shirt, Color hair)
        {
            _phase = Random.Range(0f, 6f);
            if (_visual != null)
            {
                Destroy(_visual.gameObject);
            }

            GameObject root = PropFactory.Root(transform, "Visual");
            _visual = root.transform;
            bool elite = role == NpcRole.HeadKeeper;
            bool keeper = role == NpcRole.Keeper || elite;
            Color top = keeper ? Khaki : shirt;
            Color bottom = keeper ? KhakiDark : Color.Lerp(Denim, shirt, 0.16f);
            Color skin = SkinTone(hair);
            Color accent = Color.Lerp(top, Color.white, keeper ? 0.12f : 0.42f);

            BuildTorso(root.transform, top, bottom, accent, keeper, elite);
            BuildHead(root.transform, hair, skin, top, accent, keeper, shirt, elite);
            BuildArms(root.transform, top, skin, keeper);
            BuildLegs(root.transform, bottom, keeper);
            _torsoBase = _torso.localPosition;
            BuildAlert();
        }

        private void BuildTorso(Transform parent, Color top, Color bottom, Color accent, bool keeper, bool elite)
        {
            _torso = new GameObject("Torso").transform;
            _torso.SetParent(parent, false);
            _torso.localPosition = new Vector3(0f, 0.8f, 0f);

            Vector2[] profile =
            {
                new Vector2(0f, 0f),
                new Vector2(0.22f, 0f),
                new Vector2(0.23f, 0.12f),
                new Vector2(0.29f, 0.36f),
                new Vector2(0.3f, 0.5f),
                new Vector2(0.22f, 0.62f),
                new Vector2(0f, 0.64f)
            };
            ShapeKit.Lathe(_torso, "Shirt", Vector3.zero, top, profile, 14, false, 0.24f);

            ShapeKit.Lathe(_torso, "Hem", new Vector3(0f, -0.01f, 0f), top * 0.9f,
                new[]
                {
                    new Vector2(0.225f, 0f),
                    new Vector2(0.235f, 0.09f),
                    new Vector2(0.22f, 0.09f)
                }, 14, false, 0.24f);
            ShapeKit.RoundedBox(_torso, "Belt", new Vector3(0f, 0.05f, 0f),
                new Vector3(0.5f, 0.1f, 0.44f), Belt, 0.03f, false, 0.28f);
            ShapeKit.RoundedBox(_torso, "Buckle", new Vector3(0f, 0.05f, 0.215f),
                new Vector3(0.1f, 0.09f, 0.04f), new Color(0.85f, 0.72f, 0.3f), 0.015f, false, 0.5f, 0.45f);

            ShapeKit.RoundedBox(_torso, "ButtonStrip", new Vector3(0f, 0.34f, 0.185f),
                new Vector3(0.035f, 0.42f, 0.04f), top * 0.75f, 0.01f, false, 0.26f);
            ShapeKit.RoundedBox(_torso, "Collar", new Vector3(0f, 0.6f, 0.05f),
                new Vector3(0.3f, 0.07f, 0.28f), accent, 0.02f, false, 0.28f);

            if (keeper)
            {
                if (elite)
                {
                    // Larger red shield badge with a gold pin so the Head Keeper
                    // reads before the cap detail is visible at distance.
                    ShapeKit.RoundedBox(_torso, "EliteBadge", new Vector3(-0.16f, 0.39f, 0.19f),
                        new Vector3(0.17f, 0.18f, 0.04f), EliteRed, 0.025f, false, 0.45f, 0.35f);
                    ShapeKit.RoundedBox(_torso, "EliteBadgePin", new Vector3(-0.16f, 0.39f, 0.214f),
                        new Vector3(0.07f, 0.08f, 0.025f), new Color(1f, 0.82f, 0.2f), 0.018f, false, 0.5f, 0.4f);
                }
                else
                {
                    ShapeKit.RoundedBox(_torso, "Badge", new Vector3(-0.16f, 0.4f, 0.19f),
                        new Vector3(0.12f, 0.13f, 0.035f), new Color(1f, 0.82f, 0.2f), 0.02f, false, 0.5f, 0.35f);
                }

                ShapeKit.RoundedBox(_torso, "Radio", new Vector3(0.16f, 0.3f, 0.2f),
                    new Vector3(0.11f, 0.2f, 0.06f), new Color(0.16f, 0.17f, 0.19f), 0.02f, false, 0.35f);
            }

            int variant = Variant(top, 5);
            if (!keeper && (variant == 1 || variant == 4))
            {
                ShapeKit.RoundedBox(_torso, "Backpack", new Vector3(0f, 0.34f, -0.24f),
                    new Vector3(0.42f, 0.48f, 0.2f), accent * 0.9f, 0.06f, false, 0.24f);
                for (int side = -1; side <= 1; side += 2)
                {
                    ShapeKit.RoundedBox(_torso, "Strap" + side, new Vector3(side * 0.16f, 0.42f, 0.15f),
                        new Vector3(0.05f, 0.4f, 0.04f), Belt, 0.015f, false, 0.24f);
                }
            }
        }

        private void BuildHead(Transform parent, Color hair, Color skin, Color top, Color accent, bool keeper, Color shirt, bool elite)
        {
            ShapeKit.Lathe(_torso, "Neck", new Vector3(0f, 0.6f, 0f), skin,
                new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(0.105f, 0f),
                    new Vector2(0.1f, 0.17f),
                    new Vector2(0f, 0.17f)
                }, 9, false, 0.24f);

            _head = new GameObject("Head").transform;
            _head.SetParent(_torso, false);
            _head.localPosition = new Vector3(0f, 0.94f, 0f);

            ShapeKit.Sphere(_head, "Skull", Vector3.zero, new Vector3(0.46f, 0.46f, 0.44f), skin, false, 0.24f);
            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.Sphere(_head, "Ear" + side, new Vector3(side * 0.23f, 0f, 0f),
                    new Vector3(0.1f, 0.15f, 0.09f), skin * 0.97f, false, 0.24f);
                ShapeKit.Sphere(_head, "Eye" + side, new Vector3(side * 0.1f, 0.05f, 0.2f),
                    new Vector3(0.11f, 0.12f, 0.08f), White, false, 0.45f);
                ShapeKit.Sphere(_head, "Pupil" + side, new Vector3(side * 0.1f, 0.05f, 0.245f),
                    new Vector3(0.055f, 0.065f, 0.04f), new Color(0.12f, 0.1f, 0.09f), false, 0.5f);
                ShapeKit.Sphere(_head, "Glint" + side, new Vector3(side * 0.085f, 0.075f, 0.265f),
                    Vector3.one * 0.018f, Color.white, false, 0.5f);

                ShapeKit.RoundedBox(_head, "Brow" + side, new Vector3(side * 0.1f, 0.155f, 0.21f),
                    new Vector3(0.12f, 0.035f, 0.06f), hair * 0.9f, 0.01f, false, 0.22f);
            }

            ShapeKit.Blob(_head, "Nose", new Vector3(0f, -0.02f, 0.23f),
                new Vector3(0.1f, 0.09f, 0.1f), skin * 0.96f, 1, false, 0.22f);
            ShapeKit.RoundedBox(_head, "Mouth", new Vector3(0f, -0.12f, 0.225f),
                new Vector3(0.1f, 0.022f, 0.03f), new Color(0.35f, 0.18f, 0.16f), 0.008f, false, 0.2f);

            ShapeKit.Blob(_head, "Hair", new Vector3(0f, 0.18f, -0.03f),
                new Vector3(0.49f, 0.33f, 0.47f), hair, Variant(hair, 5), false, 0.16f);
            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.RoundedBox(_head, "Sideburn" + side, new Vector3(side * 0.2f, -0.02f, 0.06f),
                    new Vector3(0.055f, 0.18f, 0.16f), hair, 0.02f, false, 0.18f);
            }

            if (keeper)
            {
                BuildKeeperCap(_head, elite);
            }
            else
            {
                BuildVisitorHeadwear(_head, top, accent, shirt);
            }
        }

        private void BuildKeeperCap(Transform head, bool elite)
        {
            Color cap = elite ? EliteRed : KhakiDark;
            ShapeKit.Sphere(head, "Cap", new Vector3(0f, 0.24f, 0f),
                new Vector3(0.48f, 0.2f, 0.46f), cap, false, 0.28f);
            ShapeKit.RoundedBox(head, "CapBrim", new Vector3(0f, 0.18f, 0.25f),
                new Vector3(0.44f, 0.045f, 0.26f), cap * 0.9f, 0.03f, false, 0.3f);
            ShapeKit.Sphere(head, "CapBadge", new Vector3(0f, 0.22f, 0.215f),
                Vector3.one * (elite ? 0.11f : 0.09f), new Color(1f, 0.82f, 0.2f), false, 0.4f);
        }

        private void BuildVisitorHeadwear(Transform head, Color top, Color accent, Color shirt)
        {
            switch (Variant(shirt, 5))
            {
                case 1:
                    ShapeKit.Sphere(head, "Cap", new Vector3(0f, 0.23f, 0f),
                        new Vector3(0.48f, 0.19f, 0.46f), accent, false, 0.28f);
                    ShapeKit.RoundedBox(head, "CapBrim", new Vector3(0f, 0.17f, 0.25f),
                        new Vector3(0.44f, 0.045f, 0.26f), accent * 0.88f, 0.03f, false, 0.3f);
                    ShapeKit.Sphere(head, "CapButton", new Vector3(0f, 0.33f, 0f),
                        Vector3.one * 0.05f, accent * 0.8f, false, 0.3f);
                    break;
                case 2:
                    ShapeKit.Blob(head, "Beanie", new Vector3(0f, 0.22f, 0f),
                        new Vector3(0.52f, 0.36f, 0.5f), accent, 2, false, 0.18f);
                    ShapeKit.Lathe(head, "BeanieRim", new Vector3(0f, 0.08f, 0f), accent * 0.9f,
                        ShapeRing(0.25f, 0.09f), 12, false, 0.22f);
                    break;
                case 3:
                    for (int side = -1; side <= 1; side += 2)
                    {
                        ShapeKit.RoundedBox(head, "Sunglasses" + side, new Vector3(side * 0.1f, 0.05f, 0.255f),
                            new Vector3(0.17f, 0.12f, 0.03f), new Color(0.1f, 0.13f, 0.16f), 0.02f, false, 0.55f);
                    }

                    ShapeKit.RoundedBox(head, "SunglassesBridge", new Vector3(0f, 0.05f, 0.26f),
                        new Vector3(0.06f, 0.03f, 0.03f), new Color(0.1f, 0.13f, 0.16f), 0.01f, false, 0.55f);
                    break;
                case 4:
                    ShapeKit.Disc(head, "SunHatBrim", new Vector3(0f, 0.19f, 0f), 0.42f, 0.04f,
                        accent, 16, false, 0.24f);
                    ShapeKit.Lathe(head, "SunHatCrown", new Vector3(0f, 0.2f, 0f), top * 1.04f,
                        new[]
                        {
                            new Vector2(0f, 0f),
                            new Vector2(0.24f, 0f),
                            new Vector2(0.22f, 0.2f),
                            new Vector2(0f, 0.2f)
                        }, 12, false, 0.24f);
                    ShapeKit.Lathe(head, "SunHatBand", new Vector3(0f, 0.22f, 0f), accent * 0.85f,
                        ShapeRing(0.235f, 0.06f), 12, false, 0.26f);
                    break;
            }
        }

        private void BuildArms(Transform parent, Color top, Color skin, bool keeper)
        {
            _armLeft = BuildArm("ArmL", -1f, top, skin, keeper);
            _armRight = BuildArm("ArmR", 1f, top, skin, keeper);
        }

        private Transform BuildArm(string name, float side, Color top, Color skin, bool keeper)
        {
            Transform shoulder = new GameObject(name).transform;
            shoulder.SetParent(_torso, false);
            shoulder.localPosition = new Vector3(side * 0.3f, 0.56f, 0f);
            shoulder.localRotation = Quaternion.Euler(0f, 0f, side * -12f);

            ShapeKit.Limb(shoulder, "Sleeve" + name, Vector3.zero, 0.3f, 0.1f, 0.085f,
                keeper ? top * 0.98f : top, 9);
            ShapeKit.Lathe(shoulder, "Cuff" + name, new Vector3(0f, -0.28f, 0f), top * 0.82f,
                ShapeRing(0.09f, 0.05f), 9, false, 0.26f);

            Transform elbow = new GameObject("Elbow" + name).transform;
            elbow.SetParent(shoulder, false);
            elbow.localPosition = new Vector3(0f, -0.3f, 0f);
            elbow.localRotation = Quaternion.Euler(-12f, 0f, 0f);
            if (side < 0)
            {
                _elbowLeft = elbow;
            }
            else
            {
                _elbowRight = elbow;
            }

            ShapeKit.Limb(elbow, "Forearm" + name, Vector3.zero, 0.28f, 0.078f, 0.065f, skin, 9);
            ShapeKit.Sphere(elbow, "Hand" + name, new Vector3(0f, -0.3f, 0.01f),
                new Vector3(0.16f, 0.14f, 0.17f), skin, false, 0.24f);
            for (int i = -1; i <= 1; i++)
            {
                ShapeKit.Sphere(elbow, "Finger" + name + "_" + i,
                    new Vector3(i * 0.04f, -0.375f, 0.055f),
                    new Vector3(0.038f, 0.08f, 0.05f), skin, false, 0.24f);
            }

            return shoulder;
        }

        private void BuildLegs(Transform parent, Color bottom, bool keeper)
        {
            _legLeft = BuildLeg(parent, "LegL", -1f, bottom, keeper, out _kneeLeft);
            _legRight = BuildLeg(parent, "LegR", 1f, bottom, keeper, out _kneeRight);
        }

        private Transform BuildLeg(Transform parent, string name, float side, Color bottom, bool keeper, out Transform knee)
        {
            Transform hip = new GameObject(name).transform;
            hip.SetParent(parent, false);
            hip.localPosition = new Vector3(side * 0.16f, 0.8f, 0f);

            ShapeKit.Limb(hip, "Thigh" + name, Vector3.zero, 0.36f, 0.13f, 0.105f, bottom, 9);

            knee = new GameObject("Knee" + name).transform;
            knee.SetParent(hip, false);
            knee.localPosition = new Vector3(0f, -0.36f, 0f);
            knee.localRotation = Quaternion.Euler(7f, 0f, 0f);

            ShapeKit.Limb(knee, "Shin" + name, Vector3.zero, 0.34f, 0.1f, 0.075f, bottom * 0.96f, 9);
            Color shoe = keeper ? new Color(0.26f, 0.19f, 0.13f) : Shoe;
            ShapeKit.RoundedBox(knee, "Shoe" + name, new Vector3(0f, -0.36f, 0.07f),
                new Vector3(0.21f, 0.13f, 0.36f), shoe, 0.05f, false, 0.3f);
            ShapeKit.RoundedBox(knee, "Sole" + name, new Vector3(0f, -0.415f, 0.07f),
                new Vector3(0.22f, 0.04f, 0.38f), keeper ? new Color(0.16f, 0.13f, 0.1f) : White * 0.85f,
                0.02f, false, 0.32f);
            return hip;
        }

        private static Color SkinTone(Color hair)
        {
            return new Color(0.93f - hair.r * 0.12f, 0.75f - hair.g * 0.1f, 0.56f - hair.b * 0.08f);
        }

        private static int Variant(Color color, int count)
        {
            return Mathf.Abs(Mathf.RoundToInt(color.r * 31f + color.g * 17f + color.b * 23f)) % count;
        }

        private static Vector2[] ShapeRing(float radius, float height)
        {
            return new[]
            {
                new Vector2(radius * 0.88f, 0f),
                new Vector2(radius, height * 0.3f),
                new Vector2(radius, height * 0.7f),
                new Vector2(radius * 0.88f, height)
            };
        }

        private void BuildAlert()
        {
            GameObject go = new GameObject("Alert");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 2.4f, 0f);
            _alert = go.AddComponent<TextMeshPro>();
            _alert.text = string.Empty;
            _alert.fontSize = 3.4f;
            _alert.alignment = TextAlignmentOptions.Center;
            _alert.textWrappingMode = TextWrappingModes.NoWrap;
            _alert.rectTransform.sizeDelta = new Vector2(1.6f, 1.6f);
            if (TMP_Settings.defaultFontAsset != null)
            {
                _alert.font = TMP_Settings.defaultFontAsset;
            }
        }

        /// <summary>Updates the floating "?" / "!" indicator.</summary>
        public void SetAlert(NpcState state)
        {
            if (_alert == null)
            {
                return;
            }

            switch (state)
            {
                case NpcState.Suspicious:
                    _alert.text = "?";
                    _alert.color = new Color(1f, 0.9f, 0.2f);
                    break;
                case NpcState.Chase:
                case NpcState.Flee:
                    _alert.text = "!";
                    _alert.color = new Color(1f, 0.28f, 0.25f);
                    break;
                default:
                    _alert.text = string.Empty;
                    break;
            }
        }

        /// <summary>Per-frame walk cycle, idle sway and alert bob.</summary>
        public void Animate(float speed, NpcState state)
        {
            if (_torso == null)
            {
                return;
            }

            float t = Time.time + _phase;
            if (!_reacting)
            {
                float gait = Mathf.Clamp01(speed / 4.6f);
                float step = Mathf.Sin(t * (6f + gait * 7f));
                float swing = step * (6f + 34f * gait);
                float breathe = Mathf.Sin(t * 2.2f);

                _torso.localPosition = _torsoBase + Vector3.up *
                    (Mathf.Abs(step) * 0.04f * gait + breathe * 0.005f);
                _torso.localRotation = Quaternion.Euler(gait * 5f, 0f, Mathf.Sin(t * 3f) * 2f * (1f - gait));
                _head.localRotation = Quaternion.Euler(
                    Mathf.Sin(t * 1.4f) * 2f,
                    Mathf.Sin(t * 0.7f) * 4f * (1f - gait) + Mathf.Sin(t * 2.3f) * 2f,
                    0f);

                SetArm(_armLeft, _elbowLeft, swing, 12f, -12f - gait * 12f);
                SetArm(_armRight, _elbowRight, -swing, -12f, -12f - gait * 12f);
                SetLeg(_legLeft, _kneeLeft, -swing * 0.9f, 7f + Mathf.Max(0f, step) * 15f * gait);
                SetLeg(_legRight, _kneeRight, swing * 0.9f, 7f + Mathf.Max(0f, -step) * 15f * gait);

                if (state == NpcState.Chase)
                {
                    _torso.localRotation = Quaternion.Euler(12f, 0f, 0f);
                    SetArm(_armLeft, _elbowLeft, -swing * 1.35f, 24f, -30f);
                    SetArm(_armRight, _elbowRight, swing * 1.35f, -24f, -30f);
                }
            }

            if (_alert != null && _alert.text.Length > 0)
            {
                Camera camera = Camera.main;
                if (camera != null)
                {
                    _alert.transform.rotation = camera.transform.rotation;
                }

                _alert.transform.localPosition = new Vector3(0f, 2.4f + Mathf.Sin(t * 4f) * 0.08f, 0f);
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

        /// <summary>Starts the cartoon reaction beat for the given reaction type.</summary>
        public void React(NpcReactionType reaction, Vector3 source)
        {
            if (_reacting)
            {
                return;
            }

            StartCoroutine(ReactionRoutine(reaction, source));
        }

        private IEnumerator ReactionRoutine(NpcReactionType reaction, Vector3 source)
        {
            _reacting = true;
            _torsoBase = _torso.localPosition;
            Vector3 toSource = source - transform.position;
            toSource.y = 0f;
            if (toSource.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(toSource.normalized, Vector3.up);
            }

            switch (reaction)
            {
                case NpcReactionType.Slip:
                    yield return Slip();
                    break;
                case NpcReactionType.Soaked:
                    yield return Soaked();
                    break;
                case NpcReactionType.Scream:
                    yield return Scream();
                    break;
                default:
                    yield return Dizzy();
                    break;
            }

            _reacting = false;
            if (_torso != null)
            {
                _torso.localPosition = _torsoBase;
            }
        }

        private IEnumerator Slip()
        {
            Quaternion start = _torso.localRotation;
            float time = 0f;
            while (time < 0.35f)
            {
                time += Time.deltaTime;
                _torso.localRotation = Quaternion.Slerp(start, Quaternion.Euler(0f, 0f, -78f), time / 0.35f);
                yield return null;
            }

            BurstStars();
            yield return new WaitForSeconds(0.5f);

            time = 0f;
            while (time < 0.4f)
            {
                time += Time.deltaTime;
                _torso.localRotation = Quaternion.Slerp(Quaternion.Euler(0f, 0f, -78f), start, time / 0.4f);
                yield return null;
            }

            _torso.localRotation = start;
        }

        private IEnumerator Soaked()
        {
            BurstDrop(new Color(0.55f, 0.85f, 1f));
            Vector3 start = transform.localPosition;
            float time = 0f;
            while (time < 0.9f)
            {
                time += Time.deltaTime;
                transform.localPosition = start + new Vector3(Mathf.Sin(time * 90f) * 0.02f, 0f, 0f);
                yield return null;
            }

            transform.localPosition = start;
        }

        private IEnumerator Scream()
        {
            Vector3 start = transform.localPosition;
            float time = 0f;
            while (time < 0.45f)
            {
                time += Time.deltaTime;
                float hop = Mathf.Sin(Mathf.Clamp01(time / 0.45f) * Mathf.PI) * 0.55f;
                transform.localPosition = start + Vector3.up * hop;
                yield return null;
            }

            transform.localPosition = start;
            BurstStars();
        }

        private IEnumerator Dizzy()
        {
            BurstStars();
            float time = 0f;
            float baseYaw = transform.eulerAngles.y;
            while (time < 1.5f)
            {
                time += Time.deltaTime;
                transform.rotation = Quaternion.Euler(0f, baseYaw + Mathf.Sin(time * 9f) * 22f, Mathf.Sin(time * 6f) * 5f);
                yield return null;
            }

            transform.rotation = Quaternion.Euler(0f, baseYaw, 0f);
        }

        private void BurstStars()
        {
            PropFactory.Burst(transform.position + Vector3.up * 2.1f, new Color(1f, 0.88f, 0.25f), 20, 4f, 0.14f);
        }

        private void BurstDrop(Color color)
        {
            PropFactory.Burst(transform.position + Vector3.up * 1.2f, color, 20, 4.5f, 0.12f);
        }
    }
}

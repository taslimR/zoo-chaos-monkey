using System.Collections;
using TMPro;
using UnityEngine;
using ZooChaos.Levels;
using ZooChaos.Pranks;
using ZooChaos.Utils;

namespace ZooChaos.AI
{
    /// <summary>
    /// Procedural zookeeper and visitor bodies with alert icons and comedic
    /// reactions. Placeholder art now, swappable for rigged characters later.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class NpcVisual : MonoBehaviour
    {
        private Transform _torso;
        private Transform _head;
        private Transform _armLeft;
        private Transform _armRight;
        private Transform _legLeft;
        private Transform _legRight;
        private TextMeshPro _alert;
        private float _phase;
        private bool _reacting;
        private Vector3 _torsoBase;

        private static readonly Color Khaki = new Color(0.72f, 0.66f, 0.42f);
        private static readonly Color KhakiDark = new Color(0.5f, 0.45f, 0.27f);
        private static readonly Color Skin = new Color(0.93f, 0.75f, 0.56f);

        /// <summary>Builds the body. Called once by the NPC factory.</summary>
        public void Build(NpcRole role, Color shirt, Color hair)
        {
            _phase = Random.Range(0f, 6f);

            GameObject root = PropFactory.Root(transform, "Visual");

            Color top = role == NpcRole.Keeper ? Khaki : shirt;
            Color bottom = role == NpcRole.Keeper ? KhakiDark : new Color(0.22f, 0.28f, 0.42f);

            _torso = PropFactory.Capsule(root.transform, "Torso", new Vector3(0f, 1.05f, 0f),
                new Vector3(0.5f, 0.42f, 0.46f), top, false).transform;
            _head = PropFactory.Sphere(root.transform, "Head", new Vector3(0f, 1.72f, 0f),
                Vector3.one * 0.42f, SkinTone(hair), false).transform;

            PropFactory.Sphere(_head, "Hair", new Vector3(0f, 0.14f, -0.02f),
                new Vector3(0.46f, 0.3f, 0.44f), hair, false);
            PropFactory.Sphere(_head, "Nose", new Vector3(0f, -0.02f, 0.22f),
                new Vector3(0.1f, 0.08f, 0.1f), SkinTone(hair) * 0.95f, false);
            PropFactory.Sphere(_head, "EyeL", new Vector3(-0.1f, 0.05f, 0.19f),
                Vector3.one * 0.07f, Color.black, false);
            PropFactory.Sphere(_head, "EyeR", new Vector3(0.1f, 0.05f, 0.19f),
                Vector3.one * 0.07f, Color.black, false);

            if (role == NpcRole.Keeper)
            {
                PropFactory.Cylinder(root.transform, "Cap", new Vector3(0f, 1.96f, 0f),
                    new Vector3(0.3f, 0.1f, 0.3f), KhakiDark, false);
                PropFactory.Box(root.transform, "CapBrim", new Vector3(0f, 1.9f, 0.22f),
                    new Vector3(0.42f, 0.04f, 0.3f), KhakiDark, false);
                PropFactory.Box(root.transform, "Badge", new Vector3(0.18f, 1.22f, 0.24f),
                    new Vector3(0.12f, 0.12f, 0.04f), new Color(1f, 0.82f, 0.2f), false);
                PropFactory.Box(root.transform, "Belt", new Vector3(0f, 0.78f, 0f),
                    new Vector3(0.56f, 0.1f, 0.5f), new Color(0.28f, 0.22f, 0.16f), false);
            }
            else
            {
                PropFactory.Sphere(root.transform, "Cap", new Vector3(0f, 1.94f, -0.02f),
                    new Vector3(0.42f, 0.18f, 0.42f), new Color(0.95f, 0.95f, 0.95f), false);
            }

            _armLeft = Limb(root.transform, "ArmL", new Vector3(-0.34f, 1.2f, 0f), top, 12f);
            _armRight = Limb(root.transform, "ArmR", new Vector3(0.34f, 1.2f, 0f), top, -12f);
            _legLeft = Limb(root.transform, "LegL", new Vector3(-0.16f, 0.5f, 0f), bottom, 0f);
            _legRight = Limb(root.transform, "LegR", new Vector3(0.16f, 0.5f, 0f), bottom, 0f);

            _torsoBase = _torso.localPosition;
            BuildAlert();
        }

        private static Color SkinTone(Color hair)
        {
            return new Color(0.93f - hair.r * 0.12f, 0.75f - hair.g * 0.1f, 0.56f - hair.b * 0.08f);
        }

        private static Transform Limb(Transform parent, string name, Vector3 position, Color color, float tilt)
        {
            GameObject limb = PropFactory.Capsule(parent, name, position,
                new Vector3(0.16f, 0.34f, 0.16f), color, false);
            limb.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            PropFactory.Sphere(limb.transform, "End", new Vector3(0f, -0.5f, 0f),
                Vector3.one * 0.2f, Skin, false);
            return limb.transform;
        }

        private void BuildAlert()
        {
            GameObject go = new GameObject("Alert");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 2.5f, 0f);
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

        /// <summary>Per-frame walk cycle and idle sway.</summary>
        public void Animate(float speed, NpcState state)
        {
            if (_torso == null)
            {
                return;
            }

            float t = Time.time + _phase;
            float gait = Mathf.Clamp01(speed / 4.6f);
            float swing = Mathf.Sin(t * (6f + gait * 7f)) * (6f + 34f * gait);

            _torso.localPosition = _torsoBase + Vector3.up * Mathf.Abs(Mathf.Sin(t * (6f + gait * 7f))) * 0.04f * gait;
            _torso.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 3f) * 2f * (1f - gait));

            if (!_reacting)
            {
                _armLeft.localRotation = Quaternion.Euler(swing, 0f, 12f);
                _armRight.localRotation = Quaternion.Euler(-swing, 0f, -12f);
                _legLeft.localRotation = Quaternion.Euler(-swing * 0.9f, 0f, 0f);
                _legRight.localRotation = Quaternion.Euler(swing * 0.9f, 0f, 0f);
            }

            if (state == NpcState.Chase)
            {
                _armLeft.localRotation = Quaternion.Euler(-swing * 1.4f, 0f, 26f);
                _armRight.localRotation = Quaternion.Euler(swing * 1.4f, 0f, -26f);
            }

            if (_alert != null && _alert.text.Length > 0)
            {
                Camera camera = Camera.main;
                if (camera != null)
                {
                    _alert.transform.rotation = camera.transform.rotation;
                }

                _alert.transform.localPosition = new Vector3(0f, 2.5f + Mathf.Sin(t * 4f) * 0.08f, 0f);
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
        }

        private IEnumerator Slip()
        {
            Transform pivot = _torso != null ? _torso : transform;
            Quaternion start = pivot.localRotation;
            float time = 0f;
            while (time < 0.35f)
            {
                time += Time.deltaTime;
                pivot.localRotation = Quaternion.Slerp(start, Quaternion.Euler(0f, 0f, -78f), time / 0.35f);
                yield return null;
            }

            BurstStars();
            yield return new WaitForSeconds(0.5f);

            time = 0f;
            while (time < 0.4f)
            {
                time += Time.deltaTime;
                pivot.localRotation = Quaternion.Slerp(Quaternion.Euler(0f, 0f, -78f), start, time / 0.4f);
                yield return null;
            }

            pivot.localRotation = start;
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

using System.Collections.Generic;
using UnityEngine;
using ZooChaos.AI;
using ZooChaos.Audio;
using ZooChaos.Core;
using ZooChaos.Levels;

namespace ZooChaos.Pranks
{
    /// <summary>
    /// A prop the monkey can prank. Targets register themselves so the player can
    /// find the closest one without physics casts or per-frame searches.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PrankTarget : MonoBehaviour, IPrankable, IInteractable
    {
        private static readonly List<PrankTarget> Registry = new List<PrankTarget>();

        [SerializeField] private PrankType _type = PrankType.BananaPeel;
        [SerializeField] private string _displayName = "Prank";
        [SerializeField] private string _prompt = "Prank it";
        [SerializeField] private float _chaosPoints = 20f;
        [SerializeField] private float _cooldownSeconds = 10f;
        [SerializeField] private float _effectRadius = 6f;
        [SerializeField] private NpcReactionType _reaction = NpcReactionType.Slip;
        [SerializeField] private bool _singleUse;
        [SerializeField] private Color _effectColor = new Color(1f, 0.85f, 0.2f);

        private float _readyAt;
        private bool _used;
        private GameObject _marker;

        /// <summary>Display name for the HUD toast line.</summary>
        public string DisplayName => _displayName;

        public PrankType Type => _type;

        public NpcReactionType Reaction => _reaction;

        public bool CanBePranked => !_used && Time.time >= _readyAt;

        public PrankType PrankType => _type;

        public float ChaosPoints => _chaosPoints;

        public string Prompt => _prompt;

        public string InteractionPrompt => _prompt;

        public bool CanInteract => CanBePranked;

        /// <summary>Every active target currently in the scene.</summary>
        public static IReadOnlyList<PrankTarget> Active => Registry;

        private void OnEnable()
        {
            if (!Registry.Contains(this))
            {
                Registry.Add(this);
            }
        }

        private void OnDisable()
        {
            Registry.Remove(this);
        }

        private void Update()
        {
            if (_marker != null)
            {
                _marker.transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
            }
        }

        /// <summary>Applies tuning from a prank asset or the level builder.</summary>
        public void Configure(
            PrankType type,
            string displayName,
            string prompt,
            float chaosPoints,
            float cooldownSeconds,
            float effectRadius,
            NpcReactionType reaction,
            bool singleUse,
            Color color)
        {
            _type = type;
            _displayName = displayName;
            _prompt = string.IsNullOrWhiteSpace(prompt) ? "Prank " + displayName : prompt;
            _chaosPoints = Mathf.Max(1f, chaosPoints);
            _cooldownSeconds = Mathf.Max(0f, cooldownSeconds);
            _effectRadius = Mathf.Max(1f, effectRadius);
            _reaction = reaction;
            _singleUse = singleUse;
            _effectColor = color;
        }

        public bool ExecutePrank(Vector3 from)
        {
            if (!CanBePranked)
            {
                return false;
            }

            _readyAt = Time.time + _cooldownSeconds;
            if (_singleUse)
            {
                _used = true;
            }

            Vector3 direction = transform.position - from;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
            {
                direction = transform.forward;
            }

            PrankEffectsRunner.Play(_type, transform.position, direction.normalized, _effectColor, transform, _effectRadius);
            NpcController.NotifyPrank(transform.position, _effectRadius, _reaction, _type);
            PrankEvents.Raise(_type, transform.position, _chaosPoints);
            PrankEvents.ShowReaction(ReactionLine(_reaction));

            AudioManager.Instance?.Play("prank", 0.7f, Random.Range(0.92f, 1.1f));
            SetFocused(false);

            if (_used)
            {
                Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null)
                    {
                        renderers[i].enabled = false;
                    }
                }
            }

            GameManager.Instance?.TrackPrank(_type);
            return true;
        }

        public void Interact(GameObject actor)
        {
            if (actor == null)
            {
                ExecutePrank(transform.position + transform.forward * -1f);
                return;
            }

            ExecutePrank(actor.transform.position);
        }

        /// <summary>Toggles the floating indicator used for the closest target.</summary>
        public void SetFocused(bool focused)
        {
            if (focused)
            {
                if (_marker == null)
                {
                    _marker = PropFactory.Root(transform, "FocusMarker");
                    _marker.transform.localPosition = new Vector3(0f, 2.4f, 0f);
                    GameObject diamond = PropFactory.Box(_marker.transform, "Diamond", Vector3.zero,
                        new Vector3(0.28f, 0.28f, 0.28f), _effectColor, false);
                    diamond.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
                    Renderer renderer = diamond.GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        renderer.sharedMaterial = MaterialLibrary.Instance.GetEmissive(_effectColor, 1.4f);
                    }
                }

                _marker.SetActive(true);
            }
            else if (_marker != null)
            {
                _marker.SetActive(false);
            }
        }

        /// <summary>Finds the closest available target inside range.</summary>
        public static bool TryFindNearest(Vector3 position, float range, out PrankTarget target)
        {
            target = null;
            float best = range * range;

            for (int i = 0; i < Registry.Count; i++)
            {
                PrankTarget candidate = Registry[i];
                if (candidate == null || !candidate.CanBePranked)
                {
                    continue;
                }

                float sqr = (candidate.transform.position - position).sqrMagnitude;
                if (sqr <= best)
                {
                    best = sqr;
                    target = candidate;
                }
            }

            return target != null;
        }

        /// <summary>Clears the registry. Used by PlayMode tests between scenes.</summary>
        public static void ClearRegistry()
        {
            Registry.Clear();
        }

        private static string ReactionLine(NpcReactionType reaction)
        {
            switch (reaction)
            {
                case NpcReactionType.Slip:
                    return "Whoops! Someone slipped!";
                case NpcReactionType.Scream:
                    return "Eek! A snake!";
                case NpcReactionType.Soaked:
                    return "Splash! Soaked!";
                default:
                    return "Dizzy stars everywhere!";
            }
        }
    }
}

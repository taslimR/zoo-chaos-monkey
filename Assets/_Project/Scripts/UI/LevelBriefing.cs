using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZooChaos.Core;
using ZooChaos.Levels;

namespace ZooChaos.UI
{
    /// <summary>
    /// Pre-level VS card. It shows the objective, target pranks, chaos goal,
    /// timer, and all three star thresholds before the player starts, and owns
    /// the pause while it is open. PLAY and SKIP both restore the level so the
    /// card can never leak a zero time scale.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LevelBriefing : MonoBehaviour
    {
        public const string PlayButtonName = "PlayButton";
        public const string SkipButtonName = "SkipButton";

        private const float CardWidth = 980f;
        private const float CardHeight = 720f;

        private LevelDefinition _definition;
        private Action _onDismiss;
        private GameManager _manager;
        private GameObject _canvasObject;
        private bool _pausedByBriefing;
        private bool _ownedTimeScale;
        private float _restoreScale = 1f;
        private bool _dismissed;

        /// <summary>True until PLAY or SKIP closes the card.</summary>
        public bool IsActive => !_dismissed;

        public LevelDefinition Definition => _definition;

        public Button PlayButton { get; private set; }

        public Button SkipButton { get; private set; }

        /// <summary>
        /// Briefing gate. A first-run tour owns onboarding, and each level
        /// entry only gets one briefing.
        /// </summary>
        public static bool ShouldShow(bool guidedTourWillShow, bool alreadyShownThisEntry)
        {
            return !guidedTourWillShow && !alreadyShownThisEntry;
        }

        /// <summary>Formats a level timer as m:ss for the briefing row.</summary>
        public static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return $"{total / 60}:{total % 60:00}";
        }

        /// <summary>Fallback tip for levels without authored tutorial copy.</summary>
        public static string ZoneTip(ZoneTheme zone)
        {
            switch (zone)
            {
                case ZoneTheme.PettingZoo:
                    return "Keepers love the petting zoo. Prank a prop, then slip behind a pen.";
                case ZoneTheme.Cafe:
                    return "Food carts tip easily. Make a mess, then blend in with the visitors.";
                case ZoneTheme.ReptileHouse:
                    return "Dark corners hide the best props - and a sneaky monkey.";
                case ZoneTheme.Aquarium:
                    return "Splashes carry. Prank the water props, then vanish around a tank.";
                case ZoneTheme.Safari:
                    return "The paths are wide open. Time your runs between keeper patrols.";
                default:
                    return "Prank glowing props, fill the chaos meter, and stay out of sight.";
            }
        }

        /// <summary>Builds a full-screen briefing and pauses the current level.</summary>
        public static LevelBriefing Show(LevelDefinition definition, Action onDismiss)
        {
            if (definition == null)
            {
                onDismiss?.Invoke();
                return null;
            }

            Canvas canvas = UIFactory.CreateCanvas("Briefing_Canvas", 30);
            LevelBriefing briefing = canvas.gameObject.AddComponent<LevelBriefing>();
            briefing._canvasObject = canvas.gameObject;
            briefing.Build(definition, onDismiss);
            return briefing;
        }

        /// <summary>Dismisses the card and resumes play.</summary>
        public void Play()
        {
            Dismiss();
        }

        /// <summary>Dismisses the card without a ceremony and resumes play.</summary>
        public void Skip()
        {
            Dismiss();
        }

        private void Build(LevelDefinition definition, Action onDismiss)
        {
            _definition = definition;
            _onDismiss = onDismiss;

            RectTransform safe = UIFactory.CreateRect(transform, "SafeArea");
            safe.gameObject.AddComponent<SafeAreaFitter>();

            Image backdrop = UIFactory.ModalBackdrop(safe, "BriefingBackdrop");
            backdrop.color = new Color(0.04f, 0.03f, 0.02f, 0.74f);

            Image card = UIFactory.ChunkyPanel(safe, "BriefingCard", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(CardWidth, CardHeight));

            string title = $"LEVEL {definition.levelNumber} / {definition.displayName}".ToUpperInvariant();
            Image ribbon = UIFactory.Ribbon(card.transform, "BriefingRibbon", title,
                UITheme.Banana, UITheme.Ink);
            UIFactory.Place(ribbon.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, 318f), new Vector2(760f, 86f));
            TextMeshProUGUI ribbonLabel = ribbon.GetComponentInChildren<TextMeshProUGUI>();
            if (ribbonLabel != null && ribbonLabel.rectTransform != null)
            {
                ribbonLabel.rectTransform.sizeDelta = new Vector2(690f, 72f);
            }

            BuildMonkeyPortrait(card.transform, new Vector2(-300f, 212f), 150f);
            BuildKeeperPortrait(card.transform, new Vector2(300f, 212f), 150f);

            TextMeshProUGUI versus = UIFactory.Text(card.transform, "Versus", "VS", 64f, UITheme.Berry);
            versus.fontStyle = FontStyles.Bold;
            UIFactory.ApplyTextOutline(versus, UITheme.Outline, 2f);
            UIFactory.Place(versus.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, 212f), new Vector2(150f, 82f));

            AddRow(card.transform, "OBJECTIVE", definition.ObjectiveSummary(), 84f, 27f);
            AddRow(card.transform, "TARGET PRANKS", $"0 / {definition.targetPranks}", 40f, 30f);
            AddRow(card.transform, "CHAOS GOAL", definition.requiredChaos.ToString(), -4f, 30f);
            AddRow(card.transform, "TIME", FormatTime(definition.timeLimitSeconds), -48f, 30f);
            BuildStarRow(card.transform, definition, -92f);

            string tip = string.IsNullOrWhiteSpace(definition.tutorialHint)
                ? ZoneTip(definition.zone)
                : definition.tutorialHint;
            Image tipPanel = UIFactory.ChunkyPanel(card.transform, "TipPanel",
                new Color(1f, 0.97f, 0.86f), UITheme.Outline, UITheme.RadiusSmall);
            UIFactory.Place(tipPanel.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, -154f), new Vector2(860f, 72f));

            TextMeshProUGUI tipText = UIFactory.Text(tipPanel.transform, "Tip", tip,
                24f, UITheme.Ink, TextAlignmentOptions.Center);
            tipText.rectTransform.offsetMin = new Vector2(24f, 8f);
            tipText.rectTransform.offsetMax = new Vector2(-24f, -8f);

            PlayButton = UIFactory.GlossyButton(card.transform, PlayButtonName, "PLAY",
                UITheme.Banana, UITheme.Ink, Play, new Vector2(380f, 88f));
            UIFactory.Place(PlayButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, -236f), new Vector2(380f, 88f));

            SkipButton = UIFactory.Button(card.transform, SkipButtonName, "SKIP",
                new Color(0f, 0f, 0f, 0f), UITheme.Muted, Skip, 24f);
            UIFactory.Place(SkipButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, -318f), new Vector2(220f, 48f));

            UIMotion.PopIn(card.rectTransform);
            PauseLevel();
        }

        private void PauseLevel()
        {
            _manager = GameManager.Instance;
            if (_manager != null)
            {
                if (_manager.State == GameState.Playing)
                {
                    _manager.Pause();
                    _pausedByBriefing = true;
                }

                return;
            }

            // Sandboxes and edit-time previews may not have a manager. Own the
            // time scale directly in that case so the card still pauses.
            _restoreScale = Time.timeScale;
            _ownedTimeScale = true;
            Time.timeScale = 0f;
        }

        private void Dismiss()
        {
            if (_dismissed)
            {
                return;
            }

            _dismissed = true;
            RestoreTimeScale();

            Action onDismiss = _onDismiss;
            _onDismiss = null;
            if (_canvasObject != null)
            {
                Destroy(_canvasObject);
            }

            onDismiss?.Invoke();
        }

        private void RestoreTimeScale()
        {
            if (_pausedByBriefing)
            {
                _pausedByBriefing = false;
                if (_manager != null && _manager.State == GameState.Paused)
                {
                    _manager.Resume();
                }
                else
                {
                    Time.timeScale = 1f;
                }
            }

            if (_ownedTimeScale)
            {
                _ownedTimeScale = false;
                Time.timeScale = _restoreScale;
            }
        }

        private void OnDestroy()
        {
            // Scene changes or a forced teardown must not strand time at zero.
            if (!_dismissed)
            {
                _dismissed = true;
                RestoreTimeScale();
            }
        }

        private static void AddRow(Transform parent, string label, string value, float y, float valueSize)
        {
            TextMeshProUGUI heading = UIFactory.Text(parent, label + "Label", label,
                22f, UITheme.Muted, TextAlignmentOptions.Left);
            heading.fontStyle = FontStyles.Bold;
            UIFactory.Place(heading.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(50f, y), new Vector2(360f, 36f));

            TextMeshProUGUI amount = UIFactory.Text(parent, label + "Value", value,
                valueSize, UITheme.Ink, TextAlignmentOptions.Right);
            amount.fontStyle = FontStyles.Bold;
            amount.textWrappingMode = TextWrappingModes.NoWrap;
            amount.enableAutoSizing = true;
            amount.fontSizeMin = 20f;
            amount.fontSizeMax = valueSize;
            UIFactory.Place(amount.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-50f, y), new Vector2(520f, 36f));
        }

        private static void BuildStarRow(Transform parent, LevelDefinition definition, float y)
        {
            TextMeshProUGUI heading = UIFactory.Text(parent, "StarsLabel", "STARS",
                22f, UITheme.Muted, TextAlignmentOptions.Left);
            heading.fontStyle = FontStyles.Bold;
            UIFactory.Place(heading.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(50f, y), new Vector2(360f, 36f));

            int[] thresholds = { 0, definition.star2Chaos, definition.star3Chaos };
            float[] columns = { 40f, 200f, 360f };
            for (int i = 0; i < columns.Length; i++)
            {
                Image star = UIFactory.IconImage(parent, "Star" + (i + 1), UIIcons.Star,
                    UITheme.Banana, 30f);
                UIFactory.Place(star.rectTransform, new Vector2(0.5f, 0.5f),
                    new Vector2(0.5f, 0.5f), new Vector2(columns[i], y), new Vector2(30f, 30f));

                TextMeshProUGUI amount = UIFactory.Text(parent, "StarValue" + (i + 1),
                    thresholds[i].ToString(), 24f, UITheme.Ink, TextAlignmentOptions.Left);
                amount.fontStyle = FontStyles.Bold;
                UIFactory.Place(amount.rectTransform, new Vector2(0.5f, 0.5f),
                    new Vector2(0f, 0.5f), new Vector2(columns[i] + 22f, y), new Vector2(64f, 32f));
            }
        }

        /// <summary>Procedural monkey portrait matching the quest card avatar.</summary>
        private static void BuildMonkeyPortrait(Transform parent, Vector2 position, float size)
        {
            Image frame = UIFactory.CircleImage(parent, "MonkeyPortrait", UITheme.Banana, size);
            UIFactory.Place(frame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                position, new Vector2(size, size));
            AddOutline(frame, UITheme.Outline, 3f);

            Color skin = new Color(0.55f, 0.36f, 0.2f);
            Image head = UIFactory.CircleImage(frame.transform, "Head", skin, size * 0.62f);
            UIFactory.Place(head.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, size * 0.02f), new Vector2(size * 0.62f, size * 0.62f));

            Color ear = Color.Lerp(skin, Color.black, 0.18f);
            Image leftEar = UIFactory.CircleImage(frame.transform, "EarLeft", ear, size * 0.22f);
            UIFactory.Place(leftEar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-size * 0.29f, size * 0.08f), new Vector2(size * 0.22f, size * 0.22f));

            Image rightEar = UIFactory.CircleImage(frame.transform, "EarRight", ear, size * 0.22f);
            UIFactory.Place(rightEar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(size * 0.29f, size * 0.08f), new Vector2(size * 0.22f, size * 0.22f));

            Image muzzle = UIFactory.CircleImage(frame.transform, "Muzzle",
                new Color(1f, 0.91f, 0.8f), size * 0.31f);
            UIFactory.Place(muzzle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -size * 0.12f), new Vector2(size * 0.31f, size * 0.31f));

            AddEye(frame.transform, "EyeLeft", -size * 0.10f, size * 0.09f, size * 0.06f);
            AddEye(frame.transform, "EyeRight", size * 0.10f, size * 0.09f, size * 0.06f);
            AddCaption(parent, "MonkeyCaption", "MONKEY", position, size);
        }

        /// <summary>Procedural keeper portrait: cap, face, and moustache.</summary>
        private static void BuildKeeperPortrait(Transform parent, Vector2 position, float size)
        {
            Image frame = UIFactory.CircleImage(parent, "KeeperPortrait", UITheme.Sky, size);
            UIFactory.Place(frame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                position, new Vector2(size, size));
            AddOutline(frame, UITheme.Outline, 3f);

            Image head = UIFactory.CircleImage(frame.transform, "Head",
                new Color(0.96f, 0.78f, 0.62f), size * 0.62f);
            UIFactory.Place(head.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -size * 0.01f), new Vector2(size * 0.62f, size * 0.62f));

            Image cap = UIFactory.Panel(frame.transform, "Cap", UITheme.Leaf, false);
            cap.sprite = UIFactory.RoundedFor(UITheme.RadiusSmall);
            cap.type = Image.Type.Sliced;
            UIFactory.Place(cap.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, size * 0.27f), new Vector2(size * 0.64f, size * 0.2f));
            AddOutline(cap, UITheme.Outline, 2f);

            Image brim = UIFactory.Panel(frame.transform, "Brim", UITheme.Darken(UITheme.Leaf, 0.2f), false);
            brim.sprite = UIFactory.RoundedFor(UITheme.RadiusSmall);
            brim.type = Image.Type.Sliced;
            UIFactory.Place(brim.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, size * 0.19f), new Vector2(size * 0.76f, size * 0.08f));

            AddEye(frame.transform, "EyeLeft", -size * 0.11f, size * 0.08f, size * 0.06f);
            AddEye(frame.transform, "EyeRight", size * 0.11f, size * 0.08f, size * 0.06f);

            Image moustache = UIFactory.Panel(frame.transform, "Moustache",
                new Color(0.35f, 0.23f, 0.15f), false);
            moustache.sprite = UIFactory.RoundedFor(UITheme.RadiusSmall);
            moustache.type = Image.Type.Sliced;
            UIFactory.Place(moustache.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -size * 0.15f), new Vector2(size * 0.4f, size * 0.09f));
            AddCaption(parent, "KeeperCaption", "KEEPER", position, size);
        }

        private static void AddEye(Transform parent, string name, float x, float y, float size)
        {
            Image eye = UIFactory.CircleImage(parent, name, UITheme.Ink, size);
            UIFactory.Place(eye.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(x, y), new Vector2(size, size));
        }

        private static void AddCaption(Transform parent, string name, string text,
            Vector2 position, float size)
        {
            TextMeshProUGUI caption = UIFactory.Text(parent, name, text, 22f, UITheme.Muted);
            caption.fontStyle = FontStyles.Bold;
            UIFactory.Place(caption.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                position + new Vector2(0f, -size * 0.58f), new Vector2(size * 1.6f, 28f));
        }

        private static void AddOutline(Graphic graphic, Color color, float width)
        {
            Outline outline = graphic.gameObject.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(width, -width);
            outline.useGraphicAlpha = true;
        }
    }
}

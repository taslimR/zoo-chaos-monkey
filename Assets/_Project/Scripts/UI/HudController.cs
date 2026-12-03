using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZooChaos.Audio;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Player;
using ZooChaos.Pranks;

namespace ZooChaos.UI
{
    /// <summary>
    /// Gameplay HUD: objective, timer, chaos meter, hearts, coins, contextual
    /// prompt, combo popup, touch stick and action buttons, pause, win, and
    /// lose screens. Built entirely at runtime.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HudController : MonoBehaviour
    {
        private LevelController _level;
        private Canvas _canvas;
        private RectTransform _safe;

        private TextMeshProUGUI _objectiveText;
        private TextMeshProUGUI _progressText;
        private TextMeshProUGUI _timerText;
        private TextMeshProUGUI _coinsText;
        private TextMeshProUGUI _promptText;
        private TextMeshProUGUI _toastText;
        private TextMeshProUGUI _goatMarker;
        private TextMeshProUGUI _comboText;
        private TextMeshProUGUI _hiddenText;
        private TextMeshProUGUI _bannerTitle;
        private TextMeshProUGUI _bannerSubtitle;
        private TextMeshProUGUI _tutorialText;
        private TextMeshProUGUI _winScoreText;
        private TextMeshProUGUI _winCoinsText;
        private TextMeshProUGUI _winRulesText;
        private TextMeshProUGUI _winDailyText;
        private TextMeshProUGUI _loseText;
        private TextMeshProUGUI _loseDailyText;
        private TextMeshProUGUI _soundLabel;
        private TextMeshProUGUI _musicLabel;

        private Image _chaosFill;
        private Image _promptPill;
        private Image _comboBackground;
        private Image[] _hearts;
        private Image[] _winStars;
        private Image _progressIcon;
        private Image _objectiveFill;
        private CanvasGroup _bannerGroup;
        private GameObject _pausePanel;
        private GameObject _winPanel;
        private GameObject _losePanel;
        private GameObject _helpPanel;
        private GameObject _tutorialPanel;
        private GameObject _eliteWarning;
        private RectTransform _eliteWarningRect;
        private GuidedTour _tour;
        private ActionButtonView _prankButton;
        private ActionButtonView _throwButton;
        private ActionButtonView _crouchButton;
        private bool _helpFromPause;
        private float _prankScanTimer;
        private bool _prankReady;
        private float _heartPunch;
        private int _heartPunchIndex = -1;
        private int _lastLives = -1;
        private bool _objectiveComplete;

        private RectTransform _joystickArea;
        private RectTransform _hiddenRect;
        private readonly List<ActionPlacement> _actionPlacements = new List<ActionPlacement>();
        private bool _leftHanded;
        private bool _layoutBuilt;

        private const float FloatingChaosLifetime = 0.8f;
        private const float ComboPunchDuration = 0.3f;
        private readonly List<FloatingChaos> _floatingChaos = new List<FloatingChaos>();
        private float _comboPunch;

        private sealed class FloatingChaos
        {
            public TextMeshProUGUI Text;
            public Vector3 World;
            public float Age;
        }

        private struct ActionPlacement
        {
            public RectTransform Rect;
            public Vector2 Position;
        }

        /// <summary>Runtime parts of one touch action so the HUD can animate it.</summary>
        private sealed class ActionButtonView
        {
            public RectTransform Rect;
            public TouchButton Touch;
            public Image Icon;
            public TextMeshProUGUI Label;
            public Image Glow;
            public GameObject CooldownBar;
            public Image CooldownFill;
        }

        /// <summary>
        /// Touch cluster anchors for one handedness. Right-handed play keeps the
        /// stick bottom-left and actions bottom-right; left-handed play mirrors
        /// both to the opposite corners.
        /// </summary>
        public readonly struct TouchControlsLayout
        {
            public TouchControlsLayout(
                Vector2 joystickAnchor,
                Vector2 joystickPivot,
                Vector2 joystickPosition,
                Vector2 actionAnchor,
                Vector2 actionPivot,
                bool mirrored)
            {
                JoystickAnchor = joystickAnchor;
                JoystickPivot = joystickPivot;
                JoystickPosition = joystickPosition;
                ActionAnchor = actionAnchor;
                ActionPivot = actionPivot;
                Mirrored = mirrored;
            }

            public Vector2 JoystickAnchor { get; }

            public Vector2 JoystickPivot { get; }

            public Vector2 JoystickPosition { get; }

            public Vector2 ActionAnchor { get; }

            public Vector2 ActionPivot { get; }

            public bool Mirrored { get; }

            /// <summary>Applies handedness to a right-handed action button offset.</summary>
            public Vector2 ActionPosition(Vector2 rightHandedPosition)
            {
                return Mirrored ? new Vector2(-rightHandedPosition.x, rightHandedPosition.y) : rightHandedPosition;
            }
        }

        /// <summary>Layout maths behind the left-handed setting, exposed for tests.</summary>
        public static TouchControlsLayout GetTouchLayout(bool leftHanded)
        {
            return new TouchControlsLayout(
                leftHanded ? new Vector2(1f, 0f) : new Vector2(0f, 0f),
                leftHanded ? new Vector2(1f, 0f) : new Vector2(0f, 0f),
                leftHanded ? new Vector2(-58f, 58f) : new Vector2(58f, 58f),
                leftHanded ? new Vector2(0f, 0f) : new Vector2(1f, 0f),
                new Vector2(0.5f, 0.5f),
                leftHanded);
        }

        /// <summary>Places a rect at a corner anchor, mirrored horizontally when needed.</summary>
        public static void PlaceMirrored(
            RectTransform rect,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 position,
            bool leftHanded)
        {
            if (rect == null)
            {
                return;
            }

            Vector2 resolvedAnchor = leftHanded ? new Vector2(1f - anchor.x, anchor.y) : anchor;
            Vector2 resolvedPivot = leftHanded ? new Vector2(1f - pivot.x, pivot.y) : pivot;
            Vector2 resolvedPosition = leftHanded ? new Vector2(-position.x, position.y) : position;

            rect.anchorMin = resolvedAnchor;
            rect.anchorMax = resolvedAnchor;
            rect.pivot = resolvedPivot;
            rect.anchoredPosition = resolvedPosition;
        }

        private float _toastTimer;
        private float _bannerTimer;
        private float _comboTimer;
        private float _tutorialTimer = 14f;
        private string _lastSummary;
        private string _lastPrompt;
        private string _lastTimer;
        private int _lastCoins = -1;
        private float _chaosTarget;
        private Vector3 _goatMarkerWorld;
        private bool _goatMarkerVisible;

        /// <summary>Builds the full HUD for the given level.</summary>
        public void Build(LevelController level)
        {
            _level = level;
            _chaosTarget = Mathf.Max(1f, level.Chaos.Required);

            _canvas = UIFactory.CreateCanvas("HUD_Canvas", 10);
            _canvas.transform.SetParent(transform, false);
            _safe = UIFactory.CreateRect(_canvas.transform, "SafeArea");
            _safe.gameObject.AddComponent<SafeAreaFitter>();

            BuildTopBar();
            BuildTouchControls();
            BuildPrompt();
            BuildTutorial();
            BuildBanner();
            BuildPausePanel();
            BuildHelpPanel();
            BuildWinPanel();
            BuildLosePanel();

            SetPrompt(string.Empty);
            ShowBanner(level.Definition.displayName, level.Definition.ObjectiveSummary());
            RefreshSettingLabels();
        }

        /// <summary>
        /// Shows the one-time controls tour when this profile has never seen it.
        /// The tour pauses the level, so it is safe to read at the start.
        /// </summary>
        public void TryShowFirstRunTour()
        {
            if (_tour != null || _safe == null)
            {
                return;
            }

            ZooChaos.SaveSystem.SaveData save = GameManager.Instance?.Save;
            if (!GuidedTour.ShouldShow(save))
            {
                return;
            }

            GameObject root = new GameObject("GuidedTour", typeof(RectTransform));
            root.transform.SetParent(_safe, false);
            _tour = root.AddComponent<GuidedTour>();
            _tour.Finished += HandleTourFinished;
            _tour.Build(save);
        }

        private void HandleTourFinished()
        {
            _tour = null;

            // The intro banner runs on unscaled time and will have expired while
            // the tour was open, so show the level title again before play resumes.
            if (_level != null && _level.Definition != null)
            {
                ShowBanner(_level.Definition.displayName, _level.Definition.ObjectiveSummary());
            }
        }

        private void BuildTopBar()
        {
            Image objectiveCard = UIFactory.Panel(_safe, "ObjectiveCard", UIFactory.Card);
            UIFactory.Place(objectiveCard.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(28f, -24f), new Vector2(470f, 248f));

            Image headingIcon = UIFactory.IconImage(objectiveCard.transform, "HeadingIcon",
                UIIcons.Target, UIFactory.Orange, 28f);
            UIFactory.Place(headingIcon.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(25f, -13f), new Vector2(28f, 28f));

            TextMeshProUGUI heading = UIFactory.Text(objectiveCard.transform, "Heading", "MISSION",
                21f, UIFactory.Muted, TextAlignmentOptions.Left);
            heading.fontStyle = FontStyles.Bold;
            UIFactory.Place(heading.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(62f, -13f), new Vector2(390f, 28f));

            Image objectiveIcon = UIFactory.IconImage(objectiveCard.transform, "ObjectiveIcon",
                UIIcons.Target, UIFactory.Orange, 32f);
            UIFactory.Place(objectiveIcon.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(26f, -48f), new Vector2(32f, 32f));

            _objectiveText = UIFactory.Text(objectiveCard.transform, "Objective", string.Empty,
                24f, UIFactory.Ink, TextAlignmentOptions.Left);
            _objectiveText.enableAutoSizing = true;
            _objectiveText.fontSizeMin = 18f;
            _objectiveText.fontSizeMax = 24f;
            UIFactory.Place(_objectiveText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(66f, -46f), new Vector2(386f, 64f));

            _progressIcon = UIFactory.IconImage(objectiveCard.transform, "ProgressIcon",
                UIIcons.Check, UIFactory.Green, 28f);
            UIFactory.Place(_progressIcon.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(29f, -111f), new Vector2(28f, 28f));

            _progressText = UIFactory.Text(objectiveCard.transform, "Progress", string.Empty,
                21f, UIFactory.Muted, TextAlignmentOptions.Left);
            _progressText.textWrappingMode = TextWrappingModes.NoWrap;
            _progressText.enableAutoSizing = true;
            _progressText.fontSizeMin = 15f;
            _progressText.fontSizeMax = 21f;
            UIFactory.Place(_progressText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(66f, -109f), new Vector2(386f, 28f));

            Image progressTrack = UIFactory.Panel(objectiveCard.transform, "ObjectiveBar",
                new Color(0.25f, 0.2f, 0.14f, 0.2f));
            UIFactory.Place(progressTrack.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(66f, -140f), new Vector2(386f, 9f));
            _objectiveFill = UIFactory.Panel(progressTrack.transform, "Fill", UIFactory.Green);
            RectTransform fillRect = _objectiveFill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            _objectiveFill.sprite = UIFactory.Circle;
            _objectiveFill.type = Image.Type.Filled;
            _objectiveFill.fillMethod = Image.FillMethod.Horizontal;
            _objectiveFill.fillOrigin = 0;
            _objectiveFill.fillAmount = 0f;

            Image timerIcon = UIFactory.IconImage(objectiveCard.transform, "TimerIcon",
                UIIcons.Clock, UIFactory.Blue, 28f);
            UIFactory.Place(timerIcon.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(29f, -160f), new Vector2(28f, 28f));

            _timerText = UIFactory.Text(objectiveCard.transform, "Timer", "2:30",
                27f, UIFactory.Ink, TextAlignmentOptions.Left);
            _timerText.fontStyle = FontStyles.Bold;
            UIFactory.Place(_timerText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(66f, -158f), new Vector2(220f, 34f));

            _hearts = new Image[3];
            for (int i = 0; i < _hearts.Length; i++)
            {
                Image heart = UIFactory.IconImage(objectiveCard.transform, "Heart" + i,
                    UIIcons.Heart, UIFactory.Red, 30f);
                UIFactory.Place(heart.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(30f + i * 38f, -203f), new Vector2(30f, 30f));
                _hearts[i] = heart;
            }

            Image chaosCard = UIFactory.Panel(_safe, "ChaosCard", UIFactory.Card);
            UIFactory.Place(chaosCard.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -24f), new Vector2(660f, 96f));

            TextMeshProUGUI chaosLabel = UIFactory.Text(chaosCard.transform, "ChaosLabel", "CHAOS METER",
                22f, UIFactory.Muted);
            UIFactory.Place(chaosLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -8f), new Vector2(600f, 26f));

            Image bar = UIFactory.ProgressBar(chaosCard.transform, "ChaosBar", new Color(0.88f, 0.84f, 0.76f),
                UIFactory.Orange, out _chaosFill);
            UIFactory.Place(bar.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 14f), new Vector2(612f, 38f));

            Image coinCard = UIFactory.Panel(_safe, "CoinCard", UIFactory.Card);
            UIFactory.Place(coinCard.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-28f, -24f), new Vector2(240f, 62f));

            UIFactory.CircleImage(coinCard.transform, "CoinIcon", UIFactory.Yellow, 38f)
                .rectTransform.anchoredPosition = new Vector2(-82f, 0f);

            _coinsText = UIFactory.Text(coinCard.transform, "Coins", "0", 32f, UIFactory.Ink,
                TextAlignmentOptions.Right);
            UIFactory.Place(_coinsText.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-22f, 0f), new Vector2(160f, 44f));

            Button pauseButton = UIFactory.Button(_safe, "PauseButton", string.Empty, UIFactory.Card,
                UIFactory.Ink, TogglePause, 34f);
            UIFactory.Place(pauseButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-28f, -98f), new Vector2(72f, 72f));
            Image pauseIcon = UIFactory.IconImage(pauseButton.transform, "Icon", UIIcons.Pause,
                UIFactory.Ink, 34f);
            pauseIcon.rectTransform.anchoredPosition = Vector2.zero;

            Button helpButton = UIFactory.Button(_safe, "HelpButton", "?", UIFactory.Card,
                UIFactory.Ink, ToggleHelp, 40f);
            UIFactory.Place(helpButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-110f, -98f), new Vector2(72f, 72f));

            _toastText = UIFactory.Text(_safe, "Toast", string.Empty, 34f, Color.white);
            UIFactory.Place(_toastText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -142f), new Vector2(1000f, 56f));
            _toastText.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.6f);

            Image eliteWarning = UIFactory.Panel(_safe, "EliteWarning",
                new Color(0.72f, 0.12f, 0.1f, 0.94f));
            UIFactory.Place(eliteWarning.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -216f), new Vector2(580f, 54f));
            TextMeshProUGUI eliteLabel = UIFactory.Text(eliteWarning.transform, "Label",
                "!  HEAD KEEPER SPOTTED", 28f, Color.white);
            eliteLabel.fontStyle = FontStyles.Bold;
            eliteLabel.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.65f);
            _eliteWarning = eliteWarning.gameObject;
            _eliteWarningRect = eliteWarning.rectTransform;
            _eliteWarning.SetActive(false);

            _comboBackground = UIFactory.Panel(_safe, "Combo", new Color(1f, 0.549f, 0.259f, 0.95f));
            UIFactory.Place(_comboBackground.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 190f), new Vector2(360f, 74f));
            _comboText = UIFactory.Text(_comboBackground.transform, "ComboLabel", "COMBO x1.5", 36f, Color.white);
            _comboText.rectTransform.offsetMin = Vector2.zero;
            _comboText.rectTransform.offsetMax = Vector2.zero;
            _comboBackground.gameObject.SetActive(false);
        }

        private void BuildTouchControls()
        {
            _leftHanded = IsLeftHanded();

            RectTransform area = UIFactory.CreateRect(_safe, "Joystick");
            _joystickArea = area;
            UIFactory.Place(area, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(58f, 58f), new Vector2(310f, 310f));

            Image background = UIFactory.Panel(area, "Background", new Color(1f, 1f, 1f, 0.22f));
            background.sprite = UIFactory.Circle;
            background.type = Image.Type.Simple;
            background.rectTransform.offsetMin = Vector2.zero;
            background.rectTransform.offsetMax = Vector2.zero;
            background.raycastTarget = true;

            RectTransform handleRect = UIFactory.CreateRect(area, "Handle");
            UIFactory.Place(handleRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(132f, 132f));
            Image handle = handleRect.gameObject.AddComponent<Image>();
            handle.sprite = UIFactory.Circle;
            handle.type = Image.Type.Simple;
            handle.color = new Color(1f, 1f, 1f, 0.75f);
            handle.raycastTarget = false;

            VirtualJoystick joystick = area.gameObject.AddComponent<VirtualJoystick>();
            joystick.Setup(area, handleRect, _canvas, 110f);

            _prankButton = CreateActionButton("PrankButton", "PRANK", UIIcons.Sparkle, UIFactory.Orange,
                new Vector2(1f, 0f), new Vector2(-320f, 255f),
                new Vector2(186f, 186f), () => InputReader.Instance?.QueuePrank(), null);

            CreateActionButton("JumpButton", "JUMP", UIIcons.Jump, UIFactory.Green,
                new Vector2(1f, 0f), new Vector2(-120f, 120f),
                new Vector2(150f, 150f), () => InputReader.Instance?.QueueJump(), null);

            _throwButton = CreateActionButton("ThrowButton", "THROW", UIIcons.Throw, UIFactory.Blue,
                new Vector2(1f, 0f), new Vector2(-135f, 388f),
                new Vector2(128f, 128f), () => InputReader.Instance?.QueueThrow(), null);
            AttachCooldownBar(_throwButton, 86f, 7f);

            _crouchButton = CreateActionButton("CrouchButton", "SNEAK", UIIcons.Sneak, UIFactory.Muted,
                new Vector2(1f, 0f), new Vector2(-492f, 342f),
                new Vector2(122f, 122f), null, held => InputReader.Instance?.SetVirtualCrouch(held));

            _hiddenText = UIFactory.Text(_safe, "Hidden", "HIDDEN", 30f, UIFactory.Blue);
            UIFactory.Place(_hiddenText.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(62f, 388f), new Vector2(220f, 40f));
            _hiddenText.gameObject.SetActive(false);
            _hiddenRect = _hiddenText.rectTransform;

            _layoutBuilt = true;
            ApplyTouchLayout();
        }

        private ActionButtonView CreateActionButton(
            string name,
            string label,
            Sprite icon,
            Color color,
            Vector2 anchor,
            Vector2 position,
            Vector2 size,
            Action pressed,
            Action<bool> held)
        {
            RectTransform rect = UIFactory.CreateRect(_safe, name);
            UIFactory.Place(rect, anchor, new Vector2(0.5f, 0.5f), position, size);

            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = UIFactory.Rounded;
            image.type = Image.Type.Sliced;
            image.color = color;

            ActionButtonView view = new ActionButtonView
            {
                Rect = rect,
                Glow = UIFactory.Panel(rect, "ReadyGlow", new Color(1f, 1f, 1f, 0f))
            };
            view.Glow.sprite = UIFactory.Rounded;
            view.Glow.type = Image.Type.Sliced;
            view.Glow.raycastTarget = false;
            UIFactory.Place(view.Glow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, size + new Vector2(24f, 24f));
            view.Glow.rectTransform.SetAsFirstSibling();
            view.Glow.gameObject.SetActive(false);

            TouchButton touch = rect.gameObject.AddComponent<TouchButton>();
            touch.Configure(image, color);
            view.Touch = touch;

            // Every action press is an accepted input; light haptics make the
            // touch controls feel responsive without adding noise to gameplay.
            touch.Pressed += () => ZooChaos.Utils.Haptics.Light();
            if (pressed != null)
            {
                touch.Pressed += pressed;
            }

            if (held != null)
            {
                touch.HeldChanged += held;
            }

            float iconSize = size.x * 0.52f;
            Image iconImage = UIFactory.IconImage(rect, "Icon", icon, Color.white, iconSize);
            UIFactory.Place(iconImage.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -size.y * 0.37f), new Vector2(iconSize, iconSize));
            view.Icon = iconImage;

            float labelSize = size.x > 170f ? 20f : size.x > 140f ? 17f : 15f;
            TextMeshProUGUI text = UIFactory.Text(rect, "Label", label, labelSize, Color.white);
            text.fontStyle = FontStyles.Bold;
            UIFactory.Place(text.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, size.y * 0.20f), new Vector2(size.x - 12f, labelSize + 10f));
            text.textWrappingMode = TextWrappingModes.NoWrap;
            view.Label = text;

            if (name == "CrouchButton")
            {
                touch.HeldChanged += down =>
                {
                    view.Icon.color = down ? UIFactory.Blue : Color.white;
                    view.Label.color = down ? UIFactory.Blue : Color.white;
                };
            }

            _actionPlacements.Add(new ActionPlacement { Rect = rect, Position = position });
            return view;
        }

        /// <summary>Adds a thin recharge bar at the top edge of an action button.</summary>
        private static void AttachCooldownBar(ActionButtonView view, float width, float height)
        {
            if (view == null)
            {
                return;
            }

            Image track = UIFactory.Panel(view.Rect, "CooldownBar",
                new Color(0f, 0f, 0f, 0.28f));
            UIFactory.Place(track.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -7f), new Vector2(width, height));

            Image fill = UIFactory.Panel(track.transform, "Fill", Color.white);
            RectTransform fillRect = fill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fill.sprite = UIFactory.Circle;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            fill.fillAmount = 1f;

            view.CooldownBar = track.gameObject;
            view.CooldownFill = fill;
            track.gameObject.SetActive(false);
        }

        /// <summary>Repositions the stick, action cluster, and hidden label for the profile's handedness.</summary>
        private void ApplyTouchLayout()
        {
            if (!_layoutBuilt)
            {
                return;
            }

            PlaceMirrored(_joystickArea, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(58f, 58f), _leftHanded);
            PlaceMirrored(_hiddenRect, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(62f, 388f), _leftHanded);

            for (int i = 0; i < _actionPlacements.Count; i++)
            {
                ActionPlacement placement = _actionPlacements[i];
                PlaceMirrored(placement.Rect, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f),
                    placement.Position, _leftHanded);
            }
        }

        private static bool IsLeftHanded()
        {
            GameManager manager = GameManager.Instance;
            return manager != null && manager.Save != null && manager.Save.leftHanded;
        }

        private void BuildPrompt()
        {
            _promptPill = UIFactory.Panel(_safe, "PromptPill", UIFactory.Card);
            UIFactory.Place(_promptPill.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 250f), new Vector2(640f, 76f));
            _promptText = UIFactory.Text(_promptPill.transform, "Prompt", string.Empty, 30f, UIFactory.Ink);
            _promptText.rectTransform.offsetMin = new Vector2(18f, 6f);
            _promptText.rectTransform.offsetMax = new Vector2(-18f, -6f);
            _promptPill.gameObject.SetActive(false);
        }

        private void BuildTutorial()
        {
            if (_level == null || !_level.Definition.isTutorial)
            {
                return;
            }

            Image panel = UIFactory.Panel(_safe, "Tutorial", new Color(1f, 0.788f, 0.235f, 0.97f));
            UIFactory.Place(panel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -360f), new Vector2(960f, 64f));

            // Keep the hint to one line so it never fights with the level banner.
            string hint = string.IsNullOrWhiteSpace(_level.Definition.tutorialHint)
                ? "Drag the left stick, then tap the sparkle button beside a glowing prop."
                : _level.Definition.tutorialHint;
            _tutorialText = UIFactory.Text(panel.transform, "TutorialText", hint, 26f, UIFactory.Ink);
            _tutorialText.textWrappingMode = TextWrappingModes.NoWrap;
            _tutorialText.rectTransform.offsetMin = new Vector2(20f, 8f);
            _tutorialText.rectTransform.offsetMax = new Vector2(-20f, -8f);
            _tutorialPanel = panel.gameObject;
        }

        private void BuildBanner()
        {
            RectTransform root = UIFactory.CreateRect(_safe, "Banner");
            UIFactory.Place(root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 120f), new Vector2(1000f, 200f));
            _bannerGroup = root.gameObject.AddComponent<CanvasGroup>();

            _bannerTitle = UIFactory.Text(root, "Title", "LEVEL", 68f, Color.white);
            UIFactory.Place(_bannerTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -8f), new Vector2(980f, 90f));
            _bannerTitle.fontStyle = FontStyles.Bold;
            _bannerTitle.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.55f);

            _bannerSubtitle = UIFactory.Text(root, "Subtitle", string.Empty, 34f, UIFactory.Yellow);
            UIFactory.Place(_bannerSubtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -98f), new Vector2(980f, 54f));
            _bannerSubtitle.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.55f);
            _bannerGroup.alpha = 0f;
        }

        private void BuildPausePanel()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "PausePanel");
            _pausePanel = backdrop.gameObject;
            UIFactory.Place(backdrop.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(4000f, 3000f));
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.Panel(backdrop.transform, "PauseCard", UIFactory.Card);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(640f, 620f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", "PAUSED", 56f, UIFactory.Ink);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -28f), new Vector2(560f, 70f));

            Button resume = UIFactory.Button(card.transform, "Resume", "RESUME", UIFactory.Green, Color.white,
                () => GameManager.Instance?.Resume());
            UIFactory.Place(resume.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -126f), new Vector2(440f, 82f));

            Button restart = UIFactory.Button(card.transform, "Restart", "RESTART LEVEL", UIFactory.Orange, Color.white,
                RestartLevel);
            UIFactory.Place(restart.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -222f), new Vector2(440f, 82f));

            Button sound = UIFactory.Button(card.transform, "Sound", "SOUND: ON", UIFactory.Blue, Color.white,
                () => ToggleSetting(true), 26f);
            UIFactory.Place(sound.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(-115f, -318f), new Vector2(210f, 70f));
            _soundLabel = sound.GetComponentInChildren<TextMeshProUGUI>();

            Button music = UIFactory.Button(card.transform, "Music", "MUSIC: ON", UIFactory.Blue, Color.white,
                () => ToggleSetting(false), 26f);
            UIFactory.Place(music.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(115f, -318f), new Vector2(210f, 70f));
            _musicLabel = music.GetComponentInChildren<TextMeshProUGUI>();

            Button help = UIFactory.Button(card.transform, "PauseHelp", "HOW TO PLAY", UIFactory.Yellow,
                UIFactory.Ink, () => OpenHelp(true), 28f);
            UIFactory.Place(help.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -398f), new Vector2(440f, 70f));

            Button menu = UIFactory.Button(card.transform, "Menu", "MAIN MENU", UIFactory.Muted, Color.white,
                () => GameManager.Instance?.LoadMainMenu());
            UIFactory.Place(menu.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -482f), new Vector2(440f, 78f));

            _pausePanel.SetActive(false);
        }

        private void BuildHelpPanel()
        {
            _helpPanel = HowToPlayView.Build(_safe, CloseHelp);
        }

        private void ToggleHelp()
        {
            if (_helpPanel == null || _level == null || _level.IsOver)
            {
                return;
            }

            if (_helpPanel.activeSelf)
            {
                CloseHelp();
                return;
            }

            OpenHelp(false);
        }

        private void OpenHelp(bool fromPause)
        {
            if (_helpPanel == null || _level == null || _level.IsOver)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            _helpFromPause = fromPause;
            if (!fromPause && manager.State != GameState.Playing)
            {
                return;
            }

            if (!fromPause)
            {
                manager.Pause();
            }

            if (_pausePanel != null)
            {
                _pausePanel.SetActive(false);
            }

            _helpPanel.SetActive(true);
        }

        private void CloseHelp()
        {
            if (_helpPanel == null)
            {
                return;
            }

            _helpPanel.SetActive(false);
            if (_helpFromPause)
            {
                if (_pausePanel != null)
                {
                    _pausePanel.SetActive(true);
                }
            }
            else
            {
                GameManager.Instance?.Resume();
            }
        }

        private void BuildWinPanel()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "WinPanel");
            _winPanel = backdrop.gameObject;
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.Panel(backdrop.transform, "WinCard", UIFactory.Card);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(820f, 700f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", "LEVEL CLEAR!", 60f, UIFactory.Ink);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -28f), new Vector2(700f, 76f));

            _winStars = new Image[3];
            for (int i = 0; i < _winStars.Length; i++)
            {
                Image star = UIFactory.Diamond(card.transform, "WinStar" + i, new Color(0.8f, 0.78f, 0.72f), 64f);
                UIFactory.Place(star.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2((i - 1) * 96f, -148f), new Vector2(64f, 64f));
                _winStars[i] = star;
            }

            _winScoreText = UIFactory.Text(card.transform, "Score", "Chaos 0", 36f, UIFactory.Ink);
            UIFactory.Place(_winScoreText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -232f), new Vector2(600f, 46f));

            _winCoinsText = UIFactory.Text(card.transform, "Coins", "+0 coins", 34f, UIFactory.Muted);
            UIFactory.Place(_winCoinsText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -288f), new Vector2(600f, 46f));

            _winRulesText = UIFactory.Text(card.transform, "StarRules", string.Empty, 22f, UIFactory.Muted);
            UIFactory.Place(_winRulesText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -328f), new Vector2(740f, 34f));
            _winRulesText.textWrappingMode = TextWrappingModes.NoWrap;

            _winDailyText = UIFactory.Text(card.transform, "DailyResult", string.Empty, 23f,
                new Color(0.13f, 0.43f, 0.31f));
            UIFactory.Place(_winDailyText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -360f), new Vector2(760f, 58f));
            _winDailyText.fontStyle = FontStyles.Bold;

            Button next = UIFactory.Button(card.transform, "Next", "NEXT LEVEL", UIFactory.Green, Color.white,
                () => _level?.LoadNextLevel());
            UIFactory.Place(next.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -428f), new Vector2(480f, 84f));

            Button replay = UIFactory.Button(card.transform, "Replay", "REPLAY", UIFactory.Orange, Color.white,
                RestartLevel);
            UIFactory.Place(replay.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(-122f, -532f), new Vector2(232f, 74f));

            Button menu = UIFactory.Button(card.transform, "Menu", "MENU", UIFactory.Muted, Color.white,
                () => GameManager.Instance?.LoadMainMenu());
            UIFactory.Place(menu.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(122f, -532f), new Vector2(232f, 74f));

            _winPanel.SetActive(false);
        }

        private void BuildLosePanel()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "LosePanel");
            _losePanel = backdrop.gameObject;
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.Panel(backdrop.transform, "LoseCard", UIFactory.Card);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(760f, 560f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", "BUSTED!", 62f, UIFactory.Red);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -34f), new Vector2(600f, 80f));

            _loseText = UIFactory.Text(card.transform, "Body",
                "The zookeepers sent you back to the trees.\nTry a quieter route!", 30f, UIFactory.Muted);
            UIFactory.Place(_loseText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -160f), new Vector2(620f, 130f));

            _loseDailyText = UIFactory.Text(card.transform, "DailyResult", string.Empty, 23f,
                new Color(0.13f, 0.43f, 0.31f));
            UIFactory.Place(_loseDailyText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -304f), new Vector2(700f, 58f));
            _loseDailyText.fontStyle = FontStyles.Bold;

            Button retry = UIFactory.Button(card.transform, "Retry", "TRY AGAIN", UIFactory.Green, Color.white,
                RestartLevel);
            UIFactory.Place(retry.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -388f), new Vector2(460f, 84f));

            Button menu = UIFactory.Button(card.transform, "Menu", "MAIN MENU", UIFactory.Muted, Color.white,
                () => GameManager.Instance?.LoadMainMenu());
            UIFactory.Place(menu.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -488f), new Vector2(460f, 74f));

            _losePanel.SetActive(false);
        }

        private void RestartLevel()
        {
            Time.timeScale = 1f;
            if (_level != null)
            {
                _level.Restart();
                return;
            }

            GameManager.Instance?.RestartLevel();
        }

        private void ToggleSetting(bool sound)
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            if (sound)
            {
                manager.Save.soundEnabled = !manager.Save.soundEnabled;
                AudioManager.Instance?.SetSfxEnabled(manager.Save.soundEnabled);
            }
            else
            {
                manager.Save.musicEnabled = !manager.Save.musicEnabled;
                AudioManager.Instance?.SetMusicEnabled(manager.Save.musicEnabled);
            }

            manager.SaveNow();
            RefreshSettingLabels();
        }

        private void RefreshSettingLabels()
        {
            SaveSystem.SaveData save = GameManager.Instance?.Save;
            if (save == null)
            {
                return;
            }

            if (_soundLabel != null)
            {
                _soundLabel.text = "SOUND: " + (save.soundEnabled ? "ON" : "OFF");
            }

            if (_musicLabel != null)
            {
                _musicLabel.text = "MUSIC: " + (save.musicEnabled ? "ON" : "OFF");
            }
        }

        /// <summary>Updates the contextual interaction prompt.</summary>
        public void SetPrompt(string prompt)
        {
            if (_promptText == null || prompt == _lastPrompt)
            {
                return;
            }

            _lastPrompt = prompt;
            _promptText.text = string.IsNullOrEmpty(prompt) ? string.Empty : prompt;
            if (_promptPill != null)
            {
                _promptPill.gameObject.SetActive(!string.IsNullOrEmpty(prompt));
            }
        }

        /// <summary>Shows the translucent level title card.</summary>
        public void ShowBanner(string title, string subtitle)
        {
            if (_bannerTitle == null)
            {
                return;
            }

            _bannerTitle.text = title;
            _bannerSubtitle.text = subtitle;
            _bannerTimer = 3.4f;
            _bannerGroup.alpha = 1f;
        }

        /// <summary>
        /// Shows a prank toast, spawns the world-anchored "+chaos" popup at the
        /// pranked prop, and refreshes/punches the combo badge.
        /// </summary>
        public void ShowPrank(PrankType type, float multiplier, int chaos, Vector3 worldPosition)
        {
            ShowToast($"{Label(type)}  +{chaos} chaos");
            SpawnFloatingChaos(chaos, multiplier, worldPosition);

            if (multiplier > 1.05f)
            {
                _comboText.text = $"COMBO x{multiplier:0.00}";
                _comboTimer = 2.2f;
                _comboBackground.gameObject.SetActive(true);
                _comboPunch = ComboPunchDuration;
            }
        }

        /// <summary>
        /// Announces a chain reaction in the HUD. Called once per hop with the
        /// cumulative number of chained props.
        /// </summary>
        public void ShowChain(int length)
        {
            if (length <= 0)
            {
                return;
            }

            int bonusPercent = Mathf.RoundToInt(PrankChainRules.ChaosBonus * 100f);
            ShowToast($"CHAIN x{length}  ·  +{bonusPercent}% chaos");
        }

        /// <summary>
        /// Spawns a short-lived popup in the HUD layer. The world position is
        /// kept so the label stays anchored to the prop while it rises.
        /// </summary>
        private void SpawnFloatingChaos(int chaos, float multiplier, Vector3 worldPosition)
        {
            if (_safe == null)
            {
                return;
            }

            string label = multiplier > 1.05f
                ? $"+{chaos} x{multiplier:0.##}"
                : $"+{chaos}";

            TextMeshProUGUI text = UIFactory.Text(_safe, "ChaosPopup", label, 44f, UIFactory.Yellow);
            text.fontStyle = FontStyles.Bold;
            text.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            text.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            text.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            text.rectTransform.sizeDelta = new Vector2(360f, 74f);
            text.gameObject.AddComponent<Outline>().effectColor = new Color(0.08f, 0.05f, 0f, 0.8f);

            FloatingChaos item = new FloatingChaos { Text = text, World = worldPosition, Age = 0f };
            _floatingChaos.Add(item);
            PositionFloatingChaos(item);
        }

        private void PositionFloatingChaos(FloatingChaos item)
        {
            Camera camera = ThirdPersonCamera.Instance != null
                ? ThirdPersonCamera.Instance.Camera
                : Camera.main;

            if (camera == null || item.Text == null)
            {
                return;
            }

            Vector3 world = item.World + Vector3.up * (0.45f + item.Age * 1.7f);
            Vector3 screen = camera.WorldToScreenPoint(world);
            if (screen.z <= 0f)
            {
                item.Text.gameObject.SetActive(false);
                return;
            }

            item.Text.gameObject.SetActive(true);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _safe, screen, null, out Vector2 local))
            {
                item.Text.rectTransform.anchoredPosition = local;
            }
        }

        private void UpdateFloatingChaos(float deltaTime)
        {
            for (int i = _floatingChaos.Count - 1; i >= 0; i--)
            {
                FloatingChaos item = _floatingChaos[i];
                item.Age += deltaTime;

                if (item.Text == null || item.Age >= FloatingChaosLifetime)
                {
                    if (item.Text != null)
                    {
                        Destroy(item.Text.gameObject);
                    }

                    _floatingChaos.RemoveAt(i);
                    continue;
                }

                float t = item.Age / FloatingChaosLifetime;
                Color color = item.Text.color;
                float alpha = t < 0.55f ? 1f : 1f - (t - 0.55f) / 0.45f;
                item.Text.color = new Color(color.r, color.g, color.b, Mathf.Clamp01(alpha));

                float pop = t < 0.2f ? Mathf.Lerp(1.35f, 1f, t / 0.2f) : 1f;
                item.Text.rectTransform.localScale = Vector3.one * pop;

                PositionFloatingChaos(item);
            }
        }

        /// <summary>Shows the Golden Banana pickup toast.</summary>
        public void ShowGoldenBanana()
        {
            ShowToast("Golden Banana found!");
        }

        /// <summary>Warns that the goat thief noticed the monkey.</summary>
        public void ShowGoatWarning()
        {
            ShowToast("Goat thief! Prank it to make it drop your coins.");
        }

        /// <summary>Announces a theft and keeps the "!" telegraph alive briefly.</summary>
        public void ShowGoatTheft(int coins)
        {
            ShowToast($"Goat thief stole {coins} coins! Prank it!");
        }

        /// <summary>Announces coins the goat dropped after being startled.</summary>
        public void ShowGoatDrop(int coins)
        {
            ShowToast($"Goat dropped {coins} coins!");
        }

        /// <summary>Current marker visibility, exposed for PlayMode verification.</summary>
        public bool GoatMarkerVisible => _goatMarker != null && _goatMarker.gameObject.activeSelf;

        /// <summary>True while the persistent elite warning is on screen.</summary>
        public bool EliteWarningVisible => _eliteWarning != null && _eliteWarning.activeSelf;

        /// <summary>
        /// Persistent "!" warning shown while a Head Keeper can see the monkey.
        /// Unlike a toast it stays up until the keeper loses sight.
        /// </summary>
        public void SetEliteWarning(bool visible)
        {
            if (_eliteWarning != null && _eliteWarning.activeSelf != visible)
            {
                _eliteWarning.SetActive(visible);
            }
        }

        /// <summary>
        /// Anchors the floating "!" over the goat while it approaches or has just
        /// stolen. Pass false to hide it.
        /// </summary>
        public void SetGoatMarker(Vector3 worldPosition, bool visible)
        {
            _goatMarkerWorld = worldPosition;
            _goatMarkerVisible = visible;

            if (visible && _goatMarker == null)
            {
                BuildGoatMarker();
            }

            if (_goatMarker != null)
            {
                _goatMarker.gameObject.SetActive(visible);
            }
        }

        private void BuildGoatMarker()
        {
            if (_safe == null)
            {
                return;
            }

            _goatMarker = UIFactory.Text(_safe, "GoatMarker", "!", 76f, new Color(1f, 0.3f, 0.22f));
            _goatMarker.fontStyle = FontStyles.Bold;
            _goatMarker.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            _goatMarker.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            _goatMarker.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            _goatMarker.rectTransform.sizeDelta = new Vector2(90f, 90f);
            _goatMarker.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.8f);
        }

        private void UpdateGoatMarker()
        {
            if (_goatMarker == null || !_goatMarkerVisible)
            {
                return;
            }

            Camera camera = ThirdPersonCamera.Instance != null
                ? ThirdPersonCamera.Instance.Camera
                : Camera.main;
            if (camera == null)
            {
                return;
            }

            Vector3 screen = camera.WorldToScreenPoint(_goatMarkerWorld);
            if (screen.z <= 0f)
            {
                _goatMarker.gameObject.SetActive(false);
                return;
            }

            _goatMarker.gameObject.SetActive(true);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _safe, screen, null, out Vector2 local))
            {
                _goatMarker.rectTransform.anchoredPosition = local;
            }

            bool reduceMotion = GameManager.Instance != null &&
                                GameManager.Instance.Save != null &&
                                GameManager.Instance.Save.reduceMotion;
            float pulse = reduceMotion ? 1f : 1f + Mathf.Sin(Time.unscaledTime * 9f) * 0.08f;
            _goatMarker.rectTransform.localScale = Vector3.one * pulse;
        }

        /// <summary>Current toast line; exposed for PlayMode verification.</summary>
        public string ToastText => _toastText != null ? _toastText.text : null;

        /// <summary>Shows the caught message and a negative tone toast.</summary>
        public void ShowCaught(string message)
        {
            ShowToast(message);
        }

        /// <summary>Shows the win modal with star results.</summary>
        public void ShowWin(int stars, int chaos, int coins, int caught)
        {
            _winScoreText.text = $"Chaos score  {chaos}";
            _winCoinsText.text = $"+{coins} coins  ·  caught {caught}x";
            if (_winRulesText != null && _level != null && _level.Definition != null)
            {
                _winRulesText.text = LevelProgress.StarRuleText(
                    _level.Definition.star2Chaos, _level.Definition.star3Chaos);
            }

            for (int i = 0; i < _winStars.Length; i++)
            {
                _winStars[i].color = i < stars ? UIFactory.Yellow : new Color(0.8f, 0.78f, 0.72f);
            }

            UpdateDailyResultText(_winDailyText, true);
            _winPanel.SetActive(true);
            _pausePanel.SetActive(false);
            _toastText.text = string.Empty;
        }

        /// <summary>Shows the lose modal.</summary>
        public void ShowLose(int chaos, string progress)
        {
            _loseText.text = $"{progress}\nThe zookeepers sent you back to the trees.";
            UpdateDailyResultText(_loseDailyText, false);
            _losePanel.SetActive(true);
            _pausePanel.SetActive(false);
            _toastText.text = string.Empty;
        }

        /// <summary>
        /// Adds the daily outcome and updated streak to the result modal. Regular
        /// levels hide the extra line entirely.
        /// </summary>
        private void UpdateDailyResultText(TextMeshProUGUI text, bool won)
        {
            if (text == null)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            bool daily = manager != null && manager.IsDailyRun && manager.LastDailyResult.IsDailyRun;
            text.gameObject.SetActive(daily);
            if (!daily)
            {
                text.text = string.Empty;
                return;
            }

            DailyRunResult result = manager.LastDailyResult;
            if (won && result.Rewarded)
            {
                text.text = $"DAILY CLEARED  ·  +{result.BonusCoins} BONUS COINS  ·  " +
                            $"STREAK {result.Streak}  ·  BEST {result.Best}";
                return;
            }

            bool alreadyRewarded = DailyChallengeProgress.HasRewardedToday(
                manager.Save, DateTime.UtcNow);
            if (alreadyRewarded)
            {
                text.text = $"DAILY REPLAY  ·  REWARD ALREADY CLAIMED TODAY  ·  STREAK {result.Streak}";
            }
            else
            {
                text.text = $"DAILY FAILED  ·  RETRY TO CLAIM TODAY'S REWARD  ·  STREAK {result.Streak}";
            }
        }

        private void ShowToast(string message)
        {
            _toastText.text = message;
            _toastTimer = 2.4f;
        }

        private void Update()
        {
            if (_level == null)
            {
                return;
            }

            float deltaTime = Time.unscaledDeltaTime;

            bool leftHanded = IsLeftHanded();
            if (leftHanded != _leftHanded)
            {
                _leftHanded = leftHanded;
                ApplyTouchLayout();
            }

            if (_tour == null && InputReader.Instance != null && InputReader.Instance.PausePressed &&
                !_level.IsOver && _pausePanel != null)
            {
                TogglePause();
            }

            UpdateHudValues();
            UpdateActionFeedback(deltaTime);
            UpdateTransient(deltaTime);
            UpdateGoatMarker();
            UpdateEliteWarning();
        }

        private void UpdateEliteWarning()
        {
            if (_eliteWarning == null || !_eliteWarning.activeSelf || _eliteWarningRect == null)
            {
                return;
            }

            bool reduceMotion = GameManager.Instance != null &&
                                GameManager.Instance.Save != null &&
                                GameManager.Instance.Save.reduceMotion;
            float pulse = reduceMotion ? 1f : 1f + Mathf.Sin(Time.unscaledTime * 7f) * 0.035f;
            _eliteWarningRect.localScale = Vector3.one * pulse;
        }

        private void UpdateHudValues()
        {
            if (_level.Chaos != null)
            {
                _chaosFill.fillAmount = Mathf.Clamp01(_level.Chaos.Value / _chaosTarget);
            }

            string timer = FormatTime(_level.TimeLeft);
            if (_timerText != null && timer != _lastTimer)
            {
                _lastTimer = timer;
                _timerText.text = timer;
            }

            if (_timerText != null)
            {
                bool urgent = _level.TimeLeft <= 30f && !_level.IsOver;
                bool reduceMotion = GameManager.Instance != null &&
                                    GameManager.Instance.Save != null &&
                                    GameManager.Instance.Save.reduceMotion;
                float pulse = urgent && !reduceMotion
                    ? 0.82f + Mathf.PingPong(Time.unscaledTime * 1.7f, 0.18f)
                    : 1f;
                _timerText.color = urgent ? UIFactory.Red : UIFactory.Ink;
                _timerText.alpha = pulse;
            }

            string summary = _level.Objective.Summary();
            if (_objectiveText != null && summary != _lastSummary)
            {
                _lastSummary = summary;
                _objectiveText.text = _level.Definition.ObjectiveSummary();
                _progressText.text = summary;
            }

            if (_objectiveFill != null)
            {
                _objectiveFill.fillAmount = Mathf.Clamp01(_level.Objective.Progress01);
                bool complete = _level.Objective.IsComplete;
                if (complete != _objectiveComplete)
                {
                    _objectiveComplete = complete;
                    _objectiveFill.color = complete ? UIFactory.Yellow : UIFactory.Green;
                    if (_progressIcon != null)
                    {
                        _progressIcon.color = complete ? UIFactory.Yellow : UIFactory.Green;
                    }
                }
            }

            int coins = GameManager.Instance != null ? GameManager.Instance.Coins : _level.LevelCoins;
            if (_coinsText != null && coins != _lastCoins)
            {
                _lastCoins = coins;
                _coinsText.text = coins.ToString();
            }

            if (_hearts != null)
            {
                if (_lastLives >= 0 && _level.Lives < _lastLives)
                {
                    _heartPunch = 1f;
                    _heartPunchIndex = Mathf.Clamp(_level.Lives, 0, _hearts.Length - 1);
                }

                _lastLives = _level.Lives;
                _heartPunch = Mathf.Max(0f, _heartPunch - Time.unscaledDeltaTime * 3.2f);

                for (int i = 0; i < _hearts.Length; i++)
                {
                    _hearts[i].color = i < _level.Lives ? UIFactory.Red : new Color(0.8f, 0.78f, 0.72f, 0.6f);
                    float punch = i == _heartPunchIndex ? 1f + Mathf.Sin(_heartPunch * Mathf.PI) * 0.45f : 1f;
                    _hearts[i].rectTransform.localScale = Vector3.one * punch;
                }
            }

            if (_hiddenText != null)
            {
                _hiddenText.gameObject.SetActive(_level.Player != null && _level.Player.IsHidden);
            }

            if (_tutorialPanel != null && _tutorialTimer > 0f)
            {
                _tutorialTimer -= Time.unscaledDeltaTime;
                if (_tutorialTimer <= 0f)
                {
                    _tutorialPanel.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Keeps the touch actions readable: PRANK glows near a ready prop, THROW
        /// drains and refills a recharge bar, and SNEAK tints while held.
        /// </summary>
        private void UpdateActionFeedback(float deltaTime)
        {
            MonkeyController player = _level != null ? _level.Player : null;
            if (player == null)
            {
                return;
            }

            _prankScanTimer -= deltaTime;
            if (_prankScanTimer <= 0f)
            {
                _prankScanTimer = 0.1f;
                float range = player.Config != null ? player.Config.interactRange : 2.5f;
                _prankReady = PrankTarget.TryFindNearest(player.Position, range, out _);
            }

            if (_prankButton != null && _prankButton.Glow != null)
            {
                bool show = _prankReady && !_level.IsOver;
                if (_prankButton.Glow.gameObject.activeSelf != show)
                {
                    _prankButton.Glow.gameObject.SetActive(show);
                }

                if (show)
                {
                    bool reduceMotion = GameManager.Instance != null &&
                                        GameManager.Instance.Save != null &&
                                        GameManager.Instance.Save.reduceMotion;
                    float pulse = reduceMotion
                        ? 0.34f
                        : 0.26f + Mathf.PingPong(Time.unscaledTime * 0.9f, 0.22f);
                    _prankButton.Glow.color = new Color(1f, 0.78f, 0.28f, pulse);
                }
            }

            if (_throwButton != null)
            {
                float ready = player.ThrowReady01;
                bool cooling = ready < 0.999f;
                if (_throwButton.CooldownBar != null &&
                    _throwButton.CooldownBar.activeSelf != cooling)
                {
                    _throwButton.CooldownBar.SetActive(cooling);
                }

                if (_throwButton.CooldownFill != null)
                {
                    _throwButton.CooldownFill.fillAmount = ready;
                }

                if (_throwButton.Icon != null)
                {
                    _throwButton.Icon.color = new Color(1f, 1f, 1f, cooling ? 0.55f + ready * 0.45f : 1f);
                }
            }

            // Mirror the real crouch/hidden state, not just the pointer hold, so
            // gamepad or keyboard crouching lights the touch button too.
            if (_crouchButton != null)
            {
                bool crouched = player.Visibility <= 0.5f;
                if (_crouchButton.Icon != null)
                {
                    _crouchButton.Icon.color = crouched ? UIFactory.Blue : Color.white;
                }

                if (_crouchButton.Label != null)
                {
                    _crouchButton.Label.color = crouched ? UIFactory.Blue : Color.white;
                }
            }
        }

        private void UpdateTransient(float deltaTime)
        {
            if (_toastTimer > 0f)
            {
                _toastTimer -= deltaTime;
                float alpha = Mathf.Clamp01(_toastTimer / 0.5f);
                Color color = _toastText.color;
                color.a = alpha;
                _toastText.color = color;
                if (_toastTimer <= 0f)
                {
                    _toastText.text = string.Empty;
                }
            }

            if (_bannerTimer > 0f)
            {
                _bannerTimer -= deltaTime;
                _bannerGroup.alpha = Mathf.Clamp01(_bannerTimer / 0.9f);
            }

            if (_comboTimer > 0f)
            {
                _comboTimer -= deltaTime;
                if (_comboTimer <= 0f)
                {
                    _comboTimer = 0f;
                    _comboPunch = 0f;
                    _comboBackground.gameObject.SetActive(false);
                    _comboBackground.rectTransform.localScale = Vector3.one;
                }
                else
                {
                    float pop = 1f + Mathf.Sin(Time.unscaledTime * 10f) * 0.03f * Mathf.Clamp01(_comboTimer);
                    float punch = 1f;
                    if (_comboPunch > 0f)
                    {
                        _comboPunch = Mathf.Max(0f, _comboPunch - deltaTime);
                        punch = 1f + Mathf.Sin((_comboPunch / ComboPunchDuration) * Mathf.PI) * 0.34f;
                    }

                    _comboBackground.rectTransform.localScale = Vector3.one * (pop * punch);
                }
            }

            UpdateFloatingChaos(deltaTime);
        }

        private void TogglePause()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || _level == null || _level.IsOver)
            {
                return;
            }

            if (manager.State == GameState.Paused)
            {
                manager.Resume();
                _pausePanel.SetActive(false);
                return;
            }

            if (manager.State != GameState.Playing)
            {
                return;
            }

            manager.Pause();
            _pausePanel.SetActive(true);
            RefreshSettingLabels();
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return $"{total / 60}:{total % 60:00}";
        }

        private static string Label(PrankType type)
        {
            switch (type)
            {
                case PrankType.BananaPeel:
                    return "Banana peel!";
                case PrankType.SignSwap:
                    return "Sign swapped!";
                case PrankType.WaterSplash:
                    return "Big splash!";
                case PrankType.FakeSnake:
                    return "Sneaky snake!";
                case PrankType.NoiseMaker:
                    return "HONK!";
                case PrankType.BucketDrop:
                    return "Bucket drop!";
                case PrankType.WhoopeeCushion:
                    return "Whoopee!";
                case PrankType.FoodCartTip:
                    return "Cart tipped!";
                case PrankType.Sprinkler:
                    return "Sprinkler on!";
                default:
                    return "Pop pop!";
            }
        }
    }
}

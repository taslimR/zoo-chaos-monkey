using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZooChaos.AI;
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
        private TextMeshProUGUI _winBreakdownText;
        private TextMeshProUGUI _winBananaText;
        private TextMeshProUGUI _winSummaryText;
        private TextMeshProUGUI _winBestBadge;
        private TextMeshProUGUI _winMasteredBadge;
        private TextMeshProUGUI _winDailyText;
        private TextMeshProUGUI _winLevelName;
        private TextMeshProUGUI _winMasteryText;
        private TextMeshProUGUI _loseText;
        private TextMeshProUGUI _loseTipText;
        private TextMeshProUGUI _loseSummaryText;
        private TextMeshProUGUI _loseDailyText;
        private TextMeshProUGUI _soundLabel;
        private TextMeshProUGUI _musicLabel;
        private TextMeshProUGUI _levelChipText;
        private TextMeshProUGUI _questObjectiveText;
        private TextMeshProUGUI _questRewardText;
        private TextMeshProUGUI _questProgressText;
        private TextMeshProUGUI _chaosGoalText;
        private TextMeshProUGUI _threatBadgeText;
        private TextMeshProUGUI _moveLabel;
        private TextMeshProUGUI _adTransparencyText;
        private GameObject _bananaHint;
        private TextMeshProUGUI _bananaHintText;
        private Image _bananaHintArrow;
        private float _bananaHintTimer;
        private float _threatTimer;
        private ThreatIndicatorView[] _threatIndicators;

        private Image _chaosFill;
        private Image _promptPill;
        private RectTransform _coinPillRect;
        private Image _comboBackground;
        private Image[] _hearts;
        private Image[] _heartCrosses;
        private Image[] _winStars;
        private Image[] _winStarChecks;
        private Image _winPhoto;
        private Image _winMasteryFill;
        private RectTransform _winCardRect;
        private RectTransform _winReplayRect;
        private RectTransform _winMenuRect;
        private Button _winDoubleCoinsButton;
        private GameObject _winBestSticker;
        private GameObject _winMasteredSticker;
        private GameObject _loseReviveButton;
        private RectTransform _loseRetryRect;
        private RectTransform _loseMenuRect;
        private RectTransform _winConfettiRoot;
        private Coroutine _confettiRoutine;
        private ResultPhoto _resultPhoto;
        private readonly ResultRules _resultRules = new ResultRules();
        private int _doubleCoinsBase;
        private int _winSerial;
        private Image _objectiveFill;
        private Image _questProgressFill;
        private Image _threatBadgeFill;
        private CanvasGroup _bannerGroup;
        private GameObject _pausePanel;
        private GameObject _winPanel;
        private GameObject _losePanel;
        private GameObject _helpPanel;
        private GameObject _reviewPanel;
        private RectTransform _reviewCardRect;
        private bool _reviewPromptQueued;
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
        private int _lastLives = -1;
        private bool _objectiveComplete;
        private bool _threatBadgeAlert;

        private RectTransform _joystickArea;
        private RectTransform _hiddenRect;
        private VirtualJoystick _joystick;
        private readonly List<ActionPlacement> _actionPlacements = new List<ActionPlacement>();
        private bool _leftHanded;
        private bool _layoutBuilt;
        private bool _briefingShownThisEntry;
        private float _clusterScale = 1f;
        private Vector2 _lastSafeSize;
        private bool _hasSafeSize;

        private int _lastTimerSecond = -1;
        private int _lastPranks = -1;
        private int _lastFocusPranks = -1;
        private int _lastCollected = -1;
        private int _lastTargetPranks = -1;
        private int _lastFocusTarget = -1;
        private int _lastCollectTarget = -1;
        private const float FloatingChaosLifetime = 0.8f;
        private readonly List<FloatingChaos> _floatingChaos = new List<FloatingChaos>();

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
            public Vector2 Size;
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

        /// <summary>One pooled keeper cue: an on-screen ring or an edge arrow.</summary>
        private sealed class ThreatIndicatorView
        {
            public GameObject Root;
            public RectTransform Rect;
            public Image Ring;
            public TextMeshProUGUI Mark;
            public Image Arrow;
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
            bool leftHanded,
            Vector2? sizeDelta = null)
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
            if (sizeDelta.HasValue)
            {
                rect.sizeDelta = sizeDelta.Value;
            }
        }

        private float _toastTimer;
        private float _bannerTimer;
        private float _comboTimer;
        private float _tutorialTimer = 14f;
        private string _lastPrompt;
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
            BuildBananaCompass();
            BuildThreatIndicators();
            BuildTouchControls();
            BuildPrompt();
            BuildTutorial();
            BuildBanner();
            BuildPausePanel();
            BuildHelpPanel();
            BuildWinPanel();
            BuildLosePanel();
            BuildReviewPanel();
            ApplyResponsiveLayout();

            SetPrompt(string.Empty);
            ShowBanner(level.Definition.displayName, level.Definition.ObjectiveSummary());
            RefreshSettingLabels();
        }

        /// <summary>True when the pre-level briefing has been offered this entry.</summary>
        public bool BriefingShownThisEntry => _briefingShownThisEntry;

        /// <summary>The contextual pill text currently on screen, or empty.</summary>
        public string CurrentPrompt => _lastPrompt;

        /// <summary>Stars earned by the most recent win, exposed for tests.</summary>
        public int LastWinStars { get; private set; }

        /// <summary>The last captured polaroid photo, or null when unavailable.</summary>
        public Sprite ResultPhotoSprite => _winPhoto != null ? _winPhoto.sprite : null;

        /// <summary>True when the optional rewarded button is on the win card.</summary>
        public bool DoubleCoinsVisible =>
            _winDoubleCoinsButton != null && _winDoubleCoinsButton.gameObject.activeSelf;

        /// <summary>True when the reserved revive slot is visible on the lose card.</summary>
        public bool ReviveVisible => _loseReviveButton != null && _loseReviveButton.activeSelf;

        /// <summary>True while the neutral one-time review card is on screen.</summary>
        public bool ReviewPromptVisible => _reviewPanel != null && _reviewPanel.activeSelf;

        /// <summary>
        /// Shows the VS briefing before play. A first-run tour takes priority
        /// because the tour already pauses the level and teaches the controls.
        /// </summary>
        public LevelBriefing TryShowBriefing()
        {
            if (_level == null || _level.Definition == null)
            {
                return null;
            }

            ZooChaos.SaveSystem.SaveData save = GameManager.Instance?.Save;
            bool tourWillShow = GuidedTour.ShouldShow(save);
            if (!LevelBriefing.ShouldShow(tourWillShow, _briefingShownThisEntry))
            {
                return null;
            }

            _briefingShownThisEntry = true;
            return LevelBriefing.Show(_level.Definition, HandleBriefingDismissed);
        }

        private void HandleBriefingDismissed()
        {
            // The intro banner runs on unscaled time and expires behind the
            // paused card, so show the level title again before play resumes.
            if (_level != null && _level.Definition != null)
            {
                ShowBanner(_level.Definition.displayName, _level.Definition.ObjectiveSummary());
            }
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
            BuildPauseRail();
            BuildObjectiveRibbon();
            BuildQuestCard();
            BuildChaosMeter();
            BuildComboRibbon();
            BuildTopTransient();
        }

        /// <summary>
        /// Top-left corner group: pause, help, coin pill, level chip, and lives.
        /// One job per corner keeps the HUD readable at every aspect ratio.
        /// </summary>
        private void BuildPauseRail()
        {
            Button pauseButton = UIFactory.IconButton(_safe, "PauseButton", UIIcons.Pause,
                TogglePause, 72f);
            UIFactory.Place(pauseButton.GetComponent<RectTransform>(), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(28f, -24f), new Vector2(72f, 72f));

            Button helpButton = UIFactory.GlossyButton(_safe, "HelpButton", "?",
                UITheme.Banana, UITheme.Ink, ToggleHelp, new Vector2(72f, 72f));
            UIFactory.Place(helpButton.GetComponent<RectTransform>(), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(108f, -24f), new Vector2(72f, 72f));

            Image coinPill = UIFactory.ChunkyPanel(_safe, "CoinCard", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusMedium);
            UIFactory.Place(coinPill.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(188f, -24f), new Vector2(250f, 62f));
            _coinPillRect = coinPill.rectTransform;

            Image banana = UIFactory.IconImage(coinPill.transform, "CoinIcon", UIIcons.Banana,
                UITheme.Banana, 40f);
            UIFactory.Place(banana.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(16f, 0f), new Vector2(40f, 40f));

            _coinsText = UIFactory.Text(coinPill.transform, "Coins", "0", 30f, UITheme.Ink,
                TextAlignmentOptions.Right);
            _coinsText.fontStyle = FontStyles.Bold;
            _coinsText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_coinsText.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-18f, 0f), new Vector2(170f, 40f));
            _coinsText.gameObject.AddComponent<UiMotionRunner>();

            Image levelChip = UIFactory.ChunkyPanel(_safe, "LevelChip", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusSmall);
            UIFactory.Place(levelChip.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(28f, -104f), new Vector2(380f, 44f));

            Image levelIcon = UIFactory.IconImage(levelChip.transform, "Icon", UIIcons.Target,
                UITheme.Tangerine, 26f);
            UIFactory.Place(levelIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(14f, 0f), new Vector2(26f, 26f));

            LevelDefinition definition = _level != null ? _level.Definition : null;
            string levelTitle = definition != null
                ? UiStrings.ContinueTitle(definition.levelNumber, definition.displayName)
                : "LEVEL 1";
            _levelChipText = UIFactory.Text(levelChip.transform, "LevelTitle", levelTitle,
                22f, UITheme.Ink, TextAlignmentOptions.Left);
            _levelChipText.fontStyle = FontStyles.Bold;
            _levelChipText.enableAutoSizing = true;
            _levelChipText.fontSizeMin = 16f;
            _levelChipText.fontSizeMax = 22f;
            _levelChipText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_levelChipText.rectTransform, new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f), new Vector2(50f, 0f), new Vector2(316f, 32f));

            Image heartsCard = UIFactory.ChunkyPanel(_safe, "HeartsCard", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusSmall);
            UIFactory.Place(heartsCard.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(28f, -158f), new Vector2(172f, 54f));

            _hearts = new Image[3];
            _heartCrosses = new Image[3];
            for (int i = 0; i < _hearts.Length; i++)
            {
                Image heart = UIFactory.IconImage(heartsCard.transform, "Heart" + i,
                    UIIcons.Heart, UITheme.Berry, 34f);
                UIFactory.Place(heart.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(32f + i * 54f, 0f), new Vector2(34f, 34f));

                Outline outline = heart.gameObject.AddComponent<Outline>();
                outline.effectColor = UITheme.Outline;
                outline.effectDistance = new Vector2(2f, -2f);
                outline.useGraphicAlpha = true;

                heart.gameObject.AddComponent<UiMotionRunner>();
                _hearts[i] = heart;

                Image cross = UIFactory.IconImage(heartsCard.transform, "HeartCross" + i,
                    UIIcons.Cross, UITheme.Ink, 20f);
                UIFactory.Place(cross.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(32f + i * 54f, 0f), new Vector2(20f, 20f));
                cross.gameObject.SetActive(false);
                _heartCrosses[i] = cross;
            }
        }

        /// <summary>
        /// Top-centre mission ribbon with the objective, timer, and a thin
        /// progress bar. The timer turns red and pulses under 30 seconds.
        /// </summary>
        private void BuildObjectiveRibbon()
        {
            Image ribbon = UIFactory.ChunkyPanel(_safe, "ObjectiveRibbon", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusMedium);
            UIFactory.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -24f), new Vector2(620f, 84f));
            AddRibbonFold(ribbon.transform, -306f);
            AddRibbonFold(ribbon.transform, 306f);

            // The fold wraps 45px into the ribbon at each end, so every piece
            // of copy starts past it instead of running underneath.
            Image missionIcon = UIFactory.IconImage(ribbon.transform, "MissionIcon",
                UIIcons.Target, UITheme.Tangerine, 22f);
            UIFactory.Place(missionIcon.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(58f, -10f), new Vector2(22f, 22f));

            TextMeshProUGUI heading = UIFactory.Text(ribbon.transform, "Heading",
                UiStrings.Mission, 18f, UITheme.Muted, TextAlignmentOptions.Left);
            heading.fontStyle = FontStyles.Bold;
            UIFactory.Place(heading.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(88f, -8f), new Vector2(200f, 24f));

            Image timerIcon = UIFactory.IconImage(ribbon.transform, "TimerIcon",
                UIIcons.Clock, UITheme.Sky, 24f);
            UIFactory.Place(timerIcon.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(466f, -8f), new Vector2(24f, 24f));

            _timerText = UIFactory.Text(ribbon.transform, "Timer", "2:30",
                26f, UIFactory.Ink, TextAlignmentOptions.Left);
            _timerText.fontStyle = FontStyles.Bold;
            _timerText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_timerText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(496f, -5f), new Vector2(106f, 32f));

            _objectiveText = UIFactory.Text(ribbon.transform, "Objective", string.Empty,
                24f, UITheme.Ink, TextAlignmentOptions.Left);
            _objectiveText.enableAutoSizing = true;
            _objectiveText.fontSizeMin = 18f;
            _objectiveText.fontSizeMax = 24f;
            _objectiveText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_objectiveText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(58f, -34f), new Vector2(390f, 34f));

            LevelDefinition definition = _level != null ? _level.Definition : null;
            if (definition != null)
            {
                _objectiveText.SetText(definition.ObjectiveSummary());
            }

            Image progressTrack = UIFactory.Panel(ribbon.transform, "ObjectiveBar",
                new Color(0.25f, 0.2f, 0.14f, 0.18f));
            UIFactory.Place(progressTrack.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(18f, -68f), new Vector2(584f, 8f));

            _objectiveFill = UIFactory.Panel(progressTrack.transform, "Fill", UITheme.Leaf);
            RectTransform fillRect = _objectiveFill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(2f, 2f);
            fillRect.offsetMax = new Vector2(-2f, -2f);
            _objectiveFill.sprite = UIFactory.Circle;
            _objectiveFill.type = Image.Type.Filled;
            _objectiveFill.fillMethod = Image.FillMethod.Horizontal;
            _objectiveFill.fillOrigin = 0;
            _objectiveFill.fillAmount = 0f;
        }

        private static void AddRibbonFold(Transform parent, float x)
        {
            Image fold = UIFactory.Panel(parent, x < 0f ? "FoldLeft" : "FoldRight",
                UITheme.Darken(UITheme.Cream, 0.12f));
            fold.sprite = UIFactory.RoundedFor(UITheme.RadiusSmall);
            fold.type = Image.Type.Sliced;
            fold.raycastTarget = false;
            UIFactory.Place(fold.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(x, 0f), new Vector2(58f, 58f));
            fold.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            Outline outline = fold.gameObject.AddComponent<Outline>();
            outline.effectColor = UITheme.Outline;
            outline.effectDistance = new Vector2(4f, -4f);
            fold.rectTransform.SetAsFirstSibling();
        }

        /// <summary>
        /// Top-right quest card: portrait, objective, reward preview, progress,
        /// and a compact keeper-status badge underneath.
        /// </summary>
        private void BuildQuestCard()
        {
            Image card = UIFactory.ChunkyPanel(_safe, "QuestCard", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusMedium);
            UIFactory.Place(card.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-28f, -24f), new Vector2(360f, 150f));

            BuildMonkeyPortrait(card.transform, new Vector2(14f, -14f), 92f);

            TextMeshProUGUI heading = UIFactory.Text(card.transform, "QuestHeading", "OBJECTIVE",
                16f, UITheme.Muted, TextAlignmentOptions.Left);
            heading.fontStyle = FontStyles.Bold;
            UIFactory.Place(heading.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(122f, -10f), new Vector2(220f, 20f));

            LevelDefinition definition = _level != null ? _level.Definition : null;
            _questObjectiveText = UIFactory.Text(card.transform, "QuestObjective",
                definition != null ? definition.ObjectiveSummary() : string.Empty,
                19f, UITheme.Ink, TextAlignmentOptions.Left);
            _questObjectiveText.fontStyle = FontStyles.Bold;
            _questObjectiveText.enableAutoSizing = true;
            _questObjectiveText.fontSizeMin = 13f;
            _questObjectiveText.fontSizeMax = 19f;
            _questObjectiveText.textWrappingMode = TextWrappingModes.Normal;
            UIFactory.Place(_questObjectiveText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(122f, -28f), new Vector2(224f, 40f));

            Image rewardIcon = UIFactory.IconImage(card.transform, "RewardIcon", UIIcons.Banana,
                UITheme.Banana, 22f);
            UIFactory.Place(rewardIcon.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(122f, -74f), new Vector2(22f, 22f));

            _questRewardText = UIFactory.Text(card.transform, "QuestReward", string.Empty,
                18f, UITheme.Muted, TextAlignmentOptions.Left);
            _questRewardText.fontStyle = FontStyles.Bold;
            _questRewardText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_questRewardText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(148f, -70f), new Vector2(190f, 26f));
            if (definition != null)
            {
                _questRewardText.SetText("REWARD +{0}", definition.rewardCoins);
            }

            _questProgressText = UIFactory.Text(card.transform, "Progress", string.Empty,
                17f, UITheme.Muted, TextAlignmentOptions.Left);
            _questProgressText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_questProgressText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(122f, -98f), new Vector2(224f, 20f));

            Image questTrack = UIFactory.Panel(card.transform, "QuestProgress",
                new Color(0.25f, 0.2f, 0.14f, 0.16f));
            UIFactory.Place(questTrack.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(122f, -122f), new Vector2(224f, 10f));

            _questProgressFill = UIFactory.Panel(questTrack.transform, "Fill", UITheme.Leaf);
            RectTransform questFillRect = _questProgressFill.rectTransform;
            questFillRect.anchorMin = Vector2.zero;
            questFillRect.anchorMax = Vector2.one;
            questFillRect.offsetMin = new Vector2(2f, 2f);
            questFillRect.offsetMax = new Vector2(-2f, -2f);
            _questProgressFill.sprite = UIFactory.Circle;
            _questProgressFill.type = Image.Type.Filled;
            _questProgressFill.fillMethod = Image.FillMethod.Horizontal;
            _questProgressFill.fillOrigin = 0;
            _questProgressFill.fillAmount = 0f;

            BuildThreatBadge();
        }

        private void BuildThreatBadge()
        {
            _threatBadgeFill = UIFactory.ChunkyPanel(_safe, "ThreatBadge", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusSmall);
            UIFactory.Place(_threatBadgeFill.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-28f, -182f), new Vector2(360f, 42f));

            _threatBadgeText = UIFactory.Text(_threatBadgeFill.transform, "Label",
                "KEEPERS: CALM", 18f, UITheme.Ink);
            _threatBadgeText.fontStyle = FontStyles.Bold;
            _threatBadgeText.textWrappingMode = TextWrappingModes.NoWrap;
            _threatBadgeText.rectTransform.offsetMin = new Vector2(10f, 4f);
            _threatBadgeText.rectTransform.offsetMax = new Vector2(-10f, -4f);
        }

        private static void BuildMonkeyPortrait(Transform parent, Vector2 topLeft, float size)
        {
            Image frame = UIFactory.CircleImage(parent, "Portrait", UITheme.Banana, size);
            UIFactory.Place(frame.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f),
                topLeft + new Vector2(size * 0.5f, -size * 0.5f), new Vector2(size, size));

            Outline frameOutline = frame.gameObject.AddComponent<Outline>();
            frameOutline.effectColor = UITheme.Outline;
            frameOutline.effectDistance = new Vector2(3f, -3f);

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

            Image leftEye = UIFactory.CircleImage(frame.transform, "EyeLeft",
                UITheme.Ink, size * 0.06f);
            UIFactory.Place(leftEye.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-size * 0.10f, size * 0.09f), new Vector2(size * 0.06f, size * 0.06f));

            Image rightEye = UIFactory.CircleImage(frame.transform, "EyeRight",
                UITheme.Ink, size * 0.06f);
            UIFactory.Place(rightEye.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(size * 0.10f, size * 0.09f), new Vector2(size * 0.06f, size * 0.06f));
        }

        /// <summary>
        /// Segmented chaos meter below the mission ribbon with a target flag at
        /// the required score.
        /// </summary>
        private void BuildChaosMeter()
        {
            _chaosFill = UIFactory.MilestoneBar(_safe, "ChaosBar", UITheme.Tangerine,
                new[] { 1f });
            RectTransform track = _chaosFill.rectTransform.parent as RectTransform;
            if (track == null)
            {
                return;
            }

            UIFactory.Place(track, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -120f), new Vector2(560f, 28f));

            Image firstDivider = UIFactory.Panel(track, "SegmentOne", UITheme.Cream);
            PlaceChaosDivider(firstDivider, 1f / 3f);
            Image secondDivider = UIFactory.Panel(track, "SegmentTwo", UITheme.Cream);
            PlaceChaosDivider(secondDivider, 2f / 3f);

            TextMeshProUGUI label = UIFactory.Text(track, "ChaosLabel", "CHAOS",
                14f, UITheme.Ink, TextAlignmentOptions.Left);
            label.fontStyle = FontStyles.Bold;
            UIFactory.ApplyTextOutline(label, UITheme.Cream, 2f);
            UIFactory.Place(label.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(12f, 0f), new Vector2(90f, 20f));

            _chaosGoalText = UIFactory.Text(track, "ChaosGoal", string.Empty,
                14f, UITheme.Ink, TextAlignmentOptions.Right);
            _chaosGoalText.fontStyle = FontStyles.Bold;
            _chaosGoalText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.ApplyTextOutline(_chaosGoalText, UITheme.Cream, 2f);
            _chaosGoalText.SetText("GOAL {0}", _chaosTarget);
            UIFactory.Place(_chaosGoalText.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-12f, 0f), new Vector2(120f, 20f));
        }

        private static void PlaceChaosDivider(Image divider, float t)
        {
            divider.raycastTarget = false;
            RectTransform rect = divider.rectTransform;
            rect.anchorMin = new Vector2(t, 0f);
            rect.anchorMax = new Vector2(t, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(4f, 18f);
            rect.anchoredPosition = Vector2.zero;
        }

        private void BuildComboRibbon()
        {
            _comboBackground = UIFactory.ChunkyPanel(_safe, "Combo", UITheme.Tangerine,
                UITheme.Outline, UITheme.RadiusMedium);
            UIFactory.Place(_comboBackground.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, 190f), new Vector2(360f, 74f));

            _comboText = UIFactory.Text(_comboBackground.transform, "ComboLabel", "COMBO x1.5",
                34f, Color.white);
            _comboText.fontStyle = FontStyles.Bold;
            _comboText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.ApplyTextOutline(_comboText, UITheme.Outline, 2f);
            _comboText.rectTransform.offsetMin = new Vector2(12f, 4f);
            _comboText.rectTransform.offsetMax = new Vector2(-12f, -4f);

            _comboBackground.gameObject.AddComponent<UiMotionRunner>();
            _comboBackground.gameObject.SetActive(false);
        }

        private void BuildTopTransient()
        {
            _toastText = UIFactory.Text(_safe, "Toast", string.Empty, 30f, Color.white);
            UIFactory.Place(_toastText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -166f), new Vector2(1000f, 48f));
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
        }

        /// <summary>
        /// Compact Golden Banana hint that appears after the player has explored
        /// for 30 seconds. It is a compass, not a marker, so the hunt still matters.
        /// </summary>
        private void BuildBananaCompass()
        {
            Image panel = UIFactory.Panel(_safe, "BananaHint", UIFactory.Card);
            UIFactory.Place(panel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(28f, -284f), new Vector2(330f, 56f));

            Image icon = UIFactory.IconImage(panel.transform, "BananaIcon", UIIcons.Banana,
                new Color(0.95f, 0.72f, 0.1f), 32f);
            UIFactory.Place(icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(14f, 0f), new Vector2(32f, 32f));

            _bananaHintText = UIFactory.Text(panel.transform, "Label", "GOLDEN BANANA · 24m",
                21f, UIFactory.Ink, TextAlignmentOptions.Left);
            _bananaHintText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_bananaHintText.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(52f, 0f), new Vector2(220f, 32f));

            _bananaHintArrow = UIFactory.IconImage(panel.transform, "Arrow", UIIcons.Arrow,
                UIFactory.Orange, 26f);
            UIFactory.Place(_bananaHintArrow.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-12f, 0f), new Vector2(26f, 26f));

            _bananaHint = panel.gameObject;
            _bananaHint.SetActive(false);
        }

        /// <summary>Builds the three reusable keeper awareness cues.</summary>
        private void BuildThreatIndicators()
        {
            _threatIndicators = new ThreatIndicatorView[3];
            for (int i = 0; i < _threatIndicators.Length; i++)
            {
                RectTransform root = UIFactory.CreateRect(_safe, "ThreatIndicator" + i);
                root.anchorMin = new Vector2(0.5f, 0.5f);
                root.anchorMax = new Vector2(0.5f, 0.5f);
                root.pivot = new Vector2(0.5f, 0.5f);
                root.sizeDelta = new Vector2(64f, 64f);

                Image ring = UIFactory.IconImage(root, "Ring", UIIcons.Ring, UIFactory.Yellow, 54f);
                ring.type = Image.Type.Filled;
                ring.fillMethod = Image.FillMethod.Radial360;
                ring.fillOrigin = (int)Image.Origin360.Top;
                ring.fillAmount = 0.5f;

                TextMeshProUGUI mark = UIFactory.Text(root, "Mark", "!", 30f, UIFactory.Red);
                mark.fontStyle = FontStyles.Bold;
                mark.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.75f);

                Image arrow = UIFactory.IconImage(root, "Arrow", UIIcons.Arrow, UIFactory.Red, 32f);
                arrow.rectTransform.anchoredPosition = Vector2.zero;
                arrow.gameObject.SetActive(false);

                root.gameObject.SetActive(false);
                _threatIndicators[i] = new ThreatIndicatorView
                {
                    Root = root.gameObject,
                    Rect = root,
                    Ring = ring,
                    Mark = mark,
                    Arrow = arrow
                };
            }
        }

        private void BuildTouchControls()
        {
            _leftHanded = IsLeftHanded();

            RectTransform area = UIFactory.CreateRect(_safe, "Joystick");
            _joystickArea = area;
            UIFactory.Place(area, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(58f, 58f), new Vector2(300f, 300f));

            // A transparent graphic keeps the whole 300 px stick area draggable
            // even when the chunky base art is inset or tinted.
            Image hitArea = area.gameObject.AddComponent<Image>();
            hitArea.color = new Color(0f, 0f, 0f, 0f);
            hitArea.raycastTarget = true;

            Image basePanel = UIFactory.ChunkyPanel(area, "Base",
                new Color(1f, 1f, 1f, 0.26f), UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(basePanel.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300f, 300f));

            Image innerRing = UIFactory.CircleImage(basePanel.transform, "Ring",
                new Color(1f, 1f, 1f, 0.18f), 196f);
            innerRing.raycastTarget = false;

            Image handle = UIFactory.CircleImage(area, "Handle", UITheme.Cream, 116f);
            handle.raycastTarget = false;
            Outline handleOutline = handle.gameObject.AddComponent<Outline>();
            handleOutline.effectColor = UITheme.Outline;
            handleOutline.effectDistance = new Vector2(4f, -4f);
            handleOutline.useGraphicAlpha = true;

            _moveLabel = UIFactory.Text(area, "MoveLabel", "MOVE", 20f, UITheme.Ink);
            _moveLabel.fontStyle = FontStyles.Bold;
            _moveLabel.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.ApplyTextOutline(_moveLabel, UITheme.Cream, 2f);
            UIFactory.Place(_moveLabel.rectTransform, new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, 26f), new Vector2(140f, 28f));

            _joystick = area.gameObject.AddComponent<VirtualJoystick>();
            _joystick.Setup(area, handle.rectTransform, _canvas, 100f);

            _prankButton = CreateActionButton("PrankButton", "PRANK", UIIcons.Sparkle, UITheme.Tangerine,
                new Vector2(1f, 0f), new Vector2(-320f, 255f),
                new Vector2(200f, 200f), () => InputReader.Instance?.QueuePrank(), null);

            CreateActionButton("JumpButton", "JUMP", UIIcons.Jump, UITheme.Leaf,
                new Vector2(1f, 0f), new Vector2(-120f, 120f),
                new Vector2(140f, 140f), () => InputReader.Instance?.QueueJump(), null);

            _throwButton = CreateActionButton("ThrowButton", "THROW", UIIcons.Throw, UITheme.Sky,
                new Vector2(1f, 0f), new Vector2(-135f, 388f),
                new Vector2(130f, 130f), () => InputReader.Instance?.QueueThrow(), null);
            AttachCooldownRing(_throwButton);

            _crouchButton = CreateActionButton("CrouchButton", "SNEAK", UIIcons.Sneak, UITheme.Muted,
                new Vector2(1f, 0f), new Vector2(-492f, 342f),
                new Vector2(120f, 120f), null, held => InputReader.Instance?.SetVirtualCrouch(held));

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
            Image image = UIFactory.ChunkyPanel(_safe, name, color, UITheme.Outline, UITheme.RadiusLarge);
            RectTransform rect = image.rectTransform;
            UIFactory.Place(rect, anchor, new Vector2(0.5f, 0.5f), position, size);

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

            float iconSize = size.x * 0.46f;
            Image iconImage = UIFactory.IconImage(rect, "Icon", icon, Color.white, iconSize);
            UIFactory.Place(iconImage.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -size.y * 0.40f), new Vector2(iconSize, iconSize));
            view.Icon = iconImage;

            float labelSize = size.x > 180f ? 24f : size.x > 140f ? 20f : 17f;
            TextMeshProUGUI text = UIFactory.Text(rect, "Label", label, labelSize, Color.white);
            text.fontStyle = FontStyles.Bold;
            UIFactory.ApplyTextOutline(text, UITheme.Outline, 1.5f);
            UIFactory.Place(text.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, size.y * 0.18f), new Vector2(size.x - 12f, labelSize + 10f));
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

            _actionPlacements.Add(new ActionPlacement
            {
                Rect = rect,
                Position = position,
                Size = size
            });
            return view;
        }

        /// <summary>
        /// Adds a recharge ring around an action button. The object keeps the
        /// established <c>CooldownBar</c> name because the play-mode HUD test
        /// looks it up directly.
        /// </summary>
        private static void AttachCooldownRing(ActionButtonView view)
        {
            if (view == null)
            {
                return;
            }

            Image ring = UIFactory.Panel(view.Rect, "CooldownBar",
                new Color(1f, 1f, 1f, 0.92f));
            RectTransform ringRect = ring.rectTransform;
            UIFactory.Place(ringRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, view.Rect.sizeDelta * CooldownRingScale);
            ring.sprite = UIIcons.Ring;
            ring.type = Image.Type.Filled;
            ring.fillMethod = Image.FillMethod.Radial360;
            ring.fillOrigin = (int)Image.Origin360.Top;
            ring.fillClockwise = true;
            ring.fillAmount = 1f;
            ring.raycastTarget = false;
            ring.rectTransform.SetAsFirstSibling();

            view.CooldownBar = ring.gameObject;
            view.CooldownFill = ring;
            ring.gameObject.SetActive(false);
        }

        /// <summary>Repositions the stick, action cluster, and hidden label for the profile's handedness.</summary>
        private void ApplyTouchLayout()
        {
            if (!_layoutBuilt)
            {
                return;
            }

            PlaceMirrored(_joystickArea, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(58f, 58f), _leftHanded, new Vector2(300f, 300f));
            PlaceMirrored(_hiddenRect, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(62f, 388f), _leftHanded);

            for (int i = 0; i < _actionPlacements.Count; i++)
            {
                ActionPlacement placement = _actionPlacements[i];
                PlaceMirrored(placement.Rect, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f),
                    placement.Position * _clusterScale, _leftHanded, placement.Size * _clusterScale);
            }

            SyncCooldownRing();
        }

        /// <summary>
        /// The ring sprite only paints its outer 31% band, so the rect is sized
        /// larger than the button to put the visible stroke on the button edge.
        /// </summary>
        private const float CooldownRingScale = 1.72f;

        private void SyncCooldownRing()
        {
            if (_throwButton == null || _throwButton.CooldownBar == null)
            {
                return;
            }

            RectTransform rect = _throwButton.CooldownBar.transform as RectTransform;
            if (rect != null)
            {
                rect.sizeDelta = _throwButton.Rect.sizeDelta * CooldownRingScale;
            }
        }

        private static bool IsLeftHanded()
        {
            GameManager manager = GameManager.Instance;
            return manager != null && manager.Save != null && manager.Save.leftHanded;
        }

        private static bool IsColorBlindSafe()
        {
            GameManager manager = GameManager.Instance;
            return manager != null && manager.Save != null && manager.Save.colorBlindSafe;
        }

        /// <summary>
        /// Applies the aspect-aware layout: one prompt width/height for 4:3,
        /// the wider pill for 16:9+, and a scaled action cluster.
        /// </summary>
        private void ApplyResponsiveLayout()
        {
            if (_safe == null)
            {
                return;
            }

            Rect rect = _safe.rect;
            float width = rect.width > 1f ? rect.width : Screen.width;
            float height = rect.height > 1f ? rect.height : Screen.height;
            float aspect = height > 0f ? width / height : 16f / 9f;

            _clusterScale = LayoutMath.ActionClusterScale(width, height);

            if (_promptPill != null)
            {
                UIFactory.Place(_promptPill.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                    new Vector2(0f, LayoutMath.PromptY(height, aspect)),
                    new Vector2(LayoutMath.PromptWidth(width, aspect), LayoutMath.PromptHeight));
            }

            _lastSafeSize = new Vector2(width, height);
            _hasSafeSize = true;
            ApplyTouchLayout();
        }

        private void BuildPrompt()
        {
            _promptPill = UIFactory.ChunkyPanel(_safe, "PromptPill", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusMedium);
            UIFactory.Place(_promptPill.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, LayoutMath.PromptY(LayoutMath.ReferenceHeight, 16f / 9f)),
                new Vector2(LayoutMath.PromptWidthWide, LayoutMath.PromptHeight));
            _promptText = UIFactory.Text(_promptPill.transform, "Prompt", string.Empty, 28f, UITheme.Ink);
            _promptText.rectTransform.offsetMin = new Vector2(22f, 6f);
            _promptText.rectTransform.offsetMax = new Vector2(-22f, -6f);
            _promptText.textWrappingMode = TextWrappingModes.NoWrap;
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

            // Transparency line is opt-in: only a live ad adapter that actually
            // serves interstitials should promise anything here. The offline
            // stub keeps the pause card clean.
            _adTransparencyText = UIFactory.Text(card.transform, "AdTransparency",
                "NEXT AD AFTER 3 LEVELS", 18f, UITheme.Muted);
            _adTransparencyText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_adTransparencyText.rectTransform, new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -566f), new Vector2(560f, 26f));
            _adTransparencyText.gameObject.SetActive(false);

            _pausePanel.SetActive(false);
        }

        private void RefreshAdTransparency()
        {
            if (_adTransparencyText == null)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            IAdService ads = manager != null ? manager.Ads : null;
            bool show = ads != null && ads.InterstitialsEnabled && !ads.RemoveAds;
            if (_adTransparencyText.gameObject.activeSelf != show)
            {
                _adTransparencyText.gameObject.SetActive(show);
            }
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

            Image card = UIFactory.ChunkyPanel(backdrop.transform, "WinCard", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusLarge);
            _winCardRect = card.rectTransform;
            UIFactory.Place(_winCardRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(900f, 860f));

            BuildResultPolaroid(card.transform);
            BuildWinBadges(card.transform);
            BuildWinStars(card.transform);
            BuildWinDetails(card.transform);
            BuildWinButtons(card.transform);

            _winConfettiRoot = UIFactory.CreateRect(card.transform, "WinConfetti");
            _winConfettiRoot.gameObject.SetActive(false);

            _resultPhoto = _winPhoto.gameObject.AddComponent<ResultPhoto>();
            _winPanel.SetActive(false);
        }

        /// <summary>
        /// Neutral, one-time review card. It never blocks progression: NOT NOW
        /// and RATE both close it, and no reward or star is attached.
        /// </summary>
        private void BuildReviewPanel()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "ReviewPanel");
            _reviewPanel = backdrop.gameObject;
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.ChunkyPanel(backdrop.transform, "ReviewCard",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusLarge);
            _reviewCardRect = card.rectTransform;
            UIFactory.Place(_reviewCardRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(840f, 440f));

            Image ribbon = UIFactory.Ribbon(card.transform, "ReviewRibbon", UiStrings.ReviewTitle,
                UITheme.Grape, Color.white);
            UIFactory.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -18f), new Vector2(720f, 84f));

            TextMeshProUGUI body = UIFactory.Text(card.transform, "ReviewBody",
                UiStrings.ReviewBody, 24f, UITheme.Ink);
            body.textWrappingMode = TextWrappingModes.Normal;
            UIFactory.Place(body.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 20f), new Vector2(700f, 110f));

            Button rate = UIFactory.GlossyButton(card.transform, "ReviewRate", UiStrings.ReviewRate,
                UITheme.Banana, UITheme.Ink, OpenStoreReview, new Vector2(300f, 84f));
            UIFactory.Place(rate.GetComponent<RectTransform>(), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(-170f, 42f), new Vector2(300f, 84f));

            Button later = UIFactory.GlossyButton(card.transform, "ReviewLater", UiStrings.ReviewLater,
                UITheme.Muted, Color.white, DismissReviewPrompt, new Vector2(300f, 84f));
            UIFactory.Place(later.GetComponent<RectTransform>(), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(170f, 42f), new Vector2(300f, 84f));

            _reviewPanel.SetActive(false);
        }

        private IEnumerator ShowReviewPromptAfterDelay()
        {
            yield return new WaitForSecondsRealtime(0.9f);
            if (_reviewPanel == null || _winPanel == null || !_winPanel.activeInHierarchy)
            {
                yield break;
            }

            _reviewPanel.SetActive(true);
            GameManager.Instance?.MarkReviewPromptShown();
            if (_reviewCardRect != null)
            {
                UIMotion.PopIn(_reviewCardRect, 0.2f);
            }
        }

        private void OpenStoreReview()
        {
            Application.OpenURL(ReviewPromptRules.StoreUrl);
            DismissReviewPrompt();
        }

        private void DismissReviewPrompt()
        {
            if (_reviewPanel != null)
            {
                _reviewPanel.SetActive(false);
            }

            GameManager.Instance?.MarkReviewPromptShown();
        }

        private void BuildResultPolaroid(Transform card)
        {
            Image polaroid = UIFactory.ChunkyPanel(card, "Polaroid", UITheme.Paper,
                UITheme.Outline, UITheme.RadiusSmall);
            UIFactory.Place(polaroid.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -14f), new Vector2(640f, 380f));

            Image well = UIFactory.Panel(polaroid.rectTransform, "PhotoWell",
                new Color(0.13f, 0.12f, 0.1f));
            well.sprite = UIFactory.RoundedFor(UITheme.RadiusSmall);
            well.type = Image.Type.Sliced;
            well.raycastTarget = false;
            UIFactory.Place(well.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -14f), new Vector2(548f, 312f));

            _winPhoto = UIFactory.Panel(well.rectTransform, "ResultPhoto", Color.white);
            _winPhoto.preserveAspect = true;
            _winPhoto.raycastTarget = false;
            _winPhoto.enabled = false;
            UIFactory.Place(_winPhoto.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(540f, 304f));

            BuildPhotoTape(polaroid.transform, -248f, 9f);
            BuildPhotoTape(polaroid.transform, 248f, -9f);

            TextMeshProUGUI title = UIFactory.Text(polaroid.transform, "Title", UiStrings.WinTitle,
                34f, UITheme.Ink);
            title.fontStyle = FontStyles.Bold;
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -322f), new Vector2(540f, 34f));

            LevelDefinition definition = _level != null ? _level.Definition : null;
            string levelName = definition != null
                ? UiStrings.ContinueTitle(definition.levelNumber, definition.displayName)
                : "LEVEL CLEAR";
            _winLevelName = UIFactory.Text(polaroid.transform, "LevelName", levelName,
                20f, UITheme.Muted);
            _winLevelName.fontStyle = FontStyles.Bold;
            _winLevelName.enableAutoSizing = true;
            _winLevelName.fontSizeMin = 13f;
            _winLevelName.fontSizeMax = 20f;
            _winLevelName.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_winLevelName.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -358f), new Vector2(540f, 22f));
        }

        private static void BuildPhotoTape(Transform parent, float x, float angle)
        {
            Image tape = UIFactory.Panel(parent, "Tape", new Color(1f, 0.93f, 0.72f, 0.92f));
            tape.sprite = UIFactory.RoundedFor(UITheme.RadiusSmall);
            tape.type = Image.Type.Sliced;
            tape.raycastTarget = false;
            UIFactory.Place(tape.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(x, -7f), new Vector2(92f, 24f));
            tape.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void BuildWinBadges(Transform card)
        {
            _winBestBadge = BuildResultBadge(card, "BestSticker", "BestBadge", "NEW BEST",
                UITheme.Banana, new Vector2(300f, 2f), new Vector2(190f, 62f), -9f,
                out _winBestSticker);
            _winMasteredBadge = BuildResultBadge(card, "MasteredSticker", "MasteredBadge",
                "LEVEL MASTERED", UITheme.Leaf, new Vector2(-300f, 2f), new Vector2(220f, 62f), 8f,
                out _winMasteredSticker);

            _winBestSticker.SetActive(false);
            _winMasteredSticker.SetActive(false);
        }

        private static TextMeshProUGUI BuildResultBadge(
            Transform parent,
            string rootName,
            string labelName,
            string text,
            Color fill,
            Vector2 position,
            Vector2 size,
            float angle,
            out GameObject root)
        {
            Image badge = UIFactory.ChunkyPanel(parent, rootName, fill, UITheme.Outline,
                UITheme.RadiusSmall);
            root = badge.gameObject;
            UIFactory.Place(badge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                position, size);
            badge.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);

            TextMeshProUGUI label = UIFactory.Text(badge.transform, labelName, text,
                UITheme.FontCaption, UITheme.Ink);
            label.fontStyle = FontStyles.Bold;
            label.enableAutoSizing = true;
            label.fontSizeMin = 13f;
            label.fontSizeMax = UITheme.FontCaption;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.rectTransform.offsetMin = new Vector2(10f, 4f);
            label.rectTransform.offsetMax = new Vector2(-10f, -4f);
            return label;
        }

        private void BuildWinStars(Transform card)
        {
            _winStars = new Image[3];
            _winStarChecks = new Image[3];
            for (int i = 0; i < _winStars.Length; i++)
            {
                Image star = UIFactory.IconImage(card, "WinStar" + i, UIIcons.Star,
                    new Color(0.8f, 0.78f, 0.72f), 66f);
                UIFactory.Place(star.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2((i - 1) * 92f, -404f), new Vector2(66f, 66f));

                Outline outline = star.gameObject.AddComponent<Outline>();
                outline.effectColor = UITheme.Outline;
                outline.effectDistance = new Vector2(3f, -3f);
                outline.useGraphicAlpha = true;
                _winStars[i] = star;

                Image check = UIFactory.IconImage(card, "WinStarCheck" + i, UIIcons.Check,
                    UITheme.Ink, 30f);
                UIFactory.Place(check.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2((i - 1) * 92f, -404f), new Vector2(30f, 30f));
                check.gameObject.SetActive(false);
                _winStarChecks[i] = check;
            }
        }

        private void BuildWinDetails(Transform card)
        {
            _winScoreText = UIFactory.Text(card, "Score", "CHAOS 0", 26f, UITheme.Ink,
                TextAlignmentOptions.Left);
            _winScoreText.fontStyle = FontStyles.Bold;
            UIFactory.Place(_winScoreText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(-170f, -464f), new Vector2(340f, 28f));

            _winCoinsText = UIFactory.Text(card, "Coins", "+0 COINS", 26f, UITheme.Leaf,
                TextAlignmentOptions.Right);
            _winCoinsText.fontStyle = FontStyles.Bold;
            UIFactory.Place(_winCoinsText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(170f, -464f), new Vector2(340f, 28f));

            _winMasteryText = UIFactory.Text(card, "MasteryLabel", "MASTERY 0/12", 18f,
                UITheme.Muted, TextAlignmentOptions.Left);
            _winMasteryText.fontStyle = FontStyles.Bold;
            _winMasteryText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_winMasteryText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -494f), new Vector2(560f, 20f));

            _winMasteryFill = UIFactory.MilestoneBar(card, "MasteryBar", UITheme.Banana,
                new[] { 1f / 3f, 2f / 3f });
            RectTransform track = _winMasteryFill.rectTransform.parent as RectTransform;
            if (track != null)
            {
                UIFactory.Place(track, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(0f, -516f), new Vector2(560f, 18f));
            }

            _winBreakdownText = UIFactory.Text(card, "StarBreakdown", string.Empty, 16f, UITheme.Ink);
            _winBreakdownText.enableAutoSizing = true;
            _winBreakdownText.fontSizeMin = 11f;
            _winBreakdownText.fontSizeMax = 16f;
            UIFactory.Place(_winBreakdownText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -536f), new Vector2(720f, 38f));

            _winRulesText = UIFactory.Text(card, "StarRules", string.Empty, 16f, UITheme.Leaf);
            _winRulesText.fontStyle = FontStyles.Bold;
            _winRulesText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_winRulesText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -576f), new Vector2(760f, 16f));

            _winBananaText = UIFactory.Text(card, "BananaResult", string.Empty, 15f, UITheme.Muted);
            UIFactory.Place(_winBananaText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -594f), new Vector2(760f, 16f));

            _winSummaryText = UIFactory.Text(card, "RunSummary", string.Empty, 14f, UITheme.Muted);
            _winSummaryText.enableAutoSizing = true;
            _winSummaryText.fontSizeMin = 10f;
            _winSummaryText.fontSizeMax = 14f;
            _winSummaryText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_winSummaryText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -612f), new Vector2(800f, 16f));

            _winDailyText = UIFactory.Text(card, "DailyResult", string.Empty, 15f,
                new Color(0.13f, 0.43f, 0.31f));
            _winDailyText.fontStyle = FontStyles.Bold;
            _winDailyText.enableAutoSizing = true;
            _winDailyText.fontSizeMin = 10f;
            _winDailyText.fontSizeMax = 15f;
            _winDailyText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_winDailyText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -634f), new Vector2(820f, 22f));
        }

        private void BuildWinButtons(Transform card)
        {
            Button next = UIFactory.GlossyButton(card, "Next", UiStrings.NextLevel,
                UITheme.Banana, UITheme.Ink, () => _level?.LoadNextLevel(), new Vector2(480f, 96f));
            UIFactory.Place(next.GetComponent<RectTransform>(), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, -708f), new Vector2(480f, 96f));

            Button replay = UIFactory.GlossyButton(card, "Replay", UiStrings.Replay,
                UITheme.Leaf, Color.white, RestartLevel, new Vector2(220f, 76f));
            _winReplayRect = replay.GetComponent<RectTransform>();

            Button menu = UIFactory.GlossyButton(card, "Menu", "MENU",
                UITheme.Muted, Color.white, () => GameManager.Instance?.LoadMainMenu(),
                new Vector2(220f, 76f));
            _winMenuRect = menu.GetComponent<RectTransform>();

            _winDoubleCoinsButton = UIFactory.GlossyButton(card, "DoubleCoins",
                UiStrings.DoubleCoins, UITheme.Grape, Color.white, HandleDoubleCoins,
                new Vector2(280f, 76f), UIIcons.Play);
            UIFactory.Place(_winDoubleCoinsButton.GetComponent<RectTransform>(),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -806f), new Vector2(280f, 76f));
            _winDoubleCoinsButton.gameObject.SetActive(false);

            LayoutWinActionRow(false);
        }

        private void LayoutWinActionRow(bool doubleCoinsVisible)
        {
            float offset = doubleCoinsVisible ? 262f : 122f;
            PlaceTopCenter(_winReplayRect, -offset, -806f, new Vector2(220f, 76f));
            PlaceTopCenter(_winMenuRect, offset, -806f, new Vector2(220f, 76f));
        }

        private static void PlaceTopCenter(RectTransform rect, float x, float y, Vector2 size)
        {
            if (rect == null)
            {
                return;
            }

            UIFactory.Place(rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(x, y), size);
        }

        private void LayoutLoseActions(bool reviveVisible)
        {
            float retryY = reviveVisible ? -512f : -458f;
            float menuY = reviveVisible ? -612f : -560f;
            PlaceTopCenter(_loseRetryRect, 0f, retryY, new Vector2(460f, 90f));
            PlaceTopCenter(_loseMenuRect, 0f, menuY, new Vector2(460f, 74f));
        }

        private void BuildLosePanel()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "LosePanel");
            _losePanel = backdrop.gameObject;
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.ChunkyPanel(backdrop.transform, "LoseCard", UITheme.Cream,
                UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(760f, 720f));

            Image ribbon = UIFactory.Ribbon(card.transform, "BustedRibbon", UiStrings.LoseTitle,
                UITheme.Berry, Color.white);
            UIFactory.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -54f), new Vector2(420f, 84f));

            BuildSadMascot(card.transform, -98f, 160f);

            _loseText = UIFactory.Text(card.transform, "Body",
                "The zookeepers sent you back to the trees.", 24f, UITheme.Muted);
            _loseText.enableAutoSizing = true;
            _loseText.fontSizeMin = 17f;
            _loseText.fontSizeMax = 24f;
            _loseText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_loseText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -250f), new Vector2(620f, 40f));

            _loseTipText = UIFactory.Text(card.transform, "TipLine", string.Empty, 17f,
                UITheme.Ink);
            _loseTipText.enableAutoSizing = true;
            _loseTipText.fontSizeMin = 11f;
            _loseTipText.fontSizeMax = 17f;
            _loseTipText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_loseTipText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -292f), new Vector2(660f, 24f));

            _loseSummaryText = UIFactory.Text(card.transform, "RunSummary", string.Empty,
                19f, UITheme.Muted);
            _loseSummaryText.enableAutoSizing = true;
            _loseSummaryText.fontSizeMin = 12f;
            _loseSummaryText.fontSizeMax = 19f;
            _loseSummaryText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_loseSummaryText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -336f), new Vector2(650f, 24f));

            _loseDailyText = UIFactory.Text(card.transform, "DailyResult", string.Empty, 17f,
                new Color(0.13f, 0.43f, 0.31f));
            _loseDailyText.fontStyle = FontStyles.Bold;
            _loseDailyText.enableAutoSizing = true;
            _loseDailyText.fontSizeMin = 11f;
            _loseDailyText.fontSizeMax = 17f;
            _loseDailyText.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Place(_loseDailyText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -372f), new Vector2(650f, 30f));

            // Reserved reward slot. The revive flow is intentionally not wired
            // yet, so it stays hidden until a future release implements it.
            Button revive = UIFactory.GlossyButton(card.transform, "Revive", "REVIVE",
                UITheme.Grape, Color.white, null, new Vector2(320f, 64f), UIIcons.Heart);
            UIFactory.Place(revive.GetComponent<RectTransform>(), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, -430f), new Vector2(320f, 64f));
            _loseReviveButton = revive.gameObject;
            _loseReviveButton.SetActive(false);

            Button retry = UIFactory.GlossyButton(card.transform, "Retry", UiStrings.Retry,
                UITheme.Banana, UITheme.Ink, RestartLevel, new Vector2(460f, 90f));
            _loseRetryRect = retry.GetComponent<RectTransform>();

            Button menu = UIFactory.GlossyButton(card.transform, "Menu", UiStrings.MainMenu,
                UITheme.Muted, Color.white, () => GameManager.Instance?.LoadMainMenu(),
                new Vector2(460f, 74f));
            _loseMenuRect = menu.GetComponent<RectTransform>();

            LayoutLoseActions(false);

            _losePanel.SetActive(false);
        }

        private static void BuildSadMascot(Transform parent, float topOffset, float size)
        {
            RectTransform root = UIFactory.CreateRect(parent, "SadMascot");
            UIFactory.Place(root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, topOffset), new Vector2(size, size));

            Color skin = new Color(0.55f, 0.36f, 0.2f);
            Image head = UIFactory.CircleImage(root, "Head", skin, size * 0.7f);
            UIFactory.Place(head.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, size * 0.03f), new Vector2(size * 0.7f, size * 0.7f));

            Color ear = Color.Lerp(skin, Color.black, 0.18f);
            Image leftEar = UIFactory.CircleImage(root, "EarLeft", ear, size * 0.24f);
            UIFactory.Place(leftEar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-size * 0.33f, size * 0.09f), new Vector2(size * 0.24f, size * 0.24f));

            Image rightEar = UIFactory.CircleImage(root, "EarRight", ear, size * 0.24f);
            UIFactory.Place(rightEar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(size * 0.33f, size * 0.09f), new Vector2(size * 0.24f, size * 0.24f));

            Image muzzle = UIFactory.CircleImage(root, "Muzzle", new Color(1f, 0.91f, 0.8f),
                size * 0.34f);
            UIFactory.Place(muzzle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -size * 0.13f), new Vector2(size * 0.34f, size * 0.34f));

            Image leftEye = UIFactory.CircleImage(root, "EyeLeft", UITheme.Ink, size * 0.07f);
            UIFactory.Place(leftEye.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-size * 0.11f, size * 0.08f), new Vector2(size * 0.07f, size * 0.07f));

            Image rightEye = UIFactory.CircleImage(root, "EyeRight", UITheme.Ink, size * 0.07f);
            UIFactory.Place(rightEye.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(size * 0.11f, size * 0.08f), new Vector2(size * 0.07f, size * 0.07f));

            BuildSadBrow(root, -size * 0.15f, size * 0.2f, size, 18f);
            BuildSadBrow(root, size * 0.15f, size * 0.2f, size, -18f);

            Image tear = UIFactory.CircleImage(root, "Tear", UITheme.Sky, size * 0.055f);
            UIFactory.Place(tear.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-size * 0.13f, -size * 0.02f), new Vector2(size * 0.055f, size * 0.055f));

            // Down-turned mouth built from five dots; no glyph dependency.
            for (int i = 0; i < 5; i++)
            {
                float t = i / 4f * 2f - 1f;
                float x = t * size * 0.15f;
                float y = -size * 0.21f + (1f - t * t) * size * 0.035f;
                Image dot = UIFactory.CircleImage(root, "Mouth" + i, UITheme.Ink, size * 0.038f);
                UIFactory.Place(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x, y), new Vector2(size * 0.038f, size * 0.038f));
            }
        }

        private static void BuildSadBrow(Transform root, float x, float y, float size, float angle)
        {
            Image brow = UIFactory.Panel(root, "Brow", UITheme.Ink);
            brow.sprite = UIFactory.RoundedFor(UITheme.RadiusSmall);
            brow.type = Image.Type.Sliced;
            brow.raycastTarget = false;
            UIFactory.Place(brow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(x, y), new Vector2(size * 0.17f, size * 0.035f));
            brow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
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
                _comboText.SetText("COMBO x{0:0.##}", multiplier);
                _comboTimer = 2.2f;
                _comboBackground.gameObject.SetActive(true);
                UIMotion.Pop(_comboBackground.rectTransform, 0.28f, 1.18f);
            }
        }

        /// <summary>
        /// Celebrates the first prank of a run with a coin flight into the
        /// wallet pill. The confetti/hit burst lives in PrankEffectsRunner so
        /// world effects keep one implementation.
        /// </summary>
        public void ShowFirstPrank(Vector3 worldPosition)
        {
            ShowToast("FIRST PRANK!  +CHAOS");
            if (_coinsText != null)
            {
                UIMotion.Pop(_coinsText.rectTransform, 0.28f, 1.22f);
            }

            if (_safe == null || _coinPillRect == null || UIMotion.ReduceMotion)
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

            Vector3 screen = camera.WorldToScreenPoint(worldPosition + Vector3.up * 1.1f);
            if (screen.z <= 0f)
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _safe, screen, null, out Vector2 start))
            {
                return;
            }

            Vector3 targetWorld = _coinPillRect.TransformPoint(_coinPillRect.rect.center);
            Vector3 targetScreen = RectTransformUtility.WorldToScreenPoint(null, targetWorld);
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _safe, targetScreen, null, out Vector2 end))
            {
                return;
            }

            StartCoroutine(CoinFlyRoutine(start, end));
        }

        private IEnumerator CoinFlyRoutine(Vector2 start, Vector2 end)
        {
            Image coin = UIFactory.CircleImage(_safe, "CoinFly", UITheme.Banana, 38f);
            coin.raycastTarget = false;
            UIFactory.Place(coin.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                start, new Vector2(38f, 38f));

            Outline outline = coin.gameObject.AddComponent<Outline>();
            outline.effectColor = UITheme.Outline;
            outline.effectDistance = new Vector2(3f, -3f);
            outline.useGraphicAlpha = true;

            Image icon = UIFactory.IconImage(coin.transform, "Icon", UIIcons.Banana,
                new Color(0.62f, 0.44f, 0.1f), 24f);
            UIFactory.Place(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(24f, 24f));

            Vector2 control = (start + end) * 0.5f + Vector2.up * 170f;
            const float duration = 0.45f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = Mathf.SmoothStep(0f, 1f, t);
                Vector2 a = Vector2.Lerp(start, control, eased);
                Vector2 b = Vector2.Lerp(control, end, eased);
                coin.rectTransform.anchoredPosition = Vector2.Lerp(a, b, eased);
                coin.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.15f, 0.62f, t);
                yield return null;
            }

            Destroy(coin.gameObject);
            if (_coinsText != null)
            {
                UIMotion.Pop(_coinsText.rectTransform, 0.2f, 1.18f);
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

        /// <summary>Shows the win modal with star results and a run summary.</summary>
        public void ShowWin(int stars, int chaos, int coins, int caught)
        {
            LastWinStars = Mathf.Clamp(stars, 0, 3);
            _winSerial += 1;
            _resultRules.ResetForWin();
            _doubleCoinsBase = Mathf.Max(0, coins);

            CaptureResultPhoto();

            if (_winScoreText != null)
            {
                _winScoreText.SetText("CHAOS {0}", chaos);
            }

            if (_winCoinsText != null)
            {
                _winCoinsText.SetText("+{0} COINS", _doubleCoinsBase);
            }

            LevelDefinition definition = _level != null ? _level.Definition : null;
            if (definition != null)
            {
                LevelProgress.StarBreakdown breakdown = LevelProgress.BuildStarBreakdown(
                    chaos, definition.star2Chaos, definition.star3Chaos, caught > 0);
                if (_winBreakdownText != null)
                {
                    _winBreakdownText.text = breakdown.SecondLine + "\n" + breakdown.ThirdLine;
                }

                if (_winRulesText != null)
                {
                    _winRulesText.text = breakdown.NextTip;
                }

                if (_winLevelName != null)
                {
                    _winLevelName.SetText(UiStrings.ContinueTitle(
                        definition.levelNumber, definition.displayName));
                }
            }

            if (_winBananaText != null)
            {
                GameManager manager = GameManager.Instance;
                bool found = manager != null &&
                             manager.CurrentLevelIndex >= 0 &&
                             manager.Save.goldenBananas != null &&
                             manager.CurrentLevelIndex < manager.Save.goldenBananas.Length &&
                             manager.Save.goldenBananas[manager.CurrentLevelIndex];
                _winBananaText.text = found ? "GOLDEN BANANA: FOUND" : "GOLDEN BANANA: MISSING";
                _winBananaText.color = found
                    ? new Color(0.72f, 0.55f, 0.06f)
                    : UIFactory.Muted;
            }

            if (_winSummaryText != null && _level != null)
            {
                _winSummaryText.text = LevelProgress.FormatRunSummary(
                    _level.ElapsedSeconds,
                    _level.Combo.PeakChain,
                    _level.Objective.Pranks,
                    _level.LevelCoins,
                    _level.CaughtCount);
            }

            GameManager gameManager = GameManager.Instance;
            SetResultBadge(_winBestSticker, _winBestBadge,
                gameManager != null && gameManager.LastRunNewBest);
            SetResultBadge(_winMasteredSticker, _winMasteredBadge,
                gameManager != null && gameManager.LastRunMastered);

            RefreshMasteryBar();
            RefreshWinStars();

            UpdateDailyResultText(_winDailyText, true);
            _winPanel.SetActive(true);
            _pausePanel.SetActive(false);
            _toastText.text = string.Empty;

            RefreshDoubleCoinsButton();

            if (_winCardRect != null)
            {
                UIMotion.PopIn(_winCardRect, 0.22f);
            }

            for (int i = 0; i < _winStars.Length && i < LastWinStars; i++)
            {
                UIMotion.Pop(_winStars[i].rectTransform, 0.28f, 1.35f, 0.08f + i * 0.09f);
            }

            PlayWinConfetti();
            PlayWinCoinFly();

            if (_level != null && _level.Player != null)
            {
                WorldVfx.WinCelebration(_level.Player.transform.position + Vector3.up * 0.5f);
            }

            if (gameManager != null && gameManager.ReviewPromptPending && !_reviewPromptQueued)
            {
                _reviewPromptQueued = true;
                StartCoroutine(ShowReviewPromptAfterDelay());
            }
        }

        /// <summary>Shows the lose modal with a compact run summary.</summary>
        public void ShowLose(int chaos, string progress)
        {
            if (_loseText != null)
            {
                _loseText.text = progress;
            }

            if (_loseTipText != null)
            {
                int tipIndex = (_level != null ? _level.LevelIndex : 0) + Mathf.Abs(chaos);
                _loseTipText.text = UiStrings.TipLabel + ": " + UiStrings.Tip(tipIndex);
            }

            if (_loseSummaryText != null && _level != null)
            {
                _loseSummaryText.text = LevelProgress.FormatRunSummary(
                    _level.ElapsedSeconds,
                    _level.Combo.PeakChain,
                    _level.Objective.Pranks,
                    _level.LevelCoins,
                    _level.CaughtCount);
            }

            UpdateDailyResultText(_loseDailyText, false);
            if (_loseReviveButton != null)
            {
                _loseReviveButton.SetActive(false);
            }

            LayoutLoseActions(false);

            _losePanel.SetActive(true);
            _pausePanel.SetActive(false);
            _toastText.text = string.Empty;
        }

        private void RefreshWinStars()
        {
            if (_winStars == null)
            {
                return;
            }

            for (int i = 0; i < _winStars.Length; i++)
            {
                _winStars[i].color = i < LastWinStars
                    ? UITheme.Banana
                    : new Color(0.8f, 0.78f, 0.72f);
                _winStars[i].rectTransform.localScale = Vector3.one;
                if (_winStarChecks != null && i < _winStarChecks.Length && _winStarChecks[i] != null)
                {
                    _winStarChecks[i].gameObject.SetActive(IsColorBlindSafe() && i < LastWinStars);
                }
            }
        }

        private void RefreshMasteryBar()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || manager.Save == null)
            {
                return;
            }

            int totalLevels = manager.Config != null
                ? Mathf.Max(1, manager.Config.totalLevels)
                : Mathf.Max(1, manager.Save.stars != null ? manager.Save.stars.Length : 1);
            int mastered = LevelProgress.TotalMastered(
                manager.Save.stars, manager.Save.goldenBananas, totalLevels);

            if (_winMasteryText != null)
            {
                _winMasteryText.SetText("MASTERY {0}/{1}", mastered, totalLevels);
            }

            if (_winMasteryFill != null)
            {
                _winMasteryFill.fillAmount = Mathf.Clamp01(mastered / (float)totalLevels);
            }
        }

        private static void SetResultBadge(GameObject sticker, TextMeshProUGUI label, bool show)
        {
            if (sticker != null)
            {
                sticker.SetActive(show);
            }

            if (label != null)
            {
                label.gameObject.SetActive(show);
            }
        }

        private void CaptureResultPhoto()
        {
            if (_winPhoto == null || _resultPhoto == null)
            {
                return;
            }

            Camera camera = ThirdPersonCamera.Instance != null
                ? ThirdPersonCamera.Instance.Camera
                : Camera.main;
            Sprite photo = _resultPhoto.Capture(camera, ResultPhoto.PhotoWidth, ResultPhoto.PhotoHeight);
            _winPhoto.sprite = photo;
            _winPhoto.color = Color.white;
            _winPhoto.enabled = photo != null;
        }

        private void RefreshDoubleCoinsButton()
        {
            if (_winDoubleCoinsButton == null)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            IAdService ads = manager != null ? manager.Ads : null;
            bool adsReady = ads != null && ads.IsInitialized && ads.RewardedEnabled;
            bool removeAds = ads != null && ads.RemoveAds;
            bool show = _resultRules.CanOfferDoubleCoins(adsReady, removeAds, _doubleCoinsBase);

            _winDoubleCoinsButton.gameObject.SetActive(show);
            _winDoubleCoinsButton.interactable = show;
            LayoutWinActionRow(show);
        }

        private void HandleDoubleCoins()
        {
            GameManager manager = GameManager.Instance;
            IAdService ads = manager != null ? manager.Ads : null;
            if (ads == null || _winDoubleCoinsButton == null)
            {
                return;
            }

            bool adsReady = ads.IsInitialized && ads.RewardedEnabled;
            bool removeAds = ads.RemoveAds;
            if (!_resultRules.CanOfferDoubleCoins(adsReady, removeAds, _doubleCoinsBase))
            {
                return;
            }

            int serial = _winSerial;
            _winDoubleCoinsButton.interactable = false;
            ads.ShowRewarded("double_coins", rewarded =>
            {
                if (this == null || serial != _winSerial)
                {
                    return;
                }

                if (_winDoubleCoinsButton != null)
                {
                    _winDoubleCoinsButton.interactable = true;
                }

                if (!rewarded)
                {
                    return;
                }

                int amount = manager.Config != null ? manager.Config.rewardedAdCoins : 0;
                if (!_resultRules.TryClaimDoubleCoins(
                        adsReady, removeAds, _doubleCoinsBase, amount, out int reward))
                {
                    return;
                }

                manager.AddCoins(reward);
                _doubleCoinsBase += reward;
                if (_winCoinsText != null)
                {
                    _winCoinsText.SetText("+{0} COINS", _doubleCoinsBase);
                    UIMotion.Pop(_winCoinsText.rectTransform, 0.28f, 1.18f);
                }

                RefreshDoubleCoinsButton();
            });
        }

        private void PlayWinConfetti()
        {
            if (_winConfettiRoot == null || UIMotion.ReduceMotion)
            {
                return;
            }

            if (_confettiRoutine != null)
            {
                StopCoroutine(_confettiRoutine);
            }

            _confettiRoutine = StartCoroutine(ConfettiRoutine());
        }

        private IEnumerator ConfettiRoutine()
        {
            _winConfettiRoot.gameObject.SetActive(true);
            Transform root = _winConfettiRoot;

            const int count = 26;
            Image[] pieces = new Image[count];
            float[] speeds = new float[count];
            float[] spins = new float[count];
            Color[] palette =
            {
                UITheme.Banana, UITheme.Tangerine, UITheme.Leaf,
                UITheme.Sky, UITheme.Berry, UITheme.Grape
            };

            for (int i = 0; i < count; i++)
            {
                Image piece = UIFactory.Panel(root, "Confetti" + i, palette[i % palette.Length]);
                piece.sprite = UIFactory.RoundedFor(UITheme.RadiusSmall);
                piece.type = Image.Type.Sliced;
                piece.raycastTarget = false;
                UIFactory.Place(piece.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                    new Vector2(UnityEngine.Random.Range(-410f, 410f),
                        UnityEngine.Random.Range(-18f, 44f)),
                    new Vector2(UnityEngine.Random.Range(9f, 15f),
                        UnityEngine.Random.Range(14f, 24f)));
                piece.rectTransform.localRotation = Quaternion.Euler(0f, 0f,
                    UnityEngine.Random.Range(0f, 360f));

                pieces[i] = piece;
                speeds[i] = UnityEngine.Random.Range(220f, 420f);
                spins[i] = UnityEngine.Random.Range(-260f, 260f);
            }

            float elapsed = 0f;
            const float duration = 1.35f;
            while (elapsed < duration)
            {
                float delta = Time.unscaledDeltaTime;
                elapsed += delta;
                for (int i = 0; i < pieces.Length; i++)
                {
                    Image piece = pieces[i];
                    if (piece == null)
                    {
                        continue;
                    }

                    RectTransform rect = piece.rectTransform;
                    rect.anchoredPosition += new Vector2(
                        Mathf.Sin((elapsed + i) * 7f) * 28f * delta, -speeds[i] * delta);
                    rect.localRotation *= Quaternion.Euler(0f, 0f, spins[i] * delta);
                }

                yield return null;
            }

            for (int i = 0; i < pieces.Length; i++)
            {
                if (pieces[i] != null)
                {
                    Destroy(pieces[i].gameObject);
                }
            }

            _winConfettiRoot.gameObject.SetActive(false);
            _confettiRoutine = null;
        }

        private void PlayWinCoinFly()
        {
            if (UIMotion.ReduceMotion || _winCoinsText == null || _coinPillRect == null ||
                _winPanel == null || !_winPanel.activeInHierarchy)
            {
                return;
            }

            if (!TryGetSafePoint(_winCoinsText.rectTransform, out Vector2 start) ||
                !TryGetSafePoint(_coinPillRect, out Vector2 end))
            {
                return;
            }

            StartCoroutine(ResultCoinFlyRoutine(start, end, 6));
        }

        private bool TryGetSafePoint(RectTransform target, out Vector2 local)
        {
            local = Vector2.zero;
            if (_safe == null || target == null)
            {
                return false;
            }

            Vector3 world = target.TransformPoint(target.rect.center);
            Vector3 screen = RectTransformUtility.WorldToScreenPoint(null, world);
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _safe, screen, null, out local);
        }

        private IEnumerator ResultCoinFlyRoutine(Vector2 start, Vector2 end, int count)
        {
            int coins = Mathf.Clamp(count, 1, 10);
            for (int i = 0; i < coins; i++)
            {
                Image coin = UIFactory.CircleImage(_safe, "ResultCoin" + i, UITheme.Banana, 34f);
                coin.raycastTarget = false;
                UIFactory.Place(coin.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    start, new Vector2(34f, 34f));
                coin.rectTransform.SetAsLastSibling();

                Outline outline = coin.gameObject.AddComponent<Outline>();
                outline.effectColor = UITheme.Outline;
                outline.effectDistance = new Vector2(3f, -3f);
                outline.useGraphicAlpha = true;

                Image icon = UIFactory.IconImage(coin.transform, "Icon", UIIcons.Banana,
                    new Color(0.62f, 0.44f, 0.1f), 22f);
                UIFactory.Place(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    Vector2.zero, new Vector2(22f, 22f));

                StartCoroutine(ResultCoinArcRoutine(coin, start, end, i * 0.055f));
            }

            yield return null;
        }

        private IEnumerator ResultCoinArcRoutine(Image coin, Vector2 start, Vector2 end, float delay)
        {
            RectTransform rect = coin.rectTransform;
            rect.localScale = Vector3.zero;

            float wait = 0f;
            while (wait < delay)
            {
                wait += Time.unscaledDeltaTime;
                yield return null;
            }

            Vector2 control = (start + end) * 0.5f + Vector2.up * 180f;
            float elapsed = 0f;
            const float duration = 0.52f;
            while (elapsed < duration && coin != null)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = Mathf.SmoothStep(0f, 1f, t);
                Vector2 a = Vector2.Lerp(start, control, eased);
                Vector2 b = Vector2.Lerp(control, end, eased);
                rect.anchoredPosition = Vector2.Lerp(a, b, eased);
                rect.localScale = Vector3.one * Mathf.Lerp(1.15f, 0.58f, t);
                yield return null;
            }

            if (coin != null)
            {
                Destroy(coin.gameObject);
            }

            if (_coinsText != null)
            {
                UIMotion.Pop(_coinsText.rectTransform, 0.2f, 1.18f);
            }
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

            if (_safe != null)
            {
                Rect safeRect = _safe.rect;
                Vector2 safeSize = new Vector2(safeRect.width, safeRect.height);
                if (!_hasSafeSize || (safeSize - _lastSafeSize).sqrMagnitude > 0.25f)
                {
                    ApplyResponsiveLayout();
                }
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
            UpdateThreatIndicators(deltaTime);
            UpdateBananaCompass(deltaTime);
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
            if (_level.Chaos != null && _chaosFill != null)
            {
                _chaosFill.fillAmount = Mathf.Clamp01(_level.Chaos.Value / _chaosTarget);
            }

            UpdateTimer();
            UpdateObjectiveProgress();
            UpdateCoins();
            UpdateHearts();
            UpdateMoveLabel();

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

        private void UpdateTimer()
        {
            if (_timerText == null)
            {
                return;
            }

            int total = Mathf.Max(0, Mathf.CeilToInt(_level.TimeLeft));
            if (total != _lastTimerSecond)
            {
                _lastTimerSecond = total;
                _timerText.SetText("{0}:{1:00}", (float)(total / 60), (float)(total % 60));
            }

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

        /// <summary>
        /// Refreshes the quest progress line only when the tracker actually
        /// changed, so the per-frame HUD path allocates no formatted strings.
        /// </summary>
        private void UpdateObjectiveProgress()
        {
            ObjectiveTracker objective = _level != null ? _level.Objective : null;
            if (objective == null)
            {
                return;
            }

            bool changed = objective.Pranks != _lastPranks ||
                           objective.FocusPranks != _lastFocusPranks ||
                           objective.Collected != _lastCollected ||
                           objective.TargetPranks != _lastTargetPranks ||
                           objective.FocusTarget != _lastFocusTarget ||
                           objective.CollectTarget != _lastCollectTarget;
            if (changed)
            {
                _lastPranks = objective.Pranks;
                _lastFocusPranks = objective.FocusPranks;
                _lastCollected = objective.Collected;
                _lastTargetPranks = objective.TargetPranks;
                _lastFocusTarget = objective.FocusTarget;
                _lastCollectTarget = objective.CollectTarget;
                if (_questProgressText != null)
                {
                    _questProgressText.SetText(objective.Summary());
                }
            }

            if (_objectiveFill == null)
            {
                return;
            }

            float progress = Mathf.Clamp01(objective.Progress01);
            _objectiveFill.fillAmount = progress;
            if (_questProgressFill != null)
            {
                _questProgressFill.fillAmount = progress;
            }

            bool complete = objective.IsComplete;
            if (complete != _objectiveComplete)
            {
                _objectiveComplete = complete;
                _objectiveFill.color = complete ? UIFactory.Yellow : UITheme.Leaf;
            }
        }

        private void UpdateCoins()
        {
            if (_coinsText == null)
            {
                return;
            }

            int coins = GameManager.Instance != null ? GameManager.Instance.Coins : _level.LevelCoins;
            if (coins == _lastCoins)
            {
                return;
            }

            bool gained = _lastCoins >= 0 && coins > _lastCoins;
            _lastCoins = coins;
            _coinsText.SetText("{0}", (float)coins);
            if (gained)
            {
                UIMotion.Pop(_coinsText.rectTransform, 0.2f, 1.18f);
            }
        }

        private void UpdateHearts()
        {
            if (_hearts == null || _hearts.Length == 0)
            {
                return;
            }

            int lives = Mathf.Clamp(_level.Lives, 0, _hearts.Length);
            if (_lastLives >= 0 && lives < _lastLives)
            {
                int lost = Mathf.Clamp(lives, 0, _hearts.Length - 1);
                UIMotion.Pop(_hearts[lost].rectTransform, 0.32f, 1.35f);
            }

            _lastLives = lives;
            bool colorBlind = IsColorBlindSafe();
            for (int i = 0; i < _hearts.Length; i++)
            {
                _hearts[i].color = i < lives
                    ? UITheme.Berry
                    : new Color(0.8f, 0.78f, 0.72f, 0.6f);
                if (_heartCrosses != null && i < _heartCrosses.Length && _heartCrosses[i] != null)
                {
                    _heartCrosses[i].gameObject.SetActive(colorBlind && i >= lives);
                }
            }
        }

        private void UpdateMoveLabel()
        {
            if (_moveLabel == null)
            {
                return;
            }

            bool show = _joystick == null || !_joystick.IsDragging;
            if (_moveLabel.gameObject.activeSelf != show)
            {
                _moveLabel.gameObject.SetActive(show);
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

        private bool CanShowLiveHud()
        {
            if (_level == null || _level.IsOver || _level.Player == null)
            {
                return false;
            }

            GameManager manager = GameManager.Instance;
            if (manager == null || manager.State != GameState.Playing)
            {
                return false;
            }

            if (_pausePanel != null && _pausePanel.activeSelf)
            {
                return false;
            }

            if (_helpPanel != null && _helpPanel.activeSelf)
            {
                return false;
            }

            return _tour == null;
        }

        /// <summary>
        /// Keeps suspicious keepers readable even when they are behind the camera.
        /// Updates at 10 Hz and reuses three fixed views, so it adds no per-frame
        /// allocations to the mobile HUD.
        /// </summary>
        private void UpdateThreatIndicators(float deltaTime)
        {
            if (_threatIndicators == null)
            {
                return;
            }

            _threatTimer -= deltaTime;
            if (_threatTimer > 0f)
            {
                return;
            }

            _threatTimer = 0.1f;

            if (!CanShowLiveHud() || _level.Player.IsHidden)
            {
                HideThreatIndicators();
                return;
            }

            Camera camera = ThirdPersonCamera.Instance != null
                ? ThirdPersonCamera.Instance.Camera
                : Camera.main;
            if (camera == null)
            {
                HideThreatIndicators();
                return;
            }

            NpcController first = null;
            NpcController second = null;
            NpcController third = null;
            float firstDistance = float.MaxValue;
            float secondDistance = float.MaxValue;
            float thirdDistance = float.MaxValue;
            Vector3 playerPosition = _level.Player.Position;

            IReadOnlyList<NpcController> npcs = NpcController.Active;
            for (int i = 0; i < npcs.Count; i++)
            {
                NpcController npc = npcs[i];
                if (npc == null || npc.Brain == null || !npc.IsKeeper)
                {
                    continue;
                }

                if (!ThreatIndicatorMath.ShouldShow(npc.Brain.State, npc.Brain.Suspicion))
                {
                    continue;
                }

                float distance = Vector3.Distance(npc.transform.position, playerPosition);
                if (first == null || distance < firstDistance)
                {
                    third = second;
                    thirdDistance = secondDistance;
                    second = first;
                    secondDistance = firstDistance;
                    first = npc;
                    firstDistance = distance;
                }
                else if (second == null || distance < secondDistance)
                {
                    third = second;
                    thirdDistance = secondDistance;
                    second = npc;
                    secondDistance = distance;
                }
                else if (third == null || distance < thirdDistance)
                {
                    third = npc;
                    thirdDistance = distance;
                }
            }

            ApplyThreatIndicator(0, first, camera);
            ApplyThreatIndicator(1, second, camera);
            ApplyThreatIndicator(2, third, camera);
            SetThreatBadge(first != null);
        }

        private void SetThreatBadge(bool alert)
        {
            if (alert == _threatBadgeAlert)
            {
                return;
            }

            _threatBadgeAlert = alert;
            if (_threatBadgeText != null)
            {
                _threatBadgeText.SetText(alert ? "KEEPERS: ALERT" : "KEEPERS: CALM");
                _threatBadgeText.color = alert ? Color.white : UITheme.Ink;
            }

            if (_threatBadgeFill != null)
            {
                _threatBadgeFill.color = alert ? UITheme.Berry : UITheme.Cream;
            }
        }

        private void ApplyThreatIndicator(int slot, NpcController npc, Camera camera)
        {
            ThreatIndicatorView view = _threatIndicators[slot];
            if (npc == null || camera == null)
            {
                if (view.Root != null)
                {
                    view.Root.SetActive(false);
                }

                return;
            }

            Vector3 world = npc.transform.position + Vector3.up * 2.2f;
            Vector3 screen = camera.WorldToScreenPoint(world);
            bool behind = screen.z <= 0f;
            Vector2 point = new Vector2(screen.x, screen.y);
            if (behind)
            {
                point = new Vector2(Screen.width - point.x, Screen.height - point.y);
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _safe, point, null, out Vector2 local))
            {
                view.Root.SetActive(false);
                return;
            }

            Rect rect = _safe.rect;
            rect.xMin += 80f;
            rect.xMax -= 80f;
            rect.yMin += 80f;
            rect.yMax -= 80f;
            if (rect.width <= 0f || rect.height <= 0f)
            {
                view.Root.SetActive(false);
                return;
            }

            if (behind)
            {
                Vector2 direction = local - rect.center;
                if (direction.sqrMagnitude < 0.0001f)
                {
                    direction = Vector2.down;
                }

                local = rect.center + direction.normalized * (rect.width + rect.height + 400f);
            }

            Vector2 position = ThreatIndicatorMath.ClampToRect(
                local, rect, out bool onScreen, out float angle);
            if (behind)
            {
                onScreen = false;
            }

            bool chase = npc.Brain != null && npc.Brain.State == NpcState.Chase;
            float suspicion = npc.Brain != null ? npc.Brain.Suspicion : 0f;
            Color color = chase
                ? UIFactory.Red
                : Color.Lerp(UIFactory.Yellow, UIFactory.Red, Mathf.Clamp01(suspicion));

            view.Root.SetActive(true);
            view.Rect.anchoredPosition = position;

            if (onScreen)
            {
                view.Ring.gameObject.SetActive(true);
                view.Mark.gameObject.SetActive(true);
                view.Arrow.gameObject.SetActive(false);
                view.Ring.color = color;
                view.Mark.color = color;
                view.Ring.fillAmount = chase ? 1f : Mathf.Clamp01(suspicion);
                view.Rect.localScale = Vector3.one;
            }
            else
            {
                view.Ring.gameObject.SetActive(false);
                view.Mark.gameObject.SetActive(false);
                view.Arrow.gameObject.SetActive(true);
                view.Arrow.color = color;
                view.Arrow.rectTransform.localEulerAngles = new Vector3(0f, 0f, angle);

                bool reduceMotion = GameManager.Instance != null &&
                                    GameManager.Instance.Save != null &&
                                    GameManager.Instance.Save.reduceMotion;
                float pulse = !reduceMotion && chase
                    ? 1f + Mathf.Sin(Time.unscaledTime * 8f) * 0.08f
                    : 1f;
                view.Rect.localScale = Vector3.one * pulse;
            }
        }

        private void HideThreatIndicators()
        {
            if (_threatIndicators == null)
            {
                return;
            }

            for (int i = 0; i < _threatIndicators.Length; i++)
            {
                ThreatIndicatorView view = _threatIndicators[i];
                if (view != null && view.Root != null && view.Root.activeSelf)
                {
                    view.Root.SetActive(false);
                }
            }
        }

        /// <summary>Points the late-run compass chip at the level's Golden Banana.</summary>
        private void UpdateBananaCompass(float deltaTime)
        {
            if (_bananaHint == null)
            {
                return;
            }

            _bananaHintTimer -= deltaTime;
            if (_bananaHintTimer > 0f)
            {
                return;
            }

            _bananaHintTimer = 0.15f;

            if (!CanShowLiveHud() || _level.ElapsedSeconds < 30f)
            {
                _bananaHint.SetActive(false);
                return;
            }

            GoldenBanana banana = _level.GoldenBanana;
            if (banana == null || banana.Collected)
            {
                _bananaHint.SetActive(false);
                return;
            }

            Camera camera = ThirdPersonCamera.Instance != null
                ? ThirdPersonCamera.Instance.Camera
                : Camera.main;
            if (camera == null)
            {
                _bananaHint.SetActive(false);
                return;
            }

            Vector3 to = banana.transform.position - _level.Player.Position;
            float distance = to.magnitude;
            float bearing = CompassMath.BearingDegrees(camera.transform.forward, to);
            _bananaHintArrow.rectTransform.localEulerAngles = new Vector3(0f, 0f, -bearing);
            _bananaHintText.text = "GOLDEN BANANA · " + CompassMath.FormatDistance(distance);
            _bananaHint.SetActive(true);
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
                    _comboBackground.gameObject.SetActive(false);
                    _comboBackground.rectTransform.localScale = Vector3.one;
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
            RefreshAdTransparency();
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

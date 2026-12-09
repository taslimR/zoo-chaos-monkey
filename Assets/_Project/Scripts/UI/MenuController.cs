using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZooChaos.Audio;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Player;
using ZooChaos.SaveSystem;

namespace ZooChaos.UI
{
    /// <summary>
    /// Main menu, level select, shop, and settings. Also builds the animated menu
    /// diorama and points the persistent camera at it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MenuController : MonoBehaviour
    {
        private static readonly string[] SkinNames = { "Classic", "Banana", "Party", "Ninja", "Royal", "Robot" };
        private static readonly int[] SkinPrices = { 0, 150, 250, 300, 400, 500 };
        private static readonly Color[] SkinColors =
        {
            new Color(0.45f, 0.28f, 0.16f),
            new Color(0.95f, 0.78f, 0.2f),
            new Color(0.9f, 0.35f, 0.55f),
            new Color(0.15f, 0.16f, 0.2f),
            new Color(0.48f, 0.2f, 0.62f),
            new Color(0.55f, 0.6f, 0.66f)
        };

        private Canvas _canvas;
        private RectTransform _safe;
        private RectTransform _levelGrid;
        private RectTransform _shopGrid;
        private RectTransform _upgradeGrid;

        private GameObject _homeScreen;
        private GameObject _levelsScreen;
        private GameObject _settingsScreen;
        private GameObject _shopScreen;
        private GameObject _howToPlayScreen;
        private GameObject _quitPanel;

        private TextMeshProUGUI _coinsText;
        private TextMeshProUGUI _starsText;
        private TextMeshProUGUI _bananaText;
        private TextMeshProUGUI _masteredText;
        private TextMeshProUGUI _toastText;
        private TextMeshProUGUI _dailyModifierText;
        private TextMeshProUGUI _dailyProgressText;
        private TextMeshProUGUI _dailyStatusText;

        private TextMeshProUGUI _wordmarkTitle;
        private TextMeshProUGUI _continueTitle;
        private TextMeshProUGUI _continueObjective;
        private TextMeshProUGUI _continueButtonLabel;
        private TextMeshProUGUI _nextUnlockText;
        private Image[] _continueStars;
        private int _continueIndex;

        private readonly List<Button> _levelButtons = new List<Button>();
        private readonly List<TextMeshProUGUI> _levelLabels = new List<TextMeshProUGUI>();
        private readonly List<TextMeshProUGUI> _levelRules = new List<TextMeshProUGUI>();
        private readonly List<Image[]> _levelStars = new List<Image[]>();
        private readonly List<Image> _levelBananas = new List<Image>();
        private readonly List<GameObject> _levelLocks = new List<GameObject>();
        private TextMeshProUGUI _levelStickerText;

        private readonly List<Button> _shopButtons = new List<Button>();
        private readonly List<TextMeshProUGUI> _shopButtonLabels = new List<TextMeshProUGUI>();
        private readonly List<Image> _shopCards = new List<Image>();
        private readonly List<Outline> _shopOutlines = new List<Outline>();
        private readonly List<GameObject> _shopSelected = new List<GameObject>();
        private readonly List<GameObject> _shopLocks = new List<GameObject>();
        private readonly List<GameObject> _shopDims = new List<GameObject>();
        private readonly List<GameObject> _shopPricePills = new List<GameObject>();
        private readonly List<TextMeshProUGUI> _shopPriceTexts = new List<TextMeshProUGUI>();
        private TextMeshProUGUI _shopNextUnlockText;

        private readonly List<Button> _upgradeButtons = new List<Button>();
        private readonly List<TextMeshProUGUI> _upgradeCostLabels = new List<TextMeshProUGUI>();
        private readonly List<TextMeshProUGUI> _upgradeEffects = new List<TextMeshProUGUI>();
        private readonly List<TextMeshProUGUI> _upgradeReasons = new List<TextMeshProUGUI>();
        private readonly List<Image[]> _upgradePips = new List<Image[]>();

        private Button _skinsTab;
        private Button _upgradesTab;
        private bool _showUpgrades;

        private TextMeshProUGUI _soundText;
        private TextMeshProUGUI _musicText;
        private TextMeshProUGUI _vibrationText;
        private TextMeshProUGUI _leftHandText;
        private TextMeshProUGUI _sensitivityText;
        private TextMeshProUGUI _qualityText;
        private TextMeshProUGUI _reduceMotionText;
        private TextMeshProUGUI _largeTextLabel;
        private TextMeshProUGUI _colorBlindText;

        private LevelDatabase _database;
        private float _toastTimer;

        private void Start()
        {
            try
            {
                GameSystems.Ensure();

                GameManager manager = GameManager.Instance;
                if (manager != null && manager.State != GameState.MainMenu)
                {
                    manager.States.Force(GameState.MainMenu);
                }

                _database = Resources.Load<LevelDatabase>("ZooChaos/Levels/LevelDatabase");
                BuildDiorama();
                BuildUi();
                ShowHome();
                RefreshAll();
            }
            catch (Exception exception)
            {
                // A construction failure must never leave a silent blank screen.
                // Log the real error for logcat and show something the player can
                // report instead of the empty skybox.
                Debug.LogException(exception);
                ShowStartupError(exception);
            }
        }

        /// <summary>Last-resort screen when the menu cannot be constructed.</summary>
        private void ShowStartupError(Exception exception)
        {
            try
            {
                Canvas canvas = UIFactory.CreateCanvas("Menu_StartupError", 50);
                canvas.transform.SetParent(transform, false);
                UIFactory.Fullscreen(canvas.transform, "Backdrop", new Color(0.08f, 0.07f, 0.06f, 1f));

                TextMeshProUGUI message = UIFactory.Text(canvas.transform, "Message",
                    "MONKEY PRANK\n\nThe menu could not be built.\n" +
                    "Please reinstall the game from the store.\n\n" +
                    exception.GetType().Name + ": " + exception.Message,
                    34f, UIFactory.Cream);
                UIFactory.Place(message.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    Vector2.zero, new Vector2(1500f, 520f));
            }
            catch (Exception fallbackException)
            {
                Debug.LogError($"ZooChaos: could not draw the startup error screen: {fallbackException}");
            }
        }

        private void BuildDiorama()
        {
            GameObject diorama = new GameObject("MenuDiorama");
            diorama.transform.SetParent(transform, false);
            MenuDiorama menu = diorama.AddComponent<MenuDiorama>();
            menu.Build();

            if (ThirdPersonCamera.Instance != null)
            {
                ThirdPersonCamera.Instance.Configure(GameSystems.LoadPlayerConfig());
                ThirdPersonCamera.Instance.EnterMenuMode(new Vector3(0f, 1.1f, 0f));
                ThirdPersonCamera.Instance.ApplyZone(ZonePalette.For(ZoneTheme.Entrance));
            }
        }

        private void BuildUi()
        {
            _canvas = UIFactory.CreateCanvas("Menu_Canvas", 5);
            _canvas.transform.SetParent(transform, false);
            _safe = UIFactory.CreateRect(_canvas.transform, "SafeArea");
            _safe.gameObject.AddComponent<SafeAreaFitter>();

            _homeScreen = BuildHome();
            _levelsScreen = BuildLevelSelect();
            _settingsScreen = BuildSettings();
            _shopScreen = BuildShop();
            _howToPlayScreen = BuildHowToPlay();

            _toastText = UIFactory.Text(_safe, "Toast", string.Empty, 32f, Color.white);
            UIFactory.Place(_toastText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 36f), new Vector2(900f, 52f));
            _toastText.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.6f);

            BuildQuitConfirm();
        }

        /// <summary>
        /// Confirmation shown before leaving the app, so a stray tap on QUIT
        /// cannot close the game by accident.
        /// </summary>
        private void BuildQuitConfirm()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "QuitConfirm");
            _quitPanel = backdrop.gameObject;
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.ChunkyPanel(backdrop.transform, "QuitCard",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(780f, 520f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", UiStrings.QuitTitle,
                UITheme.FontTitle, UITheme.Ink);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -44f), new Vector2(680f, 76f));

            TextMeshProUGUI body = UIFactory.Text(card.transform, "Body", UiStrings.QuitBody,
                UITheme.FontBody, UITheme.Muted);
            UIFactory.Place(body.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -176f), new Vector2(660f, 110f));

            Button confirm = UIFactory.GlossyButton(card.transform, "ConfirmQuit", UiStrings.QuitConfirm,
                UITheme.Berry, Color.white, ConfirmQuit, new Vector2(240f, 86f));
            UIFactory.Place(confirm.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-132f, 56f), new Vector2(240f, 86f));

            Button cancel = UIFactory.GlossyButton(card.transform, "CancelQuit", UiStrings.Cancel,
                UITheme.Muted, Color.white, HideQuitConfirm, new Vector2(240f, 86f));
            UIFactory.Place(cancel.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(132f, 56f), new Vector2(240f, 86f));

            _quitPanel.SetActive(false);
        }

        private GameObject BuildHome()
        {
            RectTransform home = UIFactory.CreateRect(_safe, "Home");
            BuildWordmark(home);
            BuildCurrencyRail(home);
            BuildContinueCard(home);
            BuildDailyCard(home);
            BuildPrimaryActions(home);
            BuildFooter(home);
            return home.gameObject;
        }

        /// <summary>Top-left brand plaque with the mascot face and display wordmark.</summary>
        private void BuildWordmark(Transform home)
        {
            Image plaque = UIFactory.ChunkyPanel(home, "Wordmark",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(plaque.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(48f, -48f), new Vector2(720f, 210f));

            BuildSkinBadge(plaque.transform, "WordmarkMonkey", SkinColors[0],
                new Vector2(0f, 0.5f), new Vector2(84f, 0f));

            TextMeshProUGUI title = UIFactory.Text(plaque.transform, "Title", UiStrings.Brand,
                UITheme.FontDisplay, UITheme.Ink, TextAlignmentOptions.Left);
            UIFactory.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(154f, -20f), new Vector2(540f, 92f));
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 4f;
            title.enableAutoSizing = true;
            title.fontSizeMin = 56f;
            title.fontSizeMax = UITheme.FontDisplay;
            _wordmarkTitle = title;

            TextMeshProUGUI subtitle = UIFactory.Text(plaque.transform, "Subtitle",
                "IN THE ZOO  /  CARTOON STEALTH", 24f, UITheme.Muted, TextAlignmentOptions.Left);
            UIFactory.Place(subtitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(156f, -124f), new Vector2(540f, 34f));
        }

        /// <summary>Top-right coin count, star chip, settings gear, and shop bag.</summary>
        private void BuildCurrencyRail(Transform home)
        {
            Image coinPill = UIFactory.ChunkyPanel(home, "CoinPill",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusMedium);
            UIFactory.Place(coinPill.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-256f, -48f), new Vector2(220f, 72f));

            Image coinChip = UIFactory.CircleImage(coinPill.transform, "CoinChip", UITheme.Banana, 48f);
            UIFactory.Place(coinChip.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(38f, 0f), new Vector2(48f, 48f));
            Image banana = UIFactory.IconImage(coinChip.transform, "Banana", UIIcons.Banana,
                UITheme.Ink, 30f);
            UIFactory.Place(banana.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(30f, 30f));

            _coinsText = UIFactory.Text(coinPill.transform, "Coins", "0", 34f, UITheme.Ink,
                TextAlignmentOptions.Right);
            UIFactory.Place(_coinsText.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-20f, 0f), new Vector2(150f, 48f));

            Image starsChip = UIFactory.ChunkyPanel(home, "StarsChip",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusMedium);
            UIFactory.Place(starsChip.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-48f, -128f), new Vector2(220f, 56f));

            Image starIcon = UIFactory.IconImage(starsChip.transform, "Star", UIIcons.Star,
                UITheme.Banana, 28f);
            UIFactory.Place(starIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(26f, 0f), new Vector2(28f, 28f));

            _starsText = UIFactory.Text(starsChip.transform, "Stars", "STARS 0/36", 22f, UITheme.Ink,
                TextAlignmentOptions.Right);
            UIFactory.Place(_starsText.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-18f, 0f), new Vector2(160f, 38f));

            Button settings = UIFactory.IconButton(home, "SettingsButton", UIIcons.Gear, ShowSettings, 72f);
            UIFactory.Place(settings.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-48f, -48f), new Vector2(72f, 72f));

            Button shop = UIFactory.IconButton(home, "ShopBagButton", UIIcons.Bag, ShowShop, 72f);
            UIFactory.Place(shop.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-136f, -48f), new Vector2(72f, 72f));
        }

        /// <summary>Bottom-left continue card that always points at the next unplayed level.</summary>
        private void BuildContinueCard(Transform home)
        {
            Image card = UIFactory.ChunkyPanel(home, "ContinueCard",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(card.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(48f, 64f), new Vector2(560f, 210f));
            AddCardButton(card, ContinueLevel);

            _continueTitle = UIFactory.Text(card.transform, "LevelTitle",
                "LEVEL 1  /  NEXT LEVEL", 26f, UITheme.Ink, TextAlignmentOptions.Left);
            _continueTitle.fontStyle = FontStyles.Bold;
            _continueTitle.enableAutoSizing = true;
            _continueTitle.fontSizeMin = 18f;
            _continueTitle.fontSizeMax = 26f;
            UIFactory.Place(_continueTitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -14f), new Vector2(512f, 34f));

            _continueStars = new Image[3];
            for (int i = 0; i < _continueStars.Length; i++)
            {
                Image star = UIFactory.IconImage(card.transform, "Star" + i, UIIcons.Star,
                    new Color(0.82f, 0.8f, 0.76f), 22f);
                UIFactory.Place(star.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f),
                    new Vector2(34f + i * 28f, -62f), new Vector2(22f, 22f));
                _continueStars[i] = star;
            }

            _bananaText = UIFactory.Text(card.transform, "GoldenBananas",
                "GOLDEN BANANAS 0/12", 17f, UITheme.Wood, TextAlignmentOptions.Left);
            UIFactory.Place(_bananaText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(118f, -51f), new Vector2(420f, 22f));

            _masteredText = UIFactory.Text(card.transform, "Mastered", "MASTERED 0/12",
                16f, UITheme.Muted, TextAlignmentOptions.Left);
            UIFactory.Place(_masteredText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(118f, -75f), new Vector2(420f, 20f));

            _continueObjective = UIFactory.Text(card.transform, "Objective",
                "Prank 3 props to start the chaos", 18f, UITheme.Ink, TextAlignmentOptions.Left);
            _continueObjective.enableAutoSizing = true;
            _continueObjective.fontSizeMin = 15f;
            _continueObjective.fontSizeMax = 18f;
            UIFactory.Place(_continueObjective.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -96f), new Vector2(512f, 34f));

            _nextUnlockText = UIFactory.Text(card.transform, "NextUnlock", string.Empty,
                14f, UITheme.Muted, TextAlignmentOptions.Left);
            _nextUnlockText.enableAutoSizing = true;
            _nextUnlockText.fontSizeMin = 12f;
            _nextUnlockText.fontSizeMax = 14f;
            UIFactory.Place(_nextUnlockText.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(24f, 16f), new Vector2(292f, 34f));

            Button continueButton = UIFactory.GlossyButton(card.transform, "ContinueButton",
                UiStrings.Continue, UITheme.Banana, UITheme.Ink, ContinueLevel, new Vector2(200f, 56f));
            UIFactory.Place(continueButton.GetComponent<RectTransform>(),
                new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-20f, 20f), new Vector2(200f, 56f));
            _continueButtonLabel = continueButton.GetComponentInChildren<TextMeshProUGUI>();
        }

        /// <summary>
        /// Home-screen daily card. It shows today's deterministic modifiers plus
        /// the persisted streak and best, and starts the run when tapped.
        /// </summary>
        private void BuildDailyCard(Transform parent)
        {
            Image card = UIFactory.ChunkyPanel(parent, "DailyCard",
                new Color(0.13f, 0.31f, 0.24f, 0.97f), UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(card.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(632f, 64f), new Vector2(480f, 190f));
            AddCardButton(card, () => GameManager.Instance?.StartDailyRun());

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", UiStrings.DailyChallenge,
                28f, UITheme.Cream, TextAlignmentOptions.Left);
            title.fontStyle = FontStyles.Bold;
            UIFactory.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -12f), new Vector2(300f, 36f));

            Button play = UIFactory.GlossyButton(card.transform, "DailyPlay", UiStrings.Play,
                UITheme.Banana, UITheme.Ink, () => GameManager.Instance?.StartDailyRun(),
                new Vector2(120f, 46f));
            UIFactory.Place(play.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-18f, 16f), new Vector2(120f, 46f));

            _dailyModifierText = UIFactory.Text(card.transform, "Modifiers", "TODAY",
                19f, UITheme.Cream, TextAlignmentOptions.Left);
            _dailyModifierText.enableAutoSizing = true;
            _dailyModifierText.fontSizeMin = 13f;
            _dailyModifierText.fontSizeMax = 19f;
            UIFactory.Place(_dailyModifierText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -48f), new Vector2(310f, 26f));

            _dailyProgressText = UIFactory.Text(card.transform, "Progress", "STREAK 0  ·  BEST 0",
                19f, new Color(0.75f, 0.93f, 0.8f), TextAlignmentOptions.Left);
            UIFactory.Place(_dailyProgressText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -76f), new Vector2(310f, 26f));

            _dailyStatusText = UIFactory.Text(card.transform, "Status",
                "ONE REWARD PER DAY  ·  RETRIES ALLOWED", 14f, new Color(0.85f, 0.9f, 0.84f),
                TextAlignmentOptions.Left);
            _dailyStatusText.enableAutoSizing = true;
            _dailyStatusText.fontSizeMin = 12f;
            _dailyStatusText.fontSizeMax = 14f;
            UIFactory.Place(_dailyStatusText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -104f), new Vector2(320f, 38f));
        }

        /// <summary>Bottom-right action stack: one primary Play plus three secondary screens.</summary>
        private void BuildPrimaryActions(Transform home)
        {
            Button play = UIFactory.GlossyButton(home, "PlayButton", UiStrings.Play,
                UITheme.Banana, UITheme.Ink, ContinueLevel, new Vector2(360f, 110f), UIIcons.Play);
            UIFactory.Place(play.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-48f, 364f), new Vector2(360f, 110f));

            Button levels = UIFactory.GlossyButton(home, "LevelsButton", UiStrings.Levels,
                UITheme.Leaf, Color.white, ShowLevels, new Vector2(300f, 84f), UIIcons.Star);
            UIFactory.Place(levels.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-48f, 264f), new Vector2(300f, 84f));

            Button shop = UIFactory.GlossyButton(home, "ShopButton", UiStrings.Shop,
                UITheme.Sky, Color.white, ShowShop, new Vector2(300f, 84f), UIIcons.Bag);
            UIFactory.Place(shop.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-48f, 164f), new Vector2(300f, 84f));

            Button howTo = UIFactory.GlossyButton(home, "HowToPlayButton", UiStrings.HowToPlay,
                UITheme.Grape, Color.white, ShowHowToPlay, new Vector2(300f, 84f), UIIcons.Joystick);
            UIFactory.Place(howTo.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-48f, 64f), new Vector2(300f, 84f));
        }

        private void BuildFooter(Transform home)
        {
            TextMeshProUGUI footer = UIFactory.Text(home, "Footer",
                UiStrings.MenuFooter(ReleaseInfo.Version), 18f,
                new Color(1f, 1f, 1f, 0.82f), TextAlignmentOptions.Center);
            UIFactory.Place(footer.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 16f), new Vector2(420f, 26f));
            UIFactory.ApplyTextOutline(footer, new Color(0f, 0f, 0f, 0.45f), 1f);
        }

        /// <summary>Adds a chunky press + click sound to a card that acts as a button.</summary>
        private static Button AddCardButton(Image target, UnityEngine.Events.UnityAction action)
        {
            Button button = target.gameObject.AddComponent<Button>();
            button.targetGraphic = target;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.95f);
            colors.pressedColor = new Color(0.9f, 0.9f, 0.9f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.5f);
            colors.fadeDuration = 0.06f;
            button.colors = colors;

            if (action != null)
            {
                button.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.Play("click", 0.6f);
                    action();
                });
            }

            target.gameObject.AddComponent<UiPress>();
            return button;
        }

        private GameObject BuildLevelSelect()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "LevelsScreen");
            RectTransform root = backdrop.rectTransform;
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            Image card = UIFactory.ChunkyPanel(root, "LevelsCard",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1420f, 880f));

            Image ribbon = UIFactory.Ribbon(card.transform, "TitleRibbon", UiStrings.SelectLevel,
                UITheme.Leaf, Color.white);
            UIFactory.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -18f), new Vector2(620f, 84f));

            Image sticker = UIFactory.Sticker(card.transform, "StarsSticker", "STARS 0/36", UITheme.Banana);
            UIFactory.Place(sticker.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-30f, -26f), new Vector2(210f, 60f));
            _levelStickerText = sticker.GetComponentInChildren<TextMeshProUGUI>();

            _levelGrid = UIFactory.CreateRect(card.transform, "Grid");
            UIFactory.Place(_levelGrid, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -6f), new Vector2(1240f, 650f));

            BuildLevelButtons();

            Button back = UIFactory.GlossyButton(card.transform, "Back", UiStrings.Back,
                UITheme.Muted, Color.white, ShowHome, new Vector2(280f, 72f));
            UIFactory.Place(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 30f), new Vector2(280f, 72f));

            backdrop.gameObject.SetActive(false);
            return backdrop.gameObject;
        }

        private void BuildLevelButtons()
        {
            _levelButtons.Clear();
            _levelLabels.Clear();
            _levelRules.Clear();
            _levelStars.Clear();
            _levelBananas.Clear();
            _levelLocks.Clear();

            int count = _database != null && _database.Count > 0 ? _database.Count : 12;
            for (int i = 0; i < count; i++)
            {
                int index = i;
                int row = i / 4;
                int column = i % 4;
                float x = -450f + column * 300f;
                float y = 200f - row * 200f;

                Image background = UIFactory.ChunkyPanel(_levelGrid, "Level" + i,
                    new Color(0.99f, 0.95f, 0.87f), UITheme.Outline, UITheme.RadiusMedium);
                UIFactory.Place(background.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x, y), new Vector2(272f, 168f));
                Button button = AddCardButton(background, () => PlayLevel(index));

                TextMeshProUGUI label = UIFactory.Text(background.transform, "Label", string.Empty,
                    26f, UITheme.Ink, TextAlignmentOptions.Top);
                label.textWrappingMode = TextWrappingModes.Normal;
                label.enableAutoSizing = true;
                label.fontSizeMin = 18f;
                label.fontSizeMax = 26f;
                UIFactory.Place(label.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(0f, -8f), new Vector2(238f, 66f));

                // Golden Banana badge (hidden until collected)
                Image banana = UIFactory.Panel(background.transform, "GoldenBananaBadge",
                    new Color(1f, 0.82f, 0.16f));
                UIFactory.Place(banana.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f),
                    new Vector2(-34f, 22f), new Vector2(50f, 20f));
                banana.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -26f);
                Image bananaTip = UIFactory.CircleImage(banana.transform, "Tip",
                    new Color(0.42f, 0.28f, 0.1f), 7f);
                bananaTip.rectTransform.anchoredPosition = new Vector2(-22f, 0f);
                banana.gameObject.SetActive(false);

                Image lockIcon = UIFactory.IconImage(background.transform, "LockIcon", UIIcons.Lock,
                    new Color(0.32f, 0.29f, 0.25f), 26f);
                UIFactory.Place(lockIcon.rectTransform, new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                    new Vector2(-23f, -23f), new Vector2(26f, 26f));
                lockIcon.gameObject.SetActive(false);

                TextMeshProUGUI rules = UIFactory.Text(background.transform, "StarRules", string.Empty,
                    15f, UITheme.Muted);
                UIFactory.Place(rules.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(0f, -58f), new Vector2(244f, 74f));
                rules.textWrappingMode = TextWrappingModes.Normal;
                rules.fontSize = 15f;

                Image[] stars = new Image[3];
                for (int s = 0; s < 3; s++)
                {
                    Image star = UIFactory.IconImage(background.transform, "Star" + s, UIIcons.Star,
                        new Color(0.82f, 0.8f, 0.76f), 20f);
                    UIFactory.Place(star.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                        new Vector2((s - 1) * 30f, 16f), new Vector2(20f, 20f));
                    stars[s] = star;
                }

                _levelButtons.Add(button);
                _levelLabels.Add(label);
                _levelRules.Add(rules);
                _levelStars.Add(stars);
                _levelBananas.Add(banana);
                _levelLocks.Add(lockIcon.gameObject);
            }
        }

        private GameObject BuildSettings()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "SettingsScreen");
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.ChunkyPanel(backdrop.transform, "SettingsCard",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1100f, 780f));

            Image ribbon = UIFactory.Ribbon(card.transform, "TitleRibbon", UiStrings.SettingsTitle,
                UITheme.Grape, Color.white);
            UIFactory.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -18f), new Vector2(620f, 84f));

            Image sticker = UIFactory.Sticker(card.transform, "OfflineSticker", "OFFLINE", UITheme.Banana);
            UIFactory.Place(sticker.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-30f, -110f), new Vector2(210f, 60f));

            _soundText = SettingRow(card.transform, "SOUND", new Vector2(-250f, 140f), ToggleSound);
            _musicText = SettingRow(card.transform, "MUSIC", new Vector2(-250f, 50f), ToggleMusic);
            _vibrationText = SettingRow(card.transform, "VIBRATION", new Vector2(-250f, -40f), ToggleVibration);
            _leftHandText = SettingRow(card.transform, "CONTROLS", new Vector2(-250f, -130f), ToggleLeftHanded);
            _sensitivityText = SettingRow(card.transform, "SENSITIVITY", new Vector2(250f, 140f), CycleSensitivity);
            _qualityText = SettingRow(card.transform, "GRAPHICS", new Vector2(250f, 50f), CycleQuality);
            _reduceMotionText = SettingRow(card.transform, "REDUCE MOTION", new Vector2(250f, -40f), ToggleReduceMotion);
            _largeTextLabel = SettingRow(card.transform, "TEXT SIZE", new Vector2(-250f, -220f), ToggleLargeText);
            _colorBlindText = SettingRow(card.transform, "COLOR BLIND", new Vector2(250f, -220f), ToggleColorBlindSafe);
            SettingRow(card.transform, "REPLAY TUTORIAL", new Vector2(250f, -130f), ReplayTutorial,
                "ReplayTutorialRow");

            Button reset = UIFactory.GlossyButton(card.transform, "Reset", "RESET PROGRESS",
                UITheme.Berry, Color.white, ResetProgress, new Vector2(320f, 64f));
            UIFactory.Place(reset.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-350f, 28f), new Vector2(320f, 64f));

            Button quit = UIFactory.GlossyButton(card.transform, "Quit", UiStrings.QuitGame,
                UITheme.Muted, Color.white, RequestQuit, new Vector2(240f, 64f));
            UIFactory.Place(quit.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 28f), new Vector2(240f, 64f));

            Button back = UIFactory.GlossyButton(card.transform, "Back", UiStrings.Back,
                UITheme.Leaf, Color.white, ShowHome, new Vector2(280f, 68f));
            UIFactory.Place(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(330f, 28f), new Vector2(280f, 68f));

            backdrop.gameObject.SetActive(false);
            return backdrop.gameObject;
        }

        private TextMeshProUGUI SettingRow(Transform card, string label, Vector2 position,
            Action action, string objectName = null)
        {
            string name = string.IsNullOrEmpty(objectName) ? label + "Row" : objectName;
            Button button = UIFactory.GlossyButton(card, name, label,
                new Color(1f, 0.95f, 0.87f), UITheme.Ink, action, new Vector2(460f, 72f));
            UIFactory.Place(button.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), position, new Vector2(460f, 72f));
            return button.GetComponentInChildren<TextMeshProUGUI>();
        }

        private GameObject BuildShop()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "ShopScreen");
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.ChunkyPanel(backdrop.transform, "ShopCard",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1420f, 880f));

            Image ribbon = UIFactory.Ribbon(card.transform, "TitleRibbon", UiStrings.ShopTitle,
                UITheme.Sky, Color.white);
            UIFactory.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -18f), new Vector2(620f, 84f));

            _skinsTab = UIFactory.GlossyButton(card.transform, "SkinsTab", "SKINS",
                UITheme.Leaf, Color.white, () => SetShopTab(false), new Vector2(230f, 60f), UIIcons.Banana);
            UIFactory.Place(_skinsTab.GetComponent<RectTransform>(), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(-140f, -118f), new Vector2(230f, 60f));

            _upgradesTab = UIFactory.GlossyButton(card.transform, "UpgradesTab", "UPGRADES",
                UITheme.Muted, Color.white, () => SetShopTab(true), new Vector2(230f, 60f), UIIcons.Sparkle);
            UIFactory.Place(_upgradesTab.GetComponent<RectTransform>(), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(140f, -118f), new Vector2(230f, 60f));

            Image nextUnlock = UIFactory.ChunkyPanel(card.transform, "NextUnlockCard",
                UITheme.Banana, UITheme.Outline, UITheme.RadiusMedium);
            UIFactory.Place(nextUnlock.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-24f, -118f), new Vector2(380f, 86f));

            TextMeshProUGUI nextTitle = UIFactory.Text(nextUnlock.transform, "Title",
                UiStrings.NextUnlock, 18f, UITheme.Ink, TextAlignmentOptions.Left);
            nextTitle.fontStyle = FontStyles.Bold;
            UIFactory.Place(nextTitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -10f), new Vector2(340f, 24f));
            _shopNextUnlockText = UIFactory.Text(nextUnlock.transform, "Detail", string.Empty,
                21f, UITheme.Ink, TextAlignmentOptions.Left);
            UIFactory.Place(_shopNextUnlockText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -40f), new Vector2(340f, 32f));

            _shopGrid = UIFactory.CreateRect(card.transform, "ShopGrid");
            UIFactory.Place(_shopGrid, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -216f), new Vector2(1300f, 560f));

            _upgradeGrid = UIFactory.CreateRect(card.transform, "UpgradeGrid");
            UIFactory.Place(_upgradeGrid, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -216f), new Vector2(1300f, 560f));

            BuildShopCards();
            BuildUpgradeCards();
            SetShopTab(false);

            Button back = UIFactory.GlossyButton(card.transform, "Back", UiStrings.Back,
                UITheme.Muted, Color.white, ShowHome, new Vector2(280f, 72f));
            UIFactory.Place(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 24f), new Vector2(280f, 72f));

            backdrop.gameObject.SetActive(false);
            return backdrop.gameObject;
        }

        private GameObject BuildHowToPlay()
        {
            return HowToPlayView.Build(_safe, ShowHome);
        }

        private void BuildShopCards()
        {
            _shopButtons.Clear();
            _shopButtonLabels.Clear();
            _shopCards.Clear();
            _shopOutlines.Clear();
            _shopSelected.Clear();
            _shopLocks.Clear();
            _shopDims.Clear();
            _shopPricePills.Clear();
            _shopPriceTexts.Clear();

            for (int i = 0; i < SkinNames.Length; i++)
            {
                int index = i;
                int column = i % 3;
                int row = i / 3;
                float x = -420f + column * 420f;
                float y = 140f - row * 280f;

                Image item = UIFactory.ChunkyPanel(_shopGrid, "Skin" + i,
                    new Color(0.99f, 0.95f, 0.87f), UITheme.Outline, UITheme.RadiusMedium);
                UIFactory.Place(item.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x, y), new Vector2(360f, 250f));

                // Icon sits in the upper-left of the card; the name, lock, and
                // price pill occupy the right column so nothing overlaps.
                BuildSkinBadge(item.transform, "Badge", SkinColors[i],
                    new Vector2(0f, 1f), new Vector2(72f, -72f));

                TextMeshProUGUI name = UIFactory.Text(item.transform, "Name", SkinNames[i],
                    26f, UITheme.Ink, TextAlignmentOptions.Left);
                name.fontStyle = FontStyles.Bold;
                name.enableAutoSizing = true;
                name.fontSizeMin = 18f;
                name.fontSizeMax = 26f;
                UIFactory.Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(132f, -16f), new Vector2(160f, 34f));

                Image lockIcon = UIFactory.IconImage(item.transform, "LockIcon", UIIcons.Lock,
                    new Color(0.32f, 0.29f, 0.25f), 24f);
                UIFactory.Place(lockIcon.rectTransform, new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                    new Vector2(-23f, -23f), new Vector2(24f, 24f));
                lockIcon.gameObject.SetActive(false);

                Button action = UIFactory.Button(item.transform, "Action", "BUY", UITheme.Leaf,
                    Color.white, () => BuySkin(index), 26f);
                UIFactory.Place(action.GetComponent<RectTransform>(), new Vector2(0.5f, 0f),
                    new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(320f, 54f));

                Image dim = UIFactory.Panel(item.transform, "LockDim",
                    new Color(0.08f, 0.06f, 0.05f, 0.22f), false);
                dim.rectTransform.anchorMin = Vector2.zero;
                dim.rectTransform.anchorMax = Vector2.one;
                dim.rectTransform.offsetMin = Vector2.zero;
                dim.rectTransform.offsetMax = Vector2.zero;
                dim.raycastTarget = false;
                dim.gameObject.SetActive(false);

                Image pricePill = UIFactory.ChunkyPanel(item.transform, "PricePill",
                    UITheme.Ink, UITheme.Outline, UITheme.RadiusSmall);
                UIFactory.Place(pricePill.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                    new Vector2(-18f, -58f), new Vector2(150f, 30f));

                Image coin = UIFactory.IconImage(pricePill.transform, "Coin", UIIcons.Banana,
                    UITheme.Banana, 18f);
                UIFactory.Place(coin.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(18f, 0f), new Vector2(18f, 18f));

                TextMeshProUGUI priceText = UIFactory.Text(pricePill.transform, "PriceText",
                    string.Empty, 18f, UITheme.Cream, TextAlignmentOptions.Right);
                UIFactory.Place(priceText.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                    new Vector2(-12f, 0f), new Vector2(106f, 24f));

                Image selected = UIFactory.Sticker(item.transform, "SelectedSticker",
                    UiStrings.Selected, UITheme.Banana);
                UIFactory.Place(selected.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f),
                    new Vector2(-14f, 72f), new Vector2(170f, 56f));
                selected.gameObject.SetActive(false);

                // Lock badge and price pill must stay readable above the dim veil.
                lockIcon.rectTransform.SetAsLastSibling();
                pricePill.rectTransform.SetAsLastSibling();

                _shopButtons.Add(action);
                _shopButtonLabels.Add(action.GetComponentInChildren<TextMeshProUGUI>());
                _shopCards.Add(item);
                _shopOutlines.Add(item.GetComponent<Outline>());
                _shopSelected.Add(selected.gameObject);
                _shopLocks.Add(lockIcon.gameObject);
                _shopDims.Add(dim.gameObject);
                _shopPricePills.Add(pricePill.gameObject);
                _shopPriceTexts.Add(priceText);
            }
        }

        /// <summary>
        /// Builds one card per permanent upgrade. Each card carries tier pips, the
        /// current effect, the next cost and level gate, and a lock reason line.
        /// </summary>
        private void BuildUpgradeCards()
        {
            _upgradeButtons.Clear();
            _upgradeCostLabels.Clear();
            _upgradeEffects.Clear();
            _upgradeReasons.Clear();
            _upgradePips.Clear();

            for (int i = 0; i < UpgradeCatalog.Count; i++)
            {
                int index = i;
                int column = i % 3;
                int row = i / 3;
                float x = -420f + column * 420f;
                float y = 130f - row * 260f;

                Image item = UIFactory.ChunkyPanel(_upgradeGrid, "Upgrade" + i,
                    new Color(0.99f, 0.95f, 0.87f), UITheme.Outline, UITheme.RadiusMedium);
                UIFactory.Place(item.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x, y), new Vector2(360f, 230f));

                UpgradeDefinition definition = UpgradeCatalog.Get(i);
                TextMeshProUGUI name = UIFactory.Text(item.transform, "Name", definition.DisplayName,
                    23f, UITheme.Ink, TextAlignmentOptions.Left);
                name.fontStyle = FontStyles.Bold;
                UIFactory.Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(18f, -10f), new Vector2(250f, 30f));

                Image[] pips = new Image[UpgradeCatalog.MaxTier];
                for (int p = 0; p < pips.Length; p++)
                {
                    pips[p] = UIFactory.CircleImage(item.transform, "Pip" + p,
                        new Color(0.82f, 0.8f, 0.76f), 18f);
                    UIFactory.Place(pips[p].rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                        new Vector2(-18f - p * 24f, -16f), new Vector2(18f, 18f));
                }

                _upgradePips.Add(pips);

                TextMeshProUGUI effect = UIFactory.Text(item.transform, "Effect",
                    UpgradeCatalog.EffectText(i, 0), 18f, UITheme.Muted, TextAlignmentOptions.Left);
                UIFactory.Place(effect.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(18f, -42f), new Vector2(324f, 24f));

                TextMeshProUGUI cost = UIFactory.Text(item.transform, "Cost", string.Empty,
                    17f, UITheme.Ink, TextAlignmentOptions.Left);
                UIFactory.Place(cost.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(18f, -68f), new Vector2(324f, 22f));

                TextMeshProUGUI reason = UIFactory.Text(item.transform, "Reason", string.Empty,
                    15f, UITheme.Berry, TextAlignmentOptions.Left);
                UIFactory.Place(reason.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(18f, -92f), new Vector2(324f, 22f));

                Button action = UIFactory.GlossyButton(item.transform, "Action", "BUY",
                    UITheme.Leaf, Color.white, () => BuyUpgrade(index), new Vector2(320f, 50f));
                UIFactory.Place(action.GetComponent<RectTransform>(), new Vector2(0.5f, 0f),
                    new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(320f, 50f));

                _upgradeButtons.Add(action);
                _upgradeCostLabels.Add(cost);
                _upgradeEffects.Add(effect);
                _upgradeReasons.Add(reason);
            }
        }

        /// <summary>
        /// Draws the per-skin shop logo: a monkey head tinted in the skin colour.
        /// Built from UI circles so it needs no sprite assets.
        /// </summary>
        private static void BuildSkinBadge(Transform parent, string name, Color skin)
        {
            BuildSkinBadge(parent, name, skin, new Vector2(0f, 1f), new Vector2(78f, -78f));
        }

        private static void BuildSkinBadge(Transform parent, string name, Color skin,
            Vector2 anchor, Vector2 position)
        {
            Image head = UIFactory.CircleImage(parent, name, skin, 100f);
            UIFactory.Place(head.rectTransform, anchor, new Vector2(0.5f, 0.5f),
                position, new Vector2(100f, 100f));

            Color ear = Color.Lerp(skin, Color.black, 0.18f);
            Image leftEar = UIFactory.CircleImage(head.transform, "EarLeft", ear, 34f);
            UIFactory.Place(leftEar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-47f, 13f), new Vector2(34f, 34f));

            Image rightEar = UIFactory.CircleImage(head.transform, "EarRight", ear, 34f);
            UIFactory.Place(rightEar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(47f, 13f), new Vector2(34f, 34f));

            Image muzzle = UIFactory.CircleImage(head.transform, "Muzzle", new Color(1f, 0.91f, 0.8f), 50f);
            UIFactory.Place(muzzle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -16f), new Vector2(50f, 50f));

            Image leftEye = UIFactory.CircleImage(head.transform, "EyeLeft", UIFactory.Ink, 10f);
            UIFactory.Place(leftEye.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-16f, 14f), new Vector2(10f, 10f));

            Image rightEye = UIFactory.CircleImage(head.transform, "EyeRight", UIFactory.Ink, 10f);
            UIFactory.Place(rightEye.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(16f, 14f), new Vector2(10f, 10f));
        }

        private void ShowHome()
        {
            SetScreen(_homeScreen);
            RefreshDailyCard();
        }

        private void ShowLevels()
        {
            SetScreen(_levelsScreen);
            RefreshLevelButtons();
        }

        private void ShowSettings()
        {
            SetScreen(_settingsScreen);
            RefreshSettings();
        }

        private void ShowShop()
        {
            SetScreen(_shopScreen);
            RefreshShop();
        }

        private void ShowHowToPlay()
        {
            SetScreen(_howToPlayScreen);
        }

        private void SetScreen(GameObject screen)
        {
            _homeScreen.SetActive(screen == _homeScreen);
            _levelsScreen.SetActive(screen == _levelsScreen);
            _settingsScreen.SetActive(screen == _settingsScreen);
            _shopScreen.SetActive(screen == _shopScreen);
            _howToPlayScreen.SetActive(screen == _howToPlayScreen);
            RefreshHeader();
        }

        private void RefreshAll()
        {
            RefreshHeader();
            RefreshLevelButtons();
            RefreshSettings();
            RefreshShop();
            RefreshDailyCard();
        }

        /// <summary>Refreshes the home daily card from today's UTC plan and profile.</summary>
        private void RefreshDailyCard()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || _dailyModifierText == null)
            {
                return;
            }

            int levelCount = _database != null && _database.Count > 0
                ? _database.Count
                : (manager.Config != null ? manager.Config.totalLevels : SaveData.DefaultLevelCount);
            DailyChallengePlan plan = DailyChallenge.Today(levelCount);
            SaveData save = manager.Save;

            _dailyModifierText.text = $"LEVEL {plan.LevelIndex + 1}  ·  {plan.ModifierSummary()}";
            _dailyProgressText.text = $"STREAK {save.dailyStreak}  ·  BEST {save.dailyBest}";

            if (_dailyStatusText != null)
            {
                _dailyStatusText.text = DailyChallengeProgress.HasRewardedToday(save, DateTime.UtcNow)
                    ? "CLEARED TODAY  ·  COME BACK TOMORROW"
                    : $"CLEAR FOR +{DailyChallenge.CompletionRewardCoins} COINS  ·  RETRY ANYTIME";
            }
        }

        /// <summary>Today's modifier line; exposed for UI verification.</summary>
        public string DailyModifierText => _dailyModifierText != null ? _dailyModifierText.text : null;

        /// <summary>Today's streak/best line; exposed for UI verification.</summary>
        public string DailyProgressText => _dailyProgressText != null ? _dailyProgressText.text : null;

        /// <summary>Hero wordmark text; exposed for UI verification.</summary>
        public string WordmarkText => _wordmarkTitle != null ? _wordmarkTitle.text : null;

        /// <summary>Continue-card heading such as "LEVEL 3  /  ENTRANCE MAYHEM".</summary>
        public string ContinueCardTitle => _continueTitle != null ? _continueTitle.text : null;

        /// <summary>Continue-card action label, "CONTINUE" or "START ADVENTURE".</summary>
        public string ContinueButtonLabel => _continueButtonLabel != null ? _continueButtonLabel.text : null;

        /// <summary>Continue-card unlock hint.</summary>
        public string NextUnlockText => _nextUnlockText != null ? _nextUnlockText.text : null;

        /// <summary>Level index targeted by the continue card.</summary>
        public int ContinueCardLevelIndex => _continueIndex;

        private void RefreshHeader()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            SaveData save = manager.Save;
            int levelCount = manager.Config.totalLevels;
            int totalStars = LevelProgress.TotalStars(save.stars);
            int totalGoldenBananas = LevelProgress.TotalGoldenBananas(save.goldenBananas, levelCount);
            int totalMastered = LevelProgress.TotalMastered(save.stars, save.goldenBananas, levelCount);

            if (_coinsText != null)
            {
                _coinsText.text = save.coins.ToString();
            }

            if (_starsText != null)
            {
                _starsText.text = $"STARS {totalStars}/{LevelProgress.MaxStars(levelCount)}";
            }

            if (_bananaText != null)
            {
                _bananaText.text = $"GOLDEN BANANAS {totalGoldenBananas}/{levelCount}";
            }

            if (_masteredText != null)
            {
                _masteredText.text = $"MASTERED {totalMastered}/{levelCount}";
            }

            if (_levelStickerText != null)
            {
                _levelStickerText.text = $"STARS {totalStars}/{LevelProgress.MaxStars(levelCount)}";
            }

            RefreshContinueCard(save, levelCount, totalStars);
        }

        /// <summary>
        /// Points the hero continue card at the first unfinished unlocked level and
        /// falls back to the final level once every stage is complete.
        /// </summary>
        private void RefreshContinueCard(SaveData save, int levelCount, int totalStars)
        {
            if (_continueTitle == null || _database == null || _database.Count == 0)
            {
                return;
            }

            int count = Mathf.Min(levelCount, _database.Count);
            _continueIndex = Mathf.Clamp(save.unlockedLevels - 1, 0, Mathf.Max(0, count - 1));

            LevelDefinition definition = _database.Get(_continueIndex);
            _continueTitle.text = UiStrings.ContinueTitle(
                _continueIndex + 1,
                definition != null ? definition.displayName : string.Empty);

            if (_continueObjective != null)
            {
                _continueObjective.text = definition != null ? definition.objectiveText : string.Empty;
            }

            int stars = save.stars != null && _continueIndex < save.stars.Length
                ? Mathf.Clamp(save.stars[_continueIndex], 0, 3)
                : 0;
            if (_continueStars != null)
            {
                for (int i = 0; i < _continueStars.Length; i++)
                {
                    if (_continueStars[i] != null)
                    {
                        _continueStars[i].color = i < stars
                            ? UITheme.Banana
                            : new Color(0.82f, 0.8f, 0.76f);
                    }
                }
            }

            if (_continueButtonLabel != null)
            {
                bool newPlayer = save.unlockedLevels <= 1 && totalStars <= 0;
                _continueButtonLabel.text = newPlayer ? UiStrings.StartAdventure : UiStrings.Continue;
            }

            if (_nextUnlockText != null)
            {
                bool allUnlocked = count <= 0 || save.unlockedLevels >= count;
                _nextUnlockText.text = UiStrings.NextUnlockLine(
                    Mathf.Clamp(save.unlockedLevels, 1, Mathf.Max(1, count)),
                    Mathf.Clamp(save.unlockedLevels + 1, 1, Mathf.Max(1, count)),
                    allUnlocked);
            }
        }

        private void RefreshLevelButtons()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || _levelButtons.Count == 0)
            {
                return;
            }

            SaveData save = manager.Save;

            for (int i = 0; i < _levelButtons.Count; i++)
            {
                LevelDefinition definition = _database != null ? _database.Get(i) : null;
                bool unlocked = LevelProgress.IsUnlocked(save.unlockedLevels, i);
                bool available = definition != null;

                Button button = _levelButtons[i];
                button.interactable = unlocked && available;

                Image background = button.GetComponent<Image>();
                background.color = !available
                    ? new Color(0.86f, 0.84f, 0.8f)
                    : (unlocked ? new Color(0.99f, 0.95f, 0.87f) : new Color(0.86f, 0.84f, 0.8f));

                string world = definition != null
                    ? WorldCatalog.Get(definition.ResolvedWorld).ShortName
                    : "MISSING";

                int stars = save.stars != null && i < save.stars.Length ? save.stars[i] : 0;
                bool collected = save.goldenBananas != null && i < save.goldenBananas.Length && save.goldenBananas[i];
                bool mastered = unlocked && LevelProgress.IsMastered(stars, collected);

                TextMeshProUGUI label = _levelLabels[i];
                label.fontSizeMax = mastered ? 23f : 26f;

                if (!available)
                {
                    label.text = $"{i + 1}\nMISSING";
                    label.color = UIFactory.Ink;
                }
                else if (!unlocked)
                {
                    label.text = $"{i + 1}\nLOCKED";
                    label.color = UIFactory.Ink;
                }
                else if (mastered)
                {
                    label.text = $"{i + 1} · MASTERED\n{world}";
                    label.color = new Color(0.55f, 0.42f, 0.05f);
                }
                else
                {
                    label.text = $"{i + 1}\n{world}";
                    label.color = UIFactory.Ink;
                }

                for (int s = 0; s < _levelStars[i].Length; s++)
                {
                    _levelStars[i][s].color = s < stars
                        ? UIFactory.Yellow
                        : new Color(0.82f, 0.8f, 0.76f, 0.9f);
                }

                Image banana = _levelBananas[i];
                if (banana != null)
                {
                    banana.gameObject.SetActive(collected);
                }

                if (i < _levelLocks.Count && _levelLocks[i] != null)
                {
                    _levelLocks[i].SetActive(!unlocked || !available);
                }

                TextMeshProUGUI rules = _levelRules[i];
                if (rules != null)
                {
                    // Locked cards show LOCKED plus a dimmed card; star rules
                    // behind the veil read as visual noise, so hide them.
                    bool showRules = unlocked && available;
                    rules.gameObject.SetActive(showRules);
                    if (showRules)
                    {
                        rules.text = LevelProgress.StarRuleText(definition.star2Chaos, definition.star3Chaos);
                    }
                }
            }
        }

        /// <summary>
        /// Whether the collected Golden Banana badge is showing for a level.
        /// Exposed for the PlayMode badge test and future accessibility checks.
        /// </summary>
        public bool IsGoldenBananaBadgeVisible(int levelIndex)
        {
            return levelIndex >= 0 &&
                   levelIndex < _levelBananas.Count &&
                   _levelBananas[levelIndex] != null &&
                   _levelBananas[levelIndex].gameObject.activeSelf;
        }

        /// <summary>Header text such as "GOLDEN BANANAS 3/12"; null before the UI is built.</summary>
        public string GoldenBananaTotalText => _bananaText != null ? _bananaText.text : null;

        /// <summary>Header text such as "MASTERED 2/12"; null before the UI is built.</summary>
        public string MasteredTotalText => _masteredText != null ? _masteredText.text : null;

        /// <summary>Level-card label; empty when the index is out of range.</summary>
        public string LevelLabelText(int levelIndex)
        {
            return levelIndex >= 0 && levelIndex < _levelLabels.Count && _levelLabels[levelIndex] != null
                ? _levelLabels[levelIndex].text
                : string.Empty;
        }

        /// <summary>Star-rule line under a level button; empty when the level is missing.</summary>
        public string StarRuleTextForLevel(int levelIndex)
        {
            return levelIndex >= 0 && levelIndex < _levelRules.Count && _levelRules[levelIndex] != null
                ? _levelRules[levelIndex].text
                : string.Empty;
        }

        private void RefreshSettings()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            SaveData save = manager.Save;
            SetLabel(_soundText, "SOUND: " + (save.soundEnabled ? "ON" : "OFF"));
            SetLabel(_musicText, "MUSIC: " + (save.musicEnabled ? "ON" : "OFF"));
            SetLabel(_vibrationText, "VIBRATION: " + (save.vibrationEnabled ? "ON" : "OFF"));
            SetLabel(_leftHandText, "CONTROLS: " + (save.leftHanded ? "LEFT HANDED" : "RIGHT HANDED"));
            SetLabel(_sensitivityText, $"SENSITIVITY: {save.sensitivity:0.0}x");
            SetLabel(_qualityText, "GRAPHICS: " + QualityName(save.quality));
            SetLabel(_reduceMotionText, "REDUCE MOTION: " + (save.reduceMotion ? "ON" : "OFF"));
            SetLabel(_largeTextLabel, UITextScale.Label(save.largeText));
            SetLabel(_colorBlindText, "COLOR BLIND: " + (save.colorBlindSafe ? "ON" : "OFF"));
        }

        private void RefreshShop()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            RefreshSkinCards(manager.Save);
            RefreshUpgradeCards(manager.Save);
            RefreshShopTabs();
            RefreshShopNextUnlock(manager.Save);
        }

        private void RefreshSkinCards(SaveData save)
        {
            for (int i = 0; i < _shopButtons.Count; i++)
            {
                string name = SkinNames[i];
                bool owned = save.ownedSkins != null && save.ownedSkins.Contains(name);
                bool equipped = save.selectedSkin == name;

                Button button = _shopButtons[i];
                TextMeshProUGUI label = _shopButtonLabels[i];

                if (equipped)
                {
                    label.text = "EQUIPPED";
                    button.interactable = false;
                }
                else if (owned)
                {
                    label.text = "EQUIP";
                    button.interactable = true;
                }
                else
                {
                    label.text = SkinPrices[i] <= 0 ? "FREE" : "BUY  " + SkinPrices[i];
                    button.interactable = save.coins >= SkinPrices[i];
                }

                if (i < _shopCards.Count && _shopOutlines[i] != null)
                {
                    Outline outline = _shopOutlines[i];
                    outline.effectColor = equipped ? UITheme.Banana : UITheme.Outline;
                    float width = equipped ? UITheme.OutlineThick : UITheme.OutlineThin;
                    outline.effectDistance = new Vector2(width, -width);
                }

                Toggle(_shopSelected, i, equipped);
                Toggle(_shopLocks, i, !owned);
                Toggle(_shopDims, i, !owned);
                Toggle(_shopPricePills, i, !owned && SkinPrices[i] > 0);

                if (i < _shopPriceTexts.Count && _shopPriceTexts[i] != null)
                {
                    _shopPriceTexts[i].text = SkinPrices[i].ToString();
                }
            }
        }

        /// <summary>Shows the cheapest skin the player still does not own.</summary>
        private void RefreshShopNextUnlock(SaveData save)
        {
            if (_shopNextUnlockText == null)
            {
                return;
            }

            for (int i = 0; i < SkinNames.Length; i++)
            {
                bool owned = save.ownedSkins != null && save.ownedSkins.Contains(SkinNames[i]);
                if (!owned)
                {
                    _shopNextUnlockText.text = SkinPrices[i] <= 0
                        ? SkinNames[i] + "  ·  FREE"
                        : SkinNames[i] + "  ·  " + SkinPrices[i] + " COINS";
                    return;
                }
            }

            _shopNextUnlockText.text = UiStrings.AllSkinsOwned;
        }

        private static void Toggle(List<GameObject> list, int index, bool visible)
        {
            if (index >= 0 && index < list.Count && list[index] != null)
            {
                list[index].SetActive(visible);
            }
        }

        private void RefreshUpgradeCards(SaveData save)
        {
            int playerLevel = LevelProgress.PlayerLevel(save.xp);
            for (int i = 0; i < _upgradeButtons.Count; i++)
            {
                int tier = UpgradeCatalog.GetTier(save.upgradeLevels, i);
                Image[] pips = _upgradePips[i];
                for (int p = 0; p < pips.Length; p++)
                {
                    pips[p].color = p < tier
                        ? UIFactory.Yellow
                        : new Color(0.82f, 0.8f, 0.76f, 0.9f);
                }

                TextMeshProUGUI effect = _upgradeEffects[i];
                effect.text = UpgradeCatalog.EffectText(i, tier);

                TextMeshProUGUI cost = _upgradeCostLabels[i];
                TextMeshProUGUI reason = _upgradeReasons[i];
                Button button = _upgradeButtons[i];
                TextMeshProUGUI buttonLabel = button.GetComponentInChildren<TextMeshProUGUI>();

                if (tier >= UpgradeCatalog.MaxTier)
                {
                    cost.text = "MAX TIER";
                    reason.text = "Fully upgraded";
                    reason.color = UIFactory.Green;
                    buttonLabel.text = "MAXED";
                    button.interactable = false;
                    continue;
                }

                int nextTier = tier + 1;
                int nextCost = UpgradeCatalog.CostForTier(nextTier);
                int requiredLevel = UpgradeCatalog.RequiredLevelForTier(nextTier);
                cost.text = $"NEXT {nextCost} coins  ·  LEVEL {requiredLevel}";

                string lockReason = UpgradeCatalog.LockReason(i, tier, playerLevel, save.coins);
                bool canBuy = string.IsNullOrEmpty(lockReason);
                reason.text = canBuy ? "READY TO BUY" : lockReason;
                reason.color = canBuy ? UIFactory.Green : UIFactory.Red;
                buttonLabel.text = "BUY  " + nextCost;
                button.interactable = canBuy;
            }
        }

        private void RefreshShopTabs()
        {
            if (_skinsTab != null)
            {
                _skinsTab.GetComponent<Image>().color = _showUpgrades ? UITheme.Muted : UITheme.Leaf;
            }

            if (_upgradesTab != null)
            {
                _upgradesTab.GetComponent<Image>().color = _showUpgrades ? UITheme.Leaf : UITheme.Muted;
            }
        }

        private void SetShopTab(bool showUpgrades)
        {
            _showUpgrades = showUpgrades;
            if (_shopGrid != null)
            {
                _shopGrid.gameObject.SetActive(!showUpgrades);
            }

            if (_upgradeGrid != null)
            {
                _upgradeGrid.gameObject.SetActive(showUpgrades);
            }

            RefreshShop();
        }

        private void BuyUpgrade(int index)
        {
            GameManager manager = GameManager.Instance;
            UpgradeDefinition definition = UpgradeCatalog.Get(index);
            if (manager == null || definition == null)
            {
                return;
            }

            SaveData save = manager.Save;
            int tier = UpgradeCatalog.GetTier(save.upgradeLevels, index);
            int playerLevel = LevelProgress.PlayerLevel(save.xp);
            string lockReason = UpgradeCatalog.LockReason(index, tier, playerLevel, save.coins);
            if (!string.IsNullOrEmpty(lockReason))
            {
                Toast(lockReason);
                return;
            }

            if (!manager.BuyUpgrade(definition.Id))
            {
                Toast("Could not buy that upgrade.");
                return;
            }

            Toast($"{definition.DisplayName} tier {tier + 1} unlocked!");
            RefreshHeader();
            RefreshShop();
        }

        /// <summary>Loads the next unfinished level shown on the continue card.</summary>
        private void ContinueLevel()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            if (_database == null || _database.Count == 0)
            {
                Toast("Levels are not built yet. Run Tools/Monkey Prank/Build All.");
                return;
            }

            int index = Mathf.Clamp(_continueIndex, 0, _database.Count - 1);
            PlayLevel(index);
        }

        private void PlayLevel(int index)
        {
            GameManager manager = GameManager.Instance;
            LevelDefinition definition = _database != null ? _database.Get(index) : null;
            if (manager == null || definition == null)
            {
                Toast("That level is not available.");
                return;
            }

            if (!LevelProgress.IsUnlocked(manager.Save.unlockedLevels, index))
            {
                Toast("Finish the earlier levels first.");
                return;
            }

            manager.LoadLevel(index, definition.sceneName);
        }

        private void BuySkin(int index)
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || index < 0 || index >= SkinNames.Length)
            {
                return;
            }

            SaveData save = manager.Save;
            string name = SkinNames[index];

            if (save.ownedSkins == null)
            {
                save.ownedSkins = new List<string> { "Classic" };
            }

            if (!save.ownedSkins.Contains(name))
            {
                if (SkinPrices[index] > 0 && !manager.SpendCoins(SkinPrices[index]))
                {
                    Toast("Not enough coins. Prank more levels!");
                    return;
                }

                save.ownedSkins.Add(name);
                Toast($"{name} monkey unlocked!");
            }

            save.selectedSkin = name;
            manager.SaveNow();
            RefreshHeader();
            RefreshShop();
        }

        private void ToggleSound()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            manager.Save.soundEnabled = !manager.Save.soundEnabled;
            ZooChaos.Audio.AudioManager.Instance?.SetSfxEnabled(manager.Save.soundEnabled);
            manager.SaveNow();
            RefreshSettings();
        }

        private void ToggleMusic()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            manager.Save.musicEnabled = !manager.Save.musicEnabled;
            ZooChaos.Audio.AudioManager.Instance?.SetMusicEnabled(manager.Save.musicEnabled);
            manager.SaveNow();
            RefreshSettings();
        }

        private void ToggleVibration()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            manager.Save.vibrationEnabled = !manager.Save.vibrationEnabled;
            manager.SaveNow();
            RefreshSettings();
        }

        private void ToggleLeftHanded()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            manager.Save.leftHanded = !manager.Save.leftHanded;
            manager.SaveNow();
            RefreshSettings();
        }

        private void ToggleReduceMotion()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            manager.Save.reduceMotion = !manager.Save.reduceMotion;
            manager.SaveNow();
            RefreshSettings();
        }

        private void ToggleLargeText()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            manager.Save.largeText = !manager.Save.largeText;
            manager.SaveNow();
            UITextScale.SetLargeText(manager.Save.largeText);
            RefreshSettings();
        }

        private void ToggleColorBlindSafe()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            manager.Save.colorBlindSafe = !manager.Save.colorBlindSafe;
            manager.SaveNow();
            RefreshSettings();
        }

        private void CycleSensitivity()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            float value = manager.Save.sensitivity + 0.1f;
            if (value > 1.55f)
            {
                value = 0.5f;
            }

            manager.Save.sensitivity = value;
            manager.SaveNow();
            RefreshSettings();
        }

        private void CycleQuality()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            manager.Save.quality = (manager.Save.quality + 1) % 3;
            QualitySettings.SetQualityLevel(manager.Save.quality, true);
            manager.SaveNow();
            RefreshSettings();
        }

        private void ReplayTutorial()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || manager.Save == null)
            {
                return;
            }

            GuidedTour.RequestReplay(manager.Save);
            manager.SaveNow();
            Toast("Tutorial will replay on your next level.");
            RefreshSettings();
        }

        private void ResetProgress()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            if (ServiceLocator.TryGet<ISaveService>(out ISaveService save))
            {
                save.Reset();
                if (ThirdPersonCamera.Instance != null)
                {
                    ThirdPersonCamera.Instance.EnterMenuMode(new Vector3(0f, 1.1f, 0f));
                }

                Toast("Progress reset.");
                RefreshAll();
                return;
            }

            Toast("Save service unavailable.");
        }

        private void RequestQuit()
        {
            if (_quitPanel == null)
            {
                ConfirmQuit();
                return;
            }

            _toastText.text = string.Empty;
            _toastTimer = 0f;
            _quitPanel.SetActive(true);
        }

        private void HideQuitConfirm()
        {
            if (_quitPanel != null)
            {
                _quitPanel.SetActive(false);
            }
        }

        private void ConfirmQuit()
        {
            GameManager.Instance?.SaveNow();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void Toast(string message)
        {
            if (_toastText == null)
            {
                return;
            }

            _toastText.text = message;
            _toastTimer = 2.8f;
        }

        private void Update()
        {
            if (_toastTimer <= 0f)
            {
                return;
            }

            _toastTimer -= Time.unscaledDeltaTime;
            Color color = _toastText.color;
            color.a = _toastTimer < 0.6f ? Mathf.Clamp01(_toastTimer / 0.6f) : 1f;
            _toastText.color = color;

            if (_toastTimer <= 0f)
            {
                _toastText.text = string.Empty;
            }
        }

        private static void SetLabel(TextMeshProUGUI label, string value)
        {
            if (label != null)
            {
                label.text = value;
            }
        }

        private static string QualityName(int quality)
        {
            switch (quality)
            {
                case 0:
                    return "LOW";
                case 1:
                    return "MEDIUM";
                default:
                    return "HIGH";
            }
        }

    }
}

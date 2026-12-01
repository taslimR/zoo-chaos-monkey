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
        private TextMeshProUGUI _playerText;
        private TextMeshProUGUI _toastText;
        private Image _xpFill;
        private TextMeshProUGUI _dailyModifierText;
        private TextMeshProUGUI _dailyProgressText;
        private TextMeshProUGUI _dailyStatusText;

        private readonly List<Button> _levelButtons = new List<Button>();
        private readonly List<TextMeshProUGUI> _levelLabels = new List<TextMeshProUGUI>();
        private readonly List<TextMeshProUGUI> _levelRules = new List<TextMeshProUGUI>();
        private readonly List<Image[]> _levelStars = new List<Image[]>();
        private readonly List<Image> _levelBananas = new List<Image>();

        private readonly List<Button> _shopButtons = new List<Button>();
        private readonly List<TextMeshProUGUI> _shopButtonLabels = new List<TextMeshProUGUI>();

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
                    "ZOO CHAOS\n\nThe menu could not be built.\n" +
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

            Image card = UIFactory.Panel(backdrop.transform, "QuitCard", UIFactory.Card);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(780f, 520f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", "QUIT GAME?", 56f, UIFactory.Ink);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -44f), new Vector2(680f, 76f));

            TextMeshProUGUI body = UIFactory.Text(card.transform, "Body",
                "Your progress is saved.\nLeave Zoo Chaos?", 30f, UIFactory.Muted);
            UIFactory.Place(body.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -176f), new Vector2(660f, 110f));

            Button confirm = UIFactory.Button(card.transform, "ConfirmQuit", "QUIT",
                new Color(0.85f, 0.3f, 0.28f), Color.white, ConfirmQuit, 34f);
            UIFactory.Place(confirm.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-132f, 56f), new Vector2(240f, 86f));

            Button cancel = UIFactory.Button(card.transform, "CancelQuit", "CANCEL", UIFactory.Muted, Color.white,
                HideQuitConfirm, 32f);
            UIFactory.Place(cancel.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(132f, 56f), new Vector2(240f, 86f));

            _quitPanel.SetActive(false);
        }

        private GameObject BuildHome()
        {
            RectTransform home = UIFactory.CreateRect(_safe, "Home");

            Image logo = UIFactory.Panel(home, "LogoCard", new Color(1f, 0.976f, 0.929f, 0.94f));
            UIFactory.Place(logo.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(40f, -40f), new Vector2(800f, 220f));

            TextMeshProUGUI title = UIFactory.Text(logo.transform, "Title", "ZOO CHAOS", 96f, UIFactory.Ink,
                TextAlignmentOptions.Left);
            UIFactory.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(34f, -22f), new Vector2(730f, 110f));
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 6f;

            TextMeshProUGUI subtitle = UIFactory.Text(logo.transform, "Subtitle",
                "MONKEY PRANK GAME 3D  ·  CARTOON STEALTH", 26f, UIFactory.Muted, TextAlignmentOptions.Left);
            UIFactory.Place(subtitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(36f, -132f), new Vector2(730f, 36f));

            Image progressCard = UIFactory.Panel(home, "ProgressCard", new Color(1f, 0.976f, 0.929f, 0.94f));
            UIFactory.Place(progressCard.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(40f, -276f), new Vector2(800f, 170f));

            _starsText = UIFactory.Text(progressCard.transform, "Stars", "STARS 0/36", 28f, UIFactory.Ink,
                TextAlignmentOptions.Left);
            UIFactory.Place(_starsText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(28f, -16f), new Vector2(400f, 34f));

            _bananaText = UIFactory.Text(progressCard.transform, "GoldenBananas", "GOLDEN BANANAS 0/12",
                24f, new Color(0.72f, 0.55f, 0.06f), TextAlignmentOptions.Left);
            UIFactory.Place(_bananaText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(28f, -54f), new Vector2(500f, 30f));

            _playerText = UIFactory.Text(progressCard.transform, "PlayerLevel", "LEVEL 1", 28f, UIFactory.Muted,
                TextAlignmentOptions.Right);
            UIFactory.Place(_playerText.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-28f, -16f), new Vector2(300f, 34f));

            Image xpBar = UIFactory.ProgressBar(progressCard.transform, "XpBar",
                new Color(0.88f, 0.84f, 0.76f), UIFactory.Green, out _xpFill);
            UIFactory.Place(xpBar.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(28f, 24f), new Vector2(744f, 26f));

            BuildDailyCard(home);

            Image coinPill = UIFactory.Panel(home, "CoinPill", new Color(1f, 0.976f, 0.929f, 0.94f));
            UIFactory.Place(coinPill.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-40f, -40f), new Vector2(260f, 70f));
            UIFactory.CircleImage(coinPill.transform, "CoinIcon", UIFactory.Yellow, 40f)
                .rectTransform.anchoredPosition = new Vector2(-92f, 0f);
            _coinsText = UIFactory.Text(coinPill.transform, "Coins", "0", 36f, UIFactory.Ink,
                TextAlignmentOptions.Right);
            UIFactory.Place(_coinsText.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-24f, 0f), new Vector2(170f, 48f));

            BuildMenuButton(home, "PLAY", UIFactory.Green, 266f, () => PlayNextLevel());
            BuildMenuButton(home, "LEVELS", UIFactory.Orange, 156f, ShowLevels);
            BuildMenuButton(home, "SHOP", UIFactory.Blue, 46f, ShowShop);
            BuildMenuButton(home, "HOW TO PLAY", new Color(0.45f, 0.35f, 0.62f), -64f, ShowHowToPlay);
            BuildMenuButton(home, "SETTINGS", UIFactory.Muted, -174f, ShowSettings);
            BuildMenuButton(home, "QUIT", new Color(0.62f, 0.6f, 0.56f), -284f, RequestQuit);

            Button adButton = UIFactory.Button(home, "FreeCoins", "FREE COINS (AD)", new Color(0.95f, 0.65f, 0.2f),
                Color.white, WatchAdForCoins, 26f);
            UIFactory.Place(adButton.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-40f, 40f), new Vector2(340f, 72f));

            TextMeshProUGUI version = UIFactory.Text(home, "Version", "Offline demo build  ·  v1.0.0", 22f,
                new Color(1f, 1f, 1f, 0.85f), TextAlignmentOptions.Left);
            UIFactory.Place(version.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(42f, 32f), new Vector2(600f, 34f));

            return home.gameObject;
        }

        /// <summary>
        /// Home-screen daily card. It shows today's deterministic modifiers plus
        /// the persisted streak and best, and starts the run when tapped.
        /// </summary>
        private void BuildDailyCard(Transform parent)
        {
            Image card = UIFactory.Panel(parent, "DailyCard",
                new Color(0.13f, 0.31f, 0.24f, 0.97f));
            UIFactory.Place(card.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(40f, -470f), new Vector2(800f, 190f));

            Button button = card.gameObject.AddComponent<Button>();
            button.targetGraphic = card;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.93f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f);
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                AudioManager.Instance?.Play("click", 0.6f);
                GameManager.Instance?.StartDailyRun();
            });

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", "DAILY CHALLENGE",
                32f, UIFactory.Cream, TextAlignmentOptions.Left);
            title.fontStyle = FontStyles.Bold;
            UIFactory.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(26f, -16f), new Vector2(560f, 40f));

            TextMeshProUGUI play = UIFactory.Text(card.transform, "Play", "TAP TO PLAY",
                20f, new Color(1f, 0.79f, 0.24f), TextAlignmentOptions.Right);
            UIFactory.Place(play.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-24f, -18f), new Vector2(260f, 36f));

            _dailyModifierText = UIFactory.Text(card.transform, "Modifiers", "TODAY",
                24f, UIFactory.Cream, TextAlignmentOptions.Left);
            UIFactory.Place(_dailyModifierText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(26f, -60f), new Vector2(740f, 34f));

            _dailyProgressText = UIFactory.Text(card.transform, "Progress", "STREAK 0  ·  BEST 0",
                24f, new Color(0.75f, 0.93f, 0.8f), TextAlignmentOptions.Left);
            UIFactory.Place(_dailyProgressText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(26f, -98f), new Vector2(740f, 32f));

            _dailyStatusText = UIFactory.Text(card.transform, "Status",
                "ONE REWARD PER DAY  ·  RETRIES ALLOWED", 20f, new Color(0.85f, 0.9f, 0.84f),
                TextAlignmentOptions.Left);
            UIFactory.Place(_dailyStatusText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(26f, -134f), new Vector2(740f, 30f));
        }

        private void BuildMenuButton(Transform parent, string label, Color color, float y, UnityEngine.Events.UnityAction action)
        {
            Button button = UIFactory.Button(parent, label + "Button", label, color, Color.white, () => action(), 40f);
            UIFactory.Place(button.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-40f, y), new Vector2(400f, 96f));
        }

        private GameObject BuildLevelSelect()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "LevelsScreen");
            RectTransform root = backdrop.rectTransform;
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            Image card = UIFactory.Panel(root, "LevelsCard", UIFactory.Card);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1420f, 920f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", "SELECT A LEVEL", 54f, UIFactory.Ink);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -30f), new Vector2(900f, 66f));

            _levelGrid = UIFactory.CreateRect(card.transform, "Grid");
            UIFactory.Place(_levelGrid, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -6f), new Vector2(1240f, 650f));

            BuildLevelButtons();

            Button back = UIFactory.Button(card.transform, "Back", "BACK", UIFactory.Muted, Color.white,
                ShowHome, 30f);
            UIFactory.Place(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 34f), new Vector2(280f, 74f));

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

            int count = _database != null && _database.Count > 0 ? _database.Count : 12;
            for (int i = 0; i < count; i++)
            {
                int index = i;
                int row = i / 4;
                int column = i % 4;
                float x = -450f + column * 300f;
                float y = 200f - row * 200f;

                Button button = UIFactory.Button(_levelGrid, "Level" + i, string.Empty, UIFactory.Card, UIFactory.Ink,
                    () => PlayLevel(index), 30f);
                UIFactory.Place(button.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x, y), new Vector2(272f, 168f));

                Image background = button.GetComponent<Image>();
                background.color = new Color(0.99f, 0.95f, 0.87f);

                TextMeshProUGUI label = UIFactory.Text(button.transform, "Label", string.Empty, 28f, UIFactory.Ink);
                label.textWrappingMode = TextWrappingModes.Normal;
                UIFactory.Place(label.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(0f, -4f), new Vector2(252f, 56f));

                // Golden Banana badge (hidden until collected)
                Image banana = UIFactory.Panel(button.transform, "GoldenBananaBadge",
                    new Color(1f, 0.82f, 0.16f));
                UIFactory.Place(banana.rectTransform, new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                    new Vector2(-36f, -28f), new Vector2(50f, 20f));
                banana.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -26f);
                Image bananaTip = UIFactory.CircleImage(banana.transform, "Tip",
                    new Color(0.42f, 0.28f, 0.1f), 7f);
                bananaTip.rectTransform.anchoredPosition = new Vector2(-22f, 0f);
                banana.gameObject.SetActive(false);

                TextMeshProUGUI rules = UIFactory.Text(button.transform, "StarRules", string.Empty,
                    16f, UIFactory.Muted);
                UIFactory.Place(rules.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(0f, -58f), new Vector2(248f, 76f));
                rules.textWrappingMode = TextWrappingModes.Normal;
                rules.fontSize = 16f;

                Image[] stars = new Image[3];
                for (int s = 0; s < 3; s++)
                {
                    Image star = UIFactory.Diamond(button.transform, "Star" + s, new Color(0.82f, 0.8f, 0.76f), 20f);
                    UIFactory.Place(star.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                        new Vector2((s - 1) * 30f, 16f), new Vector2(20f, 20f));
                    stars[s] = star;
                }

                _levelButtons.Add(button);
                _levelLabels.Add(label);
                _levelRules.Add(rules);
                _levelStars.Add(stars);
                _levelBananas.Add(banana);
            }
        }

        private GameObject BuildSettings()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "SettingsScreen");
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.Panel(backdrop.transform, "SettingsCard", UIFactory.Card);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1000f, 960f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", "SETTINGS", 54f, UIFactory.Ink);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -30f), new Vector2(700f, 66f));

            _soundText = SettingRow(card.transform, "Sound", -120f, ToggleSound);
            _musicText = SettingRow(card.transform, "Music", -208f, ToggleMusic);
            _vibrationText = SettingRow(card.transform, "Vibration", -296f, ToggleVibration);
            _leftHandText = SettingRow(card.transform, "Controls", -384f, ToggleLeftHanded);
            _sensitivityText = SettingRow(card.transform, "Sensitivity", -472f, CycleSensitivity);
            _qualityText = SettingRow(card.transform, "Graphics", -560f, CycleQuality);
            _reduceMotionText = SettingRow(card.transform, "ReduceMotion", -648f, ToggleReduceMotion);

            Button reset = UIFactory.Button(card.transform, "Reset", "RESET PROGRESS", new Color(0.85f, 0.3f, 0.28f),
                Color.white, ResetProgress, 26f);
            UIFactory.Place(reset.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -744f), new Vector2(420f, 70f));

            Button back = UIFactory.Button(card.transform, "Back", "BACK", UIFactory.Muted, Color.white,
                ShowHome, 30f);
            UIFactory.Place(back.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -836f), new Vector2(300f, 72f));

            backdrop.gameObject.SetActive(false);
            return backdrop.gameObject;
        }

        private TextMeshProUGUI SettingRow(Transform card, string label, float y, UnityEngine.Events.UnityAction action)
        {
            Button button = UIFactory.Button(card, label + "Row", label, new Color(1f, 0.95f, 0.87f), UIFactory.Ink,
                () => action(), 30f);
            UIFactory.Place(button.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, y), new Vector2(700f, 72f));
            return button.GetComponentInChildren<TextMeshProUGUI>();
        }

        private GameObject BuildShop()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "ShopScreen");
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.Panel(backdrop.transform, "ShopCard", UIFactory.Card);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1420f, 940f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", "MONKEY SHOP", 54f, UIFactory.Ink);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -28f), new Vector2(800f, 66f));

            _shopGrid = UIFactory.CreateRect(card.transform, "ShopGrid");
            UIFactory.Place(_shopGrid, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -10f), new Vector2(1300f, 600f));

            _upgradeGrid = UIFactory.CreateRect(card.transform, "UpgradeGrid");
            UIFactory.Place(_upgradeGrid, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -10f), new Vector2(1300f, 600f));

            _skinsTab = UIFactory.Button(card.transform, "SkinsTab", "SKINS", UIFactory.Green,
                Color.white, () => SetShopTab(false), 28f);
            UIFactory.Place(_skinsTab.GetComponent<RectTransform>(), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(-130f, -112f), new Vector2(230f, 56f));

            _upgradesTab = UIFactory.Button(card.transform, "UpgradesTab", "UPGRADES", UIFactory.Muted,
                Color.white, () => SetShopTab(true), 28f);
            UIFactory.Place(_upgradesTab.GetComponent<RectTransform>(), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(130f, -112f), new Vector2(230f, 56f));

            BuildShopCards();
            BuildUpgradeCards();
            SetShopTab(false);

            Button removeAds = UIFactory.Button(card.transform, "RemoveAds", "REMOVE ADS  ·  $2.99",
                new Color(0.95f, 0.65f, 0.2f), Color.white, BuyRemoveAds, 30f);
            UIFactory.Place(removeAds.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 110f), new Vector2(460f, 78f));

            Button back = UIFactory.Button(card.transform, "Back", "BACK", UIFactory.Muted, Color.white,
                ShowHome, 30f);
            UIFactory.Place(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 26f), new Vector2(280f, 70f));

            backdrop.gameObject.SetActive(false);
            return backdrop.gameObject;
        }

        private GameObject BuildHowToPlay()
        {
            Image backdrop = UIFactory.ModalBackdrop(_safe, "HowToPlayScreen");
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.Panel(backdrop.transform, "HowToPlayCard", UIFactory.Card);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1420f, 900f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", "HOW TO PLAY", 54f, UIFactory.Ink);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -30f), new Vector2(900f, 66f));

            TextMeshProUGUI subtitle = UIFactory.Text(card.transform, "Subtitle",
                "MONKEY MOVES  ·  TOUCH CONTROLS & KEYBOARD", 26f, UIFactory.Muted);
            UIFactory.Place(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -98f), new Vector2(900f, 34f));

            GuideRow(card.transform, "MoveRow", "MOVE",
                "Use the left joystick to walk. Desktop: WASD or arrow keys.",
                new Vector2(-350f, 130f));
            GuideRow(card.transform, "PrankRow", "PRANK",
                "Tap PRANK beside a glowing prop. Desktop: Q or F.",
                new Vector2(-350f, -20f));
            GuideRow(card.transform, "SneakRow", "SNEAK",
                "Hold SNEAK to crouch and hide. Desktop: C or Ctrl.",
                new Vector2(-350f, -170f));

            GuideRow(card.transform, "JumpRow", "JUMP & THROW",
                "JUMP clears low props; THROW distracts. Desktop: Space / R.",
                new Vector2(350f, 130f));
            GuideRow(card.transform, "PauseRow", "PAUSE & SETTINGS",
                "Tap II to pause, change sound, or restart. Desktop: Esc.",
                new Vector2(350f, -20f));
            GuideRow(card.transform, "CaughtRow", "DON'T GET CAUGHT",
                "Stay out of keeper sight. Three hearts, then you are busted!",
                new Vector2(350f, -170f));

            Image goal = UIFactory.Panel(card.transform, "Goal", new Color(1f, 0.788f, 0.235f, 0.95f));
            UIFactory.Place(goal.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 112f), new Vector2(1220f, 82f));
            TextMeshProUGUI goalText = UIFactory.Text(goal.transform, "GoalText",
                "GOAL  ·  Fill the CHAOS METER before the timer runs out. Collect stars and coins!",
                26f, UIFactory.Ink);
            goalText.rectTransform.offsetMin = new Vector2(16f, 6f);
            goalText.rectTransform.offsetMax = new Vector2(-16f, -6f);

            Button back = UIFactory.Button(card.transform, "Back", "BACK", UIFactory.Muted, Color.white,
                ShowHome, 30f);
            UIFactory.Place(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 26f), new Vector2(300f, 72f));

            backdrop.gameObject.SetActive(false);
            return backdrop.gameObject;
        }

        private static void GuideRow(Transform parent, string name, string title, string body, Vector2 position)
        {
            Image card = UIFactory.Panel(parent, name, new Color(1f, 0.95f, 0.87f));
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                position, new Vector2(580f, 140f));

            TextMeshProUGUI heading = UIFactory.Text(card.transform, "Title", title, 30f, UIFactory.Ink,
                TextAlignmentOptions.Left);
            UIFactory.Place(heading.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -16f), new Vector2(532f, 38f));

            TextMeshProUGUI detail = UIFactory.Text(card.transform, "Body", body, 23f, UIFactory.Muted,
                TextAlignmentOptions.Left);
            UIFactory.Place(detail.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -58f), new Vector2(532f, 68f));
        }

        private void BuildShopCards()
        {
            _shopButtons.Clear();
            _shopButtonLabels.Clear();

            for (int i = 0; i < SkinNames.Length; i++)
            {
                int index = i;
                int column = i % 3;
                int row = i / 3;
                float x = -420f + column * 420f;
                float y = 150f - row * 300f;

                Image item = UIFactory.Panel(_shopGrid, "Skin" + i, new Color(1f, 0.95f, 0.87f));
                UIFactory.Place(item.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x, y), new Vector2(380f, 268f));

                // Icon sits in the upper-left of the card; the name and price form
                // a column to its right so nothing overlaps.
                BuildSkinBadge(item.transform, "Badge", SkinColors[i]);

                TextMeshProUGUI name = UIFactory.Text(item.transform, "Name", SkinNames[i], 32f, UIFactory.Ink,
                    TextAlignmentOptions.Left);
                UIFactory.Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(148f, -30f), new Vector2(210f, 44f));

                TextMeshProUGUI price = UIFactory.Text(item.transform, "Price",
                    SkinPrices[i] <= 0 ? "STARTER" : SkinPrices[i] + " coins", 24f, UIFactory.Muted,
                    TextAlignmentOptions.Left);
                UIFactory.Place(price.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(148f, -82f), new Vector2(210f, 32f));

                Button action = UIFactory.Button(item.transform, "Action", "BUY", UIFactory.Green, Color.white,
                    () => BuySkin(index), 28f);
                UIFactory.Place(action.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                    new Vector2(0f, 22f), new Vector2(320f, 68f));

                _shopButtons.Add(action);
                _shopButtonLabels.Add(action.GetComponentInChildren<TextMeshProUGUI>());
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
                float x = -430f + column * 430f;
                float y = 145f - row * 290f;

                Image item = UIFactory.Panel(_upgradeGrid, "Upgrade" + i, new Color(1f, 0.95f, 0.87f));
                UIFactory.Place(item.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x, y), new Vector2(400f, 240f));

                UpgradeDefinition definition = UpgradeCatalog.Get(i);
                TextMeshProUGUI name = UIFactory.Text(item.transform, "Name", definition.DisplayName,
                    27f, UIFactory.Ink, TextAlignmentOptions.Left);
                UIFactory.Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(20f, -10f), new Vector2(300f, 32f));

                Image[] pips = new Image[UpgradeCatalog.MaxTier];
                for (int p = 0; p < pips.Length; p++)
                {
                    pips[p] = UIFactory.CircleImage(item.transform, "Pip" + p,
                        new Color(0.82f, 0.8f, 0.76f), 20f);
                    UIFactory.Place(pips[p].rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                        new Vector2(-20f - p * 26f, -16f), new Vector2(20f, 20f));
                }

                _upgradePips.Add(pips);

                TextMeshProUGUI effect = UIFactory.Text(item.transform, "Effect",
                    UpgradeCatalog.EffectText(i, 0), 21f, UIFactory.Muted, TextAlignmentOptions.Left);
                UIFactory.Place(effect.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(20f, -46f), new Vector2(360f, 24f));

                TextMeshProUGUI cost = UIFactory.Text(item.transform, "Cost", string.Empty,
                    20f, UIFactory.Ink, TextAlignmentOptions.Left);
                UIFactory.Place(cost.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(20f, -74f), new Vector2(360f, 24f));

                TextMeshProUGUI reason = UIFactory.Text(item.transform, "Reason", string.Empty,
                    18f, UIFactory.Red, TextAlignmentOptions.Left);
                UIFactory.Place(reason.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(20f, -100f), new Vector2(360f, 22f));

                Button action = UIFactory.Button(item.transform, "Action", "BUY", UIFactory.Green,
                    Color.white, () => BuyUpgrade(index), 24f);
                UIFactory.Place(action.GetComponent<RectTransform>(), new Vector2(0.5f, 0f),
                    new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(360f, 52f));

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
            Image head = UIFactory.CircleImage(parent, name, skin, 100f);
            UIFactory.Place(head.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(78f, -78f), new Vector2(100f, 100f));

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
                    ? "CLEARED TODAY  ·  RETRY FOR A BETTER BEST"
                    : $"CLEAR FOR +{DailyChallenge.CompletionRewardCoins} COINS  ·  RETRIES ALLOWED";
            }
        }

        /// <summary>Today's modifier line; exposed for UI verification.</summary>
        public string DailyModifierText => _dailyModifierText != null ? _dailyModifierText.text : null;

        /// <summary>Today's streak/best line; exposed for UI verification.</summary>
        public string DailyProgressText => _dailyProgressText != null ? _dailyProgressText.text : null;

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

            if (_playerText != null)
            {
                _playerText.text = $"LEVEL {LevelProgress.PlayerLevel(save.xp)}";
            }

            if (_xpFill != null)
            {
                _xpFill.fillAmount = LevelProgress.PlayerLevelProgress(save.xp);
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

                string zone = definition != null ? ZoneShortName(definition.zone) : "MISSING";
                _levelLabels[i].text = !available
                    ? $"{i + 1}\nMISSING"
                    : (unlocked ? $"{i + 1}\n{zone}" : $"{i + 1}\nLOCKED");

                int stars = save.stars != null && i < save.stars.Length ? save.stars[i] : 0;
                for (int s = 0; s < _levelStars[i].Length; s++)
                {
                    _levelStars[i][s].color = s < stars
                        ? UIFactory.Yellow
                        : new Color(0.82f, 0.8f, 0.76f, 0.9f);
                }

                bool collected = save.goldenBananas != null && i < save.goldenBananas.Length && save.goldenBananas[i];
                Image banana = _levelBananas[i];
                if (banana != null)
                {
                    banana.gameObject.SetActive(collected);
                }

                TextMeshProUGUI rules = _levelRules[i];
                if (rules != null && definition != null)
                {
                    rules.text = LevelProgress.StarRuleText(definition.star2Chaos, definition.star3Chaos);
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
                _skinsTab.GetComponent<Image>().color = _showUpgrades ? UIFactory.Muted : UIFactory.Green;
            }

            if (_upgradesTab != null)
            {
                _upgradesTab.GetComponent<Image>().color = _showUpgrades ? UIFactory.Green : UIFactory.Muted;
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

        private void PlayNextLevel()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            if (_database == null || _database.Count == 0)
            {
                Toast("Levels are not built yet. Run Tools/ZooChaos/Build All.");
                return;
            }

            int index = Mathf.Clamp(manager.Save.unlockedLevels - 1, 0, _database.Count - 1);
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

        private void WatchAdForCoins()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            manager.Ads.ShowRewarded("menu_free_coins", success =>
            {
                if (!success)
                {
                    Toast("No ad available right now.");
                    return;
                }

                manager.AddCoins(manager.Config.rewardedAdCoins);
                manager.SaveNow();
                RefreshHeader();
                RefreshShop();
                Toast($"+{manager.Config.rewardedAdCoins} coins! Thanks for watching.");
            });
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

        private void BuyRemoveAds()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            if (manager.Save.removeAds)
            {
                Toast("Ads are already removed.");
                return;
            }

            manager.Purchases.Purchase("remove_ads", success =>
            {
                if (!success)
                {
                    Toast("Purchase failed. Please try again.");
                    return;
                }

                manager.Save.removeAds = true;
                manager.Ads.RemoveAds = true;
                manager.SaveNow();
                Toast("Ads removed. Thank you!");
            });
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

        private static string ZoneShortName(ZoneTheme zone)
        {
            switch (zone)
            {
                case ZoneTheme.PettingZoo:
                    return "PETTING ZOO";
                case ZoneTheme.Cafe:
                    return "ZOO CAFE";
                case ZoneTheme.ReptileHouse:
                    return "REPTILES";
                case ZoneTheme.Aquarium:
                    return "AQUARIUM";
                case ZoneTheme.Safari:
                    return "SAFARI";
                default:
                    return "ENTRANCE";
            }
        }
    }
}

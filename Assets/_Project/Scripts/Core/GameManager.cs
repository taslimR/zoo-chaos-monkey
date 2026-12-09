using System;
using UnityEngine;
using ZooChaos.Ads;
using ZooChaos.Levels;
using ZooChaos.SaveSystem;

namespace ZooChaos.Core
{
    /// <summary>
    /// Owns the global flow, profile, and economy. Level-specific rules live in
    /// LevelController; this class only coordinates scenes and persistent state.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameConfig Config { get; private set; }
        public GameStateMachine States { get; private set; } = new GameStateMachine();
        public GameState State => States.Current;
        public SaveData Save => _save.Data;
        public IAdService Ads => _ads;
        public AdCadence AdCadence => _adCadence;
        public IPurchaseService Purchases => _purchases;
        public IAnalyticsService Analytics => _analytics;
        public int Coins => Save.coins;
        public bool IsPlaying => State == GameState.Playing;

        public int CurrentLevelIndex { get; private set; } = -1;
        public string CurrentLevelScene { get; private set; }
        public int CurrentLevelStars { get; private set; }
        public int CurrentLevelChaos { get; private set; }

        /// <summary>Runtime-only result flags consumed by the win card.</summary>
        public bool LastRunNewBest { get; private set; }
        public bool LastRunMastered { get; private set; }

        /// <summary>True while the active level is today's offline daily run.</summary>
        public bool IsDailyRun { get; private set; }

        /// <summary>Plan used by the active daily run; invalid outside a daily run.</summary>
        public DailyChallengePlan DailyPlan { get; private set; }

        /// <summary>Result of the last daily attempt, consumed by the win/lose panels.</summary>
        public DailyRunResult LastDailyResult { get; private set; }

        /// <summary>True when the one-time review card should follow this win.</summary>
        public bool ReviewPromptPending { get; private set; }

        public event Action<GameState, GameState> StateChanged;
        public event Action<int> CoinsChanged;
        public event Action<int> LevelReady;
        public event Action<int, int, int, int> LevelWon;
        public event Action<int> LevelLost;
        public event Action<string> ToastRequested;

        private ISaveService _save;
        private IAdService _ads;
        private readonly AdCadence _adCadence = new AdCadence();
        private bool _levelTransitionPending;
        private IPurchaseService _purchases;
        private IAnalyticsService _analytics;
        private bool _initialized;

        public void Initialize(
            GameConfig config,
            ISaveService save,
            IAdService ads,
            IPurchaseService purchases,
            IAnalyticsService analytics)
        {
            if (_initialized)
            {
                return;
            }

            Instance = this;
            Config = config != null ? config : GameConfig.CreateDefault();
            _save = save ?? throw new ArgumentNullException(nameof(save));
            _ads = ads ?? throw new ArgumentNullException(nameof(ads));
            _purchases = purchases ?? throw new ArgumentNullException(nameof(purchases));
            _analytics = analytics ?? throw new ArgumentNullException(nameof(analytics));
            _initialized = true;

            Application.targetFrameRate = Config.targetFrameRate;
            QualitySettings.vSyncCount = 0;

            States.Changed += HandleStateChanged;

            ServiceLocator.Register(this);
            ServiceLocator.Register(_save);
            ServiceLocator.Register(_ads);
            ServiceLocator.Register(_purchases);
            ServiceLocator.Register(_analytics);

            _analytics.SetUserProperty("game_version", Config.gameVersion);
            _analytics.Track("session_start");
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                States.Changed -= HandleStateChanged;
                Instance = null;
            }
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                SaveNow();
            }
        }

        private void HandleStateChanged(GameState from, GameState to)
        {
            StateChanged?.Invoke(from, to);
        }

        /// <summary>Loads the main menu scene and resets time scale.</summary>
        public void LoadMainMenu()
        {
            _levelTransitionPending = false;
            SaveNow();
            Time.timeScale = 1f;
            ClearDailyRun();
            if (!States.TryTransition(GameState.MainMenu))
            {
                States.Force(GameState.MainMenu);
            }

            LoadScene("MainMenu");
        }

        /// <summary>Starts a regular level scene and clears any daily-run context.</summary>
        public void LoadLevel(int levelIndex, string sceneName)
        {
            _levelTransitionPending = false;
            ClearDailyRun();
            StartLevel(levelIndex, sceneName);
        }

        /// <summary>
        /// Moves from the win card to the next level. A capped interstitial may
        /// delay the load, but it never replaces or interrupts gameplay.
        /// </summary>
        public void ProceedToNextLevel(int levelIndex, string sceneName)
        {
            if (_levelTransitionPending)
            {
                return;
            }

            bool adReady = _ads != null && _ads.InterstitialsEnabled;
            bool removeAds = _ads != null && _ads.RemoveAds;
            if (_ads == null ||
                !_adCadence.ShouldShow(removeAds, adReady, DateTime.UtcNow))
            {
                LoadLevel(levelIndex, sceneName);
                return;
            }

            _levelTransitionPending = true;
            _adCadence.MarkShown(DateTime.UtcNow);
            _ads.ShowInterstitial(() => LoadLevel(levelIndex, sceneName));
        }

        /// <summary>
        /// Starts today's deterministic offline challenge. The chosen scene is
        /// loaded normally; LevelController clones its definition before applying
        /// modifiers, so the shared asset is never touched.
        /// </summary>
        public void StartDailyRun()
        {
            LevelDatabase database = Resources.Load<LevelDatabase>("ZooChaos/Levels/LevelDatabase");
            if (database == null || database.Count == 0)
            {
                Toast("The daily challenge is not available yet.");
                return;
            }

            DailyChallengePlan plan = DailyChallenge.Today(database.Count);
            LevelDefinition definition = database.Get(plan.LevelIndex);
            if (definition == null || string.IsNullOrWhiteSpace(definition.sceneName))
            {
                Toast("Today's daily challenge scene is missing.");
                return;
            }

            IsDailyRun = true;
            DailyPlan = plan;
            LastDailyResult = default;

            _analytics.Track("daily_start", "level", (plan.LevelIndex + 1).ToString());
            _analytics.Track("daily_modifiers", "modifiers", plan.ModifierSummary());
            StartLevel(plan.LevelIndex, definition.sceneName);
        }

        /// <summary>Leaves daily-run context without changing the loaded scene.</summary>
        public void CancelDailyRun()
        {
            ClearDailyRun();
        }

        private void StartLevel(int levelIndex, string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Toast("Level scene is missing.");
                return;
            }

            CurrentLevelIndex = levelIndex;
            CurrentLevelScene = sceneName;
            CurrentLevelStars = 0;
            CurrentLevelChaos = 0;

            if (!States.TryTransition(GameState.Loading))
            {
                States.Force(GameState.Loading);
            }

            LoadScene(sceneName);
        }

        private void ClearDailyRun()
        {
            IsDailyRun = false;
            DailyPlan = default;
            LastDailyResult = default;
        }

        /// <summary>Called by LevelController on Start after spawning the player and UI.</summary>
        public void NotifyLevelReady()
        {
            if (!States.TryTransition(GameState.Playing))
            {
                States.Force(GameState.Playing);
            }

            _analytics.Track("level_start", "level", (CurrentLevelIndex + 1).ToString());
            LevelReady?.Invoke(CurrentLevelIndex);
        }

        /// <summary>Completes the current level, updates stars/unlocks, and persists.</summary>
        public void CompleteLevel(int stars, int chaos, int rewardCoins)
        {
            if (State != GameState.Playing || CurrentLevelIndex < 0)
            {
                return;
            }

            stars = Mathf.Clamp(stars, 1, 3);
            CurrentLevelStars = stars;
            CurrentLevelChaos = Mathf.Max(0, chaos);

            int index = CurrentLevelIndex;
            ReviewPromptPending = ReviewPromptRules.ShouldOffer(
                index, stars, Save.reviewPromptShown, IsDailyRun);
            LastRunNewBest = CurrentLevelChaos > Save.bestChaos[index];
            Save.stars[index] = Mathf.Max(Save.stars[index], stars);
            Save.bestChaos[index] = Mathf.Max(Save.bestChaos[index], CurrentLevelChaos);
            LastRunMastered = stars >= 3 &&
                              Save.goldenBananas != null &&
                              index < Save.goldenBananas.Length &&
                              Save.goldenBananas[index];
            Save.unlockedLevels = Mathf.Clamp(
                Mathf.Max(Save.unlockedLevels, index + 2),
                1,
                Config.totalLevels);
            Save.xp += 100 + stars * 25;

            int totalReward = Mathf.Max(0, rewardCoins);
            AddCoins(totalReward);

            if (IsDailyRun)
            {
                DailyRunResult daily = DailyChallengeProgress.RecordWin(Save, DateTime.UtcNow, CurrentLevelChaos);
                LastDailyResult = daily;
                if (daily.Rewarded)
                {
                    AddCoins(daily.BonusCoins);
                    Save.xp += daily.BonusXp;
                }

                _analytics.Track("daily_complete", "rewarded", daily.Rewarded ? "1" : "0");
                _analytics.SetUserProperty("daily_streak", daily.Streak.ToString());
            }

            States.TryTransition(GameState.Won);
            SaveNow();
            _adCadence.RegisterCompletedLevel();
            _analytics.Track("level_complete", "level", (index + 1).ToString());
            LevelWon?.Invoke(index, stars, totalReward, CurrentLevelChaos);
        }

        /// <summary>Marks the current level as failed.</summary>
        public void FailLevel(int chaos = 0)
        {
            if (State != GameState.Playing)
            {
                return;
            }

            CurrentLevelChaos = Mathf.Max(0, chaos);
            if (IsDailyRun)
            {
                LastDailyResult = DailyChallengeProgress.RecordLoss(Save, DateTime.UtcNow, CurrentLevelChaos);
                _analytics.Track("daily_fail", "level", (CurrentLevelIndex + 1).ToString());
                SaveNow();
            }

            States.TryTransition(GameState.Lost);
            _analytics.Track("level_fail", "level", (CurrentLevelIndex + 1).ToString());
            LevelLost?.Invoke(CurrentLevelIndex);
        }

        /// <summary>Records that the one-time review card was displayed.</summary>
        public void MarkReviewPromptShown()
        {
            ReviewPromptPending = false;
            if (Save.reviewPromptShown)
            {
                return;
            }

            Save.reviewPromptShown = true;
            SaveNow();
        }

        /// <summary>Reloads the active level scene.</summary>
        public void RestartLevel()
        {
            if (string.IsNullOrWhiteSpace(CurrentLevelScene))
            {
                LoadMainMenu();
                return;
            }

            Time.timeScale = 1f;
            StartLevel(CurrentLevelIndex, CurrentLevelScene);
        }

        /// <summary>Pauses gameplay. UI continues to run because it uses unscaled time.</summary>
        public void Pause()
        {
            if (States.TryTransition(GameState.Paused))
            {
                Time.timeScale = 0f;
            }
        }

        /// <summary>Resumes from the pause screen.</summary>
        public void Resume()
        {
            if (States.TryTransition(GameState.Playing))
            {
                Time.timeScale = 1f;
            }
        }

        /// <summary>Adds coins and raises CoinsChanged.</summary>
        public void AddCoins(int amount)
        {
            if (amount == 0)
            {
                return;
            }

            Save.coins = Mathf.Max(0, Save.coins + amount);
            CoinsChanged?.Invoke(Save.coins);
        }

        /// <summary>
        /// Marks a Golden Banana as found and writes the profile immediately so
        /// the level-select badge survives a crash or a quick app exit.
        /// </summary>
        /// <returns>True only when this call discovered the banana for the first time.</returns>
        public bool CollectGoldenBanana(int levelIndex)
        {
            if (Config == null || levelIndex < 0)
            {
                return false;
            }

            Save.EnsureShape(Config.totalLevels);
            if (levelIndex >= Save.goldenBananas.Length)
            {
                return false;
            }

            bool alreadyFound = Save.goldenBananas[levelIndex];
            Save.goldenBananas[levelIndex] = true;
            if (!alreadyFound)
            {
                SaveNow();
            }

            return !alreadyFound;
        }

        /// <summary>
        /// Buys the next tier of a permanent upgrade after checking the max tier,
        /// player-level gate, and coin cost. Saves immediately on success.
        /// </summary>
        public bool BuyUpgrade(string id)
        {
            if (Config == null || !UpgradeCatalog.TryGet(id, out UpgradeDefinition definition))
            {
                return false;
            }

            Save.EnsureShape(Config.totalLevels);
            int index = UpgradeCatalog.IndexOf(definition.Id);
            if (index < 0)
            {
                return false;
            }

            int tier = UpgradeCatalog.GetTier(Save.upgradeLevels, index);
            int playerLevel = LevelProgress.PlayerLevel(Save.xp);
            if (!UpgradeCatalog.CanBuy(index, tier, playerLevel, Save.coins, out _))
            {
                return false;
            }

            int cost = UpgradeCatalog.CostForTier(tier + 1);
            Save.coins -= cost;
            Save.upgradeLevels[index] = tier + 1;
            CoinsChanged?.Invoke(Save.coins);
            SaveNow();
            return true;
        }

        /// <summary>Spends coins if affordable. Returns false without changing state otherwise.</summary>
        public bool SpendCoins(int amount)
        {
            if (amount <= 0 || Save.coins < amount)
            {
                return false;
            }

            Save.coins -= amount;
            CoinsChanged?.Invoke(Save.coins);
            SaveNow();
            return true;
        }

        /// <summary>Sets the active level context for direct scene play or quick restarts.</summary>
        public void SetLevelContext(int index, string sceneName)
        {
            if (index < 0)
            {
                return;
            }

            CurrentLevelIndex = index;
            if (string.IsNullOrEmpty(CurrentLevelScene))
            {
                CurrentLevelScene = sceneName;
            }

            CurrentLevelStars = 0;
            CurrentLevelChaos = 0;
            LastRunNewBest = false;
            LastRunMastered = false;
        }

        /// <summary>Records a successful prank for lifetime stats and analytics.</summary>
        public void TrackPrank(Pranks.PrankType type)
        {
            Save.totalPranks += 1;
            _analytics.Track("prank_used", "prank", type.ToString());
        }

        /// <summary>Shows a short message through the HUD.</summary>
        public void Toast(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return;
            }

            if (Config != null && Config.debugLogs && Debug.isDebugBuild)
            {
                Debug.Log($"ZooChaos: {message}");
            }

            ToastRequested?.Invoke(message);
        }

        /// <summary>Persists the profile immediately.</summary>
        public void SaveNow()
        {
            if (_save != null)
            {
                _save.Save();
            }
        }

        private static void LoadScene(string sceneName)
        {
            if (SceneLoader.Instance == null)
            {
                Debug.LogError("ZooChaos: SceneLoader is not available. Was the Boot scene started?");
                return;
            }

            SceneLoader.Instance.Load(sceneName);
        }
    }
}

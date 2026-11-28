using System;
using UnityEngine;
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
        public IPurchaseService Purchases => _purchases;
        public IAnalyticsService Analytics => _analytics;
        public int Coins => Save.coins;
        public bool IsPlaying => State == GameState.Playing;

        public int CurrentLevelIndex { get; private set; } = -1;
        public string CurrentLevelScene { get; private set; }
        public int CurrentLevelStars { get; private set; }
        public int CurrentLevelChaos { get; private set; }

        public event Action<GameState, GameState> StateChanged;
        public event Action<int> CoinsChanged;
        public event Action<int> LevelReady;
        public event Action<int, int, int, int> LevelWon;
        public event Action<int> LevelLost;
        public event Action<string> ToastRequested;

        private ISaveService _save;
        private IAdService _ads;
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
            SaveNow();
            Time.timeScale = 1f;
            if (!States.TryTransition(GameState.MainMenu))
            {
                States.Force(GameState.MainMenu);
            }

            LoadScene("MainMenu");
        }

        /// <summary>Starts a level scene. LevelController calls NotifyLevelReady when its wiring is complete.</summary>
        public void LoadLevel(int levelIndex, string sceneName)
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
            Save.stars[index] = Mathf.Max(Save.stars[index], stars);
            Save.bestChaos[index] = Mathf.Max(Save.bestChaos[index], CurrentLevelChaos);
            Save.unlockedLevels = Mathf.Clamp(
                Mathf.Max(Save.unlockedLevels, index + 2),
                1,
                Config.totalLevels);
            Save.xp += 100 + stars * 25;

            int totalReward = Mathf.Max(0, rewardCoins);
            AddCoins(totalReward);

            States.TryTransition(GameState.Won);
            SaveNow();
            _analytics.Track("level_complete", "level", (index + 1).ToString());
            LevelWon?.Invoke(index, stars, totalReward, CurrentLevelChaos);
        }

        /// <summary>Marks the current level as failed.</summary>
        public void FailLevel()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            States.TryTransition(GameState.Lost);
            _analytics.Track("level_fail", "level", (CurrentLevelIndex + 1).ToString());
            LevelLost?.Invoke(CurrentLevelIndex);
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
            LoadLevel(CurrentLevelIndex, CurrentLevelScene);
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

            if (Config != null && Config.debugLogs)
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

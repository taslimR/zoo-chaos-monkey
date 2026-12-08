using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using ZooChaos.AI;
using ZooChaos.Audio;
using ZooChaos.Core;
using ZooChaos.Levels.Mechanics;
using ZooChaos.Player;
using ZooChaos.Pranks;
using ZooChaos.SaveSystem;
using ZooChaos.UI;
using ZooChaos.Utils;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Owns one level: builds the world, spawns the monkey and NPCs, tracks
    /// objectives, chaos, combo, lives, timer, and win/lose transitions.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LevelController : MonoBehaviour
    {
        public static LevelController Instance { get; private set; }

        [SerializeField] private int _levelIndex = -1;
        [SerializeField] private LevelDefinition _definition;
        [SerializeField] private int _lives = 3;
        [SerializeField] private float _caughtCooldownSeconds = 4f;

        private LevelLayout _layout;
        private PlayerConfig _playerConfig;
        private AIConfig _aiConfig;
        private GameObject _geometryRoot;
        private float _promptTimer;
        private PrankTarget _focused;
        private float _caughtCooldown;
        private bool _built;
        private bool _ownsPlayerConfig;
        private bool _ownsDefinition;
        private bool _firstPrankDone;
        private Coroutine _hitStopRoutine;
        private float _hitStopRestoreScale;

        private const float HitStopSeconds = 0.06f;
        private const float HitStopScale = 0.05f;

        /// <summary>Prompt shown until the first prank lands, for the first minute.</summary>
        public const string FirstPrankHintText = "TRY THE SPARKLE BUTTON";

        private const float FirstPrankHintSeconds = 60f;
        private const float StarterPropDistance = 4.2f;

        private static readonly string[] ImpactClips = { "pop", "click", "whoopee" };

        public int LevelIndex { get; private set; }

        public LevelDefinition Definition { get; private set; }

        /// <summary>Seconds of active play in this attempt, used by the result cards.</summary>
        public float ElapsedSeconds { get; private set; }

        /// <summary>The level's hidden Golden Banana, or null after pickup/unload.</summary>
        public GoldenBanana GoldenBanana => _layout != null ? _layout.GoldenBanana : null;

        /// <summary>Plan used by this scene when it is a daily run; invalid otherwise.</summary>
        public DailyChallengePlan DailyPlan { get; private set; }

        public bool IsDailyRun => DailyPlan.IsValid;

        /// <summary>Coin multiplier applied by the daily Double Coins modifier.</summary>
        public int CoinMultiplier { get; private set; } = 1;

        public MonkeyController Player { get; private set; }

        public ChaosMeter Chaos { get; private set; } = new ChaosMeter();

        public ComboSystem Combo { get; private set; } = new ComboSystem();

        public ObjectiveTracker Objective { get; private set; } = new ObjectiveTracker();

        public HudController Hud { get; private set; }

        public int Lives { get; private set; } = 3;

        public int MaxLives { get; private set; } = 3;

        public float TimeLeft { get; private set; }

        public int LevelCoins { get; private set; }

        public int CaughtCount { get; private set; }

        public bool IsOver { get; private set; }

        public int FocusedCharges => _focused != null && _focused.CanBePranked ? 1 : 0;

        public event System.Action<bool> Finished;

        /// <summary>Stores a definition before Awake runs (used by tests and sandbox scenes).</summary>
        public void Configure(LevelDefinition definition, int levelIndex)
        {
            _definition = definition;
            _levelIndex = levelIndex;
        }

        private void Awake()
        {
            Instance = this;
            GameSystems.Ensure();
            ResolveDefinition();
            BuildWorld();
        }

        private void OnEnable()
        {
            PrankEvents.PrankExecuted += HandlePrank;
        }

        private void OnDisable()
        {
            PrankEvents.PrankExecuted -= HandlePrank;
            CancelHitStop();
            AudioManager.Instance?.SetChaosIntensity(0f);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            // Refund any loot still on the ground if the scene unloads without
            // Finish (for example, quitting to the menu from the pause screen).
            RefundStolenCoins(true);

            if (_ownsPlayerConfig && _playerConfig != null)
            {
                Destroy(_playerConfig);
                _playerConfig = null;
            }

            if (_ownsDefinition && _definition != null)
            {
                Destroy(_definition);
                _definition = null;
            }
        }

        private void Start()
        {
            GameManager.Instance?.NotifyLevelReady();
            Hud?.TryShowBriefing();
            Hud?.ShowBanner(Definition.displayName, Definition.ObjectiveSummary());
            Hud?.TryShowFirstRunTour();
        }

        private void ResolveDefinition()
        {
            if (_definition == null)
            {
                LevelDatabase database = Resources.Load<LevelDatabase>("ZooChaos/Levels/LevelDatabase");
                if (database != null && database.Count > 0)
                {
                    int index = _levelIndex >= 0
                        ? _levelIndex
                        : (GameManager.Instance != null ? GameManager.Instance.CurrentLevelIndex : 0);
                    index = Mathf.Clamp(index, 0, database.Count - 1);
                    _definition = database.Get(index);
                    LevelIndex = index;
                }
            }
            else if (LevelIndex <= 0)
            {
                LevelIndex = Mathf.Max(0, _levelIndex);
            }

            if (_definition == null)
            {
                Debug.LogWarning("ZooChaos: no LevelDefinition available; building a sandbox level.");
                _definition = GameSystems.CreateRuntimeLevel(1);
            }

            // Daily runs clone the shared asset so modifiers never leak into
            // another level or back into the project's data.
            GameManager manager = GameManager.Instance;
            if (manager != null && manager.IsDailyRun && manager.DailyPlan.IsValid)
            {
                DailyPlan = manager.DailyPlan;
                _definition = Instantiate(_definition);
                _definition.name = _definition.name + " (Daily)";
                _ownsDefinition = true;
                DailyChallenge.ApplyModifiers(_definition, DailyPlan);
                CoinMultiplier = DailyPlan.Has(DailyModifier.DoubleCoins)
                    ? DailyChallenge.DoubleCoinMultiplier
                    : 1;
            }

            Definition = _definition;
            if (_levelIndex >= 0)
            {
                LevelIndex = _levelIndex;
            }

            GameManager.Instance?.SetLevelContext(LevelIndex, gameObject.scene.name);
        }

        private void BuildWorld()
        {
            if (_built)
            {
                return;
            }

            _built = true;

            // Copy the shared asset so upgrade bonuses never leak into the next
            // level or back into the project's PlayerConfig resource.
            PlayerConfig sharedConfig = GameSystems.LoadPlayerConfig();
            _playerConfig = sharedConfig != null
                ? Instantiate(sharedConfig)
                : ScriptableObject.CreateInstance<PlayerConfig>();
            _playerConfig.name = "PlayerConfig (runtime)";
            _ownsPlayerConfig = true;

            SaveData save = GameManager.Instance != null ? GameManager.Instance.Save : null;
            int comboWindowTier = UpgradeCatalog.GetTier(
                save != null ? save.upgradeLevels : null, UpgradeKind.ComboWindow);
            int prankCooldownTier = UpgradeCatalog.GetTier(
                save != null ? save.upgradeLevels : null, UpgradeKind.PrankCooldown);
            int coinMagnetTier = UpgradeCatalog.GetTier(
                save != null ? save.upgradeLevels : null, UpgradeKind.CoinMagnet);
            int throwCooldownTier = UpgradeCatalog.GetTier(
                save != null ? save.upgradeLevels : null, UpgradeKind.ThrowCooldown);
            int sneakDetectionTier = UpgradeCatalog.GetTier(
                save != null ? save.upgradeLevels : null, UpgradeKind.SneakDetection);
            int extraLifeTier = UpgradeCatalog.GetTier(
                save != null ? save.upgradeLevels : null, UpgradeKind.ExtraLife);

            _playerConfig.coinMagnetRange += UpgradeCatalog.CoinMagnetBonus(coinMagnetTier);
            float baseThrowCooldown = _playerConfig.throwCooldown > 0.01f
                ? _playerConfig.throwCooldown
                : 0.35f;
            _playerConfig.throwCooldown = Mathf.Max(0.05f,
                baseThrowCooldown * UpgradeCatalog.ThrowCooldownMultiplier(throwCooldownTier));
            PrankTarget.CooldownScale = UpgradeCatalog.PrankCooldownMultiplier(prankCooldownTier);

            _aiConfig = Resources.Load<AIConfig>("ZooChaos/AIConfig");
            if (_aiConfig == null)
            {
                _aiConfig = ScriptableObject.CreateInstance<AIConfig>();
            }

            PrankDatabase pranks = Resources.Load<PrankDatabase>("ZooChaos/Pranks/PrankDatabase");

            _geometryRoot = new GameObject("LevelGeometry");
            _geometryRoot.transform.SetParent(transform, false);
            _layout = LevelBuilder.Build(Definition, _geometryRoot.transform, pranks);
            if (_layout.GoldenBanana != null)
            {
                _layout.GoldenBanana.Configure(LevelIndex);
            }

            StageFirstPrank();
            BakeNavMesh(_geometryRoot);

            Player = MonkeyFactory.Create(transform, _layout.PlayerSpawn, _playerConfig);
            Player.SetCheckpoint(_layout.Checkpoint);
            Player.SetSneakVisibilityMultiplier(
                UpgradeCatalog.SneakDetectionMultiplier(sneakDetectionTier));
            WorldSpec world = WorldCatalog.Get(Definition.ResolvedWorld);
            ZooLighting.AttachRimLight(Player.transform, world.Palette.Accent);

            for (int i = 0; i < _layout.Goats.Count; i++)
            {
                _layout.Goats[i].BindPlayer(Player);
            }

            SpawnNpcs();

            if (ThirdPersonCamera.Instance != null)
            {
                ThirdPersonCamera.Instance.Configure(_playerConfig);
                ThirdPersonCamera.Instance.SetTarget(Player.transform);
            }

            GameConfig config = GameManager.Instance != null ? GameManager.Instance.Config : GameConfig.CreateDefault();
            Lives = Mathf.Max(1, _lives + UpgradeCatalog.BonusLives(extraLifeTier));
            MaxLives = Lives;
            // Brief grace so the opening banner is not interrupted by a catch.
            _caughtCooldown = 3f;
            TimeLeft = Mathf.Max(20f, Definition.timeLimitSeconds);
            Chaos.Reset(Mathf.Max(Definition.star3Chaos, Definition.requiredChaos));
            Objective.Setup(Definition);
            Combo.Window = config.comboWindowSeconds + UpgradeCatalog.ComboWindowBonus(comboWindowTier);
            Combo.Step = config.comboMultiplierStep;
            Combo.MaxMultiplier = config.maxComboMultiplier;
            Chaos.DecayPerSecond = config.chaosDecayPerSecond;

            Hud = gameObject.GetComponent<HudController>();
            if (Hud == null)
            {
                Hud = gameObject.AddComponent<HudController>();
            }

            Hud.Build(this);

            if (GetComponent<PrankChainRunner>() == null)
            {
                gameObject.AddComponent<PrankChainRunner>();
            }
        }

        /// <summary>
        /// Level 1 opens with one prank prop within a short walk of the spawn so
        /// the first instruction and first prank land inside the first minute.
        /// This moves a prop after the authored layout pass; targets, chaos, and
        /// timers are untouched.
        /// </summary>
        private void StageFirstPrank()
        {
            if (LevelIndex != 0 || _layout == null || _layout.Targets.Count == 0)
            {
                return;
            }

            Vector3 spawn = _layout.PlayerSpawn;
            PrankTarget nearest = null;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < _layout.Targets.Count; i++)
            {
                PrankTarget target = _layout.Targets[i];
                if (target == null)
                {
                    continue;
                }

                Vector3 offset = target.transform.position - spawn;
                offset.y = 0f;
                float sqr = offset.sqrMagnitude;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    nearest = target;
                }
            }

            if (nearest == null)
            {
                return;
            }

            Vector3 direction = nearest.transform.position - spawn;
            direction.y = 0f;
            if (bestSqr > StarterPropDistance * StarterPropDistance)
            {
                Vector3 forward = direction.sqrMagnitude > 0.01f ? direction.normalized : Vector3.forward;
                Vector3 staged = spawn + forward * StarterPropDistance;
                staged.y = nearest.transform.position.y;
                nearest.transform.position = staged;
            }
        }

        private void SpawnNpcs()
        {
            GameObject npcRoot = new GameObject("NPCs");
            npcRoot.transform.SetParent(transform, false);

            for (int i = 0; i < _layout.Npcs.Count; i++)
            {
                NpcSpawn spawn = _layout.Npcs[i];
                NpcFactory.Create(npcRoot.transform, spawn, _aiConfig, Player, Player.transform);
            }
        }

        private static void BakeNavMesh(GameObject root)
        {
            try
            {
                NavMeshSurface surface = root.AddComponent<NavMeshSurface>();
                surface.collectObjects = CollectObjects.All;
                surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
                surface.layerMask = ~0;
                surface.BuildNavMesh();
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"ZooChaos: NavMesh bake skipped. {exception.Message}");
            }
        }

        private void Update()
        {
            if (!_built || IsOver || Definition == null)
            {
                return;
            }

            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                return;
            }

            ElapsedSeconds += deltaTime;
            TimeLeft = Mathf.Max(0f, TimeLeft - deltaTime);
            Chaos.Tick(deltaTime);
            Combo.Tick(deltaTime);
            Objective.SyncChaos(Chaos.Score);
            _caughtCooldown = Mathf.Max(0f, _caughtCooldown - deltaTime);

            AudioManager.Instance?.SetChaosIntensity(Chaos.Normalized);

            UpdatePrompt(deltaTime);

            if (Objective.IsComplete)
            {
                Finish(true);
                return;
            }

            if (TimeLeft <= 0f)
            {
                Finish(false);
            }
        }

        private void UpdatePrompt(float deltaTime)
        {
            _promptTimer += deltaTime;
            if (_promptTimer < 0.1f)
            {
                return;
            }

            _promptTimer = 0f;

            if (Player == null)
            {
                return;
            }

            bool found = PrankTarget.TryFindNearest(Player.transform.position,
                _playerConfig.interactRange + 1.5f, out PrankTarget target);

            if (found && target != _focused)
            {
                _focused?.SetFocused(false);
                _focused = target;
                _focused.SetFocused(true);
            }
            else if (!found && _focused != null)
            {
                _focused.SetFocused(false);
                _focused = null;
            }

            string prompt;
            if (found)
            {
                prompt = _focused.Prompt;
            }
            else if (!_firstPrankDone && ElapsedSeconds < FirstPrankHintSeconds)
            {
                prompt = FirstPrankHintText;
            }
            else
            {
                prompt = string.Empty;
            }

            Hud?.SetPrompt(prompt);
        }

        private void HandlePrank(PrankType type, Vector3 position, float chaosPoints)
        {
            if (IsOver)
            {
                return;
            }

            if (IsDailyRun && DailyPlan.Has(DailyModifier.FocusPrankOnly) &&
                Definition != null && type != Definition.focusPrank)
            {
                GameManager.Instance?.Toast($"Focus pranks only today: {Definition.focusPrank}.");
                return;
            }

            bool firstPrank = !_firstPrankDone;
            _firstPrankDone = true;

            float multiplier = Combo.Register();
            int gained = Mathf.Max(1, Mathf.RoundToInt(chaosPoints * multiplier));
            Chaos.Add(gained);
            Objective.RegisterPrank(type, gained);

            GameConfig config = GameManager.Instance != null ? GameManager.Instance.Config : null;
            int coins = (config != null ? config.coinsPerPrank : 10) * CoinMultiplier;
            GameManager.Instance?.AddCoins(coins);
            LevelCoins += coins;

            AudioManager.Instance?.Play("chaos", 0.5f, Mathf.Clamp(0.9f + Combo.Chain * 0.06f, 0.9f, 1.5f));
            PlayImpactVariation();

            if (multiplier >= 2f)
            {
                BeginHitStop();
            }

            ThirdPersonCamera.Instance?.AddTrauma(0.26f + Mathf.Clamp01(gained / 80f) * 0.22f);
            Hud?.ShowPrank(type, multiplier, gained, position);

            if (firstPrank)
            {
                PrankEffectsRunner.Play(PrankType.BalloonPop, position + Vector3.up * 1.2f,
                    Vector3.up, UITheme.Banana, null, 5f);
                Hud?.ShowFirstPrank(position);
            }
        }

        /// <summary>
        /// Reuses the short synthesized hits with a chain-scaled pitch so repeated
        /// pranks do not sound identical.
        /// </summary>
        private void PlayImpactVariation()
        {
            string clip = ImpactClips[Random.Range(0, ImpactClips.Length)];
            float pitch = Mathf.Clamp(0.95f + Combo.Chain * 0.07f + Random.Range(-0.06f, 0.06f), 0.6f, 1.55f);
            AudioManager.Instance?.Play(clip, 0.3f, pitch);
        }

        /// <summary>
        /// Freezes the action for a few unscaled milliseconds on strong combo
        /// pranks. Ignored outside active play so pausing or ending a level can
        /// never be overridden by the freeze.
        /// </summary>
        private void BeginHitStop()
        {
            if (IsOver || Time.timeScale <= 0f)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            if (manager != null && manager.State != GameState.Playing)
            {
                return;
            }

            if (_hitStopRoutine != null)
            {
                CancelHitStop();
            }

            _hitStopRoutine = StartCoroutine(HitStopRoutine());
        }

        private IEnumerator HitStopRoutine()
        {
            float restore = Time.timeScale;
            _hitStopRestoreScale = restore;
            Time.timeScale = restore * HitStopScale;

            yield return new WaitForSecondsRealtime(HitStopSeconds);

            _hitStopRoutine = null;
            GameManager manager = GameManager.Instance;
            if (manager == null || manager.State == GameState.Playing)
            {
                Time.timeScale = _hitStopRestoreScale > 0f ? _hitStopRestoreScale : restore;
            }

            _hitStopRestoreScale = 0f;
        }

        /// <summary>Restores the timescale if a freeze is still in flight.</summary>
        private void CancelHitStop()
        {
            if (_hitStopRoutine != null)
            {
                StopCoroutine(_hitStopRoutine);
                _hitStopRoutine = null;
            }

            if (_hitStopRestoreScale > 0f)
            {
                Time.timeScale = _hitStopRestoreScale;
                _hitStopRestoreScale = 0f;
            }
        }

        /// <summary>Adds collected coins to the run and objectives.</summary>
        public void AddCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            amount *= CoinMultiplier;
            LevelCoins += amount;
            Objective.RegisterCollect(amount);
            GameManager.Instance?.AddCoins(amount);
        }

        /// <summary>Called by a zookeeper that reached the monkey.</summary>
        public void OnCaught(NpcController npc)
        {
            if (IsOver || _caughtCooldown > 0f || Player == null)
            {
                return;
            }

            _caughtCooldown = _caughtCooldownSeconds;
            CaughtCount += 1;
            Lives -= 1;
            Combo.Reset();
            Chaos.Penalty(18f);

            Player.Stun(_playerConfig.stunSeconds);
            NpcController.NotifyPrank(Player.transform.position, 4f, NpcReactionType.Dizzy, PrankType.NoiseMaker);

            string name = npc != null ? npc.DisplayName : "Zookeeper";
            Hud?.ShowCaught($"{name} caught you! -1 heart");
            GameManager.Instance?.Toast($"{name} scolded you. Find a hiding spot!");
            AudioManager.Instance?.Play("scream", 0.6f, 0.9f);
            ThirdPersonCamera.Instance?.AddTrauma(0.55f);
            Haptics.Heavy();

            if (Lives <= 0)
            {
                Finish(false);
                return;
            }

            StartCoroutine(RespawnRoutine(_playerConfig.stunSeconds + 0.35f));
        }

        private IEnumerator RespawnRoutine(float delay)
        {
            yield return new WaitForSeconds(delay);

            if (Player == null || IsOver)
            {
                yield break;
            }

            Player.Respawn(_layout.Checkpoint);
            ThirdPersonCamera.Instance?.Snap();
        }

        /// <summary>Ends the level and reports to GameManager.</summary>
        public void Finish(bool won)
        {
            if (IsOver)
            {
                return;
            }

            IsOver = true;
            CancelHitStop();
            AudioManager.Instance?.SetChaosIntensity(0f);

            // Any stolen pile the player never recovered is returned to the
            // wallet, so the goat can delay coins but never destroy them.
            RefundStolenCoins(false);

            if (won)
            {
                int stars = LevelProgress.CalculateStars(Chaos.Score, Definition.star2Chaos,
                    Definition.star3Chaos, CaughtCount > 0);
                int reward = Definition.rewardCoins + LevelCoins;
                GameManager.Instance?.CompleteLevel(stars, Chaos.Score, reward);
                AudioManager.Instance?.Play("win", 0.75f);
                ThirdPersonCamera.Instance?.AddTrauma(0.38f);
                Haptics.Medium();
                Hud?.ShowWin(stars, Chaos.Score, reward, CaughtCount);
            }
            else
            {
                GameManager.Instance?.FailLevel(Chaos.Score);
                AudioManager.Instance?.Play("lose", 0.7f);
                ThirdPersonCamera.Instance?.AddTrauma(0.5f);
                Haptics.Heavy();
                Hud?.ShowLose(Chaos.Score, ObjectiveProgressText());
            }

            // Reset only after the result cards have read PeakChain for the run summary.
            Combo.Reset();
            Finished?.Invoke(won);
        }

        private string ObjectiveProgressText()
        {
            return $"{Objective.Summary()}  ·  Chaos {Chaos.Score}/{Definition.requiredChaos}";
        }

        /// <summary>
        /// Returns any stolen pile still in the scene to the wallet. Saving is
        /// optional so normal wins can fold the refund into the completion save.
        /// </summary>
        private static void RefundStolenCoins(bool saveImmediately)
        {
            int recovered = StolenCoinPile.RecoverUncollected();
            if (recovered <= 0)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            manager?.AddCoins(recovered);
            if (saveImmediately)
            {
                manager?.SaveNow();
            }
        }

        /// <summary>Moves to the next level, falling back to the menu at the end.</summary>
        public void LoadNextLevel()
        {
            LevelDatabase database = Resources.Load<LevelDatabase>("ZooChaos/Levels/LevelDatabase");
            int next = LevelProgress.NextLevelIndex(LevelIndex, database != null ? database.Count : 0);
            if (database != null && next >= 0)
            {
                LevelDefinition definition = database.Get(next);
                GameManager manager = GameManager.Instance;
                if (manager != null)
                {
                    manager.ProceedToNextLevel(next, definition.sceneName);
                }

                return;
            }

            GameManager.Instance?.LoadMainMenu();
        }

        /// <summary>Restarts the current scene through GameManager.</summary>
        public void Restart()
        {
            if (GameManager.Instance != null && !string.IsNullOrEmpty(GameManager.Instance.CurrentLevelScene))
            {
                GameManager.Instance.RestartLevel();
                return;
            }

            UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.name);
        }
    }
}

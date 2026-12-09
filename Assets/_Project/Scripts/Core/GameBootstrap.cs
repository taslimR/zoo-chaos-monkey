using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using ZooChaos.Audio;
using ZooChaos.Ads;
using ZooChaos.Levels;
using ZooChaos.Player;
using ZooChaos.SaveSystem;
using ZooChaos.UI;

namespace ZooChaos.Core
{
    /// <summary>
    /// Boot scene entry point and shared systems factory. Creates persistent
    /// services, save profile, input, audio, camera, and scene loader exactly
    /// once, then hands control to the main menu when the Boot scene asks for it.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [SerializeField] private GameConfig _config;
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private bool _autoLoadMenu;

        private bool _initialized;
        private LoadingScreen _loadingScreen;
        private SceneLoader _sceneLoader;

        public GameConfig Config => _config;

        public GameConfig RuntimeConfig => _config != null ? _config : GameConfig.CreateDefault();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildSystems();

            if (_autoLoadMenu)
            {
                SetupLoadingScreen();
                StartCoroutine(LoadMenuAfterBoot());
            }
        }

        private void OnDestroy()
        {
            if (_sceneLoader != null)
            {
                _sceneLoader.LoadProgress -= HandleLoadProgress;
                _sceneLoader.LoadCompleted -= HandleLoadCompleted;
                _sceneLoader.LoadFailed -= HandleLoadFailed;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Idempotently creates every persistent service. Level scenes call this
        /// through GameSystems so direct Play mode also works.
        /// </summary>
        public void BuildSystems()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;

            if (_config == null)
            {
                _config = Resources.Load<GameConfig>("ZooChaos/GameConfig");
            }

            if (_config == null)
            {
                _config = GameConfig.CreateDefault();
                Debug.LogWarning("ZooChaos: GameConfig asset missing; using runtime defaults.");
            }

            if (_playerConfig == null)
            {
                _playerConfig = Resources.Load<PlayerConfig>("ZooChaos/PlayerConfig");
            }

            Application.targetFrameRate = _config.targetFrameRate;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            JsonSaveService save = new JsonSaveService(_config.totalLevels);
            save.Load();
            UITextScale.SetFromSave(save.Data);

            IAdService ads = CreateAdService();
            ads.Initialize();
            ads.RemoveAds = save.Data.removeAds;

            StubPurchaseService purchases = new StubPurchaseService();
            DebugAnalyticsService analytics =
                new DebugAnalyticsService(_config.debugLogs && Debug.isDebugBuild);

            if (GameManager.Instance == null)
            {
                GameManager manager = gameObject.AddComponent<GameManager>();
                manager.Initialize(_config, save, ads, purchases, analytics);
            }

            if (SceneLoader.Instance == null)
            {
                gameObject.AddComponent<SceneLoader>();
            }

            if (InputReader.Instance == null)
            {
                gameObject.AddComponent<InputReader>();
            }

            EnsureCamera();
            EnsureAudio(save.Data);
            EnsureEventSystem();

            QualitySettings.SetQualityLevel(Mathf.Clamp(save.Data.quality, 0, QualitySettings.names.Length - 1), true);
        }

        private static IAdService CreateAdService()
        {
#if UNITY_ANDROID || UNITY_IOS
            if (!Application.isEditor)
            {
                AdMobConfig config = AdMobConfig.Load();
                bool ios = Application.platform == RuntimePlatform.IPhonePlayer;
                if (config != null &&
                    config.HasUsableUnits(ios, Debug.isDebugBuild))
                {
                    return new AdMobAdService(config);
                }
            }
#endif
            return new StubAdService();
        }

        private void SetupLoadingScreen()        {
            _sceneLoader = SceneLoader.Instance;
            _loadingScreen = LoadingScreen.Create();
            _loadingScreen.Show(null);

            if (_sceneLoader == null)
            {
                Debug.LogWarning("ZooChaos: SceneLoader is missing; hiding the loading screen immediately.");
                _loadingScreen.Hide();
                return;
            }

            _sceneLoader.LoadProgress += HandleLoadProgress;
            _sceneLoader.LoadCompleted += HandleLoadCompleted;
            _sceneLoader.LoadFailed += HandleLoadFailed;
        }

        private void HandleLoadProgress(string sceneName, float progress)
        {
            _loadingScreen?.SetProgress(progress);
        }

        private void HandleLoadCompleted(string sceneName)
        {
            _loadingScreen?.Hide();
        }

        private void HandleLoadFailed(string sceneName)
        {
            Debug.LogError($"ZooChaos: failed to load scene '{sceneName}'.");
            _loadingScreen?.Hide();
        }

        private void EnsureCamera()
        {
            if (ThirdPersonCamera.Instance != null)
            {
                ThirdPersonCamera.Instance.Configure(_playerConfig);
                return;
            }

            GameObject cameraObject = new GameObject("ZooChaosCamera");
            cameraObject.transform.SetParent(transform, false);
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 60f;
            camera.nearClipPlane = 0.08f;
            camera.farClipPlane = 150f;
            cameraObject.AddComponent<AudioListener>();
            ThirdPersonCamera thirdPerson = cameraObject.AddComponent<ThirdPersonCamera>();
            thirdPerson.Configure(_playerConfig);
            thirdPerson.EnterMenuMode(new Vector3(0f, 0f, 0f));
        }

        private void EnsureAudio(SaveData data)
        {
            if (AudioManager.Instance == null)
            {
                GameObject audioObject = new GameObject("ZooChaosAudio");
                audioObject.transform.SetParent(transform, false);
                audioObject.AddComponent<AudioManager>();
            }

            AudioManager.Instance?.ApplySettings(data);
        }

        private IEnumerator LoadMenuAfterBoot()
        {
            // One frame lets every Awake/OnEnable subscriber finish before the menu loads.
            yield return null;

            GameManager.Instance?.LoadMainMenu();
        }

        private static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
            DontDestroyOnLoad(eventSystem);
        }
    }
}

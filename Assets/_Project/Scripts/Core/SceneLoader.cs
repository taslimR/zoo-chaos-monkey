using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZooChaos.Core
{
    /// <summary>Async scene loading with a single in-flight load and progress events.</summary>
    [DisallowMultipleComponent]
    public sealed class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        public bool IsLoading { get; private set; }

        public event Action<string, float> LoadProgress;
        public event Action<string> LoadCompleted;
        public event Action<string> LoadFailed;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>Loads a scene by build-settings name. Re-entrant calls are ignored while loading.</summary>
        public void Load(string sceneName, Action onComplete = null)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                LoadFailed?.Invoke(sceneName);
                return;
            }

            if (IsLoading)
            {
                Debug.LogWarning($"ZooChaos: ignoring load of '{sceneName}' while another scene is loading.");
                return;
            }

            StartCoroutine(LoadRoutine(sceneName, onComplete));
        }

        private IEnumerator LoadRoutine(string sceneName, Action onComplete)
        {
            IsLoading = true;
            Time.timeScale = 1f;

            AsyncOperation operation = null;
            try
            {
                operation = SceneManager.LoadSceneAsync(sceneName);
            }
            catch (Exception exception)
            {
                Debug.LogError($"ZooChaos: failed to start loading '{sceneName}'. {exception.Message}");
            }

            if (operation == null)
            {
                IsLoading = false;
                LoadFailed?.Invoke(sceneName);
                yield break;
            }

            operation.allowSceneActivation = true;
            while (!operation.isDone)
            {
                LoadProgress?.Invoke(sceneName, Mathf.Clamp01(operation.progress / 0.9f));
                yield return null;
            }

            IsLoading = false;
            LoadCompleted?.Invoke(sceneName);
            onComplete?.Invoke();
        }
    }
}

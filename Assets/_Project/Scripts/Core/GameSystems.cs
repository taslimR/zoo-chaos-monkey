using UnityEngine;
using UnityEngine.SceneManagement;
using ZooChaos.Levels;
using ZooChaos.Player;

namespace ZooChaos.Core
{
    /// <summary>
    /// Creates the persistent service object on demand. Scene controllers call
    /// Ensure so a level opened directly in the Editor still has a manager,
    /// camera, input, and audio.
    /// </summary>
    public static class GameSystems
    {
        private static bool _creating;

        public static bool Ready => GameManager.Instance != null;

        public static void Ensure()
        {
            if (GameManager.Instance != null)
            {
                return;
            }

            if (_creating)
            {
                return;
            }

            _creating = true;
            try
            {
                GameObject existing = GameObject.Find("ZooChaosSystems");
                if (existing == null)
                {
                    existing = new GameObject("ZooChaosSystems");
                    Object.DontDestroyOnLoad(existing);
                }

                GameBootstrap bootstrap = existing.GetComponent<GameBootstrap>();
                if (bootstrap == null)
                {
                    bootstrap = existing.AddComponent<GameBootstrap>();
                }

                bootstrap.BuildSystems();
            }
            finally
            {
                _creating = false;
            }
        }

        /// <summary>Loads a level by index from the level database in Resources.</summary>
        public static bool LoadLevelFromDatabase(int index)
        {
            LevelDatabase database = Resources.Load<LevelDatabase>("ZooChaos/Levels/LevelDatabase");
            if (database == null || database.Get(index) == null)
            {
                Debug.LogError($"ZooChaos: level index {index} is missing from the level database.");
                return false;
            }

            LevelDefinition definition = database.Get(index);
            GameManager.Instance?.LoadLevel(index, definition.sceneName);
            return true;
        }

        /// <summary>Creates a sandbox level definition on the fly for tests.</summary>
        public static LevelDefinition CreateRuntimeLevel(int levelNumber)
        {
            LevelDefinition definition = ScriptableObject.CreateInstance<LevelDefinition>();
            definition.name = "RuntimeLevel";
            definition.levelNumber = levelNumber;
            definition.displayName = "Sandbox";
            definition.sceneName = SceneManager.GetActiveScene().name;
            definition.targetPranks = 2;
            definition.requiredChaos = 20;
            definition.npcCount = 1;
            definition.visitorCount = 1;
            definition.coinCount = 8;
            definition.timeLimitSeconds = 120f;
            definition.rewardCoins = 10;
            definition.star2Chaos = 25;
            definition.star3Chaos = 40;
            return definition;
        }

        /// <summary>Gets the player config without requiring a bootstrap instance.</summary>
        public static PlayerConfig LoadPlayerConfig()
        {
            PlayerConfig config = Resources.Load<PlayerConfig>("ZooChaos/PlayerConfig");
            return config != null ? config : ScriptableObject.CreateInstance<PlayerConfig>();
        }
    }
}

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Player;
using ZooChaos.UI;

namespace ZooChaos.EditorTools
{
    /// <summary>
    /// Builds every scene from code so no scene YAML is hand-authored. Levels
    /// only carry a LevelController; all geometry is generated at runtime.
    /// </summary>
    /// <remarks>
    /// Creating a new scene unloads ScriptableObjects that are only referenced
    /// from managed code, so this class only carries scene names (strings) across
    /// scene creation and reloads every asset after the new scene exists.
    /// </remarks>
    public static class LevelSceneFactory
    {
        /// <summary>Folder that holds all generated scenes.</summary>
        public const string SceneFolder = "Assets/_Project/Scenes";

        private const string BootScene = "Boot";
        private const string MenuScene = "MainMenu";

        /// <summary>Creates boot, menu, sandbox, and all level scenes.</summary>
        [MenuItem("Tools/Monkey Prank/Build Scenes", priority = 30)]
        public static void BuildAll()
        {
            // Taking a new scene prompts when anything is dirty, so flush first.
            PrepareForSceneCreation();

            AssetFactory.EnsureFolder(SceneFolder);

            LevelDatabase database = LoadDatabase();
            if (database == null || database.Count == 0)
            {
                Debug.LogError("ZooChaos: level database is missing or empty. Run Tools/Monkey Prank/Build Data Assets first.");
                return;
            }

            List<string> levelScenes = new List<string>();
            for (int i = 0; i < database.Count; i++)
            {
                LevelDefinition definition = database.Get(i);
                if (definition == null || string.IsNullOrEmpty(definition.sceneName))
                {
                    continue;
                }

                levelScenes.Add(definition.sceneName);
            }

            if (levelScenes.Count == 0)
            {
                Debug.LogError("ZooChaos: the level database has no usable level entries.");
                return;
            }

            BuildBootScene();
            BuildMenuScene();

            for (int i = 0; i < levelScenes.Count; i++)
            {
                BuildLevelScene(levelScenes[i], i);
            }

            string sandboxA = levelScenes[0];
            string sandboxB = levelScenes[Mathf.Min(4, levelScenes.Count - 1)];
            BuildLevelScene("Sandbox_Player", 0, sandboxA);
            BuildLevelScene("Sandbox_Pranks", Mathf.Min(4, levelScenes.Count - 1), sandboxB);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string scratch = SceneFolder + "/_Scratch.unity";
            if (File.Exists(scratch))
            {
                AssetDatabase.DeleteAsset(scratch);
            }

            Debug.Log($"ZooChaos: scenes built ({levelScenes.Count} levels + Boot + MainMenu + 2 sandboxes).");
        }

        /// <summary>All scene names in build order: Boot, MainMenu, then every level.</summary>
        public static string[] GetBuildSceneNames()
        {
            List<string> names = new List<string> { BootScene, MenuScene };

            LevelDatabase database = LoadDatabase();
            if (database != null)
            {
                for (int i = 0; i < database.Count; i++)
                {
                    LevelDefinition definition = database.Get(i);
                    if (definition != null && !string.IsNullOrEmpty(definition.sceneName))
                    {
                        names.Add(definition.sceneName);
                    }
                }
            }

            return names.ToArray();
        }

        private static void BuildBootScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ApplyEnvironment(new Color(0.55f, 0.62f, 0.68f), new Color(0.7f, 0.8f, 0.88f));

            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(AssetFactory.ConfigPath);
            PlayerConfig player = AssetDatabase.LoadAssetAtPath<PlayerConfig>(AssetFactory.PlayerPath);

            GameObject systems = new GameObject("ZooChaosSystems");
            GameBootstrap bootstrap = systems.AddComponent<GameBootstrap>();

            SerializedObject serialized = new SerializedObject(bootstrap);
            serialized.FindProperty("_config").objectReferenceValue = config;
            serialized.FindProperty("_playerConfig").objectReferenceValue = player;
            serialized.FindProperty("_autoLoadMenu").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            SaveScene(BootScene);
        }

        private static void BuildMenuScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ApplyEnvironment(new Color(0.62f, 0.7f, 0.72f), new Color(0.78f, 0.87f, 0.92f));

            GameObject menu = new GameObject("Menu");
            menu.AddComponent<MenuController>();

            SaveScene(MenuScene);
        }

        private static void BuildLevelScene(string sceneName, int index)
        {
            BuildLevelScene(sceneName, index, sceneName);
        }

        private static void BuildLevelScene(string saveName, int index, string definitionSceneName)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ApplyEnvironment(new Color(0.55f, 0.62f, 0.66f), new Color(0.74f, 0.84f, 0.9f));

            LevelDefinition definition = AssetDatabase.LoadAssetAtPath<LevelDefinition>(
                AssetFactory.LevelAssetPath(definitionSceneName));

            if (definition == null)
            {
                Debug.LogError($"ZooChaos: level asset for '{definitionSceneName}' is missing; scene '{saveName}' skipped.");
                return;
            }

            GameObject level = new GameObject("Level");
            LevelController controller = level.AddComponent<LevelController>();

            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("_levelIndex").intValue = index;
            serialized.FindProperty("_definition").objectReferenceValue = definition;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            SaveScene(saveName);
        }

        /// <summary>
        /// Saves the open scene (or parks an untitled scratch scene on disk) so
        /// that creating a new scene never raises a save-changes dialog.
        /// </summary>
        private static void PrepareForSceneCreation()
        {
            UnityEngine.SceneManagement.Scene active = EditorSceneManager.GetActiveScene();
            if (!active.IsValid() || !active.isDirty)
            {
                return;
            }

            if (string.IsNullOrEmpty(active.path))
            {
                AssetFactory.EnsureFolder(SceneFolder);
                EditorSceneManager.SaveScene(active, SceneFolder + "/_Scratch.unity");
                return;
            }

            EditorSceneManager.SaveScene(active);
        }

        private static LevelDatabase LoadDatabase()        {
            // Force the import so references created moments earlier in the same
            // editor tick resolve instead of coming back as null.
            AssetDatabase.ImportAsset(AssetFactory.LevelDatabasePath, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<LevelDatabase>(AssetFactory.LevelDatabasePath);
        }

        private static void ApplyEnvironment(Color ambient, Color fog)
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = fog;
            RenderSettings.fogStartDistance = 38f;
            RenderSettings.fogEndDistance = 96f;
        }

        private static void SaveScene(string sceneName)
        {
            string path = SceneFolder + "/" + sceneName + ".unity";
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
        }
    }
}

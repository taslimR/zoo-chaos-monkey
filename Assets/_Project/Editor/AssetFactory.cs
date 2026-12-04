using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Player;
using ZooChaos.Pranks;

namespace ZooChaos.EditorTools
{
    /// <summary>
    /// Creates every data asset the game loads from Resources. Each build is
    /// idempotent: existing assets are refreshed in place so scene references and
    /// GUIDs stay stable between runs.
    /// </summary>
    public static class AssetFactory
    {
        /// <summary>Root folder for runtime-loaded ScriptableObjects.</summary>
        public const string ResourcesRoot = "Assets/_Project/Resources/ZooChaos";

        /// <summary>Asset path for a level definition with the given scene name.</summary>
        public static string LevelAssetPath(string sceneName)
        {
            return LevelsPath + "/" + sceneName + ".asset";
        }

        public const string ConfigPath = ResourcesRoot + "/GameConfig.asset";
        public const string PlayerPath = ResourcesRoot + "/PlayerConfig.asset";
        public const string AiPath = ResourcesRoot + "/AIConfig.asset";
        public const string ShaderReferencesPath = ResourcesRoot + "/ShaderReferences.asset";
        public const string ShaderTemplatesPath = ResourcesRoot + "/ShaderTemplates";
        public const string LevelsPath = ResourcesRoot + "/Levels";
        public const string LevelDatabasePath = LevelsPath + "/LevelDatabase.asset";
        public const string PranksPath = ResourcesRoot + "/Pranks";
        public const string PrankDatabasePath = PranksPath + "/PrankDatabase.asset";

        private static readonly PrankSpec[] PrankSpecs =
        {
            new PrankSpec(PrankType.BananaPeel, "banana_peel", "Banana Peel", "Drop banana peel",
                "A classic slip. Single use, then gone.", 20f, 8f, 6f, NpcReactionType.Slip, 0xFFD22B),
            new PrankSpec(PrankType.SignSwap, "sign_swap", "Sign Swap", "Swap the sign",
                "Flip a sign so visitors read the wrong thing.", 24f, 12f, 5f, NpcReactionType.Scream, 0xFF9F43),
            new PrankSpec(PrankType.WaterSplash, "water_splash", "Water Splash", "Splash the fountain",
                "A fountain burp that soaks the nearest visitor.", 26f, 14f, 7f, NpcReactionType.Soaked, 0x57C7FF),
            new PrankSpec(PrankType.FakeSnake, "fake_snake", "Fake Snake", "Plant the fake snake",
                "A rubber snake with excellent comedic timing.", 22f, 11f, 6f, NpcReactionType.Scream, 0x6FBF3B),
            new PrankSpec(PrankType.NoiseMaker, "noise_maker", "Noise Maker", "Honk the speaker",
                "A loud honk that makes everyone spin around.", 18f, 9f, 9f, NpcReactionType.Dizzy, 0xF25C54),
            new PrankSpec(PrankType.BucketDrop, "bucket_drop", "Bucket Drop", "Tip the bucket",
                "A wobbly bucket with a splashy surprise.", 28f, 15f, 6f, NpcReactionType.Soaked, 0x8D6E63),
            new PrankSpec(PrankType.WhoopeeCushion, "whoopee_cushion", "Whoopee Cushion", "Plant the cushion",
                "The oldest trick in the jungle.", 20f, 10f, 5f, NpcReactionType.Dizzy, 0xE84393),
            new PrankSpec(PrankType.FoodCartTip, "food_cart_tip", "Food Cart Tip", "Tip the food cart",
                "Snacks everywhere. Nobody is angry for long.", 30f, 16f, 7f, NpcReactionType.Slip, 0xE17055),
            new PrankSpec(PrankType.Sprinkler, "sprinkler", "Sprinkler", "Trigger the sprinkler",
                "A lawn sprinkler with a mind of its own.", 24f, 13f, 8f, NpcReactionType.Soaked, 0x00CEC9),
            new PrankSpec(PrankType.BalloonPop, "balloon_pop", "Balloon Pop", "Pop the balloons",
                "A whole bunch of balloons goes pop-pop-pop.", 22f, 12f, 6f, NpcReactionType.Scream, 0xFD79A8)
        };

        private static readonly LevelSpec[] LevelSpecs = BuildLevelSpecs();

        /// <summary>Rebuilds configs, prank assets, level assets, and both databases.</summary>
        [MenuItem("Tools/Monkey Prank/Build Data Assets", priority = 10)]
        public static void BuildAll()
        {
            EnsureFolder(ResourcesRoot);
            EnsureFolder(LevelsPath);
            EnsureFolder(PranksPath);

            GameConfig config = BuildGameConfig();
            BuildPlayerConfig();
            BuildAiConfig();
            BuildShaderReferences();
            PrankDatabase prankDatabase = BuildPrankDatabase();
            BuildLevels(prankDatabase, config);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"ZooChaos: data assets rebuilt under {ResourcesRoot} ({LevelSpecs.Length} levels, {PrankSpecs.Length} pranks).");
        }

        /// <summary>Creates the global config asset and returns it.</summary>
        public static GameConfig BuildGameConfig()
        {
            GameConfig config = LoadOrCreate<GameConfig>(ConfigPath);
            config.gameVersion = ReleaseInfo.Version;
            config.targetFrameRate = 60;
            config.totalLevels = LevelSpecs.Length;
            config.startingCoins = 150;
            config.coinsPerPrank = 10;
            config.levelRewardCoins = 50;
            config.rewardedAdCoins = 60;
            config.baseChaosPerPrank = 22f;
            config.comboWindowSeconds = 4f;
            config.comboMultiplierStep = 0.25f;
            config.maxComboMultiplier = 4f;
            config.chaosDecayPerSecond = 0.35f;
            config.debugLogs = true;
            Save(config);
            return config;
        }

        /// <summary>Creates the monkey tuning asset.</summary>
        public static PlayerConfig BuildPlayerConfig()
        {
            PlayerConfig config = LoadOrCreate<PlayerConfig>(PlayerPath);
            config.walkSpeed = 4.2f;
            config.sprintSpeed = 6.4f;
            config.crouchSpeed = 2.2f;
            config.acceleration = 24f;
            config.turnSpeed = 14f;
            config.gravity = -26f;
            config.jumpHeight = 1.7f;
            config.coyoteTime = 0.12f;
            config.jumpBuffer = 0.14f;
            config.climbSpeed = 3.2f;
            config.swingDuration = 1.25f;
            config.height = 1.65f;
            config.radius = 0.34f;
            config.crouchHeight = 1.05f;
            config.interactRange = 2.3f;
            config.coinMagnetRange = 1.35f;
            config.hideRange = 2.1f;
            config.throwForce = 11f;
            config.cameraDistance = 5.4f;
            config.cameraHeight = 1.55f;
            config.cameraPitch = 16f;
            config.cameraSensitivity = 1f;
            config.touchSensitivity = 0.12f;
            config.cameraCollisionRadius = 0.28f;
            config.stunSeconds = 1.1f;
            config.caughtCooldownSeconds = 2f;
            Save(config);
            return config;
        }

        /// <summary>Creates the shared NPC tuning asset.</summary>
        public static AIConfig BuildAiConfig()
        {
            AIConfig config = LoadOrCreate<AIConfig>(AiPath);
            config.patrolSpeed = 1.8f;
            config.chaseSpeed = 4.6f;
            config.waypointTolerance = 0.5f;
            config.idleAtWaypointSeconds = 1.2f;
            config.visionRange = 9f;
            config.visionAngle = 68f;
            config.hearingRadius = 8f;
            config.suspicionGainPerSecond = 1.35f;
            config.suspicionDecayPerSecond = 0.55f;
            config.catchDistance = 1.25f;
            config.loseSightSeconds = 2.5f;
            config.reactionSeconds = 1.6f;
            config.stunSeconds = 2.2f;
            config.staggerSeconds = 0.18f;
            config.slowTickSeconds = 0.1f;
            config.showVisionCones = false;
            Save(config);
            return config;
        }

        /// <summary>
        /// Creates the serialized shader table and the template materials that keep
        /// URP shaders and their variants in player builds. Nothing else in the
        /// build references these shaders because all materials are created at
        /// runtime, so without this asset the shaders are stripped and Shader.Find
        /// returns null on device.
        /// </summary>
        public static ShaderReferences BuildShaderReferences()
        {
            ShaderReferences references = LoadOrCreate<ShaderReferences>(ShaderReferencesPath);

            AssignIfFound(ref references.lit, "lit", "Universal Render Pipeline/Lit",
                "Universal Render Pipeline/Simple Lit", "Standard");
            AssignIfFound(ref references.unlit, "unlit", "Universal Render Pipeline/Unlit",
                "Unlit/Color", "Sprites/Default");
            AssignIfFound(ref references.transparent, "transparent", "Sprites/Default",
                "Universal Render Pipeline/Unlit");
            AssignIfFound(ref references.particle, "particle", "Universal Render Pipeline/Particles/Unlit",
                "Particles/Standard Unlit", "Universal Render Pipeline/Unlit");

            references.litTemplate = BuildTemplate("Mat_Lit", references.lit, false);
            references.emissiveTemplate = BuildTemplate("Mat_Emissive", references.lit, true);
            references.unlitTemplate = BuildTemplate("Mat_Unlit", references.unlit, false);
            references.transparentTemplate = BuildTemplate("Mat_Transparent", references.transparent, false);
            references.particleTemplate = BuildTemplate("Mat_Particle", references.particle, false);

            if (!references.IsComplete)
            {
                Debug.LogError(
                    "ZooChaos: ShaderReferences is incomplete. A required URP shader or template could not " +
                    "be created; player builds may render pink or blank. Check the URP package.");
            }

            Save(references);
            return references;
        }

        /// <summary>
        /// Creates or refreshes a template material in Resources. Template materials
        /// make the build keep the exact shader variants the runtime materials use,
        /// without adding the shader to Always Included Shaders (which would compile
        /// the entire variant space on every build).
        /// </summary>
        private static Material BuildTemplate(string name, Shader shader, bool emissive)
        {
            string path = ShaderTemplatesPath + "/" + name + ".mat";
            EnsureFolder(ShaderTemplatesPath);

            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                if (shader == null)
                {
                    return null;
                }

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else if (shader != null && material.shader != shader)
            {
                material.shader = shader;
            }

            if (material.shader == null)
            {
                return null;
            }

            material.name = name;
            material.enableInstancing = true;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", Color.white);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", Color.white);
            }

            if (emissive)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", Color.white);
            }
            else if (material.HasProperty("_EmissionColor"))
            {
                material.DisableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", Color.black);
            }

            if (name == "Mat_Particle" || name == "Mat_Transparent")
            {
                material.renderQueue = 3000;
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>Assigns the first shader name that resolves, keeping an existing value otherwise.</summary>
        private static void AssignIfFound(ref Shader target, string label, params string[] names)
        {
            Shader found = FindShader(names);
            if (found != null)
            {
                target = found;
                return;
            }

            if (target == null)
            {
                Debug.LogWarning($"ZooChaos: no shader found for the '{label}' slot ({string.Join(", ", names)}).");
            }
        }

        private static Shader FindShader(params string[] names)
        {
            foreach (string name in names)
            {
                Shader shader = Shader.Find(name);
                if (shader != null)
                {
                    return shader;
                }
            }

            return null;
        }

        /// <summary>Creates the ten prank assets and the lookup database.</summary>
        public static PrankDatabase BuildPrankDatabase()
        {
            PrankDatabase database = LoadOrCreate<PrankDatabase>(PrankDatabasePath);

            List<PrankDefinition> pranks = new List<PrankDefinition>();
            for (int i = 0; i < PrankSpecs.Length; i++)
            {
                PrankSpec spec = PrankSpecs[i];
                string path = $"{PranksPath}/Prank_{spec.Type}.asset";
                PrankDefinition definition = LoadOrCreate<PrankDefinition>(path);
                definition.id = spec.Id;
                definition.displayName = spec.DisplayName;
                definition.type = spec.Type;
                definition.description = spec.Description;
                definition.prompt = spec.Prompt;
                definition.chaosPoints = spec.Chaos;
                definition.cooldownSeconds = spec.Cooldown;
                definition.effectRadius = spec.Radius;
                definition.reaction = spec.Reaction;
                definition.sfxId = "prank";
                definition.effectColor = FromRgb(spec.Rgb);
                Save(definition);
                pranks.Add(definition);
            }

            database.pranks = pranks.ToArray();
            Save(database);
            return database;
        }

        /// <summary>Creates one level asset per spec and rebuilds the ordered database.</summary>
        public static LevelDatabase BuildLevels(PrankDatabase prankDatabase, GameConfig config)
        {
            LevelDatabase database = LoadOrCreate<LevelDatabase>(LevelDatabasePath);

            List<LevelDefinition> levels = new List<LevelDefinition>();
            for (int i = 0; i < LevelSpecs.Length; i++)
            {
                LevelSpec spec = LevelSpecs[i];
                string path = $"{LevelsPath}/{spec.SceneName}.asset";
                LevelDefinition definition = LoadOrCreate<LevelDefinition>(path);

                definition.levelNumber = i + 1;
                definition.displayName = spec.DisplayName;
                definition.sceneName = spec.SceneName;
                definition.zone = spec.Zone;
                definition.world = spec.World;
                definition.mechanic = spec.Zone == ZoneTheme.PettingZoo
                    ? LevelMechanic.GoatThief
                    : LevelMechanic.None;
                definition.eliteKeeper = spec.EliteKeeper;
                definition.objectiveText = spec.Objective;
                definition.targetPranks = spec.TargetPranks;
                definition.focusPrank = spec.FocusPrank;
                definition.requireFocusPrank = spec.RequireFocus;
                definition.focusCount = spec.FocusCount;
                definition.requiredChaos = spec.RequiredChaos;
                definition.collectTarget = spec.CollectTarget;
                definition.isTutorial = spec.Tutorial;
                definition.tutorialHint = spec.TutorialHint;
                definition.timeLimitSeconds = spec.TimeLimit;
                definition.npcCount = spec.Keepers;
                definition.visitorCount = spec.Visitors;
                definition.coinCount = spec.Coins;
                definition.rewardCoins = spec.RewardCoins;
                definition.star2Chaos = spec.Star2;
                definition.star3Chaos = spec.Star3;
                definition.seed = (i + 1) * 37;
                definition.playerSpawn = new Vector3(0f, 0.1f, -12f);
                Save(definition);
                levels.Add(definition);
            }

            database.levels = levels.ToArray();
            Save(database);

            if (config != null)
            {
                config.totalLevels = levels.Count;
                Save(config);
            }

            return database;
        }

        /// <summary>Loads an asset by path, creating any missing folders first.</summary>
        public static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            EnsureFolder(Path.GetDirectoryName(path));
            asset = ScriptableObject.CreateInstance<T>();
            asset.name = Path.GetFileNameWithoutExtension(path);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        /// <summary>Marks an asset dirty and persists it immediately.</summary>
        public static void Save(ScriptableObject asset)
        {
            if (asset == null)
            {
                return;
            }

            EditorUtility.SetDirty(asset);
        }

        /// <summary>Creates a project folder hierarchy if it is missing.</summary>
        public static void EnsureFolder(string path)
        {
            if (string.IsNullOrEmpty(path) || AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        private static Color FromRgb(int rgb)
        {
            return new Color(
                ((rgb >> 16) & 0xFF) / 255f,
                ((rgb >> 8) & 0xFF) / 255f,
                (rgb & 0xFF) / 255f);
        }

        private static LevelSpec[] BuildLevelSpecs()
        {
            return new[]
            {
                new LevelSpec(ZoneTheme.Entrance, WorldTheme.EntrancePlaza, "Entrance Mayhem", "Level_01_Entrance",
                    "Prank 3 props to start the chaos", 3, PrankType.SignSwap, false, 1, 70, 0,
                    true, "Drag the left stick, then tap the sparkle button beside a glowing prop.", 150f, 2, 1, 14, 40, 90, 130),
                new LevelSpec(ZoneTheme.Entrance, WorldTheme.CarnivalGate, "Ticket Booth Trouble", "Level_02_Entrance",
                    "Prank 5 props and reach 130 chaos", 5, PrankType.SignSwap, false, 1, 130, 0,
                    false, string.Empty, 150f, 2, 2, 16, 45, 160, 210),
                new LevelSpec(ZoneTheme.PettingZoo, WorldTheme.Farmyard, "Pen Pandemonium", "Level_03_PettingZoo",
                    "Drop 2 banana peels and prank 5 props", 5, PrankType.BananaPeel, true, 2, 150, 0,
                    false, string.Empty, 145f, 2, 2, 16, 45, 180, 235),
                new LevelSpec(ZoneTheme.PettingZoo, WorldTheme.GoatCanyon, "Goat Getaway", "Level_04_PettingZoo",
                    "Prank 6 props · collect 10 coins", 6, PrankType.BananaPeel, true, 2, 175, 10,
                    false, string.Empty, 140f, 3, 2, 18, 50, 205, 265),
                new LevelSpec(ZoneTheme.Cafe, WorldTheme.GardenCafe, "Cafe Calamity", "Level_05_Cafe",
                    "Tip 2 food carts and prank 6 props", 6, PrankType.FoodCartTip, true, 2, 190, 0,
                    false, string.Empty, 140f, 3, 3, 18, 50, 225, 285),
                new LevelSpec(ZoneTheme.Cafe, WorldTheme.RooftopBistro, "Umbrella Uproar", "Level_06_Cafe",
                    "Prank 7 props · collect 14 coins", 7, PrankType.FoodCartTip, true, 2, 215, 14,
                    false, string.Empty, 135f, 3, 3, 20, 55, 250, 315, true),
                new LevelSpec(ZoneTheme.ReptileHouse, WorldTheme.ReptileSwamp, "Reptile Ruckus", "Level_07_ReptileHouse",
                    "Plant 2 fake snakes and prank 7 props", 7, PrankType.FakeSnake, true, 2, 235, 0,
                    false, string.Empty, 135f, 4, 3, 20, 55, 275, 340),
                new LevelSpec(ZoneTheme.ReptileHouse, WorldTheme.SerpentTemple, "Snake Scramble", "Level_08_ReptileHouse",
                    "Prank 8 props · collect 16 coins", 8, PrankType.FakeSnake, true, 2, 255, 16,
                    false, string.Empty, 130f, 4, 4, 22, 60, 295, 365),
                new LevelSpec(ZoneTheme.Aquarium, WorldTheme.CoralReef, "Aquarium Antics", "Level_09_Aquarium",
                    "Splash 2 fountains and prank 8 props", 8, PrankType.WaterSplash, true, 2, 275, 0,
                    false, string.Empty, 130f, 4, 4, 22, 60, 315, 385),
                new LevelSpec(ZoneTheme.Aquarium, WorldTheme.SunkenRuins, "Tank Trouble", "Level_10_Aquarium",
                    "Prank 9 props · collect 18 coins", 9, PrankType.WaterSplash, true, 2, 295, 18,
                    false, string.Empty, 125f, 5, 4, 24, 65, 335, 410),
                new LevelSpec(ZoneTheme.Safari, WorldTheme.Savannah, "Safari Shenanigans", "Level_11_Safari",
                    "Honk 2 speakers and prank 9 props", 9, PrankType.NoiseMaker, true, 2, 315, 0,
                    false, string.Empty, 125f, 5, 5, 24, 65, 355, 435),
                new LevelSpec(ZoneTheme.Safari, WorldTheme.VolcanoBasin, "Zoo-Wide Chaos", "Level_12_Safari",
                    "Prank 10 props · collect 20 coins", 10, PrankType.NoiseMaker, true, 3, 340, 20,
                    false, string.Empty, 120f, 6, 5, 26, 70, 380, 465, true)
            };
        }

        private readonly struct PrankSpec
        {
            public readonly PrankType Type;
            public readonly string Id;
            public readonly string DisplayName;
            public readonly string Prompt;
            public readonly string Description;
            public readonly float Chaos;
            public readonly float Cooldown;
            public readonly float Radius;
            public readonly NpcReactionType Reaction;
            public readonly int Rgb;

            public PrankSpec(
                PrankType type,
                string id,
                string displayName,
                string prompt,
                string description,
                float chaos,
                float cooldown,
                float radius,
                NpcReactionType reaction,
                int rgb)
            {
                Type = type;
                Id = id;
                DisplayName = displayName;
                Prompt = prompt;
                Description = description;
                Chaos = chaos;
                Cooldown = cooldown;
                Radius = radius;
                Reaction = reaction;
                Rgb = rgb;
            }
        }

        private readonly struct LevelSpec
        {
            public readonly ZoneTheme Zone;
            public readonly WorldTheme World;
            public readonly string DisplayName;
            public readonly string SceneName;
            public readonly string Objective;
            public readonly int TargetPranks;
            public readonly PrankType FocusPrank;
            public readonly bool RequireFocus;
            public readonly int FocusCount;
            public readonly int RequiredChaos;
            public readonly int CollectTarget;
            public readonly bool Tutorial;
            public readonly string TutorialHint;
            public readonly float TimeLimit;
            public readonly int Keepers;
            public readonly int Visitors;
            public readonly int Coins;
            public readonly int RewardCoins;
            public readonly int Star2;
            public readonly int Star3;
            public readonly bool EliteKeeper;

            public LevelSpec(
                ZoneTheme zone,
                WorldTheme world,
                string displayName,
                string sceneName,
                string objective,
                int targetPranks,
                PrankType focusPrank,
                bool requireFocus,
                int focusCount,
                int requiredChaos,
                int collectTarget,
                bool tutorial,
                string tutorialHint,
                float timeLimit,
                int keepers,
                int visitors,
                int coins,
                int rewardCoins,
                int star2,
                int star3,
                bool eliteKeeper = false)
            {
                Zone = zone;
                World = world;
                DisplayName = displayName;
                SceneName = sceneName;
                Objective = objective;
                TargetPranks = targetPranks;
                FocusPrank = focusPrank;
                RequireFocus = requireFocus;
                FocusCount = focusCount;
                RequiredChaos = requiredChaos;
                CollectTarget = collectTarget;
                Tutorial = tutorial;
                TutorialHint = tutorialHint;
                TimeLimit = timeLimit;
                Keepers = keepers;
                Visitors = visitors;
                Coins = coins;
                RewardCoins = rewardCoins;
                Star2 = star2;
                Star3 = star3;
                EliteKeeper = eliteKeeper;
            }
        }
    }
}

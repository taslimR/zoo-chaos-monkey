using System.Collections.Generic;
using UnityEngine;
using ZooChaos.AI;
using ZooChaos.Levels.Mechanics;
using ZooChaos.Pranks;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Procedural zoo kit. The same builder serves the editor scene factory and
    /// runtime sandbox so layout never forks between edit and play mode. Every
    /// level is a flat playable plaza ringed by themed zones with prank props,
    /// hide spots, climbables, coins, and NPC patrol routes.
    /// </summary>
    public static class LevelBuilder
    {
        private const float HalfSize = 24f;

        private static readonly string[] SignTexts =
        {
            "MONKEY ZONE", "DO NOT FEED", "ZOO CAFE", "PENGUINS", "EXIT",
            "SNAKES!", "FREE BANANAS", "LIONS", "GIFT SHOP", "QUIET PLEASE"
        };

        /// <summary>Builds all geometry and returns spawn/routing data.</summary>
        public static LevelLayout Build(LevelDefinition definition, Transform root, PrankDatabase prankDatabase)
        {
            LevelLayout layout = new LevelLayout();
            ZonePalette palette = ZonePalette.For(definition.zone);
            System.Random rng = new System.Random(definition.seed * 7919 + 17);

            BuildSun(root, palette);
            BuildGround(root, palette);
            BuildPathEdging(root, palette);
            BuildPerimeter(root, palette);
            BuildPlaza(root, palette);
            BuildZoneStructures(root, definition, palette, rng);
            BuildDressing(root, palette, rng);
            BuildPranks(root, definition, palette, prankDatabase, rng, layout);
            BuildCoins(root, definition, rng, layout);
            BuildGoldenBanana(root, definition, layout);
            BuildRoutes(definition, rng, layout);
            BuildGoatThieves(root, definition, layout);

            Vector3 spawn = definition.playerSpawn;
            spawn.x = Mathf.Clamp(spawn.x, -HalfSize + 2f, HalfSize - 2f);
            spawn.z = Mathf.Clamp(spawn.z, -HalfSize + 2f, HalfSize - 2f);
            spawn.y = 0.1f;

            layout.PlayerSpawn = spawn;
            layout.Checkpoint = new Vector3(0f, 0.1f, -6f);
            layout.PlayableArea = new Bounds(Vector3.zero, new Vector3(HalfSize * 2f, 12f, HalfSize * 2f));
            return layout;
        }

        private static void BuildSun(Transform root, ZonePalette palette)
        {
            GameObject rig = PropFactory.Root(root, "Lighting");

            if (Object.FindAnyObjectByType<Light>() == null)
            {
                GameObject sun = new GameObject("Sun");
                sun.transform.SetParent(rig.transform, false);
                sun.transform.rotation = Quaternion.Euler(52f, -38f, 0f);
                Light key = sun.AddComponent<Light>();
                key.type = LightType.Directional;
                key.color = new Color(1f, 0.94f, 0.82f);
                key.intensity = 1.25f;
                key.shadows = LightShadows.Soft;
                key.shadowStrength = 0.66f;
                key.shadowBias = 0.045f;
                RenderSettings.sun = key;

                // A cool bounce fill keeps shadowed props from going flat black
                // without the cost of a second shadow-casting light.
                GameObject fill = new GameObject("SkyFill");
                fill.transform.SetParent(rig.transform, false);
                fill.transform.rotation = Quaternion.Euler(30f, 148f, 0f);
                Light bounce = fill.AddComponent<Light>();
                bounce.type = LightType.Directional;
                bounce.color = new Color(0.62f, 0.76f, 1f);
                bounce.intensity = 0.42f;
                bounce.shadows = LightShadows.None;
            }

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(palette.Sky, Color.white, 0.12f) * 0.92f;
            RenderSettings.ambientEquatorColor = Color.Lerp(palette.Sky, palette.Ground, 0.5f) * 0.78f;
            RenderSettings.ambientGroundColor = palette.Ground * 0.62f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = palette.Fog;
            RenderSettings.fogStartDistance = 36f;
            RenderSettings.fogEndDistance = 112f;
        }

        private static void BuildGround(Transform root, ZonePalette palette)
        {
            GameObject ground = PropFactory.Box(root, "Ground", new Vector3(0f, -0.25f, 0f),
                new Vector3(HalfSize * 2f + 4f, 0.5f, HalfSize * 2f + 4f), palette.Ground);
            ground.isStatic = true;

            // Path ring and cross keep the plaza readable and cheap to draw.
            GameObject ring = PropFactory.Cylinder(root, "PlazaPath", new Vector3(0f, 0.02f, 0f),
                new Vector3(7.4f, 0.02f, 7.4f), palette.Path, false);
            ring.isStatic = true;

            PropFactory.Box(root, "PathNorth", new Vector3(0f, 0.02f, 11f),
                new Vector3(4.5f, 0.03f, 22f), palette.Path, false).isStatic = true;
            PropFactory.Box(root, "PathSouth", new Vector3(0f, 0.02f, -11f),
                new Vector3(4.5f, 0.03f, 22f), palette.Path, false).isStatic = true;
            PropFactory.Box(root, "PathEast", new Vector3(11f, 0.02f, 0f),
                new Vector3(22f, 0.03f, 4.5f), palette.Path, false).isStatic = true;
            PropFactory.Box(root, "PathWest", new Vector3(-11f, 0.02f, 0f),
                new Vector3(22f, 0.03f, 4.5f), palette.Path, false).isStatic = true;
        }

        private static void BuildPathEdging(Transform root, ZonePalette palette)
        {
            GameObject edging = PropFactory.Root(root, "PathEdging");
            Color curb = Color.Lerp(palette.Path, palette.Structure, 0.62f);

            // Long curbs frame the four walkways and stop the path colour from
            // bleeding into the lawn at grazing camera angles.
            ShapeKit.RoundedBox(edging.transform, "CurbN_L", new Vector3(-2.42f, 0.06f, 13f),
                new Vector3(0.22f, 0.18f, 17.6f), curb, 0.05f, false, 0.22f);
            ShapeKit.RoundedBox(edging.transform, "CurbN_R", new Vector3(2.42f, 0.06f, 13f),
                new Vector3(0.22f, 0.18f, 17.6f), curb, 0.05f, false, 0.22f);
            ShapeKit.RoundedBox(edging.transform, "CurbS_L", new Vector3(-2.42f, 0.06f, -13f),
                new Vector3(0.22f, 0.18f, 17.6f), curb, 0.05f, false, 0.22f);
            ShapeKit.RoundedBox(edging.transform, "CurbS_R", new Vector3(2.42f, 0.06f, -13f),
                new Vector3(0.22f, 0.18f, 17.6f), curb, 0.05f, false, 0.22f);
            ShapeKit.RoundedBox(edging.transform, "CurbE_L", new Vector3(13f, 0.06f, -2.42f),
                new Vector3(17.6f, 0.18f, 0.22f), curb, 0.05f, false, 0.22f);
            ShapeKit.RoundedBox(edging.transform, "CurbE_R", new Vector3(13f, 0.06f, 2.42f),
                new Vector3(17.6f, 0.18f, 0.22f), curb, 0.05f, false, 0.22f);
            ShapeKit.RoundedBox(edging.transform, "CurbW_L", new Vector3(-13f, 0.06f, -2.42f),
                new Vector3(17.6f, 0.18f, 0.22f), curb, 0.05f, false, 0.22f);
            ShapeKit.RoundedBox(edging.transform, "CurbW_R", new Vector3(-13f, 0.06f, 2.42f),
                new Vector3(17.6f, 0.18f, 0.22f), curb, 0.05f, false, 0.22f);

            // A ring of worn stones softens the plaza edge.
            for (int i = 0; i < 14; i++)
            {
                float angle = i * (360f / 14f) + 9f;
                Vector3 point = RingPoint(angle, 4.35f);
                PropFactory.PathStone(edging.transform, "PlazaStone" + i, point + Vector3.up * 0.05f,
                    Color.Lerp(curb, palette.Ground, 0.35f));
            }
        }

        private static void BuildPerimeter(Transform root, ZonePalette palette)
        {
            GameObject fences = PropFactory.Root(root, "Perimeter");
            float side = HalfSize;
            PropFactory.Fence(fences.transform, "North",
                new Vector3(-side, 0f, side), new Vector3(-4f, 0f, side), palette.Structure);
            PropFactory.Fence(fences.transform, "North2",
                new Vector3(4f, 0f, side), new Vector3(side, 0f, side), palette.Structure);
            PropFactory.Fence(fences.transform, "South",
                new Vector3(-side, 0f, -side), new Vector3(-4f, 0f, -side), palette.Structure);
            PropFactory.Fence(fences.transform, "South2",
                new Vector3(4f, 0f, -side), new Vector3(side, 0f, -side), palette.Structure);
            PropFactory.Fence(fences.transform, "East",
                new Vector3(side, 0f, -side), new Vector3(side, 0f, side), palette.Structure);
            PropFactory.Fence(fences.transform, "West",
                new Vector3(-side, 0f, -side), new Vector3(-side, 0f, side), palette.Structure);
        }

        private static void BuildPlaza(Transform root, ZonePalette palette)
        {
            GameObject plaza = PropFactory.Root(root, "Plaza");
            PropFactory.Fountain(plaza.transform, "Fountain", new Vector3(0f, 0f, 0f),
                palette.Structure, palette.Secondary);
            PropFactory.Bench(plaza.transform, "BenchN", new Vector3(0f, 0f, 5.2f), palette.Structure * 0.9f)
                .transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            PropFactory.Bench(plaza.transform, "BenchS", new Vector3(0f, 0f, -5.2f), palette.Structure * 0.9f);
            PropFactory.Bench(plaza.transform, "BenchE", new Vector3(5.2f, 0f, 0f), palette.Structure * 0.9f)
                .transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            PropFactory.Bench(plaza.transform, "BenchW", new Vector3(-5.2f, 0f, 0f), palette.Structure * 0.9f)
                .transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            PropFactory.Lamp(plaza.transform, "LampNE", new Vector3(6.4f, 0f, 3.4f), palette.Structure, palette.Accent);
            PropFactory.Lamp(plaza.transform, "LampNW", new Vector3(-6.4f, 0f, 3.4f), palette.Structure, palette.Accent);
            PropFactory.Lamp(plaza.transform, "LampSE", new Vector3(6.4f, 0f, -3.4f), palette.Structure, palette.Accent);
            PropFactory.Lamp(plaza.transform, "LampSW", new Vector3(-6.4f, 0f, -3.4f), palette.Structure, palette.Accent);
        }

        private static void BuildZoneStructures(Transform root, LevelDefinition definition, ZonePalette palette, System.Random rng)
        {
            GameObject zones = PropFactory.Root(root, "Zones");

            switch (definition.zone)
            {
                case ZoneTheme.Entrance:
                    BuildEntrance(zones.transform, palette, rng);
                    break;
                case ZoneTheme.PettingZoo:
                    BuildPettingZoo(zones.transform, palette, rng);
                    break;
                case ZoneTheme.Cafe:
                    BuildCafe(zones.transform, palette, rng);
                    break;
                case ZoneTheme.ReptileHouse:
                    BuildReptileHouse(zones.transform, palette, rng);
                    break;
                case ZoneTheme.Aquarium:
                    BuildAquarium(zones.transform, palette, rng);
                    break;
                default:
                    BuildSafari(zones.transform, palette, rng);
                    break;
            }

            BuildSharedExhibits(zones.transform, palette, rng, definition.zone);
        }

        private static void BuildEntrance(Transform parent, ZonePalette palette, System.Random rng)
        {
            PropFactory.TicketBooth(parent, "TicketBooth", new Vector3(-10f, 0f, -14f), palette.Structure, palette.Accent);
            PropFactory.Sign(parent, "MainSign", new Vector3(0f, 0f, -18f), "ZOO CHAOS",
                palette.Accent, palette.Structure, 0f);
            PropFactory.BalloonStand(parent, "Balloons", new Vector3(11f, 0f, -12f), palette.Structure,
                new[] { palette.Accent, palette.Secondary, new Color(0.95f, 0.4f, 0.5f) });
            PropFactory.Topiary(parent, "TopiaryA", new Vector3(-14f, 0f, -8f), 1.1f, palette.Foliage);
            PropFactory.Topiary(parent, "TopiaryB", new Vector3(14f, 0f, -8f), 1.1f, palette.Foliage);
            PropFactory.Bench(parent, "WelcomeBenchA", new Vector3(-8f, 0f, -4f), palette.Structure);
            PropFactory.Bench(parent, "WelcomeBenchB", new Vector3(8f, 0f, -4f), palette.Structure);
            PropFactory.Banner(parent, "PromoBanner", new Vector3(0f, 0f, 15.5f),
                "MONKEY BUSINESS", palette.Accent, palette.Structure, 0f);
            PropFactory.Planter(parent, "GatePlanterA", new Vector3(-4.6f, 0f, -10f), 2.2f,
                palette.Structure, palette.Foliage, new Color(1f, 0.55f, 0.72f))
                .transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            PropFactory.Planter(parent, "GatePlanterB", new Vector3(4.6f, 0f, -10f), 2.2f,
                palette.Structure, palette.Foliage, new Color(1f, 0.78f, 0.32f))
                .transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        }

        private static void BuildPettingZoo(Transform parent, ZonePalette palette, System.Random rng)
        {
            PropFactory.Pen(parent, "GoatPen", new Vector3(-12f, 0f, 12f), 9f, palette.Structure, palette.Accent);
            PropFactory.Animal(parent, "GoatA", new Vector3(-13.5f, 0f, 11f), "goat",
                new Color(0.92f, 0.9f, 0.86f), palette.Structure);
            PropFactory.Animal(parent, "GoatB", new Vector3(-10.5f, 0f, 13f), "goat",
                new Color(0.8f, 0.74f, 0.62f), palette.Structure);
            PropFactory.Pen(parent, "SheepPen", new Vector3(12f, 0f, 12f), 8f, palette.Structure, palette.Accent);
            PropFactory.Animal(parent, "Sheep", new Vector3(12f, 0f, 12f), "goat",
                new Color(0.96f, 0.95f, 0.92f), palette.Accent);
            PropFactory.HayBale(parent, "HayA", new Vector3(-16f, 0f, 8f), palette.Accent);
            PropFactory.HayBale(parent, "HayB", new Vector3(16f, 0f, 8f), palette.Accent * 0.95f);
            PropFactory.Sprinkler(parent, "PenSprinkler", new Vector3(-6f, 0f, 15f), palette.Secondary);
        }

        private static void BuildCafe(Transform parent, ZonePalette palette, System.Random rng)
        {
            for (int i = 0; i < 4; i++)
            {
                float x = -15f + (i % 2) * 5f;
                float z = 8f + (i / 2) * 5f;
                PropFactory.Table(parent, "CafeTable" + i, new Vector3(x, 0f, z), palette.Accent, palette.Structure);
                PropFactory.Umbrella(parent, "CafeUmbrella" + i, new Vector3(x, 0f, z),
                    i % 2 == 0 ? palette.Secondary : palette.Accent, palette.Structure);
            }

            PropFactory.FoodCart(parent, "FoodCartA", new Vector3(13f, 0f, 13f), palette.Accent, palette.Secondary);
            PropFactory.FoodCart(parent, "FoodCartB", new Vector3(16f, 0f, 8f), palette.Secondary, palette.Accent);
            PropFactory.Sign(parent, "CafeSign", new Vector3(-16f, 0f, 15f), "CAFE",
                palette.Accent, palette.Structure, 90f);
        }

        private static void BuildReptileHouse(Transform parent, ZonePalette palette, System.Random rng)
        {
            PropFactory.Cage(parent, "LizardCage", new Vector3(-13f, 0f, 12f), palette.Structure, palette.Secondary);
            PropFactory.Animal(parent, "Lizard", new Vector3(-13f, 0f, 12f), "goat",
                new Color(0.4f, 0.62f, 0.32f), palette.Accent);
            PropFactory.Rock(parent, "RockA", new Vector3(12f, 1f, 12f), new Vector3(3f, 2.2f, 2.6f), palette.Structure);
            PropFactory.Rock(parent, "RockB", new Vector3(15f, 0.7f, 15f), new Vector3(2f, 1.4f, 2f), palette.Structure * 0.9f);
            PropFactory.GlassTank(parent, "SnakeTank", new Vector3(-14f, 0f, 16f),
                new Vector3(5f, 2.6f, 3f), palette.Structure, new Color(0.7f, 0.9f, 0.85f), palette.Secondary);
            PropFactory.Topiary(parent, "JungleA", new Vector3(14f, 0f, 7f), 1.3f, palette.Foliage);
        }

        private static void BuildAquarium(Transform parent, ZonePalette palette, System.Random rng)
        {
            PropFactory.GlassTank(parent, "ReefTank", new Vector3(-13f, 0f, 13f),
                new Vector3(7f, 3.4f, 3.4f), palette.Structure, new Color(0.7f, 0.92f, 0.98f), palette.Secondary);
            PropFactory.GlassTank(parent, "FishTank", new Vector3(13f, 0f, 13f),
                new Vector3(5f, 2.8f, 3f), palette.Structure, new Color(0.7f, 0.92f, 0.98f), palette.Accent);
            PropFactory.Fountain(parent, "AquaFountain", new Vector3(0f, 0f, 16f), palette.Structure, palette.Secondary);
            PropFactory.Rock(parent, "CoralA", new Vector3(-16f, 0.4f, 7f), new Vector3(2f, 1f, 2f), palette.Secondary);
            PropFactory.Rock(parent, "CoralB", new Vector3(16f, 0.3f, 7f), new Vector3(1.6f, 0.8f, 1.6f), palette.Accent);
        }

        private static void BuildSafari(Transform parent, ZonePalette palette, System.Random rng)
        {
            PropFactory.Pen(parent, "SafariPen", new Vector3(-13f, 0f, 13f), 12f, palette.Structure, palette.Accent * 0.8f);
            PropFactory.Animal(parent, "Elephant", new Vector3(-14f, 0f, 13f), "elephant",
                new Color(0.62f, 0.6f, 0.58f), palette.Structure);
            PropFactory.Animal(parent, "Giraffe", new Vector3(-10f, 0f, 15f), "giraffe",
                new Color(0.94f, 0.78f, 0.42f), palette.Accent);
            PropFactory.Palm(parent, "PalmA", new Vector3(14f, 0f, 13f), 1.2f, palette.Foliage, palette.Structure);
            PropFactory.Palm(parent, "PalmB", new Vector3(17f, 0f, 9f), 1f, palette.Foliage * 0.95f, palette.Structure);
            PropFactory.HayBale(parent, "SafariHay", new Vector3(12f, 0f, 17f), palette.Accent);
            PropFactory.Rock(parent, "SafariRock", new Vector3(17f, 1.1f, 16f), new Vector3(2.6f, 2f, 2.2f), palette.Structure);
        }

        private static void BuildSharedExhibits(Transform parent, ZonePalette palette, System.Random rng, ZoneTheme zone)
        {
            PropFactory.Cage(parent, "KeeperCage", new Vector3(16f, 0f, -14f), palette.Structure, palette.Secondary);
            PropFactory.Animal(parent, "Resident", new Vector3(16f, 0f, -14f), "goat",
                zone == ZoneTheme.ReptileHouse ? new Color(0.45f, 0.6f, 0.35f) : new Color(0.72f, 0.6f, 0.45f),
                palette.Accent);

            PropFactory.Sign(parent, "ZoneSign", new Vector3(-18f, 0f, -13f),
                ZoneName(zone), palette.Accent, palette.Structure, 90f);

            PropFactory.SwingBeam(parent, "SwingBeam", new Vector3(0f, 2.35f, 8.5f), palette.Structure);

            for (int i = 0; i < 6; i++)
            {
                float angle = i * 60f * Mathf.Deg2Rad;
                Vector3 position = new Vector3(Mathf.Cos(angle) * 18f, 0f, Mathf.Sin(angle) * 18f);
                PropFactory.Tree(parent, "Tree" + i, position, 1f + (float)rng.NextDouble() * 0.4f,
                    palette.Foliage, palette.Structure * 0.8f);
            }
        }

        private static void BuildDressing(Transform root, ZonePalette palette, System.Random rng)
        {
            GameObject dressing = PropFactory.Root(root, "Dressing");

            for (int i = 0; i < 7; i++)
            {
                float angle = (i * 51f + 20f) * Mathf.Deg2Rad;
                float radius = 8.5f + (float)rng.NextDouble() * 2f;
                Vector3 position = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                if (position.z < -8f && Mathf.Abs(position.x) < 6f)
                {
                    continue;
                }

                if (i % 3 == 0)
                {
                    PropFactory.Barrel(dressing.transform, "HideBarrel" + i, position, palette.Accent * 0.9f);
                }
                else
                {
                    PropFactory.Bush(dressing.transform, "HideBush" + i, position, 1f, palette.Foliage);
                }
            }

            for (int i = 0; i < 5; i++)
            {
                float angle = (i * 73f + 41f) * Mathf.Deg2Rad;
                Vector3 position = new Vector3(Mathf.Cos(angle) * 20f, 0f, Mathf.Sin(angle) * 20f);
                PropFactory.Rock(dressing.transform, "Rock" + i, position + Vector3.up * 0.4f,
                    new Vector3(1.3f, 0.8f, 1.1f), palette.Structure * 0.85f);
            }

            for (int i = 0; i < 4; i++)
            {
                float angle = (i * 90f + 45f) * Mathf.Deg2Rad;
                Vector3 position = new Vector3(Mathf.Cos(angle) * 15f, 0f, Mathf.Sin(angle) * 15f);
                PropFactory.Palm(dressing.transform, "DressingPalm" + i, position, 0.9f, palette.Foliage, palette.Structure * 0.75f);
            }

            // Planters and bins sit where visitors would actually idle: at the
            // path mouths and beside the plaza benches.
            Color flowerA = new Color(1f, 0.5f, 0.68f);
            Color flowerB = new Color(1f, 0.82f, 0.3f);
            PropFactory.Planter(dressing.transform, "PlanterN", new Vector3(-3.5f, 0f, 7.4f), 2f,
                palette.Structure, palette.Foliage, flowerA).transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            PropFactory.Planter(dressing.transform, "PlanterS", new Vector3(3.5f, 0f, -7.4f), 2f,
                palette.Structure, palette.Foliage, flowerB).transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            PropFactory.Planter(dressing.transform, "PlanterE", new Vector3(7.4f, 0f, 3.5f), 2f,
                palette.Structure, palette.Foliage, flowerB);
            PropFactory.Planter(dressing.transform, "PlanterW", new Vector3(-7.4f, 0f, -3.5f), 2f,
                palette.Structure, palette.Foliage, flowerA);

            PropFactory.LitterBin(dressing.transform, "BinNE", new Vector3(4.1f, 0f, 5.9f),
                palette.Secondary, palette.Structure);
            PropFactory.LitterBin(dressing.transform, "BinSW", new Vector3(-4.1f, 0f, -5.9f),
                palette.Secondary, palette.Structure);
            PropFactory.LitterBin(dressing.transform, "BinNW", new Vector3(-4.1f, 0f, 5.9f),
                palette.Accent, palette.Structure);

            // A distant tree line closes off the horizon so the lawn never ends
            // in a hard rectangle, without paying for extra playable geometry.
            for (int i = 0; i < 14; i++)
            {
                float angle = i * (360f / 14f) + 11f;
                Vector3 point = RingPoint(angle, 29f + (i % 3) * 2.4f);
                ShapeKit.Blob(dressing.transform, "BackdropTree" + i,
                    new Vector3(point.x, 3.6f + (i % 2) * 0.8f, point.z),
                    new Vector3(6.5f, 5.2f, 6f) * (0.85f + (i % 4) * 0.09f),
                    palette.Foliage * (0.82f + (i % 3) * 0.06f), i, false, 0.1f);
                ShapeKit.Lathe(dressing.transform, "BackdropTrunk" + i, new Vector3(point.x, 0f, point.z),
                    palette.Structure * 0.6f, new[]
                    {
                        new Vector2(0f, 0f),
                        new Vector2(0.42f, 0f),
                        new Vector2(0.3f, 2.6f),
                        new Vector2(0f, 2.6f)
                    }, 7, false, 0.1f);
            }

            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 25f;
                Vector3 point = RingPoint(angle, 42f);
                ShapeKit.Blob(dressing.transform, "DistantHill" + i,
                    new Vector3(point.x, -2.2f, point.z), new Vector3(30f, 11f, 24f),
                    Color.Lerp(palette.Foliage, palette.Sky, 0.42f), i + 1, false, 0.06f);
            }
        }

        private static void BuildPranks(
            Transform root,
            LevelDefinition definition,
            ZonePalette palette,
            PrankDatabase database,
            System.Random rng,
            LevelLayout layout)
        {
            GameObject pranks = PropFactory.Root(root, "PrankProps");

            List<PrankType> types = new List<PrankType>
            {
                definition.focusPrank,
                PrankType.SignSwap,
                PrankType.BananaPeel,
                PrankType.WaterSplash,
                PrankType.FakeSnake,
                PrankType.NoiseMaker,
                PrankType.BucketDrop,
                PrankType.WhoopeeCushion,
                PrankType.FoodCartTip,
                PrankType.Sprinkler,
                PrankType.BalloonPop
            };

            int count = Mathf.Clamp(8 + definition.levelNumber / 3, 8, types.Count);
            int total = Mathf.Max(count, 10 + Mathf.Min(2, definition.levelNumber / 6));

            for (int i = 0; i < total; i++)
            {
                PrankType type = types[i % types.Count];
                float angle = (i * 36f + 14f) * Mathf.Deg2Rad;
                float radius = i % 2 == 0 ? 9.5f : 14f;
                Vector3 position = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);

                // Keep the spawn corridor and plaza entrance clear.
                if (position.z < -8f && Mathf.Abs(position.x) < 7f)
                {
                    position.z += 10f;
                }

                PrankTarget target = SpawnPrankProp(pranks.transform, type, position, i, palette, database);
                if (target != null)
                {
                    layout.Targets.Add(target);
                }
            }
        }

        private static PrankTarget SpawnPrankProp(
            Transform parent,
            PrankType type,
            Vector3 position,
            int index,
            ZonePalette palette,
            PrankDatabase database)
        {
            GameObject prop;
            string name = type + "_" + index;

            switch (type)
            {
                case PrankType.SignSwap:
                    prop = PropFactory.Sign(parent, name, position,
                        SignTexts[index % SignTexts.Length], palette.Accent, palette.Structure, index * 37f);
                    break;
                case PrankType.WaterSplash:
                    prop = PropFactory.Fountain(parent, name, position, palette.Structure, palette.Secondary);
                    break;
                case PrankType.FoodCartTip:
                    prop = PropFactory.FoodCart(parent, name, position, palette.Accent, palette.Secondary);
                    break;
                case PrankType.Sprinkler:
                    prop = PropFactory.Sprinkler(parent, name, position, palette.Secondary);
                    break;
                case PrankType.BucketDrop:
                    prop = PropFactory.Barrel(parent, name, position + Vector3.up * 0.2f, palette.Accent);
                    break;
                case PrankType.WhoopeeCushion:
                    prop = PropFactory.Bench(parent, name, position, palette.Structure * 0.95f);
                    prop.transform.localRotation = Quaternion.Euler(0f, index * 45f, 0f);
                    break;
                case PrankType.BalloonPop:
                    prop = PropFactory.BalloonStand(parent, name, position, palette.Structure,
                        new[] { palette.Accent, palette.Secondary, new Color(0.95f, 0.45f, 0.5f) });
                    break;
                case PrankType.NoiseMaker:
                    prop = PropFactory.SpeakerPost(parent, name, position, palette.Structure, palette.Secondary);
                    break;
                case PrankType.FakeSnake:
                    prop = PropFactory.Root(parent, name, position);
                    PropFactory.Rock(prop.transform, "SnakeRock", new Vector3(0f, 0.5f, 0f),
                        new Vector3(1.5f, 1f, 1.3f), palette.Structure);
                    PropFactory.Box(prop.transform, "SnakeCrate", new Vector3(1f, 0.35f, 0.2f),
                        new Vector3(0.9f, 0.7f, 0.8f), palette.Accent * 0.85f);
                    break;
                default:
                    prop = PropFactory.Root(parent, name, position);
                    PropFactory.Table(prop.transform, "FruitTable", Vector3.zero, palette.Accent, palette.Structure);
                    for (int b = 0; b < 3; b++)
                    {
                        GameObject banana = PropFactory.Capsule(prop.transform, "Banana" + b,
                            new Vector3(-0.35f + b * 0.3f, 0.98f, 0f),
                            new Vector3(0.08f, 0.16f, 0.08f), new Color(1f, 0.86f, 0.16f), false);
                        banana.transform.localRotation = Quaternion.Euler(0f, 0f, 22f - b * 22f);
                    }

                    break;
            }

            PrankTarget target = prop.GetComponent<PrankTarget>();
            if (target == null)
            {
                target = prop.AddComponent<PrankTarget>();
            }

            PrankTuning tuning = Tuning(type, database);
            target.Configure(type, tuning.DisplayName, tuning.Prompt, tuning.Chaos, tuning.Cooldown,
                tuning.Radius, tuning.Reaction, tuning.Color);

            // A base pad makes each target readable from a distance.
            GameObject pad = PropFactory.Cylinder(prop.transform, "TargetPad", new Vector3(0f, 0.03f, 0f),
                new Vector3(0.7f, 0.02f, 0.7f), tuning.Color * 0.7f, false);
            Renderer padRenderer = pad.GetComponent<Renderer>();
            if (padRenderer != null)
            {
                padRenderer.sharedMaterial = MaterialLibrary.Instance.GetEmissive(tuning.Color * 0.8f, 0.35f);
            }

            return target;
        }

        private struct PrankTuning
        {
            public string DisplayName;
            public string Prompt;
            public float Chaos;
            public float Cooldown;
            public float Radius;
            public NpcReactionType Reaction;
            public Color Color;
        }

        private static PrankTuning Tuning(PrankType type, PrankDatabase database)
        {
            PrankTuning tuning = Defaults(type);
            PrankDefinition definition = database != null ? database.Find(type) : null;
            if (definition == null)
            {
                return tuning;
            }

            tuning.DisplayName = definition.displayName;
            tuning.Prompt = definition.prompt;
            tuning.Chaos = definition.chaosPoints;
            tuning.Cooldown = definition.cooldownSeconds;
            tuning.Radius = definition.effectRadius;
            tuning.Reaction = definition.reaction;
            tuning.Color = definition.effectColor;
            return tuning;
        }

        private static PrankTuning Defaults(PrankType type)
        {
            switch (type)
            {
                case PrankType.BananaPeel:
                    return New("Banana Peel", "Drop a banana peel", 20f, 8f, 6f, NpcReactionType.Slip, 0xFFD22B);
                case PrankType.SignSwap:
                    return New("Sign Swap", "Swap the sign", 24f, 12f, 5f, NpcReactionType.Scream, 0xFF9F43);
                case PrankType.WaterSplash:
                    return New("Water Splash", "Splash the fountain", 26f, 14f, 7f, NpcReactionType.Soaked, 0x57C7FF);
                case PrankType.FakeSnake:
                    return New("Fake Snake", "Plant the fake snake", 22f, 11f, 6f, NpcReactionType.Scream, 0x6FBF3B);
                case PrankType.NoiseMaker:
                    return New("Noise Maker", "Honk the speaker", 18f, 9f, 9f, NpcReactionType.Dizzy, 0xF25C54);
                case PrankType.BucketDrop:
                    return New("Bucket Drop", "Tip the bucket", 28f, 15f, 6f, NpcReactionType.Soaked, 0x8D6E63);
                case PrankType.WhoopeeCushion:
                    return New("Whoopee Cushion", "Plant the cushion", 20f, 10f, 5f, NpcReactionType.Dizzy, 0xE84393);
                case PrankType.FoodCartTip:
                    return New("Food Cart Tip", "Tip the food cart", 30f, 16f, 7f, NpcReactionType.Slip, 0xE17055);
                case PrankType.Sprinkler:
                    return New("Sprinkler", "Trigger the sprinkler", 24f, 13f, 8f, NpcReactionType.Soaked, 0x00CEC9);
                default:
                    return New("Balloon Pop", "Pop the balloons", 22f, 12f, 6f, NpcReactionType.Scream, 0xFD79A8);
            }
        }

        private static PrankTuning New(
            string displayName,
            string prompt,
            float chaos,
            float cooldown,
            float radius,
            NpcReactionType reaction,
            int rgb)
        {
            return new PrankTuning
            {
                DisplayName = displayName,
                Prompt = prompt,
                Chaos = chaos,
                Cooldown = cooldown,
                Radius = radius,
                Reaction = reaction,
                Color = new Color(
                    ((rgb >> 16) & 0xFF) / 255f,
                    ((rgb >> 8) & 0xFF) / 255f,
                    (rgb & 0xFF) / 255f)
            };
        }

        /// <summary>
        /// Spawns 1-2 goat thieves in Petting Zoo signature levels. Spawns sit on
        /// the far side of the plaza from the player, with a small nearby wander
        /// loop so the goat is readable before it notices the monkey.
        /// </summary>
        private static void BuildGoatThieves(Transform root, LevelDefinition definition, LevelLayout layout)
        {
            if (definition.mechanic != LevelMechanic.GoatThief)
            {
                return;
            }

            GameObject group = PropFactory.Root(root, "GoatThieves");
            int count = Mathf.Clamp(1 + Mathf.Abs(definition.seed) % 2, 1, 2);
            Vector3 spawn = definition.playerSpawn;
            float awayAngle = Mathf.Atan2(spawn.z, spawn.x) * Mathf.Rad2Deg + 180f;

            for (int i = 0; i < count; i++)
            {
                float angle = awayAngle + (i - (count - 1) * 0.5f) * 55f;
                Vector3 position = ClampToPlayArea(RingPoint(angle, 10f + i * 3f));
                position.y = 0f;

                if (GoatThiefRules.PlanarDistance(position, spawn) < 8f)
                {
                    position = ClampToPlayArea(RingPoint(angle + 65f, 14f));
                    position.y = 0f;
                }

                Vector3[] wander = new Vector3[4];
                for (int w = 0; w < wander.Length; w++)
                {
                    float wanderAngle = (i * 70f + w * 90f + 20f) * Mathf.Deg2Rad;
                    Vector3 point = position +
                        new Vector3(Mathf.Cos(wanderAngle), 0f, Mathf.Sin(wanderAngle)) * (3f + w % 2);
                    point = ClampToPlayArea(point);
                    point.y = 0f;
                    wander[w] = point;
                }

                Color body = i == 0
                    ? new Color(0.92f, 0.9f, 0.86f)
                    : new Color(0.8f, 0.74f, 0.62f);
                GameObject goat = PropFactory.Animal(group.transform, "GoatThief" + i, position, "goat",
                    body, new Color(0.36f, 0.28f, 0.2f));
                GoatThief thief = goat.AddComponent<GoatThief>();
                thief.Configure(wander, definition.isTutorial);
                layout.Goats.Add(thief);
            }
        }

        private static void BuildCoins(Transform root, LevelDefinition definition, System.Random rng, LevelLayout layout)
        {
            GameObject coins = PropFactory.Root(root, "Coins");
            int count = Mathf.Clamp(definition.coinCount, 6, 40);
            layout.Coins = count;

            for (int i = 0; i < count; i++)
            {
                float angle = (i * 137.5f) * Mathf.Deg2Rad;
                float radius = 5.5f + (float)rng.NextDouble() * 14f;
                Vector3 position = new Vector3(Mathf.Cos(angle) * radius, 0.9f, Mathf.Sin(angle) * radius);
                PropFactory.Coin(coins.transform, "Coin" + i, position);
            }
        }

        /// <summary>
        /// Hides exactly one Golden Banana per level. Candidates come from real
        /// geometry (climbable feet, hide spots, and the ticket booth) and the
        /// level seed picks which one, so replays put it in the same place.
        /// </summary>
        private static void BuildGoldenBanana(Transform root, LevelDefinition definition, LevelLayout layout)
        {
            GameObject group = PropFactory.Root(root, "GoldenBanana");
            List<GoldenBananaPlacement.Candidate> candidates =
                new List<GoldenBananaPlacement.Candidate>();

            Climbable[] climbables = root.GetComponentsInChildren<Climbable>(true);
            for (int i = 0; i < climbables.Length; i++)
            {
                Climbable climbable = climbables[i];
                if (climbable == null)
                {
                    continue;
                }

                Vector3 position = GoldenBananaPlacement.Behind(
                    climbable.transform.position,
                    climbable.transform.position,
                    climbable.radius + 0.85f);
                candidates.Add(new GoldenBananaPlacement.Candidate(
                    GoldenBananaAnchorKind.ClimbRoute, ClampToPlayArea(position)));
            }

            HideSpot[] hideSpots = root.GetComponentsInChildren<HideSpot>(true);
            for (int i = 0; i < hideSpots.Length; i++)
            {
                HideSpot spot = hideSpots[i];
                if (spot == null)
                {
                    continue;
                }

                Vector3 position = GoldenBananaPlacement.Behind(
                    spot.transform.position,
                    spot.transform.position,
                    spot.radius + 0.8f);
                candidates.Add(new GoldenBananaPlacement.Candidate(
                    GoldenBananaAnchorKind.HideSpot, ClampToPlayArea(position)));
            }

            Transform booth = FindDeep(root, "TicketBooth");
            if (booth != null)
            {
                Vector3 position = GoldenBananaPlacement.Behind(
                    booth.position, booth.forward, 1.95f);
                candidates.Add(new GoldenBananaPlacement.Candidate(
                    GoldenBananaAnchorKind.Booth, ClampToPlayArea(position)));
            }

            if (!GoldenBananaPlacement.TrySelect(definition.seed, candidates, out GoldenBananaPlacement.Candidate selected))
            {
                return;
            }

            GameObject prop = PropFactory.GoldenBananaPickup(
                group.transform, "GoldenBananaPickup", selected.Position);
            layout.GoldenBanana = prop.GetComponent<GoldenBanana>();
            if (layout.GoldenBanana != null)
            {
                layout.GoldenBanana.Configure(Mathf.Max(0, definition.levelNumber - 1));
            }
        }

        private static Vector3 ClampToPlayArea(Vector3 point)
        {
            point.x = Mathf.Clamp(point.x, -HalfSize + 2f, HalfSize - 2f);
            point.z = Mathf.Clamp(point.z, -HalfSize + 2f, HalfSize - 2f);
            return point;
        }

        private static Transform FindDeep(Transform root, string name)
        {
            Transform[] all = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == name)
                {
                    return all[i];
                }
            }

            return null;
        }

        private static void BuildRoutes(LevelDefinition definition, System.Random rng, LevelLayout layout)
        {
            int keepers = Mathf.Clamp(definition.npcCount, 0, 8);
            int visitors = Mathf.Clamp(definition.visitorCount, 0, 8);

            for (int i = 0; i < keepers; i++)
            {
                float offset = i * (360f / Mathf.Max(1, keepers)) + 18f;
                layout.Npcs.Add(new NpcSpawn
                {
                    Role = NpcRole.Keeper,
                    Position = RingPoint(offset, 15f),
                    Route = RingRoute(offset, 15f, 4),
                    Shirt = new Color(0.72f, 0.66f, 0.42f),
                    Hair = new Color(0.24f, 0.17f, 0.1f)
                });
            }

            // Zone finales add exactly one elite Head Keeper in addition to the
            // regular patrols. A slightly wider ring keeps it visible early.
            if (definition.eliteKeeper)
            {
                const float eliteOffset = 342f;
                layout.Npcs.Add(new NpcSpawn
                {
                    Role = NpcRole.HeadKeeper,
                    Position = RingPoint(eliteOffset, 17f),
                    Route = RingRoute(eliteOffset, 17f, 4),
                    Shirt = new Color(0.62f, 0.16f, 0.14f),
                    Hair = new Color(0.16f, 0.12f, 0.1f)
                });
            }

            Color[] shirts =
            {
                new Color(0.32f, 0.56f, 0.86f),
                new Color(0.9f, 0.45f, 0.52f),
                new Color(0.45f, 0.78f, 0.55f),
                new Color(0.95f, 0.7f, 0.32f),
                new Color(0.66f, 0.45f, 0.85f)
            };

            Color[] hair =
            {
                new Color(0.18f, 0.12f, 0.08f),
                new Color(0.42f, 0.28f, 0.16f),
                new Color(0.85f, 0.72f, 0.42f),
                new Color(0.12f, 0.1f, 0.1f)
            };

            for (int i = 0; i < visitors; i++)
            {
                float offset = i * (360f / Mathf.Max(1, visitors)) + 63f;
                layout.Npcs.Add(new NpcSpawn
                {
                    Role = NpcRole.Visitor,
                    Position = RingPoint(offset, 10f + (float)rng.NextDouble() * 4f),
                    Route = RingRoute(offset, 10f + (float)rng.NextDouble() * 4f, 3),
                    Shirt = shirts[i % shirts.Length],
                    Hair = hair[i % hair.Length]
                });
            }
        }

        private static Vector3 RingPoint(float angleDegrees, float radius)
        {
            float angle = angleDegrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
        }

        private static Vector3[] RingRoute(float startAngle, float radius, int count)
        {
            Vector3[] route = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                route[i] = RingPoint(startAngle + i * 72f, radius);
            }

            return route;
        }

        private static string ZoneName(ZoneTheme zone)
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

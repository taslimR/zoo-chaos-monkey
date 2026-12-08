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
            WorldSpec world = WorldCatalog.Get(definition.ResolvedWorld);
            ZonePalette palette = world.Palette;
            System.Random rng = new System.Random(definition.seed * 7919 + 17 + (int)world.Theme * 104729);

            // Resolve spawn first: the entrance dressing points its arrows at
            // the first objective from here, so it must be valid during the build.
            Vector3 spawn = definition.playerSpawn;
            spawn.x = Mathf.Clamp(spawn.x, -HalfSize + 2f, HalfSize - 2f);
            spawn.z = Mathf.Clamp(spawn.z, -HalfSize + 2f, HalfSize - 2f);
            spawn.y = 0.1f;

            layout.PlayerSpawn = spawn;
            layout.Checkpoint = new Vector3(0f, 0.1f, -6f);
            layout.PlayableArea = new Bounds(Vector3.zero, new Vector3(HalfSize * 2f, 12f, HalfSize * 2f));

            BuildSun(root, palette, world);
            BuildGround(root, palette, world, rng);
            BuildPaths(root, palette, world);
            BuildPathEdging(root, palette, world);
            BuildPerimeter(root, palette, world, rng);
            BuildBoundary(root);
            BuildPlaza(root, palette, world, rng);
            BuildZoneStructures(root, definition, palette, rng);
            BuildWorldSignature(root, world, palette, rng);
            BuildDressing(root, palette, world, rng);
            BuildPranks(root, definition, palette, prankDatabase, rng, layout);
            BuildCoins(root, definition, rng, layout);
            BuildGoldenBanana(root, definition, palette, layout);
            BuildEntrancePresentation(root, world, palette, layout);
            BuildRoutes(definition, rng, layout);
            BuildGoatThieves(root, definition, layout);

            return layout;
        }

        private static void BuildSun(Transform root, ZonePalette palette, WorldSpec world)
        {
            ZooLighting.ApplyEnvironment(root, palette, world);
        }

        private static void BuildGround(Transform root, ZonePalette palette, WorldSpec world, System.Random rng)
        {
            GameObject ground = PropFactory.Box(root, "Ground", new Vector3(0f, -0.25f, 0f),
                new Vector3(HalfSize * 2f + 4f, 0.5f, HalfSize * 2f + 4f), palette.Ground);
            ground.isStatic = true;

            GameObject detail = PropFactory.Root(root, "GroundDetail");

            switch (world.Ground)
            {
                case WorldGroundStyle.Meadow:
                    for (int i = 0; i < 16; i++)
                    {
                        Vector3 point = ScatterPoint(rng, 8f, 21f);
                        PropFactory.FlowerPatch(detail.transform, "MeadowFlower" + i, point,
                            palette.Foliage, i % 3 == 0 ? palette.Accent : palette.Secondary);
                    }
                    break;

                case WorldGroundStyle.Canyon:
                    for (int i = 0; i < 9; i++)
                    {
                        float angle = i * 40f + 12f;
                        Vector3 point = RingPoint(angle, 18f + (i % 3) * 1.8f);
                        PropFactory.Rock(detail.transform, "CanyonRock" + i, point,
                            new Vector3(2f + (i % 3) * 0.7f, 1.2f + (i % 2) * 0.8f, 1.8f),
                            palette.Structure * (0.85f + (i % 3) * 0.06f));
                    }
                    break;

                case WorldGroundStyle.Garden:
                    for (int i = 0; i < 12; i++)
                    {
                        Vector3 point = ScatterPoint(rng, 9f, 20f);
                        PropFactory.Planter(detail.transform, "GardenBed" + i, point,
                            2.2f, palette.Structure, palette.Foliage,
                            i % 2 == 0 ? new Color(1f, 0.58f, 0.72f) : new Color(1f, 0.82f, 0.32f));
                    }
                    break;

                case WorldGroundStyle.Terrace:
                    // Flat stone deck with visible seams; no raised step so the
                    // NavMesh stays one continuous surface.
                    PropFactory.Cylinder(detail.transform, "TerraceDeck", new Vector3(0f, 0.02f, 0f),
                        new Vector3(36f, 0.04f, 36f), palette.Structure * 0.82f, false).isStatic = true;
                    for (int i = -3; i <= 3; i++)
                    {
                        PropFactory.Box(detail.transform, "DeckSeamX" + i, new Vector3(i * 4.2f, 0.05f, 0f),
                            new Vector3(0.06f, 0.02f, 36f), palette.Ground, false).isStatic = true;
                        PropFactory.Box(detail.transform, "DeckSeamZ" + i, new Vector3(0f, 0.05f, i * 4.2f),
                            new Vector3(36f, 0.02f, 0.06f), palette.Ground, false).isStatic = true;
                    }
                    break;

                case WorldGroundStyle.Marsh:
                    BuildWaterPool(detail.transform, "MarshPoolA", new Vector3(-15f, 0.02f, 12f), 5.5f, palette.Secondary);
                    BuildWaterPool(detail.transform, "MarshPoolB", new Vector3(15f, 0.02f, 10f), 4.5f, palette.Secondary);
                    for (int i = 0; i < 14; i++)
                    {
                        Vector3 point = ScatterPoint(rng, 8f, 21f);
                        BuildReed(detail.transform, "Reed" + i, point, palette.Foliage);
                    }
                    break;

                case WorldGroundStyle.Courtyard:
                    for (int i = -4; i <= 4; i++)
                    {
                        PropFactory.Box(detail.transform, "TileX" + i, new Vector3(i * 4.4f, 0.04f, 0f),
                            new Vector3(0.05f, 0.02f, 40f), palette.Path * 0.72f, false).isStatic = true;
                        PropFactory.Box(detail.transform, "TileZ" + i, new Vector3(0f, 0.04f, i * 4.4f),
                            new Vector3(40f, 0.02f, 0.05f), palette.Path * 0.72f, false).isStatic = true;
                    }
                    for (int i = 0; i < 6; i++)
                    {
                        Vector3 point = ScatterPoint(rng, 12f, 21f);
                        PropFactory.PathStone(detail.transform, "LooseTile" + i, point, palette.Structure * 0.9f);
                    }
                    break;

                case WorldGroundStyle.Reef:
                    BuildWaterPool(detail.transform, "ShallowWaterA", new Vector3(-17f, 0.02f, -13f), 5f, palette.Secondary);
                    BuildWaterPool(detail.transform, "ShallowWaterB", new Vector3(17f, 0.02f, -13f), 5.5f, palette.Secondary);
                    for (int i = 0; i < 10; i++)
                    {
                        float angle = i * 36f + 18f;
                        PropFactory.Rock(detail.transform, "ShellRock" + i, RingPoint(angle, 19f),
                            new Vector3(0.8f + (i % 3) * 0.35f, 0.5f, 0.7f),
                            i % 2 == 0 ? palette.Accent : palette.Secondary);
                    }
                    break;

                case WorldGroundStyle.Ruins:
                    for (int i = 0; i < 11; i++)
                    {
                        Vector3 point = ScatterPoint(rng, 9f, 21f);
                        PropFactory.Box(detail.transform, "FallenSlab" + i, point + Vector3.up * 0.08f,
                            new Vector3(1.4f + (i % 3) * 0.6f, 0.16f, 1.1f + (i % 2) * 0.5f),
                            palette.Structure * (0.78f + (i % 3) * 0.06f), false).isStatic = true;
                    }
                    break;

                case WorldGroundStyle.Savannah:
                    for (int i = 0; i < 18; i++)
                    {
                        Vector3 point = ScatterPoint(rng, 8f, 21f);
                        BuildGrassTuft(detail.transform, "GrassTuft" + i, point, palette.Foliage);
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        float angle = i * 72f + 20f;
                        PropFactory.Rock(detail.transform, "SavannahRock" + i, RingPoint(angle, 17f),
                            new Vector3(1.2f, 0.85f, 1.1f), palette.Structure * 0.9f);
                    }
                    break;

                case WorldGroundStyle.Basalt:
                    for (int i = 0; i < 7; i++)
                    {
                        Vector3 point = ScatterPoint(rng, 9f, 21f);
                        BuildLavaCrack(detail.transform, "LavaCrack" + i, point, palette.Accent);
                    }
                    for (int i = 0; i < 8; i++)
                    {
                        float angle = i * 45f + 9f;
                        PropFactory.Rock(detail.transform, "BasaltRock" + i, RingPoint(angle, 18f),
                            new Vector3(1.4f + (i % 3) * 0.5f, 0.9f + (i % 2) * 0.5f, 1.5f),
                            palette.Structure * 0.72f);
                    }
                    break;
            }
        }

        private static void BuildPaths(Transform root, ZonePalette palette, WorldSpec world)
        {
            GameObject paths = PropFactory.Root(root, "Paths");
            switch (world.Path)
            {
                case WorldPathStyle.Cross:
                    BuildCrossPath(paths.transform, palette, 4.5f);
                    break;

                case WorldPathStyle.Ring:
                    PropFactory.Cylinder(paths.transform, "PathRing", new Vector3(0f, 0.02f, 0f),
                        new Vector3(13f, 0.03f, 13f), palette.Path, false).isStatic = true;
                    BuildCrossPath(paths.transform, palette, 4.5f);
                    break;

                case WorldPathStyle.Boardwalk:
                    BuildBoardwalk(paths.transform, palette, 3.2f);
                    break;

                case WorldPathStyle.Meander:
                    BuildMeander(paths.transform, palette, 3.4f);
                    break;

                case WorldPathStyle.DirtTrail:
                    BuildCrossPath(paths.transform, palette, 3.4f);
                    for (int i = 0; i < 10; i++)
                    {
                        float angle = i * 41f + 8f;
                        PropFactory.PathStone(paths.transform, "TrailStone" + i,
                            RingPoint(angle, 8.5f + (i % 3) * 2.2f) + Vector3.up * 0.04f,
                            palette.Path * 0.9f);
                    }
                    break;
            }
        }

        private static void BuildCrossPath(Transform parent, ZonePalette palette, float width)
        {
            PropFactory.Cylinder(parent, "PlazaPath", new Vector3(0f, 0.02f, 0f),
                new Vector3(7.4f, 0.02f, 7.4f), palette.Path, false).isStatic = true;
            PropFactory.Box(parent, "PathNorth", new Vector3(0f, 0.02f, 11f),
                new Vector3(width, 0.03f, 22f), palette.Path, false).isStatic = true;
            PropFactory.Box(parent, "PathSouth", new Vector3(0f, 0.02f, -11f),
                new Vector3(width, 0.03f, 22f), palette.Path, false).isStatic = true;
            PropFactory.Box(parent, "PathEast", new Vector3(11f, 0.02f, 0f),
                new Vector3(22f, 0.03f, width), palette.Path, false).isStatic = true;
            PropFactory.Box(parent, "PathWest", new Vector3(-11f, 0.02f, 0f),
                new Vector3(22f, 0.03f, width), palette.Path, false).isStatic = true;
        }

        private static void BuildBoardwalk(Transform parent, ZonePalette palette, float width)
        {
            Color plank = palette.Path;
            Color seam = Color.Lerp(palette.Path, palette.Structure, 0.55f);
            PropFactory.Box(parent, "BoardwalkMain", new Vector3(0f, 0.03f, 0f),
                new Vector3(width * 1.6f, 0.04f, 40f), plank, false).isStatic = true;
            PropFactory.Box(parent, "BoardwalkEast", new Vector3(10f, 0.03f, 0f),
                new Vector3(20f, 0.04f, width), plank, false).isStatic = true;

            for (int i = 0; i < 17; i++)
            {
                float z = -19f + i * 2.4f;
                PropFactory.Box(parent, "BoardPlank" + i, new Vector3(0f, 0.055f, z),
                    new Vector3(width * 1.6f, 0.01f, 0.08f), seam, false).isStatic = true;
            }

            for (int i = 0; i < 8; i++)
            {
                float x = 4.0f + i * 2.2f;
                if (x > 19f)
                {
                    break;
                }

                PropFactory.Box(parent, "BoardSeam" + i, new Vector3(x, 0.055f, 0f),
                    new Vector3(0.08f, 0.01f, width), seam, false).isStatic = true;
            }
        }

        private static void BuildMeander(Transform parent, ZonePalette palette, float width)
        {
            Vector3[] points =
            {
                new Vector3(0f, 0.02f, -20f),
                new Vector3(-4f, 0.02f, -15f),
                new Vector3(-7f, 0.02f, -7f),
                new Vector3(-8f, 0.02f, 1f),
                new Vector3(-4f, 0.02f, 8f),
                new Vector3(3f, 0.02f, 12f),
                new Vector3(7f, 0.02f, 17f),
                new Vector3(8f, 0.02f, 21f)
            };

            for (int i = 0; i < points.Length - 1; i++)
            {
                BuildPathSegment(parent, "Meander" + i, points[i], points[i + 1], width, palette.Path);
            }

            BuildPathSegment(parent, "MeanderEast", new Vector3(-7f, 0.02f, 1f),
                new Vector3(19f, 0.02f, 5f), width * 0.8f, palette.Path);
        }

        private static void BuildPathSegment(
            Transform parent,
            string name,
            Vector3 start,
            Vector3 end,
            float width,
            Color color)
        {
            Vector3 delta = end - start;
            float length = delta.magnitude;
            if (length < 0.01f)
            {
                return;
            }

            GameObject segment = PropFactory.Box(parent, name, (start + end) * 0.5f,
                new Vector3(width, 0.03f, length), color, false);
            if (delta.sqrMagnitude > 0.001f)
            {
                segment.transform.localRotation = Quaternion.LookRotation(delta, Vector3.up);
            }

            segment.isStatic = true;
        }

        private static void BuildPathEdging(Transform root, ZonePalette palette, WorldSpec world)
        {
            GameObject edging = PropFactory.Root(root, "PathEdging");
            Color curb = Color.Lerp(palette.Path, palette.Structure, 0.62f);

            if (world.Path == WorldPathStyle.Cross || world.Path == WorldPathStyle.DirtTrail)
            {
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
            }

            if (world.Path == WorldPathStyle.Boardwalk)
            {
                for (int i = 0; i < 12; i++)
                {
                    float z = -19f + i * 3.4f;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        PropFactory.Cylinder(edging.transform, "BoardPost" + i + "_" + side,
                            new Vector3(side * 3.1f, 0.25f, z), new Vector3(0.16f, 0.5f, 0.16f),
                            palette.Structure, false);
                    }
                }
            }

            float stoneRadius = world.Path == WorldPathStyle.Ring ? 7.8f : 4.35f;
            int stoneCount = world.Path == WorldPathStyle.None ? 20 : 14;
            for (int i = 0; i < stoneCount; i++)
            {
                float angle = i * (360f / stoneCount) + 9f;
                Vector3 point = RingPoint(angle, stoneRadius + (i % 3) * 0.22f);
                PropFactory.PathStone(edging.transform, "PlazaStone" + i, point + Vector3.up * 0.05f,
                    Color.Lerp(curb, palette.Ground, 0.35f));
            }
        }

        private static void BuildPerimeter(Transform root, ZonePalette palette, WorldSpec world, System.Random rng)
        {
            GameObject perimeter = PropFactory.Root(root, "Perimeter");
            float side = HalfSize;

            switch (world.Perimeter)
            {
                case WorldPerimeterStyle.Fence:
                    BuildFencePerimeter(perimeter.transform, palette, side);
                    break;

                case WorldPerimeterStyle.Festival:
                    BuildFencePerimeter(perimeter.transform, palette, side);
                    for (int i = 0; i < 10; i++)
                    {
                        float angle = i * 36f + 18f;
                        Vector3 point = RingPoint(angle, 21.5f);
                        PropFactory.Banner(perimeter.transform, "FestivalBanner" + i, point,
                            i % 2 == 0 ? "FUN" : "ZOO", palette.Accent,
                            palette.Structure, angle + 90f);
                    }
                    break;

                case WorldPerimeterStyle.RockWall:
                    BuildRockPerimeter(perimeter.transform, palette, rng);
                    break;

                case WorldPerimeterStyle.Hedge:
                    BuildHedgePerimeter(perimeter.transform, palette);
                    break;

                case WorldPerimeterStyle.Railing:
                    BuildRailingPerimeter(perimeter.transform, palette, side);
                    break;

                case WorldPerimeterStyle.Ruins:
                    BuildRuinPerimeter(perimeter.transform, palette);
                    break;

                case WorldPerimeterStyle.Water:
                    BuildWaterPerimeter(perimeter.transform, palette);
                    break;

                case WorldPerimeterStyle.PalmWall:
                    BuildPalmPerimeter(perimeter.transform, palette);
                    break;
            }
        }

        private static void BuildFencePerimeter(Transform parent, ZonePalette palette, float side)
        {
            PropFactory.Fence(parent, "North",
                new Vector3(-side, 0f, side), new Vector3(-4f, 0f, side), palette.Structure);
            PropFactory.Fence(parent, "North2",
                new Vector3(4f, 0f, side), new Vector3(side, 0f, side), palette.Structure);
            PropFactory.Fence(parent, "South",
                new Vector3(-side, 0f, -side), new Vector3(-4f, 0f, -side), palette.Structure);
            PropFactory.Fence(parent, "South2",
                new Vector3(4f, 0f, -side), new Vector3(side, 0f, -side), palette.Structure);
            PropFactory.Fence(parent, "East",
                new Vector3(side, 0f, -side), new Vector3(side, 0f, side), palette.Structure);
            PropFactory.Fence(parent, "West",
                new Vector3(-side, 0f, -side), new Vector3(-side, 0f, side), palette.Structure);
        }

        private static void BuildRockPerimeter(Transform parent, ZonePalette palette, System.Random rng)
        {
            for (int side = 0; side < 4; side++)
            {
                for (int i = 0; i < 9; i++)
                {
                    float t = -20f + i * 5f;
                    Vector3 point = PerimeterPoint(side, t, 22.4f);
                    float scale = 1.6f + (float)rng.NextDouble() * 1.4f;
                    PropFactory.Rock(parent, "WallRock" + side + "_" + i,
                        point + Vector3.up * (scale * 0.4f),
                        new Vector3(scale * 1.4f, scale, scale * 1.2f),
                        palette.Structure * (0.82f + (i % 3) * 0.07f));
                }
            }
        }

        private static void BuildHedgePerimeter(Transform parent, ZonePalette palette)
        {
            for (int side = 0; side < 4; side++)
            {
                for (int i = 0; i < 10; i++)
                {
                    float t = -21f + i * 4.7f;
                    Vector3 point = PerimeterPoint(side, t, 22.2f);
                    if (i % 3 == 0)
                    {
                        PropFactory.Tree(parent, "HedgeTree" + side + "_" + i, point,
                            0.8f + (i % 2) * 0.2f, palette.Foliage, palette.Structure);
                    }
                    else
                    {
                        PropFactory.Bush(parent, "HedgeBush" + side + "_" + i, point,
                            0.9f + (i % 2) * 0.2f, palette.Foliage);
                    }
                }
            }
        }

        private static void BuildRailingPerimeter(Transform parent, ZonePalette palette, float side)
        {
            for (int sideIndex = 0; sideIndex < 4; sideIndex++)
            {
                for (int i = 0; i < 11; i++)
                {
                    float t = -21f + i * 4.2f;
                    Vector3 point = PerimeterPoint(sideIndex, t, 22.8f);
                    PropFactory.Cylinder(parent, "RailPost" + sideIndex + "_" + i,
                        point + Vector3.up * 0.55f, new Vector3(0.16f, 1.1f, 0.16f),
                        palette.Structure, false);
                }

                Vector3 start = PerimeterPoint(sideIndex, -21f, 22.8f) + Vector3.up * 1.0f;
                Vector3 end = PerimeterPoint(sideIndex, 21f, 22.8f) + Vector3.up * 1.0f;
                Vector3 mid = (start + end) * 0.5f;
                Vector3 delta = end - start;
                GameObject rail = PropFactory.Box(parent, "Rail" + sideIndex, mid,
                    new Vector3(0.12f, 0.12f, delta.magnitude), palette.Structure, false);
                rail.transform.localRotation = Quaternion.LookRotation(delta, Vector3.up);
            }
        }

        private static void BuildRuinPerimeter(Transform parent, ZonePalette palette)
        {
            for (int i = 0; i < 14; i++)
            {
                float angle = i * (360f / 14f) + 7f;
                Vector3 point = RingPoint(angle, 22.5f);
                float height = 2.2f + (i % 4) * 0.8f;
                ShapeKit.Lathe(parent, "RuinColumn" + i, point, palette.Structure * (0.82f + (i % 3) * 0.06f),
                    new[]
                    {
                        new Vector2(0f, 0f),
                        new Vector2(0.55f, 0f),
                        new Vector2(0.45f, height),
                        new Vector2(0.7f, height + 0.12f),
                        new Vector2(0f, height + 0.12f)
                    }, 10, false, 0.25f);
                if (i % 2 == 0)
                {
                    PropFactory.Box(parent, "FallenColumn" + i, point + new Vector3(1.2f, 0.25f, 0.3f),
                        new Vector3(1.7f, 0.5f, 0.55f), palette.Structure * 0.8f, false)
                        .transform.localRotation = Quaternion.Euler(0f, i * 24f, 8f);
                }
            }
        }

        private static void BuildWaterPerimeter(Transform parent, ZonePalette palette)
        {
            BuildWaterPool(parent, "BorderWaterN", new Vector3(0f, 0.02f, 22.6f), 7f, palette.Secondary, 5.4f);
            BuildWaterPool(parent, "BorderWaterS", new Vector3(0f, 0.02f, -22.6f), 7f, palette.Secondary, 5.4f);
            BuildWaterPool(parent, "BorderWaterE", new Vector3(22.6f, 0.02f, 0f), 6f, palette.Secondary, 5.4f);
            BuildWaterPool(parent, "BorderWaterW", new Vector3(-22.6f, 0.02f, 0f), 6f, palette.Secondary, 5.4f);

            for (int i = 0; i < 14; i++)
            {
                float angle = i * (360f / 14f) + 9f;
                PropFactory.Rock(parent, "ShoreRock" + i, RingPoint(angle, 22.2f),
                    new Vector3(1f, 0.7f, 0.9f), palette.Structure * 0.9f);
            }
        }

        private static void BuildPalmPerimeter(Transform parent, ZonePalette palette)
        {
            for (int i = 0; i < 16; i++)
            {
                float angle = i * (360f / 16f) + 8f;
                Vector3 point = RingPoint(angle, 22.2f);
                if (i % 4 == 0)
                {
                    PropFactory.Tree(parent, "Acacia" + i, point, 1.05f, palette.Foliage, palette.Structure);
                }
                else
                {
                    PropFactory.Palm(parent, "PalmWall" + i, point, 0.9f + (i % 3) * 0.12f,
                        palette.Foliage, palette.Structure);
                }
            }
        }

        private static void BuildBoundary(Transform root)
        {
            // Invisible collision walls guarantee the monkey cannot leave the
            // playable plot even when a world uses water, hedges, or railings
            // instead of the classic fence.
            GameObject walls = PropFactory.Root(root, "Boundary");
            BuildBoundaryWall(walls.transform, "North", new Vector3(0f, 2f, HalfSize),
                new Vector3(HalfSize * 2f + 2f, 4f, 0.6f));
            BuildBoundaryWall(walls.transform, "South", new Vector3(0f, 2f, -HalfSize),
                new Vector3(HalfSize * 2f + 2f, 4f, 0.6f));
            BuildBoundaryWall(walls.transform, "East", new Vector3(HalfSize, 2f, 0f),
                new Vector3(0.6f, 4f, HalfSize * 2f + 2f));
            BuildBoundaryWall(walls.transform, "West", new Vector3(-HalfSize, 2f, 0f),
                new Vector3(0.6f, 4f, HalfSize * 2f + 2f));
        }

        private static void BuildBoundaryWall(Transform parent, string name, Vector3 position, Vector3 size)
        {
            GameObject wall = PropFactory.Box(parent, name, position, size, Color.clear);
            Renderer renderer = wall.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }
        }

        private static Vector3 PerimeterPoint(int side, float t, float distance)
        {
            switch (side)
            {
                case 0:
                    return new Vector3(t, 0f, distance);
                case 1:
                    return new Vector3(distance, 0f, t);
                case 2:
                    return new Vector3(t, 0f, -distance);
                default:
                    return new Vector3(-distance, 0f, t);
            }
        }

        private static Vector3 ScatterPoint(System.Random rng, float minRadius, float maxRadius)
        {
            float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
            float radius = Mathf.Lerp(minRadius, maxRadius, (float)rng.NextDouble());
            Vector3 point = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            if (point.z < -8f && Mathf.Abs(point.x) < 7f)
            {
                point.z += 12f;
            }

            return ClampToPlayArea(point);
        }

        private static void BuildWaterPool(
            Transform parent,
            string name,
            Vector3 position,
            float radius,
            Color water,
            float thickness = 0.03f)
        {
            Color tint = new Color(water.r, water.g, water.b, 0.62f);
            GameObject pool = ShapeKit.Disc(parent, name, position, radius, thickness, tint, 24, false, 0.75f);
            Renderer renderer = pool.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = MaterialLibrary.Instance.GetTransparent(tint);
            }
        }

        private static void BuildReed(Transform parent, string name, Vector3 position, Color color)
        {
            ShapeKit.Lathe(parent, name, position, color,
                new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(0.06f, 0f),
                    new Vector2(0.03f, 1.1f),
                    new Vector2(0.09f, 1.35f),
                    new Vector2(0f, 1.5f)
                }, 6, false, 0.12f);
        }

        private static void BuildGrassTuft(Transform parent, string name, Vector3 position, Color color)
        {
            for (int i = 0; i < 3; i++)
            {
                float angle = i * 120f;
                GameObject blade = PropFactory.Box(parent, name + "_" + i,
                    position + new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * 0.12f, 0.22f,
                        Mathf.Sin(angle * Mathf.Deg2Rad) * 0.12f),
                    new Vector3(0.07f, 0.42f, 0.07f), color, false);
                blade.transform.localRotation = Quaternion.Euler(0f, angle, 14f - i * 7f);
            }
        }

        private static void BuildLavaCrack(Transform parent, string name, Vector3 position, Color lava)
        {
            ShapeKit.Disc(parent, name, position + Vector3.up * 0.04f, 0.7f, 0.02f,
                lava, 16, false, 0.65f);
            Renderer renderer = parent.Find(name)?.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = MaterialLibrary.Instance.GetEmissive(lava, 0.65f);
            }
        }

        private static void BuildPlaza(Transform root, ZonePalette palette, WorldSpec world, System.Random rng)
        {
            GameObject plaza = PropFactory.Root(root, "Plaza");
            BuildCenterpiece(plaza.transform, palette, world, rng);

            float benchRadius = Mathf.Max(5.2f, CenterpieceRadius(world.Centerpiece) + 2.4f);
            PropFactory.Bench(plaza.transform, "BenchN", new Vector3(0f, 0f, benchRadius), palette.Structure * 0.9f)
                .transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            PropFactory.Bench(plaza.transform, "BenchS", new Vector3(0f, 0f, -benchRadius), palette.Structure * 0.9f);
            PropFactory.Bench(plaza.transform, "BenchE", new Vector3(benchRadius, 0f, 0f), palette.Structure * 0.9f)
                .transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            PropFactory.Bench(plaza.transform, "BenchW", new Vector3(-benchRadius, 0f, 0f), palette.Structure * 0.9f)
                .transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            float lampRadius = Mathf.Max(6.4f, CenterpieceRadius(world.Centerpiece) + 3.2f);
            PropFactory.Lamp(plaza.transform, "LampNE", new Vector3(lampRadius * 0.9f, 0f, lampRadius * 0.45f),
                palette.Structure, palette.Accent);
            PropFactory.Lamp(plaza.transform, "LampNW", new Vector3(-lampRadius * 0.9f, 0f, lampRadius * 0.45f),
                palette.Structure, palette.Accent);
            PropFactory.Lamp(plaza.transform, "LampSE", new Vector3(lampRadius * 0.9f, 0f, -lampRadius * 0.45f),
                palette.Structure, palette.Accent);
            PropFactory.Lamp(plaza.transform, "LampSW", new Vector3(-lampRadius * 0.9f, 0f, -lampRadius * 0.45f),
                palette.Structure, palette.Accent);
        }

        private static void BuildCenterpiece(
            Transform parent,
            ZonePalette palette,
            WorldSpec world,
            System.Random rng)
        {
            switch (world.Centerpiece)
            {
                case WorldCenterpieceStyle.Fountain:
                    PropFactory.Fountain(parent, "Fountain", Vector3.zero,
                        palette.Structure, palette.Secondary);
                    break;

                case WorldCenterpieceStyle.Carousel:
                    BuildCarousel(parent, palette);
                    break;

                case WorldCenterpieceStyle.Windmill:
                    BuildWindmill(parent, palette);
                    break;

                case WorldCenterpieceStyle.CanyonArch:
                    BuildCanyonArch(parent, palette, rng);
                    break;

                case WorldCenterpieceStyle.Pergola:
                    BuildPergola(parent, palette);
                    break;

                case WorldCenterpieceStyle.RooftopLounge:
                    BuildRooftopLounge(parent, palette);
                    break;

                case WorldCenterpieceStyle.SwampPool:
                    BuildSwampPool(parent, palette);
                    break;

                case WorldCenterpieceStyle.Temple:
                    BuildTemple(parent, palette);
                    break;

                case WorldCenterpieceStyle.ReefArch:
                    BuildReefArch(parent, palette);
                    break;

                case WorldCenterpieceStyle.Ruins:
                    BuildRuinsCenterpiece(parent, palette);
                    break;

                case WorldCenterpieceStyle.WateringHole:
                    BuildWateringHole(parent, palette);
                    break;

                case WorldCenterpieceStyle.Volcano:
                    BuildVolcano(parent, palette);
                    break;
            }
        }

        private static float CenterpieceRadius(WorldCenterpieceStyle centerpiece)
        {
            switch (centerpiece)
            {
                case WorldCenterpieceStyle.Carousel:
                    return 4.4f;
                case WorldCenterpieceStyle.Windmill:
                    return 3.6f;
                case WorldCenterpieceStyle.CanyonArch:
                    return 4f;
                case WorldCenterpieceStyle.Pergola:
                    return 4f;
                case WorldCenterpieceStyle.RooftopLounge:
                    return 4.2f;
                case WorldCenterpieceStyle.SwampPool:
                    return 4.6f;
                case WorldCenterpieceStyle.Temple:
                    return 4.2f;
                case WorldCenterpieceStyle.ReefArch:
                    return 4.6f;
                case WorldCenterpieceStyle.Ruins:
                    return 4f;
                case WorldCenterpieceStyle.WateringHole:
                    return 4.8f;
                case WorldCenterpieceStyle.Volcano:
                    return 5.8f;
                default:
                    return 2.5f;
            }
        }

        private static void BuildCarousel(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "Carousel");
            ShapeKit.Disc(root.transform, "Base", new Vector3(0f, 0.16f, 0f), 4.5f, 0.32f,
                palette.Structure, 24, false, 0.3f);

            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f;
                Vector3 point = RingPoint(angle, 3.4f);
                PropFactory.Cylinder(root.transform, "Pole" + i, point + Vector3.up * 1.4f,
                    new Vector3(0.1f, 1.4f, 0.1f), palette.Secondary, false);
                GameObject bulb = ShapeKit.Sphere(root.transform, "Bulb" + i,
                    point + Vector3.up * 2.75f, Vector3.one * 0.18f, palette.Accent, false, 0.4f);
                PropFactory.Paint(bulb, palette.Accent, true);
            }

            ShapeKit.Disc(root.transform, "CanopyTrim", new Vector3(0f, 2.8f, 0f), 4.8f, 0.16f,
                palette.Accent, 24, false, 0.35f);
            ShapeKit.Cone(root.transform, "Canopy", new Vector3(0f, 2.9f, 0f), 4.8f, 2.2f,
                palette.Accent, 20, false, 0.35f);
            ShapeKit.Sphere(root.transform, "Finial", new Vector3(0f, 5.15f, 0f),
                Vector3.one * 0.32f, palette.Secondary, false, 0.4f);

            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 45f;
                Vector3 seat = RingPoint(angle, 2.25f);
                GameObject cushion = ShapeKit.RoundedBox(root.transform, "Seat" + i,
                    seat + Vector3.up * 0.72f, new Vector3(2.1f, 0.35f, 0.7f),
                    i % 2 == 0 ? palette.Secondary : palette.Accent, 0.08f, false, 0.3f);
                cushion.transform.localRotation = Quaternion.Euler(0f, angle + 90f, 0f);
            }
        }

        private static void BuildWindmill(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "Windmill");
            ShapeKit.Lathe(root.transform, "Tower", Vector3.zero, palette.Structure,
                new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(2.4f, 0f),
                    new Vector2(2.15f, 0.25f),
                    new Vector2(1.2f, 4.4f),
                    new Vector2(0f, 4.4f)
                }, 16, false, 0.25f);
            ShapeKit.Cone(root.transform, "Roof", new Vector3(0f, 4.35f, 0f), 1.55f, 1.35f,
                palette.Accent, 14, false, 0.3f);
            ShapeKit.RoundedBox(root.transform, "Door", new Vector3(0f, 0.0f, -2.05f),
                new Vector3(0.95f, 1.7f, 0.18f), Color.Lerp(palette.Structure, Color.black, 0.4f),
                0.04f, false, 0.2f);

            GameObject blades = PropFactory.Root(root.transform, "Blades", new Vector3(0f, 4.0f, -2.2f));
            for (int i = 0; i < 4; i++)
            {
                GameObject arm = PropFactory.Root(blades.transform, "Arm" + i);
                arm.transform.localRotation = Quaternion.Euler(0f, 0f, i * 90f);
                ShapeKit.RoundedBox(arm.transform, "Sail", new Vector3(0f, 1.15f, 0f),
                    new Vector3(0.38f, 2.3f, 0.1f), palette.Secondary, 0.04f, false, 0.25f);
                ShapeKit.RoundedBox(arm.transform, "SailTrim", new Vector3(0.24f, 1.15f, 0f),
                    new Vector3(0.08f, 2.1f, 0.12f), palette.Structure, 0.02f, false, 0.25f);
            }

            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72f + 18f;
                PropFactory.HayBale(root.transform, "MillHay" + i, RingPoint(angle, 3.6f), palette.Accent);
            }
        }

        private static void BuildCanyonArch(Transform parent, ZonePalette palette, System.Random rng)
        {
            GameObject root = PropFactory.Root(parent, "CanyonArch");
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 basePosition = new Vector3(side * 3.1f, 0f, 0f);
                PropFactory.Rock(root.transform, "Pillar" + side, basePosition + Vector3.up * 1.4f,
                    new Vector3(2.5f, 2.8f, 2.1f), palette.Structure);
                PropFactory.Rock(root.transform, "PillarFoot" + side,
                    basePosition + new Vector3(side * 0.6f, 0.3f, 0.5f),
                    new Vector3(1.4f, 0.9f, 1.5f), palette.Structure * 0.9f);
            }

            GameObject span = ShapeKit.RoundedBox(root.transform, "RockSpan", new Vector3(0f, 3.2f, 0f),
                new Vector3(8.2f, 1.15f, 2.3f), palette.Structure * 1.04f, 0.35f, false, 0.2f);
            span.transform.localRotation = Quaternion.Euler(0f, 0f, -3f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 point = ScatterPoint(rng, 3.6f, 6.2f);
                PropFactory.Rock(root.transform, "ArchRock" + i, point + Vector3.up * 0.35f,
                    new Vector3(0.7f + (i % 3) * 0.3f, 0.55f, 0.65f), palette.Structure * 0.85f);
            }
        }

        private static void BuildPergola(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "Pergola");
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 post = new Vector3(x * 2.8f, 0f, z * 2.8f);
                    PropFactory.Cylinder(root.transform, "Post" + x + "_" + z, post + Vector3.up * 1.6f,
                        new Vector3(0.18f, 1.6f, 0.18f), palette.Structure, true);
                }
            }

            for (int i = 0; i < 7; i++)
            {
                float x = -3.2f + i * 1.07f;
                GameObject slat = PropFactory.Box(root.transform, "Slat" + i,
                    new Vector3(x, 3.25f, 0f), new Vector3(0.18f, 0.12f, 7f), palette.Structure, false);
                slat.transform.localRotation = Quaternion.Euler(0f, i % 2 == 0 ? 4f : -4f, 0f);
            }

            for (int i = 0; i < 12; i++)
            {
                float angle = i * 30f;
                Vector3 point = RingPoint(angle, 3.0f);
                ShapeKit.Blob(root.transform, "Vine" + i, point + Vector3.up * 2.9f,
                    new Vector3(0.55f, 0.75f, 0.55f), palette.Foliage, i, false, 0.15f);
                if (i % 3 == 0)
                {
                    ShapeKit.Sphere(root.transform, "VineFlower" + i,
                        point + Vector3.up * 2.7f, Vector3.one * 0.18f, palette.Accent, false, 0.3f);
                }
            }
        }

        private static void BuildRooftopLounge(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "RooftopLounge");
            ShapeKit.Disc(root.transform, "Deck", new Vector3(0f, 0.08f, 0f), 4.3f, 0.16f,
                palette.Structure * 0.8f, 24, false, 0.25f);

            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 45f;
                Vector3 post = RingPoint(angle, 3.3f);
                ShapeKit.RoundedBox(root.transform, "Post" + i, post + Vector3.up * 1.5f,
                    new Vector3(0.18f, 3f, 0.18f), palette.Structure, 0.03f, false, 0.25f);
                GameObject bulb = ShapeKit.Sphere(root.transform, "LoungeBulb" + i,
                    post + Vector3.up * 3.0f, Vector3.one * 0.22f, palette.Secondary, false, 0.35f);
                PropFactory.Paint(bulb, palette.Secondary, true);
            }

            ShapeKit.RoundedBox(root.transform, "LoungeCanopy", new Vector3(0f, 3.15f, 0f),
                new Vector3(7.4f, 0.14f, 7.4f), palette.Structure * 0.7f, 0.05f, false, 0.2f);
            ShapeKit.RoundedBox(root.transform, "Bar", new Vector3(0f, 0.85f, 2.0f),
                new Vector3(3.6f, 1.15f, 0.7f), palette.Accent, 0.06f, true, 0.28f);
            for (int i = 0; i < 4; i++)
            {
                float x = -1.2f + i * 0.8f;
                PropFactory.Cylinder(root.transform, "Glass" + i, new Vector3(x, 1.62f, 2.0f),
                    new Vector3(0.14f, 0.22f, 0.14f), palette.Secondary, false);
            }

            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 45f;
                PropFactory.Bench(root.transform, "LoungeSeat" + i, RingPoint(angle, 2.1f),
                    palette.Structure * 0.9f).transform.localRotation = Quaternion.Euler(0f, angle + 90f, 0f);
            }
        }

        private static void BuildSwampPool(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "SwampPool");
            BuildWaterPool(root.transform, "Pool", new Vector3(0f, 0.05f, 0f), 4.6f, palette.Secondary, 0.05f);
            for (int i = 0; i < 11; i++)
            {
                float angle = i * (360f / 11f) + 12f;
                Vector3 point = RingPoint(angle, 4.1f + (i % 2) * 0.45f);
                if (i % 3 == 0)
                {
                    PropFactory.Rock(root.transform, "SwampRock" + i, point + Vector3.up * 0.35f,
                        new Vector3(0.9f, 0.65f, 0.8f), palette.Structure * 0.9f);
                }
                else
                {
                    BuildReed(root.transform, "SwampReed" + i, point, palette.Foliage);
                }
            }

            for (int i = 0; i < 7; i++)
            {
                float angle = i * 51f + 10f;
                ShapeKit.Disc(root.transform, "LilyPad" + i, RingPoint(angle, 2.0f + (i % 3) * 0.7f) + Vector3.up * 0.08f,
                    0.55f, 0.02f, palette.Foliage * (0.9f + (i % 2) * 0.1f), 14, false, 0.1f);
            }

            PropFactory.Tree(root.transform, "SwampTree", new Vector3(4.8f, 0f, -3.7f), 1.15f,
                palette.Foliage * 0.8f, palette.Structure * 0.7f);
        }

        private static void BuildTemple(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "Temple");
            PropFactory.Box(root.transform, "TierLow", new Vector3(0f, 0.2f, 0f),
                new Vector3(7.6f, 0.4f, 7.6f), palette.Structure * 0.82f);
            PropFactory.Box(root.transform, "TierMid", new Vector3(0f, 0.62f, 0f),
                new Vector3(6.1f, 0.45f, 6.1f), palette.Structure * 0.9f);
            PropFactory.Box(root.transform, "TierHigh", new Vector3(0f, 1.02f, 0f),
                new Vector3(4.6f, 0.4f, 4.6f), palette.Structure);

            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 45f;
                Vector3 point = RingPoint(angle, 3.6f);
                ShapeKit.Lathe(root.transform, "Column" + i, point + Vector3.up * 1.0f,
                    palette.Structure * 1.05f,
                    new[]
                    {
                        new Vector2(0f, 0f),
                        new Vector2(0.4f, 0f),
                        new Vector2(0.32f, 2.4f),
                        new Vector2(0.52f, 2.55f),
                        new Vector2(0f, 2.55f)
                    }, 10, true, 0.25f);
            }

            ShapeKit.Lathe(root.transform, "Idol", new Vector3(0f, 1.25f, 0f), palette.Accent,
                new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(0.7f, 0f),
                    new Vector2(0.48f, 1.0f),
                    new Vector2(0.3f, 1.4f),
                    new Vector2(0f, 1.4f)
                }, 10, false, 0.3f);
            ShapeKit.Sphere(root.transform, "SerpentHead", new Vector3(0f, 2.85f, 0f),
                new Vector3(1.25f, 1.05f, 1.25f), palette.Secondary, false, 0.3f);
            for (int eye = -1; eye <= 1; eye += 2)
            {
                GameObject glow = ShapeKit.Sphere(root.transform, "Eye" + eye,
                    new Vector3(eye * 0.36f, 3.0f, -0.95f), Vector3.one * 0.15f, palette.Accent, false, 0.4f);
                PropFactory.Paint(glow, palette.Accent, true);
            }

            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 45f;
                Vector3 point = RingPoint(angle, 4.7f);
                PropFactory.Cylinder(root.transform, "Torch" + i, point + Vector3.up * 0.65f,
                    new Vector3(0.12f, 0.65f, 0.12f), palette.Structure, false);
                GameObject flame = ShapeKit.Cone(root.transform, "TorchFlame" + i,
                    point + Vector3.up * 1.5f, 0.18f, 0.4f, palette.Accent, 8, false, 0.3f);
                PropFactory.Paint(flame, palette.Accent, true);
            }
        }

        private static void BuildReefArch(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "ReefArch");
            BuildWaterPool(root.transform, "ReefPool", new Vector3(0f, 0.04f, 0f), 4.8f,
                palette.Secondary, 0.05f);

            for (int side = -1; side <= 1; side += 2)
            {
                Vector3[] points =
                {
                    new Vector3(side * 3.0f, 0f, 0f),
                    new Vector3(side * 3.35f, 1.0f, 0.2f),
                    new Vector3(side * 3.1f, 2.0f, -0.1f),
                    new Vector3(side * 2.5f, 2.7f, 0f)
                };
                float[] radii = { 0.48f, 0.4f, 0.32f, 0.25f };
                ShapeKit.Tube(root.transform, "CoralPillar" + side, points, radii,
                    side < 0 ? palette.Accent : palette.Secondary, 9);
            }

            Vector3[] arch =
            {
                new Vector3(-2.5f, 2.7f, 0f),
                new Vector3(-1.2f, 3.2f, 0f),
                new Vector3(1.2f, 3.2f, 0f),
                new Vector3(2.5f, 2.7f, 0f)
            };
            ShapeKit.Tube(root.transform, "CoralArch", arch, new[] { 0.25f, 0.2f, 0.2f, 0.25f },
                palette.Accent * 1.08f, 9);

            for (int i = 0; i < 9; i++)
            {
                float angle = i * 40f;
                Vector3 point = RingPoint(angle, 2.3f + (i % 3) * 0.7f);
                GameObject coral = ShapeKit.Cone(root.transform, "CoralSprig" + i,
                    point + Vector3.up * 0.1f, 0.18f, 0.9f + (i % 2) * 0.5f,
                    i % 2 == 0 ? palette.Accent : palette.Secondary, 7, false, 0.3f);
                coral.transform.localRotation = Quaternion.Euler(0f, i * 23f, 0f);
            }
        }

        private static void BuildRuinsCenterpiece(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "Ruins");
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 60f + 15f;
                Vector3 point = RingPoint(angle, 3.35f);
                float height = i % 2 == 0 ? 2.7f : 1.4f;
                ShapeKit.Lathe(root.transform, "BrokenColumn" + i, point, palette.Structure * (0.85f + (i % 3) * 0.06f),
                    new[]
                    {
                        new Vector2(0f, 0f),
                        new Vector2(0.45f, 0f),
                        new Vector2(0.36f, height),
                        new Vector2(0.52f, height + 0.1f),
                        new Vector2(0f, height + 0.1f)
                    }, 10, false, 0.25f);
            }

            GameObject slab = PropFactory.Box(root.transform, "FallenLintel", new Vector3(1.0f, 0.35f, 0f),
                new Vector3(4.6f, 0.7f, 1.1f), palette.Structure * 0.9f);
            slab.transform.localRotation = Quaternion.Euler(0f, 22f, 7f);
            PropFactory.Rock(root.transform, "MossRock", new Vector3(-2.7f, 0.65f, 1.8f),
                new Vector3(1.7f, 1.3f, 1.5f), palette.Foliage * 0.8f);
        }

        private static void BuildWateringHole(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "WateringHole");
            ShapeKit.Disc(root.transform, "MudRim", new Vector3(0f, 0.03f, 0f), 5.4f, 0.06f,
                palette.Structure * 0.85f, 24, false, 0.15f);
            BuildWaterPool(root.transform, "Water", new Vector3(0f, 0.08f, 0f), 4.4f,
                palette.Secondary, 0.05f);

            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f + 9f;
                Vector3 point = RingPoint(angle, 5.0f);
                PropFactory.Rock(root.transform, "WaterRock" + i, point + Vector3.up * 0.3f,
                    new Vector3(0.8f + (i % 3) * 0.35f, 0.7f, 0.7f), palette.Structure);
            }

            PropFactory.Tree(root.transform, "Acacia", new Vector3(-6.7f, 0f, 4.0f), 1.35f,
                palette.Foliage, palette.Structure);
            PropFactory.Animal(root.transform, "DrinkingGiraffe", new Vector3(3.8f, 0f, 4.2f),
                "giraffe", new Color(0.94f, 0.78f, 0.42f), palette.Accent)
                .transform.localRotation = Quaternion.Euler(0f, 210f, 0f);
        }

        private static void BuildVolcano(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "Volcano");
            GameObject cone = ShapeKit.Cone(root.transform, "Cone", new Vector3(0f, 0f, 0f), 5.8f, 5.2f,
                palette.Structure * 0.72f, 18, false, 0.2f);
            ShapeKit.AddBoxCollider(cone, new Vector3(7f, 5f, 7f), new Vector3(0f, 2.5f, 0f));
            PropFactory.Rock(root.transform, "EruptionRockA", new Vector3(-2.4f, 0.8f, 2.2f),
                new Vector3(1.8f, 1.3f, 1.6f), palette.Structure * 0.9f);
            PropFactory.Rock(root.transform, "EruptionRockB", new Vector3(2.8f, 0.65f, -1.5f),
                new Vector3(1.4f, 1.1f, 1.7f), palette.Structure);

            GameObject lava = ShapeKit.Disc(root.transform, "CraterLava", new Vector3(0f, 4.9f, 0f),
                1.45f, 0.1f, palette.Accent, 20, false, 0.7f);
            PropFactory.Paint(lava, palette.Accent, true);

            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72f + 12f;
                Vector3 start = RingPoint(angle, 5.1f);
                Vector3 end = RingPoint(angle, 7.8f + (i % 2) * 1.5f);
                BuildLavaStream(root.transform, "LavaStream" + i, start, end, palette.Accent);
            }
        }

        private static void BuildLavaStream(
            Transform parent,
            string name,
            Vector3 start,
            Vector3 end,
            Color lava)
        {
            Vector3 delta = end - start;
            float length = delta.magnitude;
            if (length < 0.05f)
            {
                return;
            }

            GameObject stream = PropFactory.Box(parent, name,
                (start + end) * 0.5f + Vector3.up * 0.07f,
                new Vector3(0.4f, 0.08f, length), lava, false);
            stream.transform.localRotation = Quaternion.LookRotation(delta, Vector3.up);
            PropFactory.Paint(stream, lava, true);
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
            PropFactory.Sign(parent, "MainSign", new Vector3(0f, 0f, -18f), "MONKEY PRANK",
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

        /// <summary>
        /// Adds the one-off landmark that makes each level recognisable even when
        /// two levels share the same zoo zone and palette family.
        /// </summary>
        private static void BuildWorldSignature(
            Transform root,
            WorldSpec world,
            ZonePalette palette,
            System.Random rng)
        {
            GameObject signature = PropFactory.Root(root, "WorldSignature");
            switch (world.Theme)
            {
                case WorldTheme.EntrancePlaza:
                    PropFactory.BalloonStand(signature.transform, "WelcomeBalloons",
                        new Vector3(18f, 0f, -7f), palette.Structure,
                        new[] { palette.Accent, palette.Secondary, palette.Foliage });
                    break;

                case WorldTheme.CarnivalGate:
                    BuildCarnivalTent(signature.transform, palette, new Vector3(-17f, 0f, -8f));
                    BuildCarnivalTent(signature.transform, palette, new Vector3(18f, 0f, -10f));
                    break;

                case WorldTheme.Farmyard:
                    BuildScarecrow(signature.transform, palette, new Vector3(-17f, 0f, -6f));
                    for (int i = 0; i < 5; i++)
                    {
                        PropFactory.HayBale(signature.transform, "CornBale" + i,
                            new Vector3(16f + (i % 2) * 1.6f, 0f, -10f + i * 2.2f), palette.Accent);
                    }
                    break;

                case WorldTheme.GoatCanyon:
                    BuildMesa(signature.transform, palette, new Vector3(-18f, 0f, -5f), 1.1f);
                    BuildMesa(signature.transform, palette, new Vector3(18f, 0f, 3f), 0.85f);
                    break;

                case WorldTheme.GardenCafe:
                    BuildFlowerArch(signature.transform, palette, new Vector3(0f, 0f, 18f));
                    break;

                case WorldTheme.RooftopBistro:
                    BuildSkyline(signature.transform, palette);
                    break;

                case WorldTheme.ReptileSwamp:
                    BuildDeadTree(signature.transform, palette, new Vector3(-17f, 0f, 6f), 1.1f);
                    BuildDeadTree(signature.transform, palette, new Vector3(17f, 0f, -7f), 0.9f);
                    break;

                case WorldTheme.SerpentTemple:
                    BuildObelisk(signature.transform, palette, new Vector3(-18f, 0f, -6f), 0.9f);
                    BuildObelisk(signature.transform, palette, new Vector3(18f, 0f, -6f), 0.9f);
                    break;

                case WorldTheme.CoralReef:
                    BuildGiantClam(signature.transform, palette, new Vector3(-18f, 0f, -7f));
                    BuildGiantClam(signature.transform, palette, new Vector3(18f, 0f, 7f));
                    break;

                case WorldTheme.SunkenRuins:
                    BuildSunkenArch(signature.transform, palette, new Vector3(0f, 0f, 18f));
                    break;

                case WorldTheme.Savannah:
                    BuildTermiteMound(signature.transform, palette, new Vector3(-18f, 0f, -5f));
                    BuildTermiteMound(signature.transform, palette, new Vector3(17f, 0f, 7f));
                    break;

                case WorldTheme.VolcanoBasin:
                    BuildLavaPool(signature.transform, palette, new Vector3(-17f, 0f, 6f), 3.4f);
                    BuildLavaPool(signature.transform, palette, new Vector3(17f, 0f, -8f), 2.7f);
                    break;
            }
        }

        private static void BuildCarnivalTent(Transform parent, ZonePalette palette, Vector3 position)
        {
            GameObject root = PropFactory.Root(parent, "CarnivalTent", position);
            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f + 45f;
                PropFactory.Cylinder(root.transform, "TentPole" + i,
                    RingPoint(angle, 3.3f) + Vector3.up * 1.7f,
                    new Vector3(0.12f, 1.7f, 0.12f), palette.Structure, false);
            }

            ShapeKit.Cone(root.transform, "TentCanopy", new Vector3(0f, 3.2f, 0f), 4.2f, 2.3f,
                palette.Accent, 8, false, 0.3f);
            ShapeKit.Cone(root.transform, "TentTop", new Vector3(0f, 5.35f, 0f), 0.8f, 0.8f,
                palette.Secondary, 8, false, 0.3f);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f;
                GameObject stripe = PropFactory.Box(root.transform, "TentStripe" + i,
                    RingPoint(angle, 2.1f) + Vector3.up * 2.8f,
                    new Vector3(0.5f, 0.08f, 2.4f), palette.Secondary, false);
                stripe.transform.localRotation = Quaternion.Euler(0f, -angle, 18f);
            }

            PropFactory.Sign(root.transform, "TentSign", new Vector3(0f, 1.4f, -3.3f),
                "PRIZES!", palette.Secondary, palette.Structure, 0f);
        }

        private static void BuildScarecrow(Transform parent, ZonePalette palette, Vector3 position)
        {
            GameObject root = PropFactory.Root(parent, "Scarecrow", position);
            PropFactory.Cylinder(root.transform, "Post", new Vector3(0f, 1.2f, 0f),
                new Vector3(0.16f, 1.2f, 0.16f), palette.Structure, true);
            PropFactory.Box(root.transform, "Arms", new Vector3(0f, 2.0f, 0f),
                new Vector3(2.4f, 0.16f, 0.16f), palette.Structure, false);
            ShapeKit.Sphere(root.transform, "Head", new Vector3(0f, 2.55f, 0f),
                Vector3.one * 0.55f, palette.Accent, false, 0.2f);
            ShapeKit.Cone(root.transform, "Hat", new Vector3(0f, 2.95f, 0f), 0.65f, 0.55f,
                palette.Structure, 10, false, 0.2f);
            ShapeKit.RoundedBox(root.transform, "Shirt", new Vector3(0f, 1.75f, 0f),
                new Vector3(1.2f, 1.1f, 0.5f), palette.Secondary, 0.08f, false, 0.2f);
            for (int i = -1; i <= 1; i += 2)
            {
                GameObject eye = ShapeKit.Sphere(root.transform, "Eye" + i,
                    new Vector3(i * 0.2f, 2.6f, -0.45f), Vector3.one * 0.09f, palette.Structure, false, 0.2f);
                eye.transform.localScale = new Vector3(0.09f, 0.13f, 0.05f);
            }
        }

        private static void BuildMesa(Transform parent, ZonePalette palette, Vector3 position, float scale)
        {
            GameObject root = PropFactory.Root(parent, "Mesa", position);
            for (int i = 0; i < 3; i++)
            {
                float size = (4.8f - i * 1.0f) * scale;
                PropFactory.Rock(root.transform, "MesaTier" + i,
                    new Vector3(0f, (0.7f + i * 1.15f) * scale, 0f),
                    new Vector3(size, 1.5f * scale, size * 0.8f),
                    palette.Structure * (0.82f + i * 0.07f));
            }
        }

        private static void BuildFlowerArch(Transform parent, ZonePalette palette, Vector3 position)
        {
            GameObject root = PropFactory.Root(parent, "FlowerArch", position);
            for (int side = -1; side <= 1; side += 2)
            {
                PropFactory.Cylinder(root.transform, "ArchPost" + side,
                    new Vector3(side * 2.6f, 1.5f, 0f), new Vector3(0.18f, 1.5f, 0.18f),
                    palette.Structure, true);
            }

            Vector3[] arch =
            {
                new Vector3(-2.6f, 3.0f, 0f),
                new Vector3(-1.4f, 3.75f, 0f),
                new Vector3(1.4f, 3.75f, 0f),
                new Vector3(2.6f, 3.0f, 0f)
            };
            ShapeKit.Tube(root.transform, "Arch", arch, new[] { 0.22f, 0.18f, 0.18f, 0.22f },
                palette.Foliage, 8, false);
            for (int i = 0; i < 12; i++)
            {
                float t = i / 11f;
                Vector3 point = Vector3.Lerp(arch[0], arch[3], t);
                point.y += Mathf.Sin(t * Mathf.PI) * 0.7f;
                ShapeKit.Sphere(root.transform, "ArchFlower" + i, point,
                    Vector3.one * 0.2f, i % 2 == 0 ? palette.Accent : palette.Secondary, false, 0.3f);
            }
        }

        private static void BuildSkyline(Transform parent, ZonePalette palette)
        {
            GameObject root = PropFactory.Root(parent, "Skyline");
            for (int i = 0; i < 9; i++)
            {
                float x = -32f + i * 8f;
                float height = 5f + (i % 4) * 2.4f;
                PropFactory.Box(root.transform, "Building" + i,
                    new Vector3(x, height * 0.5f, 34f),
                    new Vector3(6.2f, height, 4.5f), palette.Structure * (0.7f + (i % 3) * 0.08f), false);
                for (int window = 0; window < 3; window++)
                {
                    GameObject glow = PropFactory.Box(root.transform, "Window" + i + "_" + window,
                        new Vector3(x - 1.8f + window * 1.8f, height * 0.55f, 31.6f),
                        new Vector3(0.7f, 0.9f, 0.1f), palette.Accent, false);
                    PropFactory.Paint(glow, palette.Accent, true);
                }
            }
        }

        private static void BuildDeadTree(Transform parent, ZonePalette palette, Vector3 position, float scale)
        {
            GameObject root = PropFactory.Root(parent, "DeadTree", position);
            ShapeKit.Lathe(root.transform, "Trunk", Vector3.zero, palette.Structure * 0.7f,
                new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(0.55f * scale, 0f),
                    new Vector2(0.28f * scale, 3.4f * scale),
                    new Vector2(0f, 3.4f * scale)
                }, 9, true, 0.16f);

            for (int i = 0; i < 4; i++)
            {
                float angle = i * 83f;
                Vector3[] branch =
                {
                    new Vector3(0f, 1.8f * scale, 0f),
                    new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * 1.1f * scale, 2.6f * scale,
                        Mathf.Sin(angle * Mathf.Deg2Rad) * 1.1f * scale),
                    new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * 2.0f * scale, 3.2f * scale,
                        Mathf.Sin(angle * Mathf.Deg2Rad) * 2.0f * scale)
                };
                ShapeKit.Tube(root.transform, "Branch" + i, branch,
                    new[] { 0.16f * scale, 0.1f * scale, 0.03f * scale },
                    palette.Structure * 0.65f, 7, false);
            }

            for (int i = 0; i < 5; i++)
            {
                ShapeKit.Blob(root.transform, "Moss" + i,
                    RingPoint(i * 72f, 1.4f) + Vector3.up * 0.25f,
                    new Vector3(0.9f, 0.25f, 0.8f), palette.Foliage * 0.8f, i, false, 0.1f);
            }
        }

        private static void BuildObelisk(Transform parent, ZonePalette palette, Vector3 position, float scale)
        {
            GameObject root = PropFactory.Root(parent, "Obelisk", position);
            ShapeKit.Lathe(root.transform, "Stone", Vector3.zero, palette.Structure,
                new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(1.0f * scale, 0f),
                    new Vector2(0.65f * scale, 3.8f * scale),
                    new Vector2(0f, 4.3f * scale)
                }, 4, false, 0.2f);
            for (int i = 0; i < 4; i++)
            {
                GameObject rune = PropFactory.Box(root.transform, "Rune" + i,
                    new Vector3(0f, 1.0f + i * 0.7f, -0.72f * scale),
                    new Vector3(0.28f, 0.28f, 0.08f), palette.Accent, false);
                rune.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                PropFactory.Paint(rune, palette.Accent, true);
            }
        }

        private static void BuildGiantClam(Transform parent, ZonePalette palette, Vector3 position)
        {
            GameObject root = PropFactory.Root(parent, "GiantClam", position);
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject shell = ShapeKit.Sphere(root.transform, "Shell" + side,
                    new Vector3(side * 0.35f, 0.75f, 0f),
                    new Vector3(1.8f, 0.7f, 1.4f), palette.Accent * (side < 0 ? 1f : 0.92f), false, 0.2f);
                shell.transform.localRotation = Quaternion.Euler(0f, 0f, side * 12f);
            }

            ShapeKit.Sphere(root.transform, "Pearl", new Vector3(0f, 1.0f, 0f),
                Vector3.one * 0.4f, palette.Secondary, false, 0.4f);
            BuildWaterPool(root.transform, "ClamPool", Vector3.zero, 3.1f, palette.Secondary, 0.04f);
        }

        private static void BuildSunkenArch(Transform parent, ZonePalette palette, Vector3 position)
        {
            GameObject root = PropFactory.Root(parent, "SunkenArch", position);
            for (int side = -1; side <= 1; side += 2)
            {
                ShapeKit.Lathe(root.transform, "ArchPillar" + side,
                    new Vector3(side * 3.2f, 0f, 0f), palette.Structure,
                    new[]
                    {
                        new Vector2(0f, 0f),
                        new Vector2(0.7f, 0f),
                        new Vector2(0.5f, 2.5f),
                        new Vector2(0.7f, 2.7f),
                        new Vector2(0f, 2.7f)
                    }, 8, false, 0.25f);
            }

            Vector3[] arch =
            {
                new Vector3(-3.2f, 2.65f, 0f),
                new Vector3(-1.5f, 3.55f, 0f),
                new Vector3(1.5f, 3.55f, 0f),
                new Vector3(3.2f, 2.65f, 0f)
            };
            ShapeKit.Tube(root.transform, "ArchSpan", arch, new[] { 0.35f, 0.3f, 0.3f, 0.35f },
                palette.Structure * 0.95f, 8, true);
            for (int i = 0; i < 6; i++)
            {
                ShapeKit.Blob(root.transform, "ArchMoss" + i,
                    RingPoint(i * 60f, 2.8f) + Vector3.up * (2.6f + (i % 2) * 0.5f),
                    new Vector3(0.8f, 0.35f, 0.7f), palette.Foliage * 0.8f, i, false, 0.1f);
            }
        }

        private static void BuildTermiteMound(Transform parent, ZonePalette palette, Vector3 position)
        {
            GameObject root = PropFactory.Root(parent, "TermiteMound", position);
            ShapeKit.Lathe(root.transform, "Mound", Vector3.zero, palette.Structure * 0.9f,
                new[]
                {
                    new Vector2(0f, 0f),
                    new Vector2(1.35f, 0f),
                    new Vector2(0.8f, 1.8f),
                    new Vector2(0.35f, 2.8f),
                    new Vector2(0f, 3.1f)
                }, 9, true, 0.12f);
            for (int i = 0; i < 4; i++)
            {
                ShapeKit.Cone(root.transform, "Spire" + i, RingPoint(i * 90f, 0.8f),
                    0.32f, 1.2f + (i % 2) * 0.5f, palette.Structure * 0.82f, 7, false, 0.12f);
            }
        }

        private static void BuildLavaPool(Transform parent, ZonePalette palette, Vector3 position, float radius)
        {
            GameObject root = PropFactory.Root(parent, "LavaPool", position);
            ShapeKit.Disc(root.transform, "Pool", new Vector3(0f, 0.04f, 0f), radius, 0.04f,
                palette.Accent, 18, false, 0.65f);
            GameObject glow = ShapeKit.Disc(root.transform, "Glow", new Vector3(0f, 0.06f, 0f),
                radius * 0.68f, 0.03f, palette.Secondary, 18, false, 0.7f);
            PropFactory.Paint(glow, palette.Secondary, true);
            for (int i = 0; i < 7; i++)
            {
                Vector3 rock = RingPoint(i * (360f / 7f) + 8f, radius + 0.3f);
                PropFactory.Rock(root.transform, "LavaRock" + i,
                    rock + Vector3.up * 0.25f,
                    new Vector3(0.8f, 0.55f, 0.7f), palette.Structure);
            }
        }

        private static void BuildDressing(Transform root, ZonePalette palette, WorldSpec world, System.Random rng)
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
                if (world.Ground == WorldGroundStyle.Savannah || world.Ground == WorldGroundStyle.Reef)
                {
                    PropFactory.Palm(dressing.transform, "DressingPalm" + i, position, 0.9f,
                        palette.Foliage, palette.Structure * 0.75f);
                }
                else if (world.Ground == WorldGroundStyle.Basalt)
                {
                    PropFactory.Rock(dressing.transform, "DressingRock" + i, position + Vector3.up * 0.4f,
                        new Vector3(1.7f, 1.1f, 1.4f), palette.Structure);
                }
                else
                {
                    PropFactory.Tree(dressing.transform, "DressingTree" + i, position, 0.85f,
                        palette.Foliage, palette.Structure * 0.75f);
                }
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
        private static void BuildGoldenBanana(Transform root, LevelDefinition definition, ZonePalette palette, LevelLayout layout)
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
                Vector3 shrinePoint = prop.transform.position;
                PropFactory.GoldenBananaShrine(group.transform, "GoldenBananaShrine",
                    new Vector3(shrinePoint.x, 0f, shrinePoint.z),
                    new Color(1f, 0.82f, 0.18f), palette.Structure);
            }
        }

        /// <summary>
        /// Dresses the entrance as a designed, readable threshold: a challenge
        /// banner, a named arch behind the spawn, a photo frame, first-objective
        /// arrows, and staff warnings by the keeper cage. Everything here is
        /// cosmetic and built after the pranks so arrows can target the nearest
        /// real objective.
        /// </summary>
        private static void BuildEntrancePresentation(
            Transform root,
            WorldSpec world,
            ZonePalette palette,
            LevelLayout layout)
        {
            GameObject entrance = PropFactory.Root(root, "EntrancePresentation");
            Vector3 camera = layout.PlayerSpawn + new Vector3(0f, 0f, -5.4f);

            Color bannerCloth = Color.Lerp(palette.Accent, new Color(0.14f, 0.16f, 0.22f), 0.32f);
            Color header = Color.Lerp(new Color(0.86f, 0.24f, 0.18f), palette.Secondary, 0.18f);
            Vector3 bannerPosition = new Vector3(-5.2f, -0.75f, -9.2f);
            PropFactory.TodaysChallengeBanner(entrance.transform, "TodaysChallengeBanner",
                bannerPosition, WorldPresentation.ChallengeFor(world),
                bannerCloth, palette.Structure, header,
                WorldPresentation.FacingYaw(bannerPosition, camera));

            Color archBoard = Color.Lerp(palette.Structure, Color.black, 0.42f);
            PropFactory.EntranceArch(entrance.transform, "ZoneEntranceArch",
                new Vector3(0f, 0f, -9.6f),
                WorldPresentation.EntranceTitle(world.DisplayName),
                palette.Structure, palette.Accent, archBoard, 0f);

            Vector3 photoPosition = new Vector3(6.9f, 0f, -7.2f);
            PropFactory.PhotoSpotFrame(entrance.transform, "PhotoSpotFrame",
                photoPosition, palette.Secondary, palette.Accent,
                palette.Structure, Color.white,
                WorldPresentation.FacingYaw(photoPosition, camera));

            BuildStaffWarnings(entrance.transform, palette, camera);

            PrankTarget first = NearestTarget(layout.Targets, layout.PlayerSpawn);
            if (first == null)
            {
                return;
            }

            BuildObjectiveArrows(entrance.transform, layout.PlayerSpawn, first, palette, camera);
        }

        private static void BuildStaffWarnings(Transform parent, ZonePalette palette, Vector3 viewer)
        {
            Color board = new Color(0.8f, 0.2f, 0.16f);
            Color icon = new Color(1f, 0.94f, 0.78f);

            // The keeper cage sits at (16, -14); the two boards flank its path
            // so the warning reads before a player walks into the patrol ring.
            Vector3 staffPosition = new Vector3(13.5f, 0f, -11.7f);
            Vector3 keepOutPosition = new Vector3(17.9f, 0f, -16.6f);
            PropFactory.WarningSign(parent, "StaffOnlySign", staffPosition,
                WorldPresentation.StaffOnlyLabel, board, palette.Structure, icon,
                WorldPresentation.FacingYaw(staffPosition, viewer));
            PropFactory.WarningSign(parent, "KeepOutSign", keepOutPosition,
                WorldPresentation.KeepOutLabel, board, palette.Structure, icon,
                WorldPresentation.FacingYaw(keepOutPosition, viewer));
        }

        private static void BuildObjectiveArrows(
            Transform parent,
            Vector3 spawn,
            PrankTarget first,
            ZonePalette palette,
            Vector3 viewer)
        {
            Vector3 direction = first.transform.position - spawn;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            direction.Normalize();
            float yaw = WorldPresentation.GroundYaw(spawn, first.transform.position);
            Color arrow = Color.Lerp(palette.Accent, Color.white, 0.2f);

            for (int i = 0; i < 3; i++)
            {
                Vector3 point = spawn + direction * (2.1f + i * 0.72f);
                point.y = 0.02f;
                PropFactory.DirectionArrow(parent, "ObjectiveArrow" + i, point, yaw, arrow);
            }

            Vector3 signPosition = new Vector3(4.4f, 0f, -5f);
            float signYaw = WorldPresentation.FacingYaw(signPosition, viewer);
            GameObject sign = PropFactory.DirectionSign(parent, "FirstObjectiveSign",
                signPosition, WorldPresentation.FirstPrankLabel,
                WorldPresentation.PointsRight(spawn, first.transform.position),
                Color.Lerp(palette.Structure, Color.black, 0.38f), palette.Structure, arrow, signYaw);
            sign.name = "FirstObjectiveSign";
        }

        private static PrankTarget NearestTarget(List<PrankTarget> targets, Vector3 spawn)
        {
            PrankTarget nearest = null;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < targets.Count; i++)
            {
                PrankTarget target = targets[i];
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

            return nearest;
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

using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Every level gets its own hand-tuned world. The zone still supplies the
    /// signature gameplay props, but the palette, ground treatment, path shape,
    /// perimeter, and centrepiece all change per level so two levels in the same
    /// zone never read as the same place.
    /// </summary>
    public enum WorldTheme
    {
        Auto = 0,
        EntrancePlaza,
        CarnivalGate,
        Farmyard,
        GoatCanyon,
        GardenCafe,
        RooftopBistro,
        ReptileSwamp,
        SerpentTemple,
        CoralReef,
        SunkenRuins,
        Savannah,
        VolcanoBasin
    }

    public enum WorldGroundStyle
    {
        Plaza,
        Meadow,
        Canyon,
        Garden,
        Terrace,
        Marsh,
        Courtyard,
        Reef,
        Ruins,
        Savannah,
        Basalt
    }

    public enum WorldPathStyle
    {
        Cross,
        Ring,
        Boardwalk,
        Meander,
        DirtTrail,
        None
    }

    public enum WorldPerimeterStyle
    {
        Fence,
        Festival,
        RockWall,
        Hedge,
        Railing,
        Ruins,
        Water,
        PalmWall
    }

    public enum WorldCenterpieceStyle
    {
        Fountain,
        Carousel,
        Windmill,
        CanyonArch,
        Pergola,
        RooftopLounge,
        SwampPool,
        Temple,
        ReefArch,
        Ruins,
        WateringHole,
        Volcano
    }

    /// <summary>Data-only description of one level's world so tests can inspect it.</summary>
    public readonly struct WorldSpec
    {
        public readonly WorldTheme Theme;
        public readonly string DisplayName;
        public readonly ZoneTheme Zone;
        public readonly ZonePalette Palette;
        public readonly WorldGroundStyle Ground;
        public readonly WorldPathStyle Path;
        public readonly WorldPerimeterStyle Perimeter;
        public readonly WorldCenterpieceStyle Centerpiece;
        public readonly Color SunColor;
        public readonly float SunIntensity;
        public readonly float FogStart;
        public readonly float FogEnd;
        public readonly string BannerText;

        public WorldSpec(
            WorldTheme theme,
            string displayName,
            ZoneTheme zone,
            ZonePalette palette,
            WorldGroundStyle ground,
            WorldPathStyle path,
            WorldPerimeterStyle perimeter,
            WorldCenterpieceStyle centerpiece,
            Color sunColor,
            float sunIntensity,
            float fogStart,
            float fogEnd,
            string bannerText)
        {
            Theme = theme;
            DisplayName = displayName;
            Zone = zone;
            Palette = palette;
            Ground = ground;
            Path = path;
            Perimeter = perimeter;
            Centerpiece = centerpiece;
            SunColor = sunColor;
            SunIntensity = sunIntensity;
            FogStart = fogStart;
            FogEnd = fogEnd;
            BannerText = bannerText;
        }

        public string ShortName => string.IsNullOrEmpty(DisplayName)
            ? "WORLD"
            : DisplayName.ToUpperInvariant();
    }

    /// <summary>
    /// Copy and sign labels used by the diegetic level entrance. Kept here so the
    /// world table remains the single source of presentation data and tests can
    /// verify every level gets readable signage without opening a scene.
    /// </summary>
    public static class WorldPresentation
    {
        public const string ChallengeLabel = "TODAY'S CHALLENGE";
        public const string PhotoSpotLabel = "PHOTO SPOT";
        public const string StaffOnlyLabel = "STAFF ONLY";
        public const string KeepOutLabel = "KEEP OUT";
        public const string FirstPrankLabel = "FIRST PRANK";

        /// <summary>Uppercased level name used on the entrance arch.</summary>
        public static string EntranceTitle(string displayName)
        {
            return string.IsNullOrWhiteSpace(displayName)
                ? "ZOO LEVEL"
                : displayName.Trim().ToUpperInvariant();
        }

        /// <summary>The authored challenge line, with a stable fallback.</summary>
        public static string ChallengeFor(WorldSpec world)
        {
            return string.IsNullOrWhiteSpace(world.BannerText)
                ? "MONKEY PRANK"
                : world.BannerText.Trim().ToUpperInvariant();
        }

        /// <summary>Planar yaw that turns a prop from <paramref name="from"/> toward <paramref name="to"/>.</summary>
        public static float GroundYaw(Vector3 from, Vector3 to)
        {
            Vector3 flat = to - from;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.0001f)
            {
                return 0f;
            }

            return Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
        }

        /// <summary>True when the objective lies to the right of the entrance path.</summary>
        public static bool PointsRight(Vector3 from, Vector3 to)
        {
            return to.x > from.x;
        }

        /// <summary>
        /// Yaw that turns a prop's readable face toward a viewer. Props are built
        /// facing -Z at yaw 0, so the yaw is the direction from the prop to the
        /// viewer, mirrored into the prop's local space.
        /// </summary>
        public static float FacingYaw(Vector3 prop, Vector3 viewer)
        {
            Vector3 flat = viewer - prop;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.0001f)
            {
                return 0f;
            }

            return Mathf.Atan2(-flat.x, -flat.z) * Mathf.Rad2Deg;
        }
    }

    /// <summary>Static lookup for the twelve level worlds and their fallback rules.</summary>
    public static class WorldCatalog
    {
        private static readonly WorldSpec[] Worlds = BuildWorlds();

        public static int Count => Worlds.Length;

        /// <summary>Resolves an explicit or auto world selection against a level number and zone.</summary>
        public static WorldTheme Resolve(WorldTheme theme, int levelNumber, ZoneTheme zone)
        {
            return theme != WorldTheme.Auto ? theme : ForLevel(levelNumber, zone);
        }

        /// <summary>Returns the authored world for a level, with stable fallbacks for custom content.</summary>
        public static WorldTheme ForLevel(int levelNumber, ZoneTheme zone)
        {
            if (levelNumber >= 1 && levelNumber <= Worlds.Length)
            {
                return Worlds[levelNumber - 1].Theme;
            }

            if (levelNumber > Worlds.Length)
            {
                return Worlds[(levelNumber - 1) % Worlds.Length].Theme;
            }

            return FirstForZone(zone);
        }

        /// <summary>Returns a world definition by identity.</summary>
        public static WorldSpec Get(WorldTheme theme)
        {
            for (int i = 0; i < Worlds.Length; i++)
            {
                if (Worlds[i].Theme == theme)
                {
                    return Worlds[i];
                }
            }

            return Worlds[0];
        }

        /// <summary>Returns the authored world at a zero-based index.</summary>
        public static WorldSpec GetAt(int index)
        {
            if (Worlds.Length == 0)
            {
                return default;
            }

            index = Mathf.Clamp(index, 0, Worlds.Length - 1);
            return Worlds[index];
        }

        private static WorldTheme FirstForZone(ZoneTheme zone)
        {
            for (int i = 0; i < Worlds.Length; i++)
            {
                if (Worlds[i].Zone == zone)
                {
                    return Worlds[i].Theme;
                }
            }

            return WorldTheme.EntrancePlaza;
        }

        private static WorldSpec[] BuildWorlds()
        {
            return new[]
            {
                new WorldSpec(
                    WorldTheme.EntrancePlaza, "Entrance Plaza", ZoneTheme.Entrance,
                    Palette(0x87CEEB, 0xCFE8F3, 0x6BBF59, 0xE9D8A6, 0xF2C14E, 0xEE6C4D, 0x3E8E41, 0xB07D4A),
                    WorldGroundStyle.Plaza, WorldPathStyle.Cross, WorldPerimeterStyle.Fence,
                    WorldCenterpieceStyle.Fountain, new Color(1f, 0.94f, 0.82f), 1.25f, 36f, 112f,
                    "WELCOME TO THE ZOO"),

                new WorldSpec(
                    WorldTheme.CarnivalGate, "Carnival Gate", ZoneTheme.Entrance,
                    Palette(0x6A4C93, 0x8E6A9B, 0x5E8C61, 0xF2C14E, 0xEF476F, 0x06D6A0, 0x3D7A4F, 0x7A4E2D),
                    WorldGroundStyle.Plaza, WorldPathStyle.Ring, WorldPerimeterStyle.Festival,
                    WorldCenterpieceStyle.Carousel, new Color(1f, 0.85f, 0.66f), 1.1f, 30f, 95f,
                    "BIG TOP BANANAS"),

                new WorldSpec(
                    WorldTheme.Farmyard, "Sunny Farmyard", ZoneTheme.PettingZoo,
                    Palette(0x9BD1F0, 0xE9F4D7, 0x8FBF4D, 0xC79A5B, 0xD1495B, 0xF4D35E, 0x5A8F29, 0x8C5A3C),
                    WorldGroundStyle.Meadow, WorldPathStyle.DirtTrail, WorldPerimeterStyle.Fence,
                    WorldCenterpieceStyle.Windmill, new Color(1f, 0.95f, 0.78f), 1.3f, 40f, 120f,
                    "HAPPY HAY DAY"),

                new WorldSpec(
                    WorldTheme.GoatCanyon, "Goat Canyon", ZoneTheme.PettingZoo,
                    Palette(0xF4A261, 0xE8B07A, 0xB07D4A, 0xD9B26F, 0xE76F51, 0x2A9D8F, 0x6B8E23, 0x6E4B32),
                    WorldGroundStyle.Canyon, WorldPathStyle.Meander, WorldPerimeterStyle.RockWall,
                    WorldCenterpieceStyle.CanyonArch, new Color(1f, 0.81f, 0.62f), 1.15f, 32f, 100f,
                    "GOAT CANYON"),

                new WorldSpec(
                    WorldTheme.GardenCafe, "Garden Cafe", ZoneTheme.Cafe,
                    Palette(0xCFE8F3, 0xEAF4E3, 0x7CB518, 0xE7C8A0, 0xE76F51, 0x2A9D8F, 0x4F772D, 0x8D6E63),
                    WorldGroundStyle.Garden, WorldPathStyle.Ring, WorldPerimeterStyle.Hedge,
                    WorldCenterpieceStyle.Pergola, new Color(1f, 0.93f, 0.8f), 1.22f, 35f, 110f,
                    "TEA AND TANTRUMS"),

                new WorldSpec(
                    WorldTheme.RooftopBistro, "Rooftop Bistro", ZoneTheme.Cafe,
                    Palette(0x2B2D42, 0x4A4E69, 0x6C757D, 0xB08968, 0xFFB703, 0x219EBC, 0x4F772D, 0x3A3A4A),
                    WorldGroundStyle.Terrace, WorldPathStyle.Boardwalk, WorldPerimeterStyle.Railing,
                    WorldCenterpieceStyle.RooftopLounge, new Color(1f, 0.84f, 0.65f), 1.05f, 26f, 90f,
                    "DINNER AND CHAOS"),

                new WorldSpec(
                    WorldTheme.ReptileSwamp, "Reptile Swamp", ZoneTheme.ReptileHouse,
                    Palette(0x24352C, 0x3B4D3A, 0x40573B, 0x6A5B45, 0xD9A441, 0x8FB573, 0x2F5D3A, 0x4E3B2A),
                    WorldGroundStyle.Marsh, WorldPathStyle.Boardwalk, WorldPerimeterStyle.Hedge,
                    WorldCenterpieceStyle.SwampPool, Hex(0xA8C686), 0.9f, 22f, 78f,
                    "SWAMP SOAKED"),

                new WorldSpec(
                    WorldTheme.SerpentTemple, "Serpent Temple", ZoneTheme.ReptileHouse,
                    Palette(0x2E4A3A, 0x41624A, 0x6B7F5A, 0xA68B5B, 0xE9C46A, 0x2A9D8F, 0x3F6B45, 0x7A6650),
                    WorldGroundStyle.Courtyard, WorldPathStyle.Cross, WorldPerimeterStyle.Ruins,
                    WorldCenterpieceStyle.Temple, Hex(0xC7E9B0), 1f, 28f, 95f,
                    "TEMPLE OF HISS"),

                new WorldSpec(
                    WorldTheme.CoralReef, "Coral Reef", ZoneTheme.Aquarium,
                    Palette(0x62D6E8, 0x9FE7EE, 0xE8D8B0, 0x54A7C7, 0xFF6B6B, 0xFFD166, 0x2E8B7A, 0xF1FAEE),
                    WorldGroundStyle.Reef, WorldPathStyle.Ring, WorldPerimeterStyle.Water,
                    WorldCenterpieceStyle.ReefArch, Hex(0xDFF8FF), 1.25f, 30f, 105f,
                    "REEF RUMPUS"),

                new WorldSpec(
                    WorldTheme.SunkenRuins, "Sunken Ruins", ZoneTheme.Aquarium,
                    Palette(0x13304D, 0x1B4568, 0x486B72, 0x7FA6A8, 0xFFD166, 0x62D6E8, 0x2E6F62, 0x9AA5A0),
                    WorldGroundStyle.Ruins, WorldPathStyle.Meander, WorldPerimeterStyle.Water,
                    WorldCenterpieceStyle.Ruins, Hex(0x9BD8E8), 0.9f, 20f, 80f,
                    "LOST LAGOON"),

                new WorldSpec(
                    WorldTheme.Savannah, "Savannah", ZoneTheme.Safari,
                    Palette(0xF4A261, 0xE9C46A, 0xC2B280, 0xB08968, 0xE76F51, 0x264653, 0x6B8E23, 0x8D6E63),
                    WorldGroundStyle.Savannah, WorldPathStyle.DirtTrail, WorldPerimeterStyle.PalmWall,
                    WorldCenterpieceStyle.WateringHole, new Color(1f, 0.82f, 0.54f), 1.35f, 38f, 130f,
                    "SAFARI STAMPEDE"),

                new WorldSpec(
                    WorldTheme.VolcanoBasin, "Volcano Basin", ZoneTheme.Safari,
                    Palette(0x2B1B1B, 0x4A2A28, 0x3A3535, 0x6B4A3A, 0xFF6B35, 0xFFC857, 0x4F5D3A, 0x4A4340),
                    WorldGroundStyle.Basalt, WorldPathStyle.None, WorldPerimeterStyle.RockWall,
                    WorldCenterpieceStyle.Volcano, Hex(0xFFB38A), 1.1f, 24f, 90f,
                    "VOLCANO VANDAL")
            };
        }

        private static ZonePalette Palette(
            int sky,
            int fog,
            int ground,
            int path,
            int accent,
            int secondary,
            int foliage,
            int structure)
        {
            return ZonePalette.Custom(
                Hex(sky), Hex(fog), Hex(ground), Hex(path),
                Hex(accent), Hex(secondary), Hex(foliage), Hex(structure));
        }

        private static Color Hex(int rgb)
        {
            return new Color(
                ((rgb >> 16) & 0xFF) / 255f,
                ((rgb >> 8) & 0xFF) / 255f,
                (rgb & 0xFF) / 255f,
                1f);
        }
    }
}

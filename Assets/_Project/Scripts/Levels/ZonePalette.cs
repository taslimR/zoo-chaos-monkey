using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Colour script per zoo zone. Kept data-only so editor and runtime builders agree.</summary>
    public readonly struct ZonePalette
    {
        public readonly Color Sky;
        public readonly Color Fog;
        public readonly Color Ground;
        public readonly Color Path;
        public readonly Color Accent;
        public readonly Color Secondary;
        public readonly Color Foliage;
        public readonly Color Structure;

        private ZonePalette(Color sky, Color fog, Color ground, Color path, Color accent, Color secondary, Color foliage, Color structure)
        {
            Sky = sky;
            Fog = fog;
            Ground = ground;
            Path = path;
            Accent = accent;
            Secondary = secondary;
            Foliage = foliage;
            Structure = structure;
        }

        /// <summary>Creates a palette for a bespoke world that departs from its zone's base colours.</summary>
        public static ZonePalette Custom(
            Color sky,
            Color fog,
            Color ground,
            Color path,
            Color accent,
            Color secondary,
            Color foliage,
            Color structure)
        {
            return new ZonePalette(sky, fog, ground, path, accent, secondary, foliage, structure);
        }

        public static ZonePalette For(ZoneTheme zone)
        {
            switch (zone)
            {
                case ZoneTheme.ReptileHouse:
                    return new ZonePalette(
                        Hex(0x1F2E27), Hex(0x24352C), Hex(0x4C5F3F), Hex(0x6A5B45),
                        Hex(0xD9A441), Hex(0x8FB573), Hex(0x3F6B45), Hex(0x5C4A3A));
                case ZoneTheme.Aquarium:
                    return new ZonePalette(
                        Hex(0x13304D), Hex(0x1B4568), Hex(0x2B6F8E), Hex(0x54A7C7),
                        Hex(0x62D6E8), Hex(0xFFD166), Hex(0x2E8B7A), Hex(0xE8F1F2));
                case ZoneTheme.Cafe:
                    return new ZonePalette(
                        Hex(0xFFD9A0), Hex(0xF2C894), Hex(0xC9A66B), Hex(0xE7C8A0),
                        Hex(0xE76F51), Hex(0x2A9D8F), Hex(0x6B8E23), Hex(0x8D6E63));
                case ZoneTheme.Safari:
                    return new ZonePalette(
                        Hex(0xF4A261), Hex(0xE9C46A), Hex(0xB5A642), Hex(0xD9B26F),
                        Hex(0xE76F51), Hex(0x264653), Hex(0x6B8E23), Hex(0x8D6E63));
                case ZoneTheme.PettingZoo:
                    return new ZonePalette(
                        Hex(0xA8DADC), Hex(0xCDEAC0), Hex(0x7CB518), Hex(0xD4E09B),
                        Hex(0xF4A261), Hex(0xE76F51), Hex(0x5A8F29), Hex(0xF1FAEE));
                default:
                    return new ZonePalette(
                        Hex(0x87CEEB), Hex(0xCFE8F3), Hex(0x6BBF59), Hex(0xE9D8A6),
                        Hex(0xF2C14E), Hex(0xEE6C4D), Hex(0x3E8E41), Hex(0xB07D4A));
            }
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

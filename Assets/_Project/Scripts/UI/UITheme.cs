using UnityEngine;

namespace ZooChaos.UI
{
    /// <summary>
    /// Shared visual tokens for the "Toy Diorama" UI language. Keep colors,
    /// radii, outline weights, type sizes, spacing, and the minimum touch
    /// target here so every screen stays in the same toy box.
    /// </summary>
    public static class UITheme
    {
        // Palette. Values come from docs/VISUAL_UPGRADE_PLAN.md section 3.
        public static readonly Color Ink = new Color32(42, 36, 28, 255);          // #2A241C
        public static readonly Color Cream = new Color32(255, 246, 229, 255);     // #FFF6E5
        public static readonly Color Paper = new Color32(255, 255, 255, 255);     // #FFFFFF
        public static readonly Color Banana = new Color32(255, 201, 60, 255);     // #FFC93C
        public static readonly Color Tangerine = new Color32(255, 140, 66, 255);  // #FF8C42
        public static readonly Color Leaf = new Color32(46, 139, 87, 255);        // #2E8B57
        public static readonly Color Sky = new Color32(78, 165, 217, 255);        // #4EA5D9
        public static readonly Color Berry = new Color32(230, 76, 76, 255);       // #E64C4C
        public static readonly Color Grape = new Color32(107, 79, 160, 255);      // #6B4FA0
        public static readonly Color Wood = new Color32(139, 94, 60, 255);        // #8B5E3C

        /// <summary>Warm grey for secondary text and quiet buttons.</summary>
        public static readonly Color Muted = new Color(0.42f, 0.38f, 0.32f, 1f);

        /// <summary>Ink outline used on every chunky panel and button.</summary>
        public static readonly Color Outline = Ink;

        /// <summary>#1A140F at 22%, offset y -10 behind cards.</summary>
        public static readonly Color Shadow = new Color32(26, 20, 15, 56);

        // Rounded corner radii, in reference pixels.
        public const int RadiusSmall = 18;
        public const int RadiusMedium = 24;
        public const int RadiusLarge = 32;

        // Ink outline widths, in reference pixels.
        public const float OutlineThin = 4f;
        public const float OutlineThick = 6f;

        // Type scale at the 1920x1080 reference resolution.
        public const float FontDisplay = 88f;
        public const float FontTitle = 56f;
        public const float FontBody = 30f;
        public const float FontCaption = 22f;

        /// <summary>
        /// Smallest type size used for a readable label. Detail lines that
        /// previously shrank below this are raised when the label is built.
        /// </summary>
        public const float MinReadableFont = 14f;

        // Spacing scale.
        public const float Space8 = 8f;
        public const float Space16 = 16f;
        public const float Space24 = 24f;
        public const float Space32 = 32f;
        public const float Space48 = 48f;

        /// <summary>Minimum touch target at 1080p.</summary>
        public const float MinTouch = 96f;

        /// <summary>Reference height used by the layout math helpers.</summary>
        public const float ReferenceHeight = 1080f;

        /// <summary>Returns the same color with a new alpha.</summary>
        public static Color WithAlpha(Color color, float alpha)
        {
            color.a = Mathf.Clamp01(alpha);
            return color;
        }

        /// <summary>Darkens a color toward black while keeping its alpha.</summary>
        public static Color Darken(Color color, float amount)
        {
            float t = Mathf.Clamp01(amount);
            return new Color(
                Mathf.Lerp(color.r, 0f, t),
                Mathf.Lerp(color.g, 0f, t),
                Mathf.Lerp(color.b, 0f, t),
                color.a);
        }

        /// <summary>Lightens a color toward white while keeping its alpha.</summary>
        public static Color Lighten(Color color, float amount)
        {
            float t = Mathf.Clamp01(amount);
            return new Color(
                Mathf.Lerp(color.r, 1f, t),
                Mathf.Lerp(color.g, 1f, t),
                Mathf.Lerp(color.b, 1f, t),
                color.a);
        }
    }
}

using UnityEngine;

namespace ZooChaos.UI
{
    /// <summary>
    /// Pure layout helpers shared by the HUD and any responsive UI. These take
    /// plain numbers so they can be covered by EditMode tests without a scene.
    /// </summary>
    public static class LayoutMath
    {
        public const float ReferenceWidth = 1920f;
        public const float ReferenceHeight = 1080f;

        /// <summary>Height of the bottom-right action cluster at 16:9.</summary>
        public const float ActionClusterHeight = 340f;

        public const float MinActionClusterScale = 0.72f;
        public const float MaxActionClusterScale = 1.15f;

        /// <summary>Prompt pill width on 16:9 and wider canvases.</summary>
        public const float PromptWidthWide = 620f;

        /// <summary>Prompt pill width on 4:3 (and squarer) canvases.</summary>
        public const float PromptWidthNarrow = 520f;

        /// <summary>Prompt pill height used by the HUD.</summary>
        public const float PromptHeight = 72f;

        private const float WideAspect = 16f / 9f;
        private const float NarrowAspect = 4f / 3f;
        private const float UltraWideAspect = 21f / 9f;
        private const float NarrowPromptAspect = 3f / 2f;

        /// <summary>
        /// Bottom-anchored Y for the prompt pill. The prompt always sits above
        /// the action cluster, and moves higher on narrow 4:3 screens where the
        /// cluster reaches further toward the middle of the canvas.
        /// </summary>
        public static float PromptY(float canvasHeight, float aspect)
        {
            if (canvasHeight <= 0f)
            {
                return 0f;
            }

            float safeAspect = SanitizeAspect(aspect);
            float narrow = Mathf.InverseLerp(WideAspect, NarrowAspect, safeAspect);
            float cluster = ActionClusterHeight *
                           Mathf.Clamp(canvasHeight / ReferenceHeight, 0.5f, 1.5f);
            float margin = Mathf.Max(24f, canvasHeight * 0.022f);
            float lift = canvasHeight * 0.06f * narrow;
            return cluster + margin + lift;
        }

        /// <summary>
        /// Scales the bottom-right action cluster down on narrow screens and
        /// caps it on very large canvases so it never dominates the view.
        /// </summary>
        public static float ActionClusterScale(float width, float height)
        {
            if (width <= 0f || height <= 0f)
            {
                return 1f;
            }

            float scale = Mathf.Min(width / ReferenceWidth, height / ReferenceHeight);
            return Mathf.Clamp(scale, MinActionClusterScale, MaxActionClusterScale);
        }

        /// <summary>
        /// Prompt pill width. Narrow (3:2 and squarer) canvases use the shorter
        /// pill so it clears the action cluster, and the pill never grows wider
        /// than the usable safe area.
        /// </summary>
        public static float PromptWidth(float canvasWidth, float aspect)
        {
            if (canvasWidth <= 0f)
            {
                return PromptWidthWide;
            }

            float safeAspect = SanitizeAspect(aspect);
            float desired = safeAspect <= NarrowPromptAspect ? PromptWidthNarrow : PromptWidthWide;
            float usable = Mathf.Max(320f, canvasWidth - SafeMargin(canvasWidth) * 2f);
            return Mathf.Min(desired, usable);
        }

        /// <summary>
        /// Safe edge margin: 48 px at the 1920 reference width, never below
        /// 24 px on small screens, capped at 64 px on very wide displays.
        /// </summary>
        public static float SafeMargin(float width)
        {
            if (width <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp(width * 0.025f, 24f, 64f);
        }

        private static float SanitizeAspect(float aspect)
        {
            if (float.IsNaN(aspect) || float.IsInfinity(aspect) || aspect <= 0f)
            {
                return WideAspect;
            }

            return Mathf.Clamp(aspect, NarrowAspect, UltraWideAspect);
        }
    }
}

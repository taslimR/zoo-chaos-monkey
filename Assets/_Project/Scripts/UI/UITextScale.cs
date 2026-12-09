using UnityEngine;
using ZooChaos.SaveSystem;

namespace ZooChaos.UI
{
    /// <summary>
    /// One global accessibility text scale. UIFactory attaches a
    /// <see cref="TextScaleTag"/> to every label and this class keeps the
    /// current factor in sync with the saved LARGE TEXT preference.
    /// </summary>
    public static class UITextScale
    {
        public const float LargeFactor = 1.15f;

        /// <summary>Current multiplier applied to authored font sizes.</summary>
        public static float Factor { get; private set; } = 1f;

        /// <summary>Reads the saved preference. Call after the profile loads.</summary>
        public static void SetFromSave(SaveData save)
        {
            Factor = save != null && save.largeText ? LargeFactor : 1f;
        }

        /// <summary>Updates the factor and applies it to every built label.</summary>
        public static void SetLargeText(bool large)
        {
            Factor = large ? LargeFactor : 1f;
            RefreshAll();
        }

        /// <summary>Reapplies the current factor to every label, including inactive screens.</summary>
        public static void RefreshAll()
        {
#if UNITY_2023_1_OR_NEWER
            TextScaleTag[] tags = Object.FindObjectsByType<TextScaleTag>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
            TextScaleTag[] tags = Object.FindObjectsOfType<TextScaleTag>(true);
#endif
            for (int i = 0; i < tags.Length; i++)
            {
                tags[i]?.Apply(Factor);
            }
        }

        /// <summary>Menu label for the setting row.</summary>
        public static string Label(bool large)
        {
            return "TEXT SIZE: " + (large ? "LARGE" : "NORMAL");
        }
    }
}

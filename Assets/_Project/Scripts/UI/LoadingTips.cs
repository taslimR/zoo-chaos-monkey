namespace ZooChaos.UI
{
    /// <summary>
    /// Deterministic access to the short, child-friendly tips shown while the
    /// game loads. The copy itself lives in <see cref="UiStrings"/> so the game
    /// keeps one player-facing string source; this helper only selects a tip.
    /// </summary>
    public static class LoadingTips
    {
        /// <summary>Longest tip the loading row can show without wrapping badly.</summary>
        public const int MaxLength = 80;

        /// <summary>Number of available tips.</summary>
        public static int Count => UiStrings.Tips.Length;

        /// <summary>
        /// Picks a tip from a seed. The same seed always returns the same tip,
        /// and any integer (including negatives) wraps safely.
        /// </summary>
        public static string Pick(int seed)
        {
            if (Count == 0)
            {
                return string.Empty;
            }

            int index = seed % Count;
            if (index < 0)
            {
                index += Count;
            }

            return UiStrings.Tips[index];
        }

        /// <summary>True when a tip is present and fits the loading row.</summary>
        public static bool IsValid(string tip)
        {
            return !string.IsNullOrWhiteSpace(tip) && tip.Length <= MaxLength;
        }
    }
}

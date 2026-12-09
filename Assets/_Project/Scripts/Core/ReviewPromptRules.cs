namespace ZooChaos.Core
{
    /// <summary>
    /// Neutral, one-time review prompt rules. The prompt appears only after a
    /// three-star clear of level 3, never in Daily Challenge runs, and never
    /// changes rewards, progression, or star thresholds.
    /// </summary>
    public static class ReviewPromptRules
    {
        /// <summary>Zero-based index of level 3.</summary>
        public const int TargetLevelIndex = 2;

        public const string StoreUrl =
            "https://play.google.com/store/apps/details?id=com.zoochaos.monkeyprank";

        /// <summary>
        /// True only for the first eligible three-star level-3 win. The caller
        /// records the prompt as shown when the card is actually displayed.
        /// </summary>
        public static bool ShouldOffer(int levelIndex, int stars, bool alreadyShown, bool dailyRun)
        {
            return !alreadyShown &&
                   !dailyRun &&
                   levelIndex == TargetLevelIndex &&
                   stars >= 3;
        }
    }
}

namespace ZooChaos.UI
{
    /// <summary>
    /// One source of truth for player-facing UI copy. This is deliberately
    /// English-only for now; a future localization pass can swap the source
    /// without hunting through screen builders.
    /// </summary>
    public static class UiStrings
    {
        // Brand
        public const string Brand = "MONKEY PRANK";
        public const string BrandSubtitle = "IN THE ZOO";
        public const string BrandTagline = "IN THE ZOO  ·  CARTOON STEALTH";
        public const string Publisher = "Monkey Prank Studio";

        // Menu and shared CTAs
        public const string Play = "PLAY";
        public const string Levels = "LEVELS";
        public const string Shop = "SHOP";
        public const string HowToPlay = "HOW TO PLAY";
        public const string Settings = "SETTINGS";
        public const string Quit = "QUIT";
        public const string Back = "BACK";
        public const string Continue = "CONTINUE";
        public const string StartAdventure = "START ADVENTURE";
        public const string Cancel = "CANCEL";
        public const string Retry = "TRY AGAIN";
        public const string NextLevel = "NEXT LEVEL";
        public const string Replay = "REPLAY";
        public const string MainMenu = "MAIN MENU";
        public const string Claim = "CLAIM";
        public const string DoubleCoins = "DOUBLE COINS";
        public const string Selected = "SELECTED";
        public const string NextUnlock = "NEXT UNLOCK";
        public const string AllSkinsOwned = "ALL SKINS OWNED";
        public const string QuitGame = "QUIT GAME";
        public const string AllLevelsUnlocked = "ALL LEVELS UNLOCKED";

        // Screen titles
        public const string SelectLevel = "SELECT A LEVEL";
        public const string ShopTitle = "MONKEY SHOP";
        public const string SettingsTitle = "SETTINGS";
        public const string HowToPlayTitle = "HOW TO PLAY";
        public const string HowToPlaySubtitle = "TOUCH CONTROLS  ·  MOBILE PLAY";
        public const string DailyChallenge = "DAILY CHALLENGE";

        // Loading screen
        public const string GettingReady = "GETTING READY";
        public const string TipLabel = "TIP";

        // Quit confirm
        public const string QuitTitle = "QUIT GAME?";
        public const string QuitBody = "Your progress is saved.\nLeave the zoo?";
        public const string QuitConfirm = "QUIT";

        // Results and pause
        public const string WinTitle = "NICE PRANK!";
        public const string LoseTitle = "BUSTED!";
        public const string PausedTitle = "PAUSED";

        // Neutral, one-time review prompt
        public const string ReviewTitle = "ENJOYING THE PRANKS?";
        public const string ReviewBody =
            "A quick store rating helps other players find the zoo. No reward, no pressure.";
        public const string ReviewRate = "RATE THE GAME";
        public const string ReviewLater = "NOT NOW";

        // HUD labels
        public const string Mission = "MISSION";
        public const string Chaos = "CHAOS";
        public const string Stars = "STARS";
        public const string Coins = "COINS";
        public const string GoldenBananas = "GOLDEN BANANAS";
        public const string Mastered = "MASTERED";

        /// <summary>Short, child-friendly loading and menu tips.</summary>
        public static readonly string[] Tips =
        {
            "Sneak past keepers by staying out of their vision cone.",
            "Chain nearby pranks for a bigger chaos combo.",
            "Collect the Golden Banana in every level for mastery.",
            "Tap the daily challenge for a fresh offline run.",
            "Throw a ball to pull a keeper away from your path.",
            "Hold sneak to crouch behind planters and benches.",
            "Fill the chaos meter before the timer runs out.",
            "Three stars means you pranked the whole zoo."
        };

        /// <summary>Deterministic, wrap-safe tip lookup.</summary>
        public static string Tip(int index)
        {
            if (Tips.Length == 0)
            {
                return string.Empty;
            }

            int wrapped = index % Tips.Length;
            if (wrapped < 0)
            {
                wrapped += Tips.Length;
            }

            return Tips[wrapped];
        }

        public static string StarsProgress(int current, int max)
        {
            return "STARS " + current + "/" + max;
        }

        public static string CoinsProgress(int coins)
        {
            return coins.ToString();
        }

        public static string LevelNumber(int level)
        {
            return "LEVEL " + level;
        }

        public static string VersionLabel(string version)
        {
            return "Offline  ·  v" + version;
        }

        /// <summary>Footer line for the recomposed menu.</summary>
        public static string MenuFooter(string version)
        {
            return "OFFLINE  /  v" + version;
        }

        /// <summary>Continue-card title such as "LEVEL 3  /  ENTRANCE MAYHEM".</summary>
        public static string ContinueTitle(int level, string displayName)
        {
            string name = string.IsNullOrEmpty(displayName) ? "NEXT LEVEL" : displayName.ToUpperInvariant();
            return "LEVEL " + level + "  /  " + name;
        }

        /// <summary>Compact next-unlock line for the continue card.</summary>
        public static string NextUnlockLine(int currentLevel, int nextLevel, bool allUnlocked)
        {
            return allUnlocked
                ? AllLevelsUnlocked
                : "FINISH LEVEL " + currentLevel + " TO UNLOCK LEVEL " + nextLevel;
        }
    }
}

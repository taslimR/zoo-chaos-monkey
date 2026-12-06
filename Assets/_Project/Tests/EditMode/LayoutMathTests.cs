using NUnit.Framework;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the responsive HUD math at the three aspect ratios that matter:
    /// 16:9 phones, 20:9 tall phones, and 4:3 tablets.
    /// </summary>
    public sealed class LayoutMathTests
    {
        private const float SixteenNine = 16f / 9f;
        private const float TwentyNine = 20f / 9f;
        private const float FourThree = 4f / 3f;

        [Test]
        public void PromptSitsAboveTheClusterAtSixteenNine()
        {
            float prompt = LayoutMath.PromptY(1080f, SixteenNine);

            Assert.Greater(prompt, LayoutMath.ActionClusterHeight);
            Assert.Less(prompt, 1080f * 0.45f);
        }

        [Test]
        public void PromptSitsAboveTheClusterAtTwentyNine()
        {
            float prompt = LayoutMath.PromptY(1080f, TwentyNine);
            float cluster = LayoutMath.ActionClusterHeight * LayoutMath.ActionClusterScale(2400f, 1080f);

            Assert.Greater(prompt, cluster);
        }

        [Test]
        public void PromptMovesHigherAtFourThree()
        {
            float wide = LayoutMath.PromptY(1080f, SixteenNine);
            float narrow = LayoutMath.PromptY(1080f, FourThree);
            float cluster = LayoutMath.ActionClusterHeight * LayoutMath.ActionClusterScale(1440f, 1080f);

            Assert.Greater(narrow, wide);
            Assert.Greater(narrow, cluster);
        }

        [Test]
        public void PromptScalesWithCanvasHeight()
        {
            float small = LayoutMath.PromptY(720f, SixteenNine);
            float large = LayoutMath.PromptY(1080f, SixteenNine);

            Assert.Greater(large, small);
            Assert.AreEqual(0f, LayoutMath.PromptY(0f, SixteenNine));
        }

        [Test]
        public void PromptSanitizesInvalidAndExtremeAspects()
        {
            float wide = LayoutMath.PromptY(1080f, SixteenNine);

            Assert.AreEqual(wide, LayoutMath.PromptY(1080f, 0f), 0.001f);
            Assert.AreEqual(wide, LayoutMath.PromptY(1080f, float.NaN), 0.001f);
            Assert.AreEqual(LayoutMath.PromptY(1080f, 21f / 9f), LayoutMath.PromptY(1080f, 3f), 0.001f);
        }

        [Test]
        public void ActionClusterIsFullSizeAtSixteenNine()
        {
            Assert.AreEqual(1f, LayoutMath.ActionClusterScale(1920f, 1080f), 0.001f);
        }

        [Test]
        public void ActionClusterIsHeightLimitedOnTwentyNine()
        {
            Assert.AreEqual(1f, LayoutMath.ActionClusterScale(2400f, 1080f), 0.001f);
        }

        [Test]
        public void ActionClusterShrinksAtFourThree()
        {
            float narrow = LayoutMath.ActionClusterScale(1440f, 1080f);

            Assert.Less(narrow, 1f);
            Assert.GreaterOrEqual(narrow, LayoutMath.MinActionClusterScale);
        }

        [Test]
        public void ActionClusterClampsOnSmallAndInvalidCanvases()
        {
            Assert.AreEqual(LayoutMath.MinActionClusterScale, LayoutMath.ActionClusterScale(1280f, 720f), 0.001f);
            Assert.AreEqual(1f, LayoutMath.ActionClusterScale(0f, 0f), 0.001f);
        }

        [Test]
        public void PromptWidthMatchesThePlanAtEachAspect()
        {
            Assert.AreEqual(LayoutMath.PromptWidthWide,
                LayoutMath.PromptWidth(1920f, SixteenNine), 0.001f);
            Assert.AreEqual(LayoutMath.PromptWidthWide,
                LayoutMath.PromptWidth(2400f, TwentyNine), 0.001f);
            Assert.AreEqual(LayoutMath.PromptWidthNarrow,
                LayoutMath.PromptWidth(1440f, FourThree), 0.001f);
        }

        [Test]
        public void PromptWidthNeverExceedsTheCanvas()
        {
            Assert.LessOrEqual(LayoutMath.PromptWidth(360f, FourThree), 360f);
            Assert.LessOrEqual(LayoutMath.PromptWidth(480f, SixteenNine), 480f);
            Assert.Greater(LayoutMath.PromptWidth(0f, SixteenNine), 0f);
        }

        [Test]
        public void NarrowPromptClearsTheScaledActionClusterAtFourThree()
        {
            float promptY = LayoutMath.PromptY(1080f, FourThree);
            float promptWidth = LayoutMath.PromptWidth(1440f, FourThree);
            float clusterScale = LayoutMath.ActionClusterScale(1440f, 1080f);

            Assert.Greater(promptY, LayoutMath.ActionClusterHeight * clusterScale,
                "The prompt must sit above the scaled action cluster at 4:3.");
            Assert.Less(promptWidth, LayoutMath.PromptWidthWide,
                "The prompt must narrow at 4:3 so it does not reach the action cluster.");
        }

        [Test]
        public void SafeMarginMatchesThePlan()
        {
            Assert.AreEqual(48f, LayoutMath.SafeMargin(1920f), 0.001f);
            Assert.AreEqual(24f, LayoutMath.SafeMargin(720f), 0.001f);
            Assert.AreEqual(60f, LayoutMath.SafeMargin(2400f), 0.001f);
            Assert.AreEqual(0f, LayoutMath.SafeMargin(0f), 0.001f);
        }

        [Test]
        public void SafeMarginGrowsWithWidth()
        {
            Assert.Greater(LayoutMath.SafeMargin(1920f), LayoutMath.SafeMargin(1280f));
            Assert.Greater(LayoutMath.SafeMargin(2400f), LayoutMath.SafeMargin(1920f));
        }
    }
}

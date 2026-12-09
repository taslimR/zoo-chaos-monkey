using NUnit.Framework;
using UnityEngine;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>Guards the Toy Diorama palette, type scale, and spacing tokens.</summary>
    public sealed class UIThemeTests
    {
        [Test]
        public void PaletteMatchesTheArtDirection()
        {
            AssertColor("#2A241C", UITheme.Ink);
            AssertColor("#FFF6E5", UITheme.Cream);
            AssertColor("#FFFFFF", UITheme.Paper);
            AssertColor("#FFC93C", UITheme.Banana);
            AssertColor("#FF8C42", UITheme.Tangerine);
            AssertColor("#2E8B57", UITheme.Leaf);
            AssertColor("#4EA5D9", UITheme.Sky);
            AssertColor("#E64C4C", UITheme.Berry);
            AssertColor("#6B4FA0", UITheme.Grape);
            AssertColor("#8B5E3C", UITheme.Wood);
        }

        [Test]
        public void OutlineUsesInk()
        {
            Assert.AreEqual(UITheme.Ink, UITheme.Outline);
        }

        [Test]
        public void ShadowIsInkBlackAtTwentyTwoPercent()
        {
            Assert.AreEqual(26f / 255f, UITheme.Shadow.r, 0.002f);
            Assert.AreEqual(20f / 255f, UITheme.Shadow.g, 0.002f);
            Assert.AreEqual(15f / 255f, UITheme.Shadow.b, 0.002f);
            Assert.AreEqual(0.22f, UITheme.Shadow.a, 0.005f);
        }

        [Test]
        public void RadiiFollowTheShapeScale()
        {
            Assert.AreEqual(18, UITheme.RadiusSmall);
            Assert.AreEqual(24, UITheme.RadiusMedium);
            Assert.AreEqual(32, UITheme.RadiusLarge);
            Assert.Less(UITheme.RadiusSmall, UITheme.RadiusMedium);
            Assert.Less(UITheme.RadiusMedium, UITheme.RadiusLarge);
        }

        [Test]
        public void OutlineWidthsAreFourAndSix()
        {
            Assert.AreEqual(4f, UITheme.OutlineThin);
            Assert.AreEqual(6f, UITheme.OutlineThick);
        }

        [Test]
        public void FontScaleMatchesThePlan()
        {
            Assert.AreEqual(88f, UITheme.FontDisplay);
            Assert.AreEqual(56f, UITheme.FontTitle);
            Assert.AreEqual(30f, UITheme.FontBody);
            Assert.AreEqual(22f, UITheme.FontCaption);
        }

        [Test]
        public void SpacingScaleIsOrdered()
        {
            Assert.AreEqual(8f, UITheme.Space8);
            Assert.AreEqual(16f, UITheme.Space16);
            Assert.AreEqual(24f, UITheme.Space24);
            Assert.AreEqual(32f, UITheme.Space32);
            Assert.AreEqual(48f, UITheme.Space48);
            Assert.Less(UITheme.Space8, UITheme.Space16);
            Assert.Less(UITheme.Space16, UITheme.Space24);
            Assert.Less(UITheme.Space24, UITheme.Space32);
            Assert.Less(UITheme.Space32, UITheme.Space48);
        }

        [Test]
        public void MinimumTouchTargetIsNinetySix()
        {
            Assert.AreEqual(96f, UITheme.MinTouch);
            Assert.AreEqual(1080f, UITheme.ReferenceHeight);
            Assert.AreEqual(14f, UITheme.MinReadableFont);
        }

        [Test]
        public void ColorHelpersClampAndPreserveAlpha()
        {
            Color faded = UITheme.WithAlpha(UITheme.Banana, 0.4f);
            Assert.AreEqual(0.4f, faded.a, 0.001f);
            Assert.AreEqual(UITheme.Banana.r, faded.r, 0.001f);

            Color clamped = UITheme.WithAlpha(UITheme.Banana, 2f);
            Assert.AreEqual(1f, clamped.a, 0.001f);

            Color darker = UITheme.Darken(UITheme.Paper, 0.5f);
            Assert.AreEqual(0.5f, darker.r, 0.001f);
            Assert.AreEqual(1f, darker.a, 0.001f);

            Color lighter = UITheme.Lighten(UITheme.Ink, 0.5f);
            Assert.Greater(lighter.r, UITheme.Ink.r);
            Assert.AreEqual(1f, lighter.a, 0.001f);
        }

        private static void AssertColor(string html, Color actual)
        {
            Assert.IsTrue(ColorUtility.TryParseHtmlString(html, out Color expected), html);
            Assert.AreEqual(expected.r, actual.r, 0.002f, html + " red");
            Assert.AreEqual(expected.g, actual.g, 0.002f, html + " green");
            Assert.AreEqual(expected.b, actual.b, 0.002f, html + " blue");
            Assert.AreEqual(1f, actual.a, 0.002f, html + " alpha");
        }
    }
}

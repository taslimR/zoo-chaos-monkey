using System.Collections.Generic;
using NUnit.Framework;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>Guards the shared player-facing copy source.</summary>
    public sealed class UiStringsTests
    {
        [Test]
        public void BrandAndCoreCallsToActionArePresent()
        {
            Assert.IsNotEmpty(UiStrings.Brand);
            Assert.IsNotEmpty(UiStrings.BrandSubtitle);
            Assert.IsNotEmpty(UiStrings.Play);
            Assert.IsNotEmpty(UiStrings.Levels);
            Assert.IsNotEmpty(UiStrings.Shop);
            Assert.IsNotEmpty(UiStrings.HowToPlay);
            Assert.IsNotEmpty(UiStrings.Settings);
            Assert.IsNotEmpty(UiStrings.Back);
        }

        [Test]
        public void QuitConfirmCopyIsComplete()
        {
            Assert.IsNotEmpty(UiStrings.QuitTitle);
            Assert.IsNotEmpty(UiStrings.QuitBody);
            Assert.IsNotEmpty(UiStrings.QuitConfirm);
            Assert.IsNotEmpty(UiStrings.Cancel);
        }

        [Test]
        public void TipsAreUniqueAndChildFriendlyLength()
        {
            var seen = new HashSet<string>();
            Assert.AreEqual(8, UiStrings.Tips.Length);

            foreach (string tip in UiStrings.Tips)
            {
                Assert.IsNotEmpty(tip);
                Assert.LessOrEqual(tip.Length, 90, tip);
                Assert.IsTrue(seen.Add(tip), "Duplicate tip: " + tip);
            }
        }

        [Test]
        public void TipLookupWrapsBothDirections()
        {
            Assert.AreEqual(UiStrings.Tips[0], UiStrings.Tip(0));
            Assert.AreEqual(UiStrings.Tips[1], UiStrings.Tip(1));
            Assert.AreEqual(UiStrings.Tips[0], UiStrings.Tip(UiStrings.Tips.Length));
            Assert.AreEqual(UiStrings.Tips[UiStrings.Tips.Length - 1], UiStrings.Tip(-1));
        }

        [Test]
        public void FormattingHelpersStayConsistent()
        {
            Assert.AreEqual("STARS 3/9", UiStrings.StarsProgress(3, 9));
            Assert.AreEqual("LEVEL 3", UiStrings.LevelNumber(3));
            Assert.AreEqual("Offline  ·  v1.1.0", UiStrings.VersionLabel("1.1.0"));
            Assert.AreEqual("192", UiStrings.CoinsProgress(192));
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the loading tip pool: eight unique, short, child-friendly lines
    /// and a deterministic selector that wraps safely.
    /// </summary>
    public sealed class LoadingTipsTests
    {
        [Test]
        public void HasEightTips()
        {
            Assert.AreEqual(8, LoadingTips.Count);
        }

        [Test]
        public void TipsAreUniqueShortAndChildFriendly()
        {
            var seen = new HashSet<string>();
            for (int i = 0; i < LoadingTips.Count; i++)
            {
                string tip = LoadingTips.Pick(i);
                Assert.IsTrue(LoadingTips.IsValid(tip), tip);
                Assert.LessOrEqual(tip.Length, LoadingTips.MaxLength, tip);
                Assert.IsTrue(seen.Add(tip), "Duplicate loading tip: " + tip);
            }
        }

        [Test]
        public void PickIsDeterministic()
        {
            for (int i = 0; i < LoadingTips.Count; i++)
            {
                Assert.AreEqual(LoadingTips.Pick(i), LoadingTips.Pick(i));
            }
        }

        [Test]
        public void PickWrapsForPositiveAndNegativeSeeds()
        {
            Assert.AreEqual(LoadingTips.Pick(0), LoadingTips.Pick(LoadingTips.Count));
            Assert.AreEqual(LoadingTips.Pick(0), LoadingTips.Pick(LoadingTips.Count * 3));
            Assert.AreEqual(LoadingTips.Pick(LoadingTips.Count - 1), LoadingTips.Pick(-1));
            Assert.AreEqual(LoadingTips.Pick(1), LoadingTips.Pick(-(LoadingTips.Count - 1)));
        }

        [Test]
        public void PickHandlesExtremeSeedsWithoutThrowing()
        {
            Assert.IsTrue(LoadingTips.IsValid(LoadingTips.Pick(int.MinValue)));
            Assert.IsTrue(LoadingTips.IsValid(LoadingTips.Pick(int.MaxValue)));
        }

        [Test]
        public void IsValidRejectsBlankAndOverlongTips()
        {
            Assert.IsFalse(LoadingTips.IsValid(null));
            Assert.IsFalse(LoadingTips.IsValid(string.Empty));
            Assert.IsFalse(LoadingTips.IsValid("   "));
            Assert.IsFalse(LoadingTips.IsValid(new string('a', LoadingTips.MaxLength + 1)));
            Assert.IsTrue(LoadingTips.IsValid(new string('a', LoadingTips.MaxLength)));
        }
    }
}

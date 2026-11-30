using NUnit.Framework;
using UnityEngine;
using ZooChaos.Levels.Mechanics;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Pure rules coverage for the Petting Zoo goat thief: steal clamp, startup
    /// and cooldown gates, hidden-player checks, and the prank drop radius.
    /// </summary>
    public sealed class GoatThiefRulesTests
    {
        private const float ReadyTime = GoatThiefRules.StartupDelaySeconds + 1f;

        [Test]
        public void StealAmountClampsToWalletAndEightCoinCap()
        {
            Assert.AreEqual(0, GoatThiefRules.StealAmount(-12));
            Assert.AreEqual(0, GoatThiefRules.StealAmount(0));
            Assert.AreEqual(3, GoatThiefRules.StealAmount(3));
            Assert.AreEqual(GoatThiefRules.MaxStealCoins, GoatThiefRules.StealAmount(8));
            Assert.AreEqual(GoatThiefRules.MaxStealCoins, GoatThiefRules.StealAmount(9));
            Assert.AreEqual(GoatThiefRules.MaxStealCoins, GoatThiefRules.StealAmount(999));
        }

        [Test]
        public void TheftIsDisabledForTheFirstFiveSeconds()
        {
            Assert.IsFalse(GoatThiefRules.CanSteal(false, false, 0f, 0f, 1f, 20));
            Assert.IsFalse(GoatThiefRules.CanSteal(false, false,
                GoatThiefRules.StartupDelaySeconds - 0.01f, 0f, 1f, 20));
            Assert.IsTrue(GoatThiefRules.CanSteal(false, false,
                GoatThiefRules.StartupDelaySeconds, 0f, 1f, 20));
        }

        [Test]
        public void TheftRespectsTheTwelveSecondCooldown()
        {
            Assert.IsFalse(GoatThiefRules.CanSteal(false, false, ReadyTime,
                GoatThiefRules.StealCooldownSeconds, 1f, 20));
            Assert.IsFalse(GoatThiefRules.CanSteal(false, false, ReadyTime, 0.01f, 1f, 20));
            Assert.IsTrue(GoatThiefRules.CanSteal(false, false, ReadyTime, 0f, 1f, 20));
        }

        [Test]
        public void HiddenPlayerCannotBeNoticedOrRobbed()
        {
            Assert.IsFalse(GoatThiefRules.CanNoticePlayer(true, false, ReadyTime, 0f, 2f));
            Assert.IsFalse(GoatThiefRules.CanSteal(true, false, ReadyTime, 0f, 1f, 20));

            Assert.IsTrue(GoatThiefRules.CanNoticePlayer(false, false, ReadyTime, 0f, 2f));
            Assert.IsTrue(GoatThiefRules.CanSteal(false, false, ReadyTime, 0f, 1f, 20));
        }

        [Test]
        public void TutorialDisablesTheft()
        {
            Assert.IsFalse(GoatThiefRules.CanNoticePlayer(false, true, ReadyTime, 0f, 1f));
            Assert.IsFalse(GoatThiefRules.CanSteal(false, true, ReadyTime, 0f, 1f, 20));
        }

        [Test]
        public void NoticeAndContactRangesMatchTheDesign()
        {
            Assert.IsTrue(GoatThiefRules.CanNoticePlayer(false, false, ReadyTime, 0f,
                GoatThiefRules.NoticeRadius));
            Assert.IsFalse(GoatThiefRules.CanNoticePlayer(false, false, ReadyTime, 0f,
                GoatThiefRules.NoticeRadius + 0.01f));

            Assert.IsTrue(GoatThiefRules.CanSteal(false, false, ReadyTime, 0f,
                GoatThiefRules.StealRadius, 20));
            Assert.IsFalse(GoatThiefRules.CanSteal(false, false, ReadyTime, 0f,
                GoatThiefRules.StealRadius + 0.01f, 20));
        }

        [Test]
        public void EmptyWalletBlocksTheft()
        {
            Assert.IsFalse(GoatThiefRules.CanSteal(false, false, ReadyTime, 0f, 1f, 0));
            Assert.IsFalse(GoatThiefRules.CanSteal(false, false, ReadyTime, 0f, 1f, -4));
        }

        [Test]
        public void PranksInsideFourMetresMakeTheGoatDropCoins()
        {
            Assert.IsTrue(GoatThiefRules.CanDropCoins(GoatThiefRules.DropRadius));
            Assert.IsTrue(GoatThiefRules.CanDropCoins(1.5f));
            Assert.IsFalse(GoatThiefRules.CanDropCoins(GoatThiefRules.DropRadius + 0.01f));
        }

        [Test]
        public void PlanarDistanceIgnoresHeight()
        {
            Assert.AreEqual(3f, GoatThiefRules.PlanarDistance(
                new Vector3(0f, 50f, 0f), new Vector3(3f, -5f, 0f)), 0.0001f);
        }
    }
}

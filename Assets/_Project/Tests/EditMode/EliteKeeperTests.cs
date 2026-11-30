using NUnit.Framework;
using ZooChaos.AI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Pure coverage for the zone-finale Head Keeper: the appended role value,
    /// elite vision/patrol multipliers, whistle alerts, and the distraction
    /// transition that clears suspicion for the full four-second stun.
    /// </summary>
    public sealed class EliteKeeperTests
    {
        [Test]
        public void HeadKeeperAppendsWithoutReorderingExistingRoles()
        {
            Assert.AreEqual(0, (int)NpcRole.Keeper);
            Assert.AreEqual(1, (int)NpcRole.Visitor);
            Assert.AreEqual(2, (int)NpcRole.HeadKeeper);
            Assert.IsTrue(EliteKeeperRules.IsElite(NpcRole.HeadKeeper));
            Assert.IsFalse(EliteKeeperRules.IsElite(NpcRole.Keeper));
            Assert.IsFalse(EliteKeeperRules.IsElite(NpcRole.Visitor));
        }

        [Test]
        public void EliteConfigMultipliesVisionAndPatrolSpeed()
        {
            Assert.AreEqual(12.15f, EliteKeeperRules.VisionRange(NpcRole.HeadKeeper, 9f), 0.0001f);
            Assert.AreEqual(1.44f, EliteKeeperRules.PatrolSpeed(NpcRole.HeadKeeper, 1.8f), 0.0001f);

            Assert.AreEqual(9f, EliteKeeperRules.VisionRange(NpcRole.Keeper, 9f), 0.0001f);
            Assert.AreEqual(1.8f, EliteKeeperRules.PatrolSpeed(NpcRole.Keeper, 1.8f), 0.0001f);
        }

        [Test]
        public void EliteDistractionAndWhistleRadiiMatchTheDesign()
        {
            Assert.AreEqual(12f, EliteKeeperRules.WhistleAlertRadius, 0.0001f);
            Assert.AreEqual(3f, EliteKeeperRules.DistractRadius, 0.0001f);
            Assert.AreEqual(4f, EliteKeeperRules.DistractSeconds, 0.0001f);
            Assert.Greater(EliteKeeperRules.WhistleSuspicion, 0.35f);
        }

        [Test]
        public void HeadKeeperUsesKeeperChaseRules()
        {
            NpcBrain brain = new NpcBrain(NpcRole.HeadKeeper)
            {
                SuspicionGain = 10f,
                SuspicionDecay = 0f
            };

            brain.Tick(0.05f, true, false, 6f);
            Assert.AreEqual(NpcState.Suspicious, brain.State);

            brain.Tick(0.1f, true, false, 6f);
            Assert.AreEqual(NpcState.Chase, brain.State);
        }

        [Test]
        public void WhistleAlertRaisesPatrollingKeeperSuspicion()
        {
            NpcBrain keeper = new NpcBrain(NpcRole.Keeper);
            keeper.Alert(EliteKeeperRules.WhistleSuspicion);

            Assert.AreEqual(NpcState.Suspicious, keeper.State);
            Assert.GreaterOrEqual(keeper.Suspicion, EliteKeeperRules.WhistleSuspicion - 0.0001f);
        }

        [Test]
        public void DistractionStunsHeadKeeperForFourSecondsThenReturns()
        {
            NpcBrain brain = new NpcBrain(NpcRole.HeadKeeper)
            {
                SuspicionGain = 10f,
                SuspicionDecay = 0f
            };
            brain.Tick(0.2f, true, false, 5f);
            Assert.AreEqual(NpcState.Chase, brain.State);

            brain.Distract(EliteKeeperRules.DistractSeconds);
            Assert.AreEqual(NpcState.Reacting, brain.State);
            Assert.AreEqual(0f, brain.Suspicion, 0.0001f);

            brain.Tick(EliteKeeperRules.DistractSeconds - 0.1f, false, false, 9f);
            Assert.AreEqual(NpcState.Reacting, brain.State);

            brain.Tick(0.2f, false, false, 9f);
            Assert.AreEqual(NpcState.Return, brain.State);
        }
    }
}

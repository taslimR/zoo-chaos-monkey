using NUnit.Framework;
using ZooChaos.AI;
using ZooChaos.Pranks;

namespace ZooChaos.Tests.EditMode
{
    public sealed class NpcBrainTests
    {
        private static NpcBrain CreateKeeper()
        {
            return new NpcBrain(NpcRole.Keeper)
            {
                SuspicionGain = 10f,
                SuspicionDecay = 0f,
                ReactionSeconds = 1f,
                CatchDistance = 1.25f
            };
        }

        [Test]
        public void StartsPatrollingWithNoSuspicion()
        {
            NpcBrain brain = new NpcBrain(NpcRole.Keeper);
            Assert.AreEqual(NpcState.Patrol, brain.State);
            Assert.AreEqual(0f, brain.Suspicion, 0.0001f);
            Assert.IsFalse(brain.ConsumeCatch());
        }

        [Test]
        public void SeeingPlayerRaisesSuspicionIntoWaryState()
        {
            NpcBrain brain = new NpcBrain(NpcRole.Keeper) { SuspicionGain = 1.35f };
            brain.Tick(0.3f, true, false, 5f);

            Assert.GreaterOrEqual(brain.Suspicion, 0.35f);
            Assert.AreEqual(NpcState.Suspicious, brain.State);
            Assert.IsTrue(brain.CanSee);
            Assert.AreEqual(5f, brain.Distance, 0.0001f);
        }

        [Test]
        public void FullSuspicionStartsChase()
        {
            NpcBrain brain = CreateKeeper();
            brain.Tick(0.05f, true, false, 6f);
            Assert.AreEqual(NpcState.Suspicious, brain.State);

            brain.Tick(0.1f, true, false, 6f);
            Assert.AreEqual(NpcState.Chase, brain.State);
            Assert.IsFalse(brain.ConsumeCatch());
        }

        [Test]
        public void CloseEnoughDuringChaseQueuesOneCatch()
        {
            NpcBrain brain = CreateKeeper();
            brain.Tick(0.2f, true, false, 5f);
            Assert.AreEqual(NpcState.Chase, brain.State);

            brain.Tick(0.05f, true, false, 1f);
            Assert.IsTrue(brain.ConsumeCatch());
            Assert.IsFalse(brain.ConsumeCatch());
        }

        [Test]
        public void LosingSightLongEnoughDropsChaseToSuspicious()
        {
            NpcBrain brain = CreateKeeper();
            brain.LoseSightSeconds = 0.5f;
            brain.Tick(0.2f, true, false, 5f);
            Assert.AreEqual(NpcState.Chase, brain.State);

            brain.Tick(0.7f, false, false, 5f);
            Assert.AreEqual(NpcState.Suspicious, brain.State);
        }

        [Test]
        public void VisitorFleesWhenPlayerIsNearby()
        {
            NpcBrain brain = new NpcBrain(NpcRole.Visitor) { SuspicionGain = 1f };
            brain.Tick(0.1f, true, false, 4f);
            Assert.AreEqual(NpcState.Flee, brain.State);
        }

        [Test]
        public void VisitorCalmsDownAfterLosingSight()
        {
            NpcBrain brain = new NpcBrain(NpcRole.Visitor);
            brain.Tick(0.1f, true, false, 4f);
            Assert.AreEqual(NpcState.Flee, brain.State);

            brain.Tick(2.5f, false, false, 8f);
            Assert.AreEqual(NpcState.Return, brain.State);
        }

        [Test]
        public void HeardNoiseMakesPatrollingNpcSuspicious()
        {
            NpcBrain brain = new NpcBrain(NpcRole.Keeper);
            brain.Tick(0.01f, false, true, 20f);

            // The noise bumps suspicion to 0.6, then the same tick decays it slightly.
            Assert.GreaterOrEqual(brain.Suspicion, 0.59f);
            Assert.AreEqual(NpcState.Suspicious, brain.State);
        }

        [Test]
        public void HeardNoiseIsIgnoredWhileChasing()
        {
            NpcBrain brain = CreateKeeper();
            brain.Tick(0.2f, true, false, 5f);
            Assert.AreEqual(NpcState.Chase, brain.State);

            brain.HearNoise();
            Assert.AreEqual(NpcState.Chase, brain.State);
        }

        [Test]
        public void ReactingToPrankClearsSuspicionForSlip()
        {
            NpcBrain brain = CreateKeeper();
            brain.Tick(0.2f, true, false, 5f);

            brain.React(NpcReactionType.Slip, 0.5f);
            Assert.AreEqual(NpcState.Reacting, brain.State);
            Assert.AreEqual(0f, brain.Suspicion, 0.0001f);
        }

        [Test]
        public void KeeperReturnsAfterFinishingReaction()
        {
            NpcBrain brain = CreateKeeper();
            brain.React(NpcReactionType.Soaked, 0.4f);
            brain.Tick(0.5f, false, false, 9f);

            Assert.AreEqual(NpcState.Return, brain.State);
        }

        [Test]
        public void ArrivingAtRoutePointEndsReturnTrip()
        {
            NpcBrain brain = new NpcBrain(NpcRole.Visitor);
            brain.Tick(0.1f, true, false, 4f);
            brain.Tick(2.5f, false, false, 8f);
            Assert.AreEqual(NpcState.Return, brain.State);

            brain.ArrivedAtRoutePoint();
            Assert.AreEqual(NpcState.Patrol, brain.State);
        }

        [Test]
        public void ZeroDeltaTickIsIgnored()
        {
            NpcBrain brain = CreateKeeper();
            brain.Tick(0f, true, false, 1f);

            Assert.AreEqual(0f, brain.Suspicion, 0.0001f);
            Assert.AreEqual(NpcState.Patrol, brain.State);
        }

        [Test]
        public void ResetReturnsToCleanPatrol()
        {
            NpcBrain brain = CreateKeeper();
            brain.Tick(0.2f, true, false, 1f);
            brain.ConsumeCatch();

            brain.Reset();
            Assert.AreEqual(NpcState.Patrol, brain.State);
            Assert.AreEqual(0f, brain.Suspicion, 0.0001f);
            Assert.AreEqual(0f, brain.StateTime, 0.0001f);
            Assert.IsFalse(brain.ConsumeCatch());
        }
    }
}

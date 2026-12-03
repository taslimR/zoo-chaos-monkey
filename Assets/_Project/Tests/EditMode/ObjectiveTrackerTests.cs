using NUnit.Framework;
using ZooChaos.Levels;
using ZooChaos.Pranks;

namespace ZooChaos.Tests.EditMode
{
    public sealed class ObjectiveTrackerTests
    {
        private static ObjectiveTracker CreateTracker()
        {
            ObjectiveTracker tracker = new ObjectiveTracker();
            tracker.Setup(3, 100, PrankType.SignSwap, false, 1, 0);
            return tracker;
        }

        [Test]
        public void SetupClampsToSaneMinimums()
        {
            ObjectiveTracker tracker = new ObjectiveTracker();
            tracker.Setup(0, 0, PrankType.BananaPeel, true, 0, -3);

            Assert.AreEqual(1, tracker.TargetPranks);
            Assert.AreEqual(1, tracker.RequiredChaos);
            Assert.AreEqual(1, tracker.FocusTarget);
            Assert.AreEqual(0, tracker.CollectTarget);
        }

        [Test]
        public void PrankCountAndChaosAccumulate()
        {
            ObjectiveTracker tracker = CreateTracker();
            tracker.RegisterPrank(PrankType.SignSwap, 20);
            tracker.RegisterPrank(PrankType.BananaPeel, 30);

            Assert.AreEqual(2, tracker.Pranks);
            Assert.AreEqual(50, tracker.Chaos);
            Assert.IsFalse(tracker.PranksDone);
        }

        [Test]
        public void FocusPranksOnlyCountMatchingType()
        {
            ObjectiveTracker tracker = new ObjectiveTracker();
            tracker.Setup(5, 100, PrankType.FakeSnake, true, 2, 0);

            tracker.RegisterPrank(PrankType.FakeSnake, 10);
            tracker.RegisterPrank(PrankType.BananaPeel, 10);

            Assert.AreEqual(2, tracker.Pranks);
            Assert.AreEqual(1, tracker.FocusPranks);
            Assert.IsFalse(tracker.FocusDone);
        }

        [Test]
        public void CompletionNeedsEveryRequirement()
        {
            ObjectiveTracker tracker = CreateTracker();
            tracker.RegisterPrank(PrankType.SignSwap, 40);
            tracker.RegisterPrank(PrankType.SignSwap, 40);
            tracker.RegisterPrank(PrankType.SignSwap, 40);

            Assert.IsTrue(tracker.PranksDone);
            Assert.IsTrue(tracker.ChaosDone);
            Assert.IsTrue(tracker.IsComplete);
        }

        [Test]
        public void CollectTargetBlocksCompletion()
        {
            ObjectiveTracker tracker = new ObjectiveTracker();
            tracker.Setup(2, 20, PrankType.SignSwap, false, 1, 5);
            tracker.RegisterPrank(PrankType.SignSwap, 20);
            tracker.RegisterPrank(PrankType.SignSwap, 10);

            Assert.IsFalse(tracker.IsComplete);
            tracker.RegisterCollect(5);
            Assert.IsTrue(tracker.IsComplete);
        }

        [Test]
        public void SyncChaosOnlyMovesForward()
        {
            ObjectiveTracker tracker = CreateTracker();
            tracker.SyncChaos(60);
            tracker.SyncChaos(20);
            Assert.AreEqual(60, tracker.Chaos);
        }

        [Test]
        public void ProgressMovesGraduallyBeforeCompletion()
        {
            ObjectiveTracker tracker = CreateTracker();
            Assert.AreEqual(0f, tracker.Progress01, 0.0001f);

            tracker.RegisterPrank(PrankType.SignSwap, 50);
            float partial = tracker.Progress01;
            Assert.Greater(partial, 0f);
            Assert.Less(partial, 1f);
        }

        [Test]
        public void ProgressReachesOneWhenComplete()
        {
            ObjectiveTracker tracker = CreateTracker();
            tracker.RegisterPrank(PrankType.SignSwap, 100);
            tracker.RegisterPrank(PrankType.SignSwap, 10);
            tracker.RegisterPrank(PrankType.SignSwap, 10);

            Assert.AreEqual(1f, tracker.Progress01, 0.0001f);
        }

        [Test]
        public void SummaryMentionsFocusPrankWhenRequired()
        {
            ObjectiveTracker tracker = new ObjectiveTracker();
            tracker.Setup(4, 100, PrankType.NoiseMaker, true, 2, 0);
            tracker.RegisterPrank(PrankType.NoiseMaker, 10);

            StringAssert.Contains("NoiseMaker", tracker.Summary());
        }
    }
}

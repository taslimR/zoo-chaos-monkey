using NUnit.Framework;
using ZooChaos.Pranks;

namespace ZooChaos.Tests.EditMode
{
    public sealed class ChaosMeterTests
    {
        [Test]
        public void ResetClampsRequiredToOne()
        {
            ChaosMeter meter = new ChaosMeter();
            meter.Reset(-5f);
            Assert.AreEqual(1f, meter.Required, 0.0001f);
            Assert.AreEqual(0f, meter.Value, 0.0001f);
        }

        [Test]
        public void AddRaisesScoreAndNormalisedValue()
        {
            ChaosMeter meter = new ChaosMeter();
            meter.Reset(100f);
            meter.Add(25f);
            Assert.AreEqual(25, meter.Score);
            Assert.AreEqual(0.25f, meter.Normalized, 0.0001f);
        }

        [Test]
        public void AddIgnoresNonPositiveAmounts()
        {
            ChaosMeter meter = new ChaosMeter();
            meter.Reset(100f);
            meter.Add(0f);
            meter.Add(-40f);
            Assert.AreEqual(0f, meter.Value, 0.0001f);
        }

        [Test]
        public void DecayReducesButNeverGoesNegative()
        {
            ChaosMeter meter = new ChaosMeter { DecayPerSecond = 10f };
            meter.Reset(100f);
            meter.Add(12f);
            meter.Tick(5f);
            Assert.AreEqual(0f, meter.Value, 0.0001f);
        }

        [Test]
        public void PenaltyCannotDropBelowZero()
        {
            ChaosMeter meter = new ChaosMeter();
            meter.Reset(100f);
            meter.Add(10f);
            meter.Penalty(50f);
            Assert.AreEqual(0f, meter.Value, 0.0001f);
        }

        [Test]
        public void CompletesWhenRequiredReached()
        {
            ChaosMeter meter = new ChaosMeter();
            meter.Reset(80f);
            meter.Add(80f);
            Assert.IsTrue(meter.IsComplete);
        }

        [Test]
        public void StarsNeedFlawlessForThree()
        {
            ChaosMeter meter = new ChaosMeter();
            meter.Reset(300f);
            meter.Add(220f);

            Assert.AreEqual(3, meter.Stars(120, 200, true));
            Assert.AreEqual(2, meter.Stars(120, 200, false));
        }

        [Test]
        public void StarsFallBackToOneBelowTwoStarScore()
        {
            ChaosMeter meter = new ChaosMeter();
            meter.Reset(300f);
            meter.Add(40f);
            Assert.AreEqual(1, meter.Stars(120, 200, true));
        }
    }
}

using NUnit.Framework;
using ZooChaos.Pranks;

namespace ZooChaos.Tests.EditMode
{
    public sealed class ComboSystemTests
    {
        [Test]
        public void FirstPrankHasNoBonus()
        {
            ComboSystem combo = new ComboSystem();
            Assert.AreEqual(1f, combo.Register(), 0.0001f);
            Assert.AreEqual(1, combo.Chain);
        }

        [Test]
        public void ChainedPranksAddStepPerLink()
        {
            ComboSystem combo = new ComboSystem { Step = 0.25f, MaxMultiplier = 4f };
            combo.Register();
            Assert.AreEqual(1.25f, combo.Register(), 0.0001f);
            Assert.AreEqual(1.5f, combo.Register(), 0.0001f);
        }

        [Test]
        public void MultiplierIsCapped()
        {
            ComboSystem combo = new ComboSystem { Step = 1f, MaxMultiplier = 2.5f };
            for (int i = 0; i < 10; i++)
            {
                combo.Register();
            }

            Assert.AreEqual(2.5f, combo.Multiplier, 0.0001f);
        }

        [Test]
        public void WindowExpiryResetsChain()
        {
            ComboSystem combo = new ComboSystem { Window = 2f };
            combo.Register();
            combo.Register();
            Assert.AreEqual(2, combo.Chain);

            combo.Tick(2.5f);
            Assert.AreEqual(0, combo.Chain);
            Assert.AreEqual(1f, combo.Register(), 0.0001f);
        }

        [Test]
        public void TickInsideWindowKeepsChain()
        {
            ComboSystem combo = new ComboSystem { Window = 2f };
            combo.Register();
            combo.Tick(1f);
            Assert.AreEqual(1, combo.Chain);
            Assert.Greater(combo.Remaining, 0f);
        }

        [Test]
        public void ResetClearsChain()
        {
            ComboSystem combo = new ComboSystem();
            combo.Register();
            combo.Reset();
            Assert.AreEqual(0, combo.Chain);
            Assert.AreEqual(0, combo.PeakChain);
            Assert.AreEqual(0f, combo.Remaining);
        }

        [Test]
        public void PeakChainRemembersTheLongestChain()
        {
            ComboSystem combo = new ComboSystem { Window = 2f };
            combo.Register();
            combo.Register();
            combo.Register();
            Assert.AreEqual(3, combo.PeakChain);

            combo.Tick(3f);
            Assert.AreEqual(0, combo.Chain);
            Assert.AreEqual(3, combo.PeakChain, "Expiry must not erase the run's best chain.");

            combo.Register();
            Assert.AreEqual(3, combo.PeakChain);
            combo.Reset();
            Assert.AreEqual(0, combo.PeakChain);
        }
    }
}

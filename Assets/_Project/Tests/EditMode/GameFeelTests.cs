using NUnit.Framework;
using UnityEngine;
using ZooChaos.Audio;
using ZooChaos.Player;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Pure maths behind the procedural game-feel pass: camera trauma response
    /// and the chaos-driven music layer.
    /// </summary>
    public sealed class GameFeelTests
    {
        [Test]
        public void TraumaAccumulatesAndClampsToFull()
        {
            Assert.AreEqual(0.4f, ThirdPersonCamera.AccumulateTrauma(0.25f, 0.15f), 0.0001f);
            Assert.AreEqual(1f, ThirdPersonCamera.AccumulateTrauma(0.8f, 0.5f), 0.0001f);
            Assert.AreEqual(1f, ThirdPersonCamera.AccumulateTrauma(1f, 1f), 0.0001f);
        }

        [Test]
        public void TraumaIgnoresNegativeInput()
        {
            Assert.AreEqual(0.3f, ThirdPersonCamera.AccumulateTrauma(0.3f, -0.5f), 0.0001f);
            Assert.AreEqual(0f, ThirdPersonCamera.AccumulateTrauma(-0.4f, 0f), 0.0001f);
        }

        [Test]
        public void TraumaDecaysAtTheConfiguredRate()
        {
            float decayed = ThirdPersonCamera.DecayTrauma(0.8f, 0.25f);
            Assert.AreEqual(0.4f, decayed, 0.0001f);
        }

        [Test]
        public void TraumaDecayScalesWithDeltaTimeAndStopsAtZero()
        {
            Assert.AreEqual(0.6f, ThirdPersonCamera.DecayTrauma(0.68f, 0.05f), 0.0001f);
            Assert.AreEqual(0f, ThirdPersonCamera.DecayTrauma(0.05f, 1f), 0.0001f);
            Assert.AreEqual(0f, ThirdPersonCamera.DecayTrauma(0f, 5f), 0.0001f);
        }

        [Test]
        public void ShakeStrengthIsQuadraticAndClamped()
        {
            Assert.AreEqual(0f, ThirdPersonCamera.ShakeStrength(0f), 0.0001f);
            Assert.AreEqual(0.25f, ThirdPersonCamera.ShakeStrength(0.5f), 0.0001f);
            Assert.AreEqual(1f, ThirdPersonCamera.ShakeStrength(1f), 0.0001f);
            Assert.AreEqual(1f, ThirdPersonCamera.ShakeStrength(4f), 0.0001f);
            Assert.AreEqual(0f, ThirdPersonCamera.ShakeStrength(-2f), 0.0001f);
        }

        [Test]
        public void ChaosIntensityClampsToUnitRange()
        {
            Assert.AreEqual(0f, AudioManager.ClampIntensity(-0.75f), 0.0001f);
            Assert.AreEqual(0.45f, AudioManager.ClampIntensity(0.45f), 0.0001f);
            Assert.AreEqual(1f, AudioManager.ClampIntensity(3f), 0.0001f);
            Assert.AreEqual(0f, AudioManager.ClampIntensity(float.NaN), 0.0001f);
        }
    }
}

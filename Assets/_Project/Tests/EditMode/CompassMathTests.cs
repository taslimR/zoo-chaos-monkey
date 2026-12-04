using NUnit.Framework;
using UnityEngine;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>Guards the Golden Banana bearing used to rotate the compass arrow.</summary>
    public sealed class CompassMathTests
    {
        [Test]
        public void TargetAheadIsZeroBearing()
        {
            Assert.AreEqual(0f, CompassMath.BearingDegrees(Vector3.forward, Vector3.forward), 0.001f);
        }

        [Test]
        public void TargetToTheRightIsPositive()
        {
            Assert.AreEqual(90f, CompassMath.BearingDegrees(Vector3.forward, Vector3.right), 0.001f);
        }

        [Test]
        public void TargetToTheLeftIsNegative()
        {
            Assert.AreEqual(-90f, CompassMath.BearingDegrees(Vector3.forward, Vector3.left), 0.001f);
        }

        [Test]
        public void HeightIsIgnored()
        {
            float flat = CompassMath.BearingDegrees(Vector3.forward, Vector3.right);
            float elevated = CompassMath.BearingDegrees(
                new Vector3(0f, 12f, 1f), new Vector3(1f, -7f, 0f));

            Assert.AreEqual(flat, elevated, 0.001f);
        }

        [Test]
        public void ZeroLengthVectorsReturnZero()
        {
            Assert.AreEqual(0f, CompassMath.BearingDegrees(Vector3.zero, Vector3.right));
            Assert.AreEqual(0f, CompassMath.BearingDegrees(Vector3.forward, Vector3.zero));
        }

        [Test]
        public void CloseTargetsReadRightHere()
        {
            Assert.AreEqual("RIGHT HERE", CompassMath.FormatDistance(0f));
            Assert.AreEqual("RIGHT HERE", CompassMath.FormatDistance(2.9f));
            Assert.AreEqual("RIGHT HERE", CompassMath.FormatDistance(3f));
        }

        [Test]
        public void FarTargetsReadRoundedMetres()
        {
            Assert.AreEqual("4m", CompassMath.FormatDistance(3.6f));
            Assert.AreEqual("24m", CompassMath.FormatDistance(23.6f));
            Assert.AreEqual("120m", CompassMath.FormatDistance(120f));
        }
    }
}

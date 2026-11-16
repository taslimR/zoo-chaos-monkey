using NUnit.Framework;
using UnityEngine;
using ZooChaos.AI;

namespace ZooChaos.Tests.EditMode
{
    public sealed class VisionConeTests
    {
        private static readonly Vector3 Origin = Vector3.zero;
        private static readonly Vector3 Forward = Vector3.forward;

        [Test]
        public void TargetStraightAheadIsVisible()
        {
            Assert.IsTrue(VisionCone.InView(Origin, Forward, new Vector3(0f, 0f, 5f), 9f, 68f));
        }

        [Test]
        public void TargetBehindIsNotVisible()
        {
            Assert.IsFalse(VisionCone.InView(Origin, Forward, new Vector3(0f, 0f, -5f), 9f, 68f));
        }

        [Test]
        public void TargetOutsideAngleIsNotVisible()
        {
            // 80 degrees off centre with a 68 degree cone.
            float radians = 80f * Mathf.Deg2Rad;
            Vector3 point = new Vector3(Mathf.Sin(radians) * 4f, 0f, Mathf.Cos(radians) * 4f);
            Assert.IsFalse(VisionCone.InView(Origin, Forward, point, 9f, 68f));
        }

        [Test]
        public void TargetBeyondRangeIsNotVisible()
        {
            Assert.IsFalse(VisionCone.InView(Origin, Forward, new Vector3(0f, 0f, 12f), 9f, 68f));
        }

        [Test]
        public void HeightDifferenceOutsideToleranceIsNotVisible()
        {
            Assert.IsFalse(VisionCone.InView(Origin, Forward, new Vector3(0f, 6f, 3f), 9f, 68f));
        }

        [Test]
        public void TargetOnOriginIsVisible()
        {
            Assert.IsTrue(VisionCone.InView(Origin, Forward, Vector3.zero, 9f, 68f));
        }

        [Test]
        public void DegenerateForwardStillDetects()
        {
            Assert.IsTrue(VisionCone.InView(Origin, Vector3.zero, new Vector3(0f, 0f, 2f), 9f, 68f));
        }
    }
}

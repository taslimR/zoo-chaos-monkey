using NUnit.Framework;
using UnityEngine;
using ZooChaos.Levels;
using ZooChaos.Player;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Checks the pure gait/blink/tail curves and the assembled monkey rig so the
    /// procedural character stays within the controller capsule.
    /// </summary>
    public sealed class MonkeyMotionTests
    {
        [Test]
        public void GaitAdvancesWithDistanceAndWraps()
        {
            float phase = MonkeyMotion.AdvanceGait(0f, 4f, 0.5f);
            Assert.AreEqual(4f * 0.5f * MonkeyMotion.GaitRadiansPerMetre, phase, 0.0001f);

            float wrapped = MonkeyMotion.AdvanceGait(Mathf.PI * 2f - 0.01f, 10f, 0.1f);
            Assert.GreaterOrEqual(wrapped, 0f);
            Assert.Less(wrapped, Mathf.PI * 2f);
        }

        [Test]
        public void GaitIgnoresZeroSpeedAndNegativeDeltaTime()
        {
            Assert.AreEqual(1.25f, MonkeyMotion.AdvanceGait(1.25f, 0f, 0.2f), 0.0001f);
            Assert.AreEqual(1.25f, MonkeyMotion.AdvanceGait(1.25f, 4f, -0.2f), 0.0001f);
        }

        [Test]
        public void BlinkIsShortAndPeaksAtOne()
        {
            // The pulse is centred in the blink window.
            float peak = 4.6f * 2f - 1.3f + MonkeyMotion.BlinkLength * 0.5f;
            Assert.AreEqual(1f, MonkeyMotion.Blink(peak), 0.001f);
            Assert.AreEqual(0f, MonkeyMotion.Blink(peak + MonkeyMotion.BlinkLength), 0.001f);
        }

        [Test]
        public void BodyBobIsCentredAndScalesWithGait()
        {
            Assert.AreEqual(0f, MonkeyMotion.BodyBob(1.1f, 0f), 0.0001f);

            for (int i = 0; i < 32; i++)
            {
                float bob = MonkeyMotion.BodyBob(i * 0.2f, 1f);
                Assert.GreaterOrEqual(bob, -0.0351f);
                Assert.LessOrEqual(bob, 0.0351f);
            }
        }

        [Test]
        public void TailWaveGrowsTowardTheTipAndStaysBounded()
        {
            float rootBend = Mathf.Abs(MonkeyMotion.TailSway(1.7f, 0, 1f));
            float tipBend = Mathf.Abs(MonkeyMotion.TailSway(1.7f, 6, 1f));
            Assert.Greater(tipBend, rootBend);

            for (int i = 0; i < 64; i++)
            {
                float bend = Mathf.Abs(MonkeyMotion.TailSway(i * 0.15f, 6, 1f));
                Assert.LessOrEqual(bend, (4f + 6f * 1.8f) + 0.001f);
            }
        }

        [Test]
        public void TailTubeFollowsItsPathAndTapers()
        {
            Vector3[] points =
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 0.2f, 0f),
                new Vector3(0.1f, 0.4f, 0f)
            };
            float[] radii = { 0.1f, 0.07f, 0.04f };

            Mesh mesh = ShapeKit.TubeMesh(points, radii, 8);
            Assert.Greater(mesh.vertexCount, 0);

            Bounds bounds = mesh.bounds;
            Assert.Greater(bounds.max.y, 0.39f, "The tube did not follow its path.");
            Assert.Greater(bounds.max.x, 0.1f, "The first ring has no radius.");
            Assert.GreaterOrEqual(bounds.min.x, -0.11f);
        }

        [Test]
        public void MalformedTailTubeFallsBackToASphere()
        {
            Mesh mesh = ShapeKit.TubeMesh(new[] { Vector3.zero }, new float[] { 0.1f }, 8);
            Assert.IsNotNull(mesh);
            Assert.Greater(mesh.vertexCount, 0);
        }

        [Test]
        public void BuiltMonkeyFitsTheControllerCapsule()        {
            GameObject root = new GameObject("MonkeyVisualTest");
            try
            {
                MonkeyVisual visual = root.AddComponent<MonkeyVisual>();
                visual.BuildIfNeeded();

                Assert.IsNotNull(visual.Body, "The monkey has no body.");
                Assert.IsNotNull(visual.Head, "The monkey has no head.");
                Assert.IsNotNull(visual.ArmLeft, "The monkey has no left arm.");
                Assert.IsNotNull(visual.ArmRight, "The monkey has no right arm.");
                Assert.IsNotNull(visual.LegLeft, "The monkey has no left leg.");
                Assert.IsNotNull(visual.LegRight, "The monkey has no right leg.");
                Assert.IsNotNull(visual.Tail, "The monkey has no tail.");

                Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
                Assert.Greater(renderers.Length, 40, "The detailed monkey lost most of its parts.");

                Bounds bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }

                Assert.Less(bounds.min.y, 0.12f, "The feet do not reach the ground.");
                Assert.Greater(bounds.max.y, 1.45f, "The monkey is too short.");
                Assert.Less(bounds.max.y, 1.85f, "The monkey pokes far above the controller.");
                Assert.Greater(bounds.size.x, 0.85f, "The head and ears are not wide enough.");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void AnimateAcceptsEveryMovementState()
        {
            GameObject root = new GameObject("MonkeyAnimateTest");
            try
            {
                MonkeyVisual visual = root.AddComponent<MonkeyVisual>();
                visual.BuildIfNeeded();

                Assert.DoesNotThrow(() =>
                {
                    visual.Animate(0f, true, false, false, false, 0f, false, false, 0f);
                    visual.Animate(4.4f, true, false, false, false, 0f, false, false, 0f);
                    visual.Animate(7f, false, false, false, false, 0f, false, false, 6f);
                    visual.Animate(0f, true, true, false, false, 0f, true, false, 0f);
                    visual.Animate(0f, false, false, true, false, 0f, false, false, 0f);
                    visual.Animate(0f, false, false, false, true, 0f, false, false, 0f);
                    visual.Animate(0f, true, false, false, false, 0.4f, false, false, 0f);
                    visual.Animate(0f, true, false, false, false, 0f, false, true, 0f);
                });
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}

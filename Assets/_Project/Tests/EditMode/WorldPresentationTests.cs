using NUnit.Framework;
using UnityEngine;
using ZooChaos.Levels;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Pure coverage for the entrance copy and VFX quality gates added by the
    /// world presentation pass. Both helpers are data-only so they run fast and
    /// stay independent of scene loading.
    /// </summary>
    public sealed class WorldPresentationTests
    {
        [Test]
        public void EveryWorldHasReadableEntranceCopy()
        {
            Assert.AreEqual("TODAY'S CHALLENGE", WorldPresentation.ChallengeLabel);
            Assert.AreEqual("PHOTO SPOT", WorldPresentation.PhotoSpotLabel);
            Assert.AreEqual("STAFF ONLY", WorldPresentation.StaffOnlyLabel);
            Assert.AreEqual("KEEP OUT", WorldPresentation.KeepOutLabel);

            for (int i = 0; i < WorldCatalog.Count; i++)
            {
                WorldSpec spec = WorldCatalog.GetAt(i);
                string challenge = WorldPresentation.ChallengeFor(spec);
                Assert.IsFalse(string.IsNullOrWhiteSpace(challenge), $"{spec.DisplayName} has no challenge copy.");
                Assert.AreEqual(spec.BannerText.Trim().ToUpperInvariant(), challenge);

                string title = WorldPresentation.EntranceTitle(spec.DisplayName);
                Assert.AreEqual(spec.DisplayName.Trim().ToUpperInvariant(), title);
            }
        }

        [Test]
        public void EntranceCopyFallsBackInsteadOfShowingBlanks()
        {
            Assert.AreEqual("ZOO LEVEL", WorldPresentation.EntranceTitle("  "));
            Assert.AreEqual("TOY ZOO", WorldPresentation.EntranceTitle(" toy zoo "));
        }

        [Test]
        public void ObjectiveHelpersPointFromSpawnTowardTheTarget()
        {
            Vector3 spawn = new Vector3(0f, 0.1f, -12f);

            Assert.AreEqual(0f, WorldPresentation.GroundYaw(spawn, spawn + Vector3.forward), 0.001f);
            Assert.AreEqual(90f, WorldPresentation.GroundYaw(spawn, spawn + Vector3.right), 0.001f);
            Assert.AreEqual(-90f, WorldPresentation.GroundYaw(spawn, spawn + Vector3.left), 0.001f);

            Assert.IsTrue(WorldPresentation.PointsRight(spawn, new Vector3(5f, 0f, -12f)));
            Assert.IsFalse(WorldPresentation.PointsRight(spawn, new Vector3(-5f, 0f, -12f)));
        }

        [Test]
        public void FacingYawTurnsSignsTowardTheViewer()
        {
            Vector3 viewer = new Vector3(0f, 1.65f, -17.4f);
            Assert.AreEqual(0f, WorldPresentation.FacingYaw(new Vector3(0f, 0f, -9f), viewer), 0.001f);
            Assert.AreEqual(-32.37f,
                WorldPresentation.FacingYaw(new Vector3(-5.2f, 0f, -9.2f), viewer), 0.05f);
            Assert.AreEqual(40.5f,
                WorldPresentation.FacingYaw(new Vector3(6.4f, 0f, -9.9f), viewer), 0.05f);
        }

        [Test]
        public void VfxQualityGateDisablesLowQualityAndReduceMotion()
        {
            Assert.IsFalse(WorldVfx.ShouldPlay(0, false));
            Assert.IsTrue(WorldVfx.ShouldPlay(1, false));
            Assert.IsTrue(WorldVfx.ShouldPlay(2, false));
            Assert.IsFalse(WorldVfx.ShouldPlay(2, true));
        }

        [Test]
        public void VfxBurstsStayUnderTheParticleCeiling()
        {
            Assert.LessOrEqual(WorldVfx.ConfettiBudget, WorldVfx.MaxParticles);
            Assert.LessOrEqual(WorldVfx.DustBudget, WorldVfx.MaxParticles);
            Assert.LessOrEqual(WorldVfx.SplashBudget, WorldVfx.MaxParticles);
            Assert.LessOrEqual(WorldVfx.SparkleBudget, WorldVfx.MaxParticles);
            Assert.LessOrEqual(
                WorldVfx.ConfettiBudget + WorldVfx.DustBudget + WorldVfx.SplashBudget + WorldVfx.SparkleBudget,
                WorldVfx.MaxParticles);

            Assert.AreEqual(0, WorldVfx.ClampCount(-5, WorldVfx.ConfettiBudget));
            Assert.AreEqual(WorldVfx.ConfettiBudget, WorldVfx.ClampCount(500, WorldVfx.ConfettiBudget));
            Assert.AreEqual(10, WorldVfx.ClampCount(10, 500));
        }

        [Test]
        public void ConfettiPaletteCyclesStably()
        {
            Color first = WorldVfx.ConfettiColor(0);
            Assert.AreEqual(first, WorldVfx.ConfettiColor(WorldVfx.ConfettiColorCount));
            Assert.AreNotEqual(first, WorldVfx.ConfettiColor(1));
        }

        [Test]
        public void ParticleMaterialUsesSoftTransparentTexture()
        {
            Material material = MaterialLibrary.Instance.GetParticle(Color.white);
            Assert.IsNotNull(material, "Particle materials need a usable shader template.");
            Assert.AreEqual(3000, material.renderQueue);
            Assert.IsTrue(material.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT"));

            if (material.HasProperty("_BaseMap"))
            {
                Assert.IsNotNull(material.GetTexture("_BaseMap"),
                    "Particles should sample the radial dot instead of the default square.");
            }

            if (material.HasProperty("_ZWrite"))
            {
                Assert.AreEqual(0f, material.GetFloat("_ZWrite"), 0.001f);
            }
        }
    }
}

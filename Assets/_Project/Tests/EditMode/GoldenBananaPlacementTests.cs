using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using ZooChaos.Levels;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Pure placement rules for the hidden Golden Banana: the same level seed
    /// must always pick the same anchor, the pick must stay in range, and the
    /// offset helper must keep the fruit at pickup height.
    /// </summary>
    public sealed class GoldenBananaPlacementTests
    {
        [Test]
        public void SameSeedAlwaysSelectsTheSameCandidate()
        {
            for (int seed = 1; seed <= 24; seed++)
            {
                int first = GoldenBananaPlacement.SelectIndex(seed, 7);
                int second = GoldenBananaPlacement.SelectIndex(seed, 7);

                Assert.AreEqual(first, second, $"Seed {seed} was not deterministic.");
                Assert.That(first, Is.InRange(0, 6), $"Seed {seed} picked an out-of-range slot.");
            }
        }

        [Test]
        public void DifferentSeedsSpreadAcrossCandidates()
        {
            HashSet<int> seen = new HashSet<int>();
            for (int seed = 0; seed < 64; seed++)
            {
                seen.Add(GoldenBananaPlacement.SelectIndex(seed, 4));
            }

            Assert.Greater(seen.Count, 1, "Placement ignored the seed and always used one slot.");
        }

        [Test]
        public void SelectIndexHandlesEmptyCandidateLists()
        {
            Assert.AreEqual(-1, GoldenBananaPlacement.SelectIndex(5, 0));
            Assert.AreEqual(-1, GoldenBananaPlacement.SelectIndex(5, -3));
        }

        [Test]
        public void TrySelectReturnsTheSeedSelectedCandidate()
        {
            List<GoldenBananaPlacement.Candidate> candidates = new List<GoldenBananaPlacement.Candidate>
            {
                new GoldenBananaPlacement.Candidate(GoldenBananaAnchorKind.ClimbRoute, new Vector3(1f, 0.55f, 0f)),
                new GoldenBananaPlacement.Candidate(GoldenBananaAnchorKind.HideSpot, new Vector3(2f, 0.55f, 0f)),
                new GoldenBananaPlacement.Candidate(GoldenBananaAnchorKind.Booth, new Vector3(3f, 0.55f, 0f))
            };

            const int seed = 11;
            int expected = GoldenBananaPlacement.SelectIndex(seed, candidates.Count);

            Assert.IsTrue(GoldenBananaPlacement.TrySelect(seed, candidates, out GoldenBananaPlacement.Candidate selected));
            Assert.AreEqual(candidates[expected].Kind, selected.Kind);
            Assert.AreEqual(candidates[expected].Position, selected.Position);
        }

        [Test]
        public void TrySelectFailsWhenThereAreNoAnchors()
        {
            Assert.IsFalse(GoldenBananaPlacement.TrySelect(3, null, out _));
            Assert.IsFalse(GoldenBananaPlacement.TrySelect(3, new List<GoldenBananaPlacement.Candidate>(), out _));
        }

        [Test]
        public void BehindOffsetsAwayFromTheFeatureAndSnapsToPickupHeight()
        {
            Vector3 anchor = new Vector3(2f, 1.8f, 3f);

            Vector3 point = GoldenBananaPlacement.Behind(anchor, Vector3.forward, 2f);

            Assert.AreEqual(2f, point.x, 0.0001f);
            Assert.AreEqual(GoldenBananaPlacement.SpawnHeight, point.y, 0.0001f);
            Assert.AreEqual(5f, point.z, 0.0001f);
        }

        [Test]
        public void BehindFallsBackToForwardWhenTheOutwardVectorIsFlatZero()
        {
            Vector3 point = GoldenBananaPlacement.Behind(new Vector3(1f, 2f, 1f), Vector3.zero, 1.5f);

            Assert.AreEqual(1f, point.x, 0.0001f);
            Assert.AreEqual(2.5f, point.z, 0.0001f);
            Assert.AreEqual(GoldenBananaPlacement.SpawnHeight, point.y, 0.0001f);
        }

        [Test]
        public void PickupRangeIsOnePointTwoMetresFromTheMonkey()
        {
            Assert.AreEqual(1.2f, GoldenBananaPlacement.CollectRadius, 0.0001f);
            Assert.IsTrue(GoldenBananaPlacement.IsInRange(Vector3.zero, new Vector3(1.19f, 0f, 0f)));
            Assert.IsFalse(GoldenBananaPlacement.IsInRange(Vector3.zero, new Vector3(1.21f, 0f, 0f)));
        }

        [Test]
        public void BananaAtSpawnHeightIsReachableByAGroundLevelPlayer()
        {
            Vector3 player = Vector3.zero;
            Vector3 banana = new Vector3(0f, GoldenBananaPlacement.SpawnHeight, 0f);

            Assert.IsTrue(GoldenBananaPlacement.IsInRange(player, banana),
                "The spawn height sits outside the 1.2 m pickup sphere.");
        }
    }
}

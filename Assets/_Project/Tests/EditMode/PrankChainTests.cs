using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using ZooChaos.Pranks;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Pure chain-selection rules: range, depth cap, nearest-first order, and
    /// the per-burst duplicate guard.
    /// </summary>
    public sealed class PrankChainTests
    {
        private readonly List<int> _results = new List<int>();
        private readonly HashSet<int> _used = new HashSet<int>();

        [SetUp]
        public void SetUp()
        {
            _results.Clear();
            _used.Clear();
        }

        [Test]
        public void SelectsOnlyReadyPropsInsideTheRadius()
        {
            List<PrankChainRules.Candidate> candidates = new List<PrankChainRules.Candidate>
            {
                new PrankChainRules.Candidate(1, new Vector3(2f, 0f, 0f), true),
                new PrankChainRules.Candidate(2, new Vector3(-4.4f, 0f, 0f), true),
                new PrankChainRules.Candidate(3, new Vector3(5f, 0f, 0f), true),
                new PrankChainRules.Candidate(4, new Vector3(1f, 0f, 0f), false)
            };

            int count = PrankChainRules.SelectTargets(Vector3.zero, 1, candidates, _used, _results);

            Assert.AreEqual(2, count);
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, _results);
            Assert.IsFalse(_results.Contains(3), "A prop beyond the 4.5 m radius was chained.");
            Assert.IsFalse(_results.Contains(4), "A cooling-down prop was chained.");
        }

        [Test]
        public void DepthCapStopsAfterTwoHops()
        {
            Assert.IsFalse(PrankChainRules.CanChain(0));
            Assert.IsTrue(PrankChainRules.CanChain(1));
            Assert.IsTrue(PrankChainRules.CanChain(2));
            Assert.IsFalse(PrankChainRules.CanChain(3));

            List<PrankChainRules.Candidate> candidates = new List<PrankChainRules.Candidate>
            {
                new PrankChainRules.Candidate(1, new Vector3(1f, 0f, 0f), true)
            };

            Assert.AreEqual(0, PrankChainRules.SelectTargets(Vector3.zero, 3, candidates, _used, _results));
            Assert.AreEqual(0, _used.Count, "A stopped chain should not consume target ids.");
        }

        [Test]
        public void DuplicateTargetsAreNotSelectedTwice()
        {
            List<PrankChainRules.Candidate> candidates = new List<PrankChainRules.Candidate>
            {
                new PrankChainRules.Candidate(1, new Vector3(1f, 0f, 0f), true),
                new PrankChainRules.Candidate(2, new Vector3(2f, 0f, 0f), true),
                new PrankChainRules.Candidate(3, new Vector3(3f, 0f, 0f), true)
            };

            _used.Add(1);
            int first = PrankChainRules.SelectTargets(Vector3.zero, 1, candidates, _used, _results);

            Assert.AreEqual(2, first);
            CollectionAssert.AreEquivalent(new[] { 2, 3 }, _results);

            int second = PrankChainRules.SelectTargets(Vector3.zero, 1, candidates, _used, _results);
            Assert.AreEqual(0, second, "A target fired twice in the same burst.");
            CollectionAssert.IsEmpty(_results);
        }

        [Test]
        public void SelectsTheNearestTwoPropsFirst()
        {
            List<PrankChainRules.Candidate> candidates = new List<PrankChainRules.Candidate>
            {
                new PrankChainRules.Candidate(1, new Vector3(3.5f, 0f, 0f), true),
                new PrankChainRules.Candidate(2, new Vector3(0.5f, 0f, 0f), true),
                new PrankChainRules.Candidate(3, new Vector3(1.5f, 0f, 0f), true)
            };

            int count = PrankChainRules.SelectTargets(Vector3.zero, 1, candidates, _used, _results);

            Assert.AreEqual(2, count);
            CollectionAssert.AreEqual(new[] { 2, 3 }, _results);
        }
    }
}

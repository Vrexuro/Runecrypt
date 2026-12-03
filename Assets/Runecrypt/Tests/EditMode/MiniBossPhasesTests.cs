using NUnit.Framework;
using Runecrypt.Core;

namespace Runecrypt.Tests
{
    // M4c Task 1: pelacak fase mini boss (spec M4c §5.2, Review Focus 1).
    public class MiniBossPhasesTests
    {
        [Test]
        public void Starts_AtPhaseZero()
        {
            var p = new MiniBossPhases(new[] { 0.67f, 0.33f });
            Assert.AreEqual(0, p.Phase);
            Assert.AreEqual(3, p.Count);
        }

        [Test]
        public void CrossingOneThreshold_EntersNextPhaseOnce()
        {
            var p = new MiniBossPhases(new[] { 0.67f, 0.33f });
            CollectionAssert.AreEqual(new[] { 1 }, p.Advance(0.66f));
            CollectionAssert.IsEmpty(p.Advance(0.5f));
            Assert.AreEqual(1, p.Phase);
        }

        [Test]
        public void BigHit_CrossesTwoThresholds_InOrder()
        {
            var p = new MiniBossPhases(new[] { 0.67f, 0.33f });
            CollectionAssert.AreEqual(new[] { 1, 2 }, p.Advance(0.2f));
        }

        [Test]
        public void ExactThreshold_CountsAsCrossed()
        {
            var p = new MiniBossPhases(new[] { 0.5f });
            CollectionAssert.AreEqual(new[] { 1 }, p.Advance(0.5f));
        }

        [Test]
        public void Death_EntersRemainingPhases_ThenNothing()
        {
            var p = new MiniBossPhases(new[] { 0.67f, 0.33f });
            CollectionAssert.AreEqual(new[] { 1, 2 }, p.Advance(0f));
            CollectionAssert.IsEmpty(p.Advance(0f));
        }

        [Test]
        public void HealingNeverGoesBack()
        {
            var p = new MiniBossPhases(new[] { 0.5f });
            p.Advance(0.4f);
            CollectionAssert.IsEmpty(p.Advance(0.9f));
            Assert.AreEqual(1, p.Phase);
        }
    }
}

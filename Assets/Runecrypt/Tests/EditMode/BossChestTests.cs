using NUnit.Framework;
using Runecrypt.Core;

namespace Runecrypt.Tests
{
    // Spec M5b §5: Hadiah 70 / Mimik 15 / Kutukan 15, tanpa pengaman.
    public class BossChestTests
    {
        [Test]
        public void Roll_Distribution()
        {
            var rng = new System.Random(1);
            int reward = 0, mimic = 0, curse = 0;
            for (int i = 0; i < 10000; i++)
            {
                var o = BossChestRoll.Roll(rng);
                if (o == ChestOutcome.Reward) reward++; else if (o == ChestOutcome.Mimic) mimic++; else curse++;
            }
            Assert.That(reward / 10000f, Is.InRange(0.67f, 0.73f));
            Assert.That(mimic / 10000f, Is.InRange(0.13f, 0.17f));
            Assert.That(curse / 10000f, Is.InRange(0.13f, 0.17f));
        }

        [Test] public void Roll_ZeroWeights() => Assert.AreEqual(ChestOutcome.Mimic, BossChestRoll.Roll(new System.Random(1), 0, 1, 0));
        [Test] public void Roll_OnlyCurse() => Assert.AreEqual(ChestOutcome.Curse, BossChestRoll.Roll(new System.Random(7), 0, 0, 1));
    }
}

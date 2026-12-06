using NUnit.Framework;
using Runecrypt.Core;

namespace Runecrypt.Tests
{
    // Peluang hati dari guci (spec Pickup §5.1): 20% + 50% × (hilang ÷ maks), jaminan setelah 3 gagal saat terluka.
    public class HeartDropTests
    {
        [Test]
        public void Chance_FullHp_Is20() => Assert.AreEqual(0.2f, HeartDrop.Chance(6f, 6f), 1e-5f);

        [Test]
        public void Chance_HalfHp_Is45() => Assert.AreEqual(0.45f, HeartDrop.Chance(3f, 6f), 1e-5f);

        [Test]
        public void Chance_NearDeath_Near70()
        {
            Assert.AreEqual(0.2f + 0.5f * 5.5f / 6f, HeartDrop.Chance(0.5f, 6f), 1e-5f);
            Assert.AreEqual(0.7f, HeartDrop.Chance(0f, 6f), 1e-5f);
            Assert.AreEqual(0.2f, HeartDrop.Chance(9f, 6f), 1e-5f, "di atas maks tetap dibatasi");
        }

        [Test]
        public void Pity_GuaranteedAfterThreeInjuredFails()
        {
            var d = new HeartDropper();
            for (int i = 0; i < 3; i++) Assert.IsFalse(d.Roll(5f, 6f, 0.99f));
            Assert.AreEqual(3, d.Failures);
            Assert.IsTrue(d.Roll(5f, 6f, 0.99f), "guci ke-4 pasti menjatuhkan hati");
        }

        [Test]
        public void Pity_FullHpFailsDoNotCount()
        {
            var d = new HeartDropper();
            for (int i = 0; i < 5; i++) Assert.IsFalse(d.Roll(6f, 6f, 0.99f));
            Assert.AreEqual(0, d.Failures);
            Assert.IsFalse(d.Roll(5f, 6f, 0.99f), "gagal saat HP penuh tidak dihitung");
        }

        [Test]
        public void Pity_ResetsAfterDrop()
        {
            var d = new HeartDropper();
            d.Roll(5f, 6f, 0.99f);
            d.Roll(5f, 6f, 0.99f);
            Assert.IsTrue(d.Roll(5f, 6f, 0.0f));
            Assert.AreEqual(0, d.Failures);
        }
    }
}

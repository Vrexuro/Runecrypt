using NUnit.Framework;
using Runecrypt.Core;

namespace Runecrypt.Tests
{
    // Spec M5b §8a: peredup cahaya pemain dikalikan, batas bawah 0,5; tiap sumber mencabut kuncinya sendiri.
    public class LightDimmersTests
    {
        [Test] public void Empty_IsOne() => Assert.AreEqual(1f, new LightDimmers().Scale, 1e-4f);

        [Test]
        public void Product_OfSources()
        {
            var d = new LightDimmers(); d.Set(LightDimmers.Curse, 0.8f); d.Set(LightDimmers.Pemadam, 0.7f);
            Assert.AreEqual(0.56f, d.Scale, 1e-4f);
        }

        [Test]
        public void Floor_IsHalf()
        {
            var d = new LightDimmers(); d.Set(LightDimmers.Curse, 0.8f); d.Set(LightDimmers.Pemadam, 0.7f); d.Set(LightDimmers.Guru, 0.8f);
            Assert.AreEqual(0.5f, d.Scale, 1e-4f);
        }

        [Test]
        public void Remove_OnlyOwnKey()
        {
            var d = new LightDimmers(); d.Set(LightDimmers.Curse, 0.8f); d.Set(LightDimmers.Guru, 0.8f); d.Remove(LightDimmers.Guru);
            Assert.AreEqual(0.8f, d.Scale, 1e-4f);
        }

        [Test]
        public void Set_SameKeyReplaces()
        {
            var d = new LightDimmers(); d.Set(LightDimmers.Curse, 0.8f); d.Set(LightDimmers.Curse, 0.9f);
            Assert.AreEqual(0.9f, d.Scale, 1e-4f);
        }

        [Test]
        public void Clear_ResetsToOne()
        {
            var d = new LightDimmers(); d.Set(LightDimmers.BossDoor, 0.9f); d.Clear();
            Assert.AreEqual(1f, d.Scale, 1e-4f);
        }
    }
}

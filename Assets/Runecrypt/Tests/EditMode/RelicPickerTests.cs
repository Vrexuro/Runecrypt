using System.Collections.Generic;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;

namespace Runecrypt.Tests
{
    // Kelangkaan relic, Biasa : Langka = 3 : 1 (spec M4b-2a §6).
    public class RelicPickerTests
    {
        static RelicDefinition R(RelicRarity rarity)
        {
            var r = ScriptableObject.CreateInstance<RelicDefinition>();
            r.rarity = rarity;
            return r;
        }

        [Test]
        public void WeightedPick_IsThreeToOne()
        {
            var common = R(RelicRarity.Common);
            var pool = new List<RelicDefinition> { common, R(RelicRarity.Rare) };
            var rng = new System.Random(7);
            int commons = 0;
            for (int i = 0; i < 4000; i++)
                if (RelicPicker.PickUnownedWeighted(pool, new List<RelicDefinition>(), rng) == common) commons++;
            Assert.That(commons / 4000f, Is.InRange(0.70f, 0.80f));
        }

        [Test]
        public void OnlyRareLeft_StillPicked()
        {
            var common = R(RelicRarity.Common);
            var rare = R(RelicRarity.Rare);
            var pool = new List<RelicDefinition> { common, rare };
            Assert.AreSame(rare, RelicPicker.PickUnownedWeighted(pool, new List<RelicDefinition> { common }, new System.Random(1)));
        }

        [Test]
        public void AllOwned_ReturnsNull()
        {
            var pool = new List<RelicDefinition> { R(RelicRarity.Common), R(RelicRarity.Rare) };
            Assert.IsNull(RelicPicker.PickUnownedWeighted(pool, pool, new System.Random(1)));
            Assert.IsNull(RelicPicker.PickUnownedWeighted(new List<RelicDefinition>(), pool, new System.Random(1)));
        }

        [Test]
        public void SameSeed_SameSequence()
        {
            var pool = new List<RelicDefinition> { R(RelicRarity.Common), R(RelicRarity.Rare), R(RelicRarity.Common) };
            var a = new System.Random(42);
            var b = new System.Random(42);
            for (int i = 0; i < 20; i++)
                Assert.AreSame(RelicPicker.PickUnownedWeighted(pool, new List<RelicDefinition>(), a),
                    RelicPicker.PickUnownedWeighted(pool, new List<RelicDefinition>(), b));
        }

        [TestCase(RelicRarity.Common, "RELIC")]
        [TestCase(RelicRarity.Rare, "RELIC · RARE")]
        public void Card_ShowsRarity(RelicRarity rarity, string kind)
        {
            var go = new GameObject("RelicPickup");
            var pickup = go.AddComponent<RelicPickup>();
            pickup.Init(R(rarity));
            string shown = pickup.Card.Kind;
            Object.DestroyImmediate(go);
            Assert.AreEqual(kind, shown);
        }
    }
}

using System.Collections.Generic;
using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // XP, level, dan dek upgrade (spec M4b-1 §5.1–5.5; rencana Task 1).
    public class ProgressionTests
    {
        readonly List<Object> made = new List<Object>();

        [TearDown]
        public void Clean()
        {
            foreach (var o in made) Object.DestroyImmediate(o);
            made.Clear();
        }

        UpgradeDefinition Up(string name)
        {
            var u = ScriptableObject.CreateInstance<UpgradeDefinition>();
            u.displayName = name;
            u.mods = new[] { new StatMod { stat = Stat.Damage, op = StatOp.Percent, value = 0.1f } };
            made.Add(u);
            return u;
        }

        List<UpgradeDefinition> Pool(int n)
        {
            var p = new List<UpgradeDefinition>();
            for (int i = 0; i < n; i++) p.Add(Up("U" + i));
            return p;
        }

        [Test]
        public void XpToNext_FollowsCurve()
        {
            Assert.AreEqual(8, PlayerProgress.XpToNext(1));
            Assert.AreEqual(32, PlayerProgress.XpToNext(9));
            int sum = 0;
            for (int l = 1; l <= 9; l++) sum += PlayerProgress.XpToNext(l);
            Assert.AreEqual(180, sum);
        }

        [Test]
        public void AddXp_LevelsUpAndGivesPoint()
        {
            var p = new PlayerProgress();
            Assert.AreEqual(1, p.AddXp(8));
            Assert.AreEqual(2, p.Level);
            Assert.AreEqual(0, p.Xp);
            Assert.AreEqual(1, p.Points);
        }

        [Test]
        public void AddXp_OverflowGivesSeveralLevels()
        {
            var p = new PlayerProgress();
            Assert.AreEqual(2, p.AddXp(20));
            Assert.AreEqual(3, p.Level);
            Assert.AreEqual(1, p.Xp);
            Assert.AreEqual(2, p.Points);
        }

        [Test]
        public void AddXp_StopsAtMax()
        {
            var p = new PlayerProgress();
            p.AddXp(1000);
            Assert.AreEqual(10, p.Level);
            Assert.IsTrue(p.IsMax);
            Assert.AreEqual(9, p.Points);
            Assert.AreEqual(1f, p.Fill);
            Assert.AreEqual(0, p.AddXp(5));
        }

        [Test]
        public void AddXp_IgnoresNonPositive()
        {
            var p = new PlayerProgress();
            Assert.AreEqual(0, p.AddXp(0));
            Assert.AreEqual(0, p.AddXp(-3));
            Assert.AreEqual(0, p.Xp);
        }

        [Test]
        public void SpendPoint_FalseWhenEmpty()
        {
            var p = new PlayerProgress();
            Assert.IsFalse(p.SpendPoint());
            p.AddXp(8);
            Assert.IsTrue(p.SpendPoint());
            Assert.AreEqual(0, p.Points);
        }

        [Test]
        public void Offer_GivesThreeDistinct()
        {
            var deck = new UpgradeDeck(Pool(6));
            var offer = deck.Offer(new System.Random(1));
            Assert.AreEqual(3, offer.Count);
            Assert.AreEqual(3, new HashSet<UpgradeDefinition>(offer).Count);
        }

        [Test]
        public void Offer_IsLockedUntilTaken()
        {
            var deck = new UpgradeDeck(Pool(6));
            var a = new List<UpgradeDefinition>(deck.Offer(new System.Random(1)));
            var b = deck.Offer(new System.Random(999));
            CollectionAssert.AreEqual(a, b);
            Assert.IsTrue(deck.Take(a[1]));
            Assert.AreEqual(1, deck.TierOf(a[1]));
            Assert.IsNull(deck.CurrentOffer);
        }

        [Test]
        public void Take_RejectsNotOffered()
        {
            var pool = Pool(6);
            var deck = new UpgradeDeck(pool);
            var offer = deck.Offer(new System.Random(1));
            var outside = pool.Find(u => !((IList<UpgradeDefinition>)offer).Contains(u));
            Assert.IsFalse(deck.Take(outside));
            Assert.AreEqual(0, deck.TierOf(outside));
        }

        [Test]
        public void Offer_SkipsMaxedAndShrinks()
        {
            var pool = Pool(2);
            var deck = new UpgradeDeck(pool);
            for (int i = 0; i < 3; i++)
            {
                deck.Offer(new System.Random(i));
                Assert.IsTrue(deck.Take(pool[0]));
            }
            var offer = deck.Offer(new System.Random(5));
            Assert.AreEqual(1, offer.Count);
            Assert.AreSame(pool[1], offer[0]);
            for (int i = 0; i < 3; i++)
            {
                deck.Offer(new System.Random(i));
                Assert.IsTrue(deck.Take(pool[1]));
            }
            Assert.IsFalse(deck.AnyLeft);
            Assert.AreEqual(0, deck.Offer(new System.Random(1)).Count);
        }

        [Test]
        public void LightRules_ExtraBonusAddsWhenLit()
        {
            var rules = ScriptableObject.CreateInstance<LightRules>();
            made.Add(rules);
            Assert.AreEqual(13f, rules.ApplyDamage(10f, true, 0.05f), 1e-4f);
            Assert.AreEqual(10f, rules.ApplyDamage(10f, false, 0.05f), 1e-4f);
            Assert.AreEqual(12.5f, rules.ApplyDamage(10f, true), 1e-4f);
        }
    }
}

using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M3s Skill Senjata (Docs/specs/2026-11-26-skill-senjata-design.md): data, slot, dan hadiah ruangan.
    public class SkillLogicTests
    {
        static SkillDefinition Skill(string name, float cooldown = 5f)
        {
            var s = ScriptableObject.CreateInstance<SkillDefinition>();
            s.displayName = name;
            s.cooldown = cooldown;
            return s;
        }

        [Test]
        public void Loadout_AddFillsFirstEmptyThenSecond()
        {
            var l = new SkillLoadout();
            SkillDefinition a = Skill("A"), b = Skill("B");
            Assert.IsTrue(l.TryAdd(a));
            Assert.IsTrue(l.TryAdd(b));
            Assert.AreSame(a, l.Get(0));
            Assert.AreSame(b, l.Get(1));
            Assert.IsTrue(l.IsFull);
        }

        [Test]
        public void Loadout_AddFailsWhenFullOrAlreadyCarried()
        {
            var l = new SkillLoadout();
            var a = Skill("A");
            l.TryAdd(a);
            Assert.IsFalse(l.TryAdd(a), "sudah dibawa");
            Assert.IsFalse(l.TryAdd(null));
            l.TryAdd(Skill("B"));
            Assert.IsFalse(l.TryAdd(Skill("C")), "penuh");
        }

        [Test]
        public void Loadout_SwapReturnsOld()
        {
            var l = new SkillLoadout();
            SkillDefinition a = Skill("A"), b = Skill("B"), c = Skill("C");
            l.TryAdd(a); l.TryAdd(b);
            Assert.AreSame(b, l.Swap(1, c));
            Assert.AreSame(c, l.Get(1));
            Assert.IsFalse(l.Has(b));
        }

        [Test]
        public void Loadout_NewSkillStartsReady()
        {
            var l = new SkillLoadout();
            l.TryAdd(Skill("A"));
            Assert.IsTrue(l.IsReady(0, 0f));
            Assert.IsFalse(l.IsReady(1, 0f), "slot kosong tidak siap");
        }

        // Keputusan builder check: cooldown mengikuti skill, jadi tukar keluar-masuk tidak mengatur ulang.
        [Test]
        public void Loadout_CooldownFollowsSkillAcrossSwap()
        {
            var l = new SkillLoadout();
            SkillDefinition a = Skill("A", 5f), b = Skill("B"), c = Skill("C");
            l.TryAdd(a); l.TryAdd(b);
            l.StartCooldown(0, 0f);
            l.Swap(0, c);
            l.Swap(0, a);
            Assert.IsFalse(l.IsReady(0, 1f));
            Assert.AreEqual(4f, l.Remaining(0, 1f), 1e-4f);
            Assert.IsTrue(l.IsReady(0, 5f));
        }

        [Test]
        public void ChargeShot_FourToTwelve()
        {
            Assert.AreEqual(4f, ChargeShot.Damage(0f), 1e-4f);
            Assert.AreEqual(8f, ChargeShot.Damage(0.5f), 1e-4f);
            Assert.AreEqual(12f, ChargeShot.Damage(1f), 1e-4f);
            Assert.AreEqual(12f, ChargeShot.Damage(2f), 1e-4f);
            Assert.AreEqual(4f, ChargeShot.Damage(-1f), 1e-4f);
        }

        [Test]
        public void RoomReward_OddSkillEvenRelic()
        {
            Assert.AreEqual(RewardKind.Skill, RoomReward.ForRoom(1));
            Assert.AreEqual(RewardKind.Relic, RoomReward.ForRoom(2));
            Assert.AreEqual(RewardKind.Skill, RoomReward.ForRoom(3));
            Assert.AreEqual(RewardKind.Relic, RoomReward.ForRoom(4));
            Assert.AreEqual(RewardKind.Skill, RoomReward.ForRoom(5));
        }

        [Test]
        public void PickUnowned_SkipsOwned()
        {
            SkillDefinition a = Skill("A"), b = Skill("B");
            var picked = RelicPicker.PickUnowned(new[] { a, b }, new[] { a }, new System.Random(1));
            Assert.AreSame(b, picked);
            Assert.IsNull(RelicPicker.PickUnowned(new[] { a }, new[] { a }, new System.Random(1)));
        }
    }
}

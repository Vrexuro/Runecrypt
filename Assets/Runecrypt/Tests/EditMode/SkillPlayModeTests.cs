using System.Collections;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Efek uji: mencatat panggilan, bisa diatur sebagai skill yang ditahan.
    public class TestSkillEffect : SkillEffect
    {
        public static int Begun, Released, Cancelled;
        public static SkillCast Last;
        public bool held;
        public float move = 1f;

        public override bool IsHeld => held;
        public override float MoveMultiplier => move;
        public override void Begin(in SkillCast c) { Begun++; Last = c; if (!held) Destroy(gameObject); }
        public override void Release(in SkillCast c) { Released++; Last = c; Destroy(gameObject); }
        public override void Cancel() { Cancelled++; base.Cancel(); }

        public static void ResetCounts() { Begun = Released = Cancelled = 0; Last = default; }
    }

    // M3s Skill Senjata (Docs/plans/2026-11-26-m3s-skill-senjata.md). Scene test kosong: objek di x >= 700.
    public class SkillPlayModeTests
    {
        const float X = 700f;

        static SkillDefinition TestSkill(bool held = false, float move = 1f, float cooldown = 2f, string name = "Uji")
        {
            var template = new GameObject("SkillTemplate");
            template.SetActive(false);
            var fx = template.AddComponent<TestSkillEffect>();
            fx.held = held;
            fx.move = move;
            var def = ScriptableObject.CreateInstance<SkillDefinition>();
            def.displayName = name;
            def.cooldown = cooldown;
            def.effectPrefab = template;
            return def;
        }

        internal static IEnumerator WaitGameSeconds(float seconds)
        {
            float target = Time.time + seconds;
            float giveUp = Time.realtimeSinceStartup + seconds * 3f + 2f;
            while (Time.time < target && Time.realtimeSinceStartup < giveUp) yield return null;
        }

        // ---------- Task 2: slot dan tombol ----------
        [UnityTest]
        public IEnumerator PressSkill_UsesSkillAndStartsCooldown()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            player.Skills.TryAdd(TestSkill(cooldown: 2f));
            float now = Time.time;
            bool used = player.PressSkill(0, now);
            int begun = TestSkillEffect.Begun;
            Vector2 aim = TestSkillEffect.Last.Aim;
            bool readyNow = player.Skills.IsReady(0, now), readyLater = player.Skills.IsReady(0, now + 2.01f);
            yield return new ExitPlayMode();
            Assert.IsTrue(used);
            Assert.AreEqual(1, begun);
            Assert.AreEqual(Vector2.right, aim, "arah bidik saat ini");
            Assert.IsFalse(readyNow, "cooldown mulai saat dipakai");
            Assert.IsTrue(readyLater);
        }

        [UnityTest]
        public IEnumerator PressSkill_EmptySlotDoesNothing()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            bool used = player.PressSkill(1, Time.time);
            yield return new ExitPlayMode();
            Assert.IsFalse(used);
            Assert.AreEqual(0, TestSkillEffect.Begun);
        }

        [UnityTest]
        public IEnumerator HeldSkill_SlowsMoveUntilRelease_CooldownStartsOnRelease()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            player.Skills.TryAdd(TestSkill(held: true, move: 0.5f));
            float t0 = Time.time;
            player.PressSkill(0, t0);
            float slowed = player.MoveMultiplier;
            bool readyWhileHeld = player.Skills.IsReady(0, t0);
            player.ReleaseSkill(0, t0 + 0.3f);
            float afterRelease = player.MoveMultiplier;
            float heldSeconds = TestSkillEffect.Last.HeldSeconds;
            bool readyAfter = player.Skills.IsReady(0, t0 + 0.3f);
            yield return new ExitPlayMode();
            Assert.AreEqual(0.5f, slowed, 1e-4f, "gerak 50% saat mengisi");
            Assert.IsTrue(readyWhileHeld, "cooldown belum mulai selama ditahan");
            Assert.AreEqual(1, TestSkillEffect.Released);
            Assert.AreEqual(0.3f, heldSeconds, 1e-3f);
            Assert.AreEqual(1f, afterRelease, 1e-4f);
            Assert.IsFalse(readyAfter, "cooldown mulai saat dilepas");
        }

        // Review Focus 2: skill yang ditahan terputus karena ditukar.
        [UnityTest]
        public IEnumerator HeldSkill_CancelledOnSwap_RestoresMoveAndStartsCooldown()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var bow = TestSkill(held: true, move: 0.5f, cooldown: 5f, name: "Busur");
            var other = TestSkill(name: "Lain");
            player.Skills.TryAdd(bow);
            float t0 = Time.time;
            player.PressSkill(0, t0);
            var old = player.SwapSkill(0, other, t0 + 0.2f);
            float move = player.MoveMultiplier;
            bool lockedUntilRelease = !player.PressSkill(0, t0 + 0.3f);
            player.ReleaseSkill(0, t0 + 0.4f);
            bool usableAfterRelease = player.PressSkill(0, t0 + 0.5f);
            player.SwapSkill(0, bow, t0 + 0.6f);
            bool bowReady = player.Skills.IsReady(0, t0 + 1f);
            yield return new ExitPlayMode();
            Assert.AreSame(bow, old);
            Assert.AreEqual(1, TestSkillEffect.Cancelled, "efek yang ditahan dibatalkan");
            Assert.AreEqual(1f, move, 1e-4f, "gerak kembali normal");
            Assert.IsTrue(lockedUntilRelease, "tombol yang baru menukar tidak langsung memakai skill");
            Assert.IsTrue(usableAfterRelease);
            Assert.IsFalse(bowReady, "cooldown Busur tetap berjalan setelah dibatalkan");
        }

        [Test]
        public void InputActions_HaveSkillBindings()
        {
            var c = new RunecryptControls();
            var s1 = c.Gameplay.Skill1.bindings.Select(b => b.path).ToList();
            var s2 = c.Gameplay.Skill2.bindings.Select(b => b.path).ToList();
            Object.DestroyImmediate(c.asset); // Dispose memakai Destroy, tidak boleh di edit mode
            CollectionAssert.IsSupersetOf(s1, new[] { "<Keyboard>/q", "<Gamepad>/leftTrigger" });
            CollectionAssert.IsSupersetOf(s2, new[] { "<Keyboard>/e", "<Gamepad>/leftShoulder" });
        }
    }
}

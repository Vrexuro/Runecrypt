using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Pilihan slot skill (spec Pickup §5.4, §5.8). F disimulasikan lewat InteractionService.TryInteract(),
    // Q/E lewat SlotChooser.Choose(slot), batal lewat Cancel().
    public class SlotChooserPlayModeTests
    {
        const float X = 100f;

        static SkillDefinition Skill(string name, bool held = false)
        {
            var d = ScriptableObject.CreateInstance<SkillDefinition>();
            d.name = d.displayName = name;
            d.description = "uji";
            d.cooldown = 2f;
            var template = new GameObject("Fx_" + name);
            template.SetActive(false);
            template.transform.position = new Vector2(X + 500f, 0f);
            var fx = template.AddComponent<TestSkillEffect>();
            fx.held = held;
            fx.move = held ? 0.5f : 1f;
            d.effectPrefab = template;
            return d;
        }

        static SkillPickup Pickup(SkillDefinition s, Vector2 pos)
        {
            var go = new GameObject("SkillPickup");
            go.transform.position = pos;
            go.AddComponent<CircleCollider2D>().isTrigger = true;
            var p = go.AddComponent<SkillPickup>();
            p.Init(s);
            return p;
        }

        static void Reset()
        {
            GamePause.IsPaused = false;
            Time.timeScale = 1f;
        }

        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

        [UnityTest]
        public IEnumerator Chooser_OpensOnInteract_PausesTime()
        {
            yield return new EnterPlayMode();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            p.Skills.TryAdd(Skill("A"));
            Pickup(Skill("C"), new Vector2(X + 0.5f, 0f));
            yield return Frames(2);
            InteractionService.Instance.TryInteract();
            bool open = SlotChooser.IsOpen, paused = GamePause.IsPaused;
            float scale = Time.timeScale;
            bool cast = p.PressSkill(0, Time.time);
            yield return Frames(2);
            bool stillOpen = SlotChooser.IsOpen;
            SlotChooser.Instance.Cancel();
            Reset();
            yield return new ExitPlayMode();
            Assert.IsTrue(open, "F membuka panel");
            Assert.IsTrue(paused);
            Assert.AreEqual(0f, scale, "waktu berhenti");
            Assert.IsFalse(cast, "selama panel terbuka skill tidak keluar");
            Assert.IsTrue(stillOpen, "tekan F yang membuka tidak langsung membatalkan");
        }

        [UnityTest]
        public IEnumerator Chooser_Q_PutsSkillInSlot0_DropsOld()
        {
            yield return new EnterPlayMode();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            SkillDefinition a = Skill("A"), b = Skill("B"), c = Skill("C");
            p.Skills.TryAdd(a);
            p.Skills.TryAdd(b);
            var pickup = Pickup(c, new Vector2(X + 0.5f, 0f));
            yield return Frames(2);
            InteractionService.Instance.TryInteract();
            SlotChooser.Instance.Choose(0);
            var slot0 = p.Skills.Get(0);
            var slot1 = p.Skills.Get(1);
            var dropped = pickup != null ? pickup.Skill : null;
            bool open = SlotChooser.IsOpen, paused = GamePause.IsPaused;
            float scale = Time.timeScale;
            Reset();
            yield return new ExitPlayMode();
            Assert.AreSame(c, slot0);
            Assert.AreSame(b, slot1);
            Assert.AreSame(a, dropped, "skill lama jatuh ke lantai");
            Assert.IsFalse(open);
            Assert.IsFalse(paused);
            Assert.AreEqual(1f, scale);
        }

        [UnityTest]
        public IEnumerator Chooser_E_IntoEmptySlot_RemovesPickup()
        {
            yield return new EnterPlayMode();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            SkillDefinition a = Skill("A"), c = Skill("C");
            p.Skills.TryAdd(a);
            var pickup = Pickup(c, new Vector2(X + 0.5f, 0f));
            yield return Frames(2);
            InteractionService.Instance.TryInteract();
            SlotChooser.Instance.Choose(1);
            yield return null;
            var slot0 = p.Skills.Get(0);
            var slot1 = p.Skills.Get(1);
            bool gone = pickup == null;
            Reset();
            yield return new ExitPlayMode();
            Assert.AreSame(a, slot0);
            Assert.AreSame(c, slot1);
            Assert.IsTrue(gone, "slot kosong: pickup hilang");
        }

        [UnityTest]
        public IEnumerator Chooser_Cancel_RestoresState()
        {
            yield return new EnterPlayMode();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            SkillDefinition a = Skill("A"), c = Skill("C");
            p.Skills.TryAdd(a);
            var pickup = Pickup(c, new Vector2(X + 0.5f, 0f));
            yield return Frames(2);
            InteractionService.Instance.TryInteract();
            SlotChooser.Instance.Cancel();
            yield return Frames(2);
            var slot0 = p.Skills.Get(0);
            var slot1 = p.Skills.Get(1);
            bool present = pickup != null && pickup.Skill == c;
            bool open = SlotChooser.IsOpen, paused = GamePause.IsPaused;
            float scale = Time.timeScale;
            bool focusedAgain = InteractionService.Instance.Focused == pickup;
            Reset();
            yield return new ExitPlayMode();
            Assert.AreSame(a, slot0);
            Assert.IsNull(slot1);
            Assert.IsTrue(present, "pickup tetap berisi skill yang sama");
            Assert.IsFalse(open);
            Assert.IsFalse(paused);
            Assert.AreEqual(1f, scale);
            Assert.IsTrue(focusedAgain, "kartu tampil lagi setelah batal");
        }

        // Review Focus 2: hit-stop tidak mengembalikan timeScale selama panel terbuka.
        [UnityTest]
        public IEnumerator Chooser_HitStopDoesNotUnpause()
        {
            yield return new EnterPlayMode();
            var hitStop = new GameObject("HitStop").AddComponent<HitStop>();
            InteractionPlayModeTests.Player(new Vector2(X, 0f));
            Pickup(Skill("C"), new Vector2(X + 0.5f, 0f));
            yield return Frames(2);
            hitStop.Request(0.05f); // hit-stop yang sedang berjalan saat panel dibuka
            InteractionService.Instance.TryInteract();
            float end = Time.realtimeSinceStartup + 0.25f;
            float maxScale = 0f;
            while (Time.realtimeSinceStartup < end) { maxScale = Mathf.Max(maxScale, Time.timeScale); yield return null; }
            SlotChooser.Instance.Choose(0);
            yield return Frames(2);
            float after = Time.timeScale;
            Reset();
            yield return new ExitPlayMode();
            Assert.AreEqual(0f, maxScale, "waktu tetap berhenti selama panel terbuka");
            Assert.AreEqual(1f, after, "waktu berjalan lagi setelah memilih");
        }

        // Review Focus 5: Q/E di dekat pickup mengeluarkan skill, tidak menukar.
        [UnityTest]
        public IEnumerator SkillKeysNearPickup_CastNotSwap()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            p.GetComponent<Rigidbody2D>().useFullKinematicContacts = true;
            SkillDefinition a = Skill("A"), b = Skill("B"), c = Skill("C");
            p.Skills.TryAdd(a);
            p.Skills.TryAdd(b);
            var pickup = Pickup(c, new Vector2(X, 0f)); // tepat di bawah kaki
            yield return ProjectilePlayModeTests.Steps(5);
            bool cast = p.PressSkill(0, Time.time);
            var slot0 = p.Skills.Get(0);
            var onFloor = pickup.Skill;
            yield return new ExitPlayMode();
            Assert.IsTrue(cast, "Q memakai skill");
            Assert.AreSame(a, slot0, "tidak menukar");
            Assert.AreSame(c, onFloor);
        }

        // Review Focus 4: pemain mati saat panel terbuka -> panel tertutup; jeda Tumbang tidak dilepas panel.
        [UnityTest]
        public IEnumerator Chooser_ClosesOnPlayerDeath()
        {
            yield return new EnterPlayMode();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            Pickup(Skill("C"), new Vector2(X + 0.5f, 0f));
            yield return Frames(2);
            InteractionService.Instance.TryInteract();
            p.Health.TakeDamage(99f);
            yield return null;
            bool open = SlotChooser.IsOpen, visible = SlotChooser.Instance.Visible, paused = GamePause.IsPaused;
            Reset();
            yield return new ExitPlayMode();
            Assert.IsFalse(open, "panel tertutup saat pemain mati");
            Assert.IsFalse(visible);
            Assert.IsTrue(paused, "layar Tumbang tetap menjeda game");
        }

        [Test]
        public void SkillPickup_IsSixtyPercentScale()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/SkillPickup.prefab");
            Assert.AreEqual(0.6f, prefab.transform.Find("Icon").localScale.x, 1e-4f, "ikon 60%");
            Assert.AreEqual(0.6f, prefab.transform.Find("Glow").localScale.x, 1e-4f, "kilau ikut 60%");
        }
        // Minor review pickup: lepas tombol selama panel tidak tercatat, jadi skill yang ditahan dibatalkan saat panel dibuka.
        [UnityTest]
        public IEnumerator Chooser_OpenCancelsHeldSkill()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            p.Skills.TryAdd(Skill("Busur", held: true));
            Pickup(Skill("C"), new Vector2(X + 0.5f, 0f));
            yield return Frames(2);
            p.PressSkill(0, Time.time);
            float slowed = p.MoveMultiplier;
            InteractionService.Instance.TryInteract();
            int cancelled = TestSkillEffect.Cancelled;
            float move = p.MoveMultiplier;
            SlotChooser.Instance.Cancel();
            Reset();
            yield return new ExitPlayMode();
            Assert.AreEqual(0.5f, slowed, 1e-4f, "prasyarat: sedang mengisi");
            Assert.AreEqual(1, cancelled, "dibatalkan saat panel dibuka");
            Assert.AreEqual(1f, move, 1e-4f, "gerak kembali normal");
        }

        // Minor review pickup: pindah ruangan menutup panel.
        [UnityTest]
        public IEnumerator Chooser_ClosedByRoomChange()
        {
            yield return new EnterPlayMode();
            InteractionPlayModeTests.Player(new Vector2(X, 0f));
            Pickup(Skill("C"), new Vector2(X + 0.5f, 0f));
            yield return Frames(2);
            InteractionService.Instance.TryInteract();
            PickupFx.ClearAll();
            bool open = SlotChooser.IsOpen, paused = GamePause.IsPaused;
            float scale = Time.timeScale;
            Reset();
            yield return new ExitPlayMode();
            Assert.IsFalse(open);
            Assert.IsFalse(paused);
            Assert.AreEqual(1f, scale);
        }
    }
}

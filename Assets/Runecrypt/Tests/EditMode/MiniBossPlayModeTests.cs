using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M4c Task 5: komponen MiniBoss (spec M4c §5.2, §5.5, Review Focus 1 dan 3).
    public class MiniBossPlayModeTests
    {
        const float X = 100f;

        internal static MiniBoss MakeBoss(Vector2 pos, float hp = 120f, float[] thresholds = null, HeartPickup heart = null)
        {
            var e = ProjectilePlayModeTests.MakeEnemy(pos, hp);
            e.Definition.ignoresKnockback = true;
            var def = ScriptableObject.CreateInstance<MiniBossDefinition>();
            def.displayName = "Uji";
            def.phaseThresholds = thresholds ?? new[] { 0.67f, 0.33f };
            var go = e.gameObject;
            go.SetActive(false);
            var boss = go.AddComponent<MiniBoss>();
            var so = new SerializedObject(boss);
            so.FindProperty("definition").objectReferenceValue = def;
            if (heart != null) so.FindProperty("heartPrefab").objectReferenceValue = heart;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            return boss;
        }

        static HitInfo Hit(float damage) => new HitInfo(damage, Element.Fire, false, new Vector2(X - 1f, 0f));

        static Enemy Template()
        {
            var t = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 300f, 0f), 12f);
            t.gameObject.SetActive(false);
            return t;
        }

        [UnityTest]
        public IEnumerator Intro_IsInvulnerable_ThenVulnerable()
        {
            yield return new EnterPlayMode();
            var boss = MakeBoss(new Vector2(X, 0f));
            boss.BeginIntro(Time.time);
            bool inIntro = boss.InIntro;
            boss.Enemy.TakeHit(Hit(10f));
            float hpIntro = boss.Enemy.CurrentHp;
            yield return SkillPlayModeTests.WaitGameSeconds(1.6f);
            bool after = boss.InIntro;
            boss.Enemy.TakeHit(Hit(10f));
            float hpAfter = boss.Enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.IsTrue(inIntro);
            Assert.AreEqual(120f, hpIntro, 1e-4f, "kebal selama intro");
            Assert.IsFalse(after, "intro ±1,5 dtk");
            Assert.AreEqual(110f, hpAfter, 1e-4f);
        }

        [UnityTest]
        public IEnumerator PhaseEntered_FiresOncePerThreshold_WithInvulnerability()
        {
            yield return new EnterPlayMode();
            var boss = MakeBoss(new Vector2(X, 0f));
            var phases = new List<int>();
            boss.PhaseEntered += p => phases.Add(p);
            boss.Enemy.TakeHit(Hit(41f)); // 79/120 = 0,66
            bool invul = boss.Enemy.IsInvulnerable;
            boss.Enemy.TakeHit(Hit(10f));
            float hpInvul = boss.Enemy.CurrentHp;
            yield return SkillPlayModeTests.WaitGameSeconds(1.1f);
            boss.Enemy.TakeHit(Hit(5f)); // 74/120, masih fase 1
            int phase = boss.Phase;
            yield return new ExitPlayMode();
            CollectionAssert.AreEqual(new[] { 1 }, phases);
            Assert.IsTrue(invul, "kebal 1 dtk setelah fase baru");
            Assert.AreEqual(79f, hpInvul, 1e-4f);
            Assert.AreEqual(1, phase);
        }

        [UnityTest]
        public IEnumerator BigHit_FiresBothPhases()
        {
            yield return new EnterPlayMode();
            var boss = MakeBoss(new Vector2(X, 0f));
            var phases = new List<int>();
            boss.PhaseEntered += p => phases.Add(p);
            boss.Enemy.TakeHit(Hit(90f)); // 30/120 = 0,25
            int phase = boss.Phase;
            yield return null;
            yield return new ExitPlayMode();
            CollectionAssert.AreEqual(new[] { 1, 2 }, phases, "dua batas sekaligus, berurutan, masing-masing sekali");
            Assert.AreEqual(2, phase);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Summon_RespectsTwelveAliveCap()
        {
            yield return new EnterPlayMode();
            var boss = MakeBoss(new Vector2(X, 0f));
            var template = Template();
            int first = boss.Summon(template, 2);
            for (int i = 0; i < 8; i++) ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 10f + i * 2f, 20f), 12f);
            int alive = Enemy.Active.Count; // boss + 2 + 8 = 11
            int second = boss.Summon(template, 2);
            int total = Enemy.Active.Count, tracked = boss.Summoned.Count;
            yield return new ExitPlayMode();
            Assert.AreEqual(2, first);
            Assert.AreEqual(11, alive);
            Assert.AreEqual(1, second, "hanya sebanyak yang muat");
            Assert.AreEqual(12, total, "tidak melebihi 12 musuh hidup");
            Assert.AreEqual(3, tracked);
        }

        // Review akhir I3: panggilan tidak muncul di atas pemain atau di dalam dinding, dan memudar masuk 0,5 dtk
        // tanpa fisika (tidak bisa melukai) seperti musuh gelombang.
        [UnityTest]
        public IEnumerator Summon_AvoidsPlayerAndWalls_FadesIn()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 1.5f, 0f));
            var wall = new GameObject("Wall") { layer = LayerMask.NameToLayer("Walls") };
            wall.transform.position = new Vector2(X - 2f, 0f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(1.5f, 6f);
            yield return new WaitForFixedUpdate();
            var boss = MakeBoss(new Vector2(X, 0f));
            int n = boss.Summon(Template(), 2);
            var adds = new List<Enemy>(boss.Summoned);
            var posFar = adds.TrueForAll(a => Vector2.Distance(a.transform.position, player.transform.position) >= 1.5f);
            var posFree = adds.TrueForAll(a => Physics2D.OverlapCircle(a.transform.position, 0.35f, LayerMask.GetMask("Walls")) == null);
            bool simulatedAtOnce = adds.Exists(a => a.GetComponent<Rigidbody2D>().simulated);
            yield return SkillPlayModeTests.WaitGameSeconds(0.6f);
            bool simulatedLater = adds.TrueForAll(a => a.GetComponent<Rigidbody2D>().simulated);
            yield return new ExitPlayMode();
            Assert.AreEqual(2, n);
            Assert.IsTrue(posFar, "tidak muncul di dekat pemain");
            Assert.IsTrue(posFree, "tidak muncul di dalam dinding");
            Assert.IsFalse(simulatedAtOnce, "belum bisa melukai saat memudar masuk");
            Assert.IsTrue(simulatedLater);
        }

        [UnityTest]
        public IEnumerator Death_CollapsesSummoned_DropsOneFullHeart_RaisesDefeatedOnce()
        {
            yield return new EnterPlayMode();
            var heartPrefab = AssetDatabase.LoadAssetAtPath<HeartPickup>("Assets/Runecrypt/Prefabs/HeartPickup.prefab");
            var boss = MakeBoss(new Vector2(X, 0f), heart: heartPrefab);
            boss.Summon(Template(), 2);
            var summoned = new List<Enemy>(boss.Summoned);
            int defeated = 0, died = 0;
            boss.Defeated += _ => defeated++;
            System.Action<Enemy> onDied = d => { if (summoned.Contains(d)) died++; };
            Enemy.AnyDied += onDied;
            boss.Enemy.TakeHit(Hit(500f));
            boss.Enemy.TakeHit(Hit(500f));
            yield return null;
            Enemy.AnyDied -= onDied;
            int hearts = Object.FindObjectsByType<HeartPickup>(FindObjectsSortMode.None).Length;
            int left = boss.Summoned.Count;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, defeated, "Defeated sekali");
            Assert.AreEqual(2, died, "musuh panggilan ikut runtuh");
            Assert.AreEqual(0, left);
            Assert.AreEqual(1, hearts, "satu hati");
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator DeathDuringIntro_NotPossible()
        {
            yield return new EnterPlayMode();
            var boss = MakeBoss(new Vector2(X, 0f));
            int defeated = 0;
            boss.Defeated += _ => defeated++;
            boss.BeginIntro(Time.time);
            boss.Enemy.TakeHit(Hit(9999f));
            yield return null;
            float hp = boss.Enemy.CurrentHp;
            bool alive = boss.Enemy.enabled;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, defeated);
            Assert.AreEqual(120f, hp, 1e-4f);
            Assert.IsTrue(alive);
        }
    }
}

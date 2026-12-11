using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5a Task 4: otak Sang Pemadam dirakit dari komponen (spec M5a §4). Serangan diuji lewat prefab di Task 5.
    public class PemadamPlayModeTests
    {
        const float X = 420f;

        static IEnumerator Realtime(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        static void Hit(Enemy e, float dmg) => e.TakeHit(new HitInfo(dmg, Element.None, false, (Vector2)e.transform.position + Vector2.left));

        internal static (MiniBoss boss, PemadamBrain brain) MakeBoss(Vector2 pos, float summonEvery = 10f, float hp = 100f, float controlCooldown = 0f)
        {
            var def = ScriptableObject.CreateInstance<EnemyDefinition>();
            def.maxHp = hp; def.moveSpeed = 0f; def.ignoresKnockback = true; def.controlCooldown = controlCooldown;
            var mb = ScriptableObject.CreateInstance<MiniBossDefinition>();
            mb.displayName = "Test Boss"; mb.phaseThresholds = new[] { 0.66f, 0.33f }; mb.phaseInvulnerable = 0f; mb.introSeconds = 0f;
            var pelita = ProjectilePlayModeTests.MakeEnemy(new Vector2(-900f, -900f), 5f);
            pelita.gameObject.SetActive(false);
            var crystal = new GameObject("TestCrystal");
            crystal.SetActive(false);
            var pillar = new GameObject("TestPillar");
            pillar.SetActive(false);

            var go = new GameObject("Pemadam");
            go.SetActive(false);
            go.transform.position = pos;
            go.AddComponent<Rigidbody2D>().gravityScale = 0f;
            go.AddComponent<CircleCollider2D>().radius = 0.6f;
            var enemy = go.AddComponent<Enemy>();
            var so = new SerializedObject(enemy);
            so.FindProperty("definition").objectReferenceValue = def;
            so.FindProperty("lightRules").objectReferenceValue = ScriptableObject.CreateInstance<LightRules>();
            so.ApplyModifiedPropertiesWithoutUndo();
            var boss = go.AddComponent<MiniBoss>();
            var bso = new SerializedObject(boss);
            bso.FindProperty("definition").objectReferenceValue = mb;
            bso.ApplyModifiedPropertiesWithoutUndo();
            var brain = go.AddComponent<PemadamBrain>();
            var rso = new SerializedObject(brain);
            rso.FindProperty("pelitaPrefab").objectReferenceValue = pelita;
            rso.FindProperty("iceCrystalPrefab").objectReferenceValue = crystal;
            rso.FindProperty("pillarPrefab").objectReferenceValue = pillar;
            rso.FindProperty("summonEvery").floatValue = summonEvery;
            var offs = rso.FindProperty("propOffsets");
            offs.arraySize = 4;
            offs.GetArrayElementAtIndex(0).vector2Value = new Vector2(-4f, 3f);
            offs.GetArrayElementAtIndex(1).vector2Value = new Vector2(4f, -3f);
            offs.GetArrayElementAtIndex(2).vector2Value = new Vector2(-4f, -3f);
            offs.GetArrayElementAtIndex(3).vector2Value = new Vector2(4f, 3f);
            rso.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            brain.SetArena(pos);
            boss.BeginIntro(Time.time);
            return (boss, brain);
        }

        static int Named(string name)
        {
            int n = 0;
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)) if (t.name.StartsWith(name) && t.gameObject.activeSelf) n++;
            return n;
        }

        [UnityTest]
        public IEnumerator Phase1_SummonsTwoPelitaEveryPeriod_MaxFour()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _) = MakeBoss(new Vector2(X, 0f), summonEvery: 0.4f);
            yield return Realtime(0.55f);
            int first = boss.Summoned.Count;
            yield return Realtime(1.6f);
            int later = boss.Summoned.Count;
            yield return new ExitPlayMode();
            Assert.AreEqual(2, first, "2 Pelita Sesat per panggilan");
            Assert.AreEqual(4, later, "paling banyak 4 panggilan hidup");
        }

        [UnityTest]
        public IEnumerator Phase2_ShrinksPlayerLightTo70()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _) = MakeBoss(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 40f);
            yield return null;
            float scale = player.LightRadiusScale;
            yield return new ExitPlayMode();
            Assert.AreEqual(0.7f, scale, 1e-4f);
        }

        [UnityTest]
        public IEnumerator Phase2_SpawnsTwoCrystalsTwoPillars_AndStopsSummoning()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _) = MakeBoss(new Vector2(X, 0f), summonEvery: 0.3f);
            yield return null;
            Hit(boss.Enemy, 40f);
            yield return null;
            int crystals = Named("TestCrystal"), pillars = Named("TestPillar");
            boss.CollapseSummoned();
            yield return Realtime(0.8f);
            int summons = boss.Summoned.Count;
            yield return new ExitPlayMode();
            Assert.AreEqual(2, crystals);
            Assert.AreEqual(2, pillars);
            Assert.AreEqual(0, summons, "fase 2 tidak memanggil");
        }

        [UnityTest]
        public IEnumerator Phase3_HalvesDamage()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _) = MakeBoss(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 70f);
            yield return null;
            float before = boss.Enemy.CurrentHp;
            Hit(boss.Enemy, 10f);
            float lost = before - boss.Enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(5f, lost, 1e-3f);
        }

        [UnityTest]
        public IEnumerator Phase3_StunnedTakesOneAndHalf()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _) = MakeBoss(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 70f);
            yield return null;
            boss.Enemy.Stun(Time.time + 0.5f);
            yield return null;
            float before = boss.Enemy.CurrentHp;
            Hit(boss.Enemy, 10f);
            float lost = before - boss.Enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(15f, lost, 1e-3f);
        }

        [UnityTest]
        public IEnumerator Phase3_StunExtendedToOneAndHalfSeconds()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _) = MakeBoss(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 70f);
            yield return null;
            boss.Enemy.Stun(Time.time + 0.2f);
            yield return Realtime(0.9f);
            bool still = boss.Enemy.IsStunned;
            yield return new ExitPlayMode();
            Assert.IsTrue(still, "stun Ledakan Cahaya ditahan 1,5 dtk");
        }

        [UnityTest]
        public IEnumerator Death_RestoresLightAndHunger()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            bool hunger = false;
            System.Action<bool> h = on => hunger = on;
            PemadamBrain.HungerChanged += h;
            var (boss, _) = MakeBoss(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 70f);
            yield return null;
            bool during = hunger;
            Hit(boss.Enemy, 999f);
            yield return null;
            float scale = player.LightRadiusScale;
            PemadamBrain.HungerChanged -= h;
            yield return new ExitPlayMode();
            Assert.IsTrue(during, "Kelaparan mulai di fase 3");
            Assert.IsFalse(hunger, "Kelaparan selesai saat mati");
            Assert.AreEqual(1f, scale, 1e-4f, "cahaya pemain pulih");
        }

        // M5b §8a: kematian boss hanya mencabut peredupnya sendiri; Kutukan Redup tetap.
        [UnityTest]
        public IEnumerator Death_KeepsCurseDimmer()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            player.SetDimmer(LightDimmers.Curse, 0.8f);
            var (boss, _) = MakeBoss(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 50f);
            yield return null;
            float during = player.LightRadiusScale;
            Hit(boss.Enemy, 999f);
            yield return null;
            float after = player.LightRadiusScale;
            yield return new ExitPlayMode();
            Assert.AreEqual(0.56f, during, 1e-4f, "kutukan x fase 2");
            Assert.AreEqual(0.8f, after, 1e-4f, "kutukan tetap setelah boss mati");
        }

        // Review akhir M5a: hanya stun yang lolos dari jeda kebal kontrol; buta tetap dibatasi (spec §4).
        [UnityTest]
        public IEnumerator Stun_IgnoresControlCooldown_BlindDoesNot()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _) = MakeBoss(new Vector2(X, 0f), controlCooldown: 5f);
            yield return null;
            var e = boss.Enemy;
            e.Blind(Time.time + 0.1f);
            yield return Realtime(0.25f);
            e.Blind(Time.time + 5f);
            bool blindAgain = e.IsStunnedOrBlind;
            e.Stun(Time.time + 0.1f);
            yield return Realtime(0.25f);
            e.Stun(Time.time + 5f);
            bool stunAgain = e.IsStunned;
            yield return new ExitPlayMode();
            Assert.IsFalse(blindAgain, "buta kedua ditolak selama jeda kebal");
            Assert.IsTrue(stunAgain, "stun selalu masuk");
        }

        [UnityTest]
        public IEnumerator Intro_NoSummons()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _) = MakeBoss(new Vector2(X, 0f), summonEvery: 0.2f);
            boss.BeginIntro(Time.time + 5f);
            yield return Realtime(0.6f);
            int n = boss.Summoned.Count;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, n);
        }
    }
}

using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M4c Task 8: Ossuarium Hidup dari prefab hasil builder (spec M4c §5.3, §5.7).
    public class OssuariumPlayModeTests
    {
        const float X = 100f;
        const string PrefabPath = "Assets/Runecrypt/Prefabs/Ossuarium.prefab";

        static GameObject Prefab => AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);

        static MiniBoss Spawn(Vector2 pos) =>
            Object.Instantiate(Prefab, pos, Quaternion.identity).GetComponent<MiniBoss>();

        static void Hit(Enemy e, float dmg) => e.TakeHit(new HitInfo(dmg, Element.None, false, e.transform.position));

        static int AliveOthers(Enemy boss)
        {
            int n = 0;
            foreach (var e in Enemy.Active) if (e != boss) n++;
            return n;
        }

        [UnityTest]
        public IEnumerator Phase1_Charges_StopsAtPillar_Dazed()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 10f, 0f));
            var pillar = new GameObject("Pillar") { layer = LayerMask.NameToLayer("Props") };
            pillar.transform.position = new Vector2(X + 5f, 0f);
            pillar.AddComponent<BoxCollider2D>().size = new Vector2(1f, 3f);
            var boss = Spawn(new Vector2(X, 0f));
            var charge = boss.GetComponent<ChargeAttack>();
            yield return FloorDirectorPlayModeTests.Until(() => charge.Dazed, 6f);
            bool dazed = charge.Dazed;
            float x = boss.transform.position.x;
            yield return new ExitPlayMode();
            Assert.IsTrue(dazed, "menyeruduk lalu pusing setelah menabrak pilar");
            Assert.Greater(x, X + 1f, "benar-benar menggelinding");
            Assert.Less(x, X + 4.5f, "berhenti di depan pilar");
        }

        [UnityTest]
        public IEnumerator CrossingThreshold_Summons2Tulang_AndSwapsSprite()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 30f, 30f));
            var boss = Spawn(new Vector2(X, 0f));
            yield return null;
            string before = boss.GetComponent<SpriteRenderer>().sprite.name;
            Hit(boss.Enemy, 41f); // 79/120
            yield return null;
            yield return null;
            string after = boss.GetComponent<SpriteRenderer>().sprite.name;
            int adds = AliveOthers(boss.Enemy);
            bool tulang = boss.Summoned.Count > 0 && boss.Summoned[0].Definition.displayName == "Tulang Penjaga";
            yield return new ExitPlayMode();
            StringAssert.StartsWith("ossuarium_idle", before);
            StringAssert.StartsWith("ossuarium_cracked", after, "satu lapisan rontok");
            Assert.AreEqual(2, adds, "2 Tulang Penjaga bangkit");
            Assert.IsTrue(tulang);
        }

        [UnityTest]
        public IEnumerator BigHit_TwoThresholds_Summons4()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 30f, 30f));
            var boss = Spawn(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 90f); // 30/120
            yield return null;
            int adds = AliveOthers(boss.Enemy);
            yield return new ExitPlayMode();
            Assert.AreEqual(4, adds, "rontok dua kali: 2 + 2 Tulang");
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Phase3_CoreLit_IsAlwaysLit()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 30f, 30f));
            var boss = Spawn(new Vector2(X, 0f));
            yield return null;
            bool litBefore = LightFieldHost.Field.IsLit(boss.transform.position);
            Hit(boss.Enemy, 90f);
            yield return null;
            bool litAfter = LightFieldHost.Field.IsLit(boss.transform.position);
            yield return new ExitPlayMode();
            Assert.IsFalse(litBefore, "fase 1: gelap");
            Assert.IsTrue(litAfter, "fase 3: inti terbuka menjadi cahaya aturan");
        }

        // Addendum spec 3 Des 2026: lajur telegraph sepanjang jarak gelinding nyata, berhenti di penghalang,
        // dan isinya merambat dari kosong ke penuh selama telegraph 0,8 dtk.
        [UnityTest]
        public IEnumerator ChargeLane_MatchesRoll_AndFills()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 10f, 0f));
            var boss = Spawn(new Vector2(X, 0f));
            var charge = boss.GetComponent<ChargeAttack>();
            yield return FloorDirectorPlayModeTests.Until(() => charge.TelegraphShown, 3f);
            float openLen = charge.LaneLength, reach = charge.RollReach, fillStart = charge.FillProgress;
            yield return SkillPlayModeTests.WaitGameSeconds(0.65f);
            float fillLate = charge.FillProgress;
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 10f, 0f));
            var pillar = new GameObject("Pillar") { layer = LayerMask.NameToLayer("Props") };
            pillar.transform.position = new Vector2(X + 5f, 0f);
            pillar.AddComponent<BoxCollider2D>().size = new Vector2(1f, 3f);
            var boss2 = Spawn(new Vector2(X, 0f));
            var charge2 = boss2.GetComponent<ChargeAttack>();
            yield return FloorDirectorPlayModeTests.Until(() => charge2.TelegraphShown, 3f);
            float laneEndX = charge2.LaneEnd.x;
            yield return new ExitPlayMode();

            Assert.Greater(reach, 5f);
            Assert.LessOrEqual(openLen, reach, "lajur tidak lebih panjang dari jarak gelinding");
            Assert.Greater(openLen, reach - 1.5f, "di ruang terbuka lajur hampir sepanjang gelinding");
            Assert.Less(fillStart, 0.3f, "isi mulai dari hampir kosong");
            Assert.Greater(fillLate, 0.75f, "isi hampir penuh menjelang seruduk");
            Assert.That(laneEndX, Is.InRange(X + 4.2f, X + 4.6f), "lajur berhenti di depan pilar");
        }

        internal static void AssertPattern(SerializedObject brain, string field, int count, int waves, float fan, bool aim, float spin = 0f)
        {
            var b = brain.FindProperty(field).objectReferenceValue as RadialBurst;
            Assert.IsNotNull(b, field);
            var so = new SerializedObject(b);
            Assert.AreEqual(count, so.FindProperty("count").intValue, field);
            Assert.AreEqual(waves, so.FindProperty("waves").intValue, field);
            Assert.AreEqual(fan, so.FindProperty("fanAngle").floatValue, 1e-4f, field);
            Assert.AreEqual(aim, so.FindProperty("aimAtPlayer").boolValue, field);
            Assert.AreEqual(spin, so.FindProperty("spin").floatValue, 1e-4f, field);
            Assert.IsNotNull(so.FindProperty("shotPrefab").objectReferenceValue, field);
        }

        [Test]
        public void Prefab_ValuesMatchSpec()
        {
            var go = Prefab;
            Assert.IsNotNull(go, "jalankan menu Runecrypt/M4c/Build Mini Boss");
            var enemy = go.GetComponent<Enemy>();
            Assert.AreEqual(120f, enemy.Definition.maxHp);
            Assert.IsTrue(enemy.Definition.ignoresKnockback);
            Assert.AreEqual(1f, enemy.Definition.contactDamage);
            var boss = go.GetComponent<MiniBoss>();
            CollectionAssert.AreEqual(new[] { 0.67f, 0.33f }, boss.Definition.phaseThresholds);
            Assert.AreEqual("Ossuarium Hidup", boss.Definition.displayName);
            var charge = new SerializedObject(go.GetComponent<ChargeAttack>());
            Assert.AreEqual(0.8f, charge.FindProperty("telegraph").floatValue, 1e-4f);
            Assert.AreEqual(1.5f, charge.FindProperty("maxRoll").floatValue, 1e-4f);
            Assert.AreEqual(1f, charge.FindProperty("daze").floatValue, 1e-4f);
            Assert.AreEqual(1.5f, charge.FindProperty("cooldown").floatValue, 1e-4f, "spike tekanan: jeda seruduk dipendekkan");
            Assert.AreEqual(1f, charge.FindProperty("damage").floatValue, 1e-4f);
            Assert.AreEqual(5f, enemy.Definition.controlCooldown, 1e-4f, "stun/buta sekali tiap 5 detik");
            var brain = new SerializedObject(go.GetComponent<OssuariumBrain>());
            Assert.AreEqual(2, brain.FindProperty("phase3Chain").intValue);
            Assert.AreEqual(1f, brain.FindProperty("phase3Cooldown").floatValue, 1e-4f);
            // Serangan jarak jauh (spec addendum 3 Des 2026): kipas serpih, spiral, cincin benturan.
            AssertPattern(brain, "volley", count: 5, waves: 3, fan: 50f, aim: true);
            AssertPattern(brain, "spiral", count: 3, waves: 30, fan: 360f, aim: false, spin: 14f);
            AssertPattern(brain, "impactBurst", count: 12, waves: 1, fan: 360f, aim: false);
            var heart = new SerializedObject(new SerializedObject(boss).FindProperty("heartPrefab").objectReferenceValue);
            Assert.AreEqual(2f, heart.FindProperty("heal").floatValue, 1e-4f, "satu hati penuh");
            Assert.GreaterOrEqual(go.transform.Find("Eyes").GetComponent<SpriteRenderer>().sortingOrder, 9);
        }
    }
}

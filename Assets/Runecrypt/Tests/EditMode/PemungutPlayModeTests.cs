using System.Collections;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M4c Task 9: Pemungut Sumbu dari prefab hasil builder (spec M4c §5.4, §5.7, Review Focus 5).
    public class PemungutPlayModeTests
    {
        const float X = 100f;
        const string PrefabPath = "Assets/Runecrypt/Prefabs/Pemungut.prefab";

        static GameObject Prefab => AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);

        static MiniBoss Spawn(Vector2 pos) =>
            Object.Instantiate(Prefab, pos, Quaternion.identity).GetComponent<MiniBoss>();

        static BreakablePart[] Lanterns(MiniBoss b) => b.GetComponentsInChildren<BreakablePart>(true);

        static void SkillHit(IDamageable d, Vector2 at) => d.TakeHit(new HitInfo(4f, Element.Fire, false, at));

        [UnityTest]
        public IEnumerator LanternBreak_LeavesFreeFlame_AndStaggers()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 30f, 30f));
            var boss = Spawn(new Vector2(X, 0f));
            yield return null;
            var lantern = Lanterns(boss)[0];
            Vector2 at = lantern.transform.position;
            float hp = boss.Enemy.CurrentHp;
            SkillHit(lantern, at);
            bool staggered = boss.GetComponent<PemungutBrain>().Staggered;
            bool lit = LightFieldHost.Field.IsLit(at);
            float hpAfter = boss.Enemy.CurrentHp;
            yield return SkillPlayModeTests.WaitGameSeconds(1.1f);
            bool later = boss.GetComponent<PemungutBrain>().Staggered;
            yield return new ExitPlayMode();
            Assert.IsTrue(lantern.Broken);
            Assert.IsTrue(lit, "nyala bebas menjadi cahaya aturan");
            Assert.IsTrue(staggered, "terhuyung");
            Assert.IsFalse(later, "terhuyung 1 dtk");
            Assert.AreEqual(hp, hpAfter, 1e-4f, "damage ke lentera tidak mengurangi HP Pemungut");
        }

        [UnityTest]
        public IEnumerator ThreeLanternsBroken_BossLitNearFlames()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 30f, 30f));
            var boss = Spawn(new Vector2(X, 0f));
            yield return null;
            bool before = LightFieldHost.Field.IsLit(boss.transform.position);
            foreach (var l in Lanterns(boss)) SkillHit(l, l.transform.position);
            bool after = LightFieldHost.Field.IsLit(boss.transform.position);
            yield return new ExitPlayMode();
            Assert.IsFalse(before);
            Assert.IsTrue(after, "Pemungut Tersingkap di dekat nyala bebas");
        }

        [UnityTest]
        public IEnumerator Snuffs_LitBrazier_WithinTenSeconds()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 30f, 30f));
            var pos = new Vector2(X + 4f, 0f);
            var brazier = MiniBossEnemyPlayModeTests.MakeBrazier(pos);
            brazier.TakeHit(new HitInfo(3f, Element.Fire, false, pos));
            Spawn(new Vector2(X, 0f));
            float t0 = Time.time;
            yield return FloorDirectorPlayModeTests.Until(() => !brazier.IsLit, 12f);
            float took = Time.time - t0;
            bool lit = brazier.IsLit;
            yield return new ExitPlayMode();
            Assert.IsFalse(lit, "Anglo dipadamkan");
            Assert.LessOrEqual(took, 10f);
        }

        // Review akhir I1: Anglo asli punya collider padat di layer Props; Pemungut tidak bisa menempel ke pusatnya.
        [UnityTest]
        public IEnumerator Snuffs_RealBrazierPrefab_WithinTenSeconds()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 30f, 30f));
            var pos = new Vector2(X + 4f, 0f);
            var prefab = AssetDatabase.LoadAssetAtPath<Brazier>("Assets/Runecrypt/Prefabs/Brazier.prefab");
            var brazier = Object.Instantiate(prefab, pos, Quaternion.identity);
            brazier.gameObject.SetActive(true);
            brazier.TakeHit(new HitInfo(3f, Element.Fire, false, pos));
            bool litAtStart = brazier.IsLit;
            Spawn(new Vector2(X, 0f));
            float t0 = Time.time;
            yield return FloorDirectorPlayModeTests.Until(() => !brazier.IsLit, 12f);
            float took = Time.time - t0;
            bool lit = brazier.IsLit;
            yield return new ExitPlayMode();
            Assert.IsTrue(litAtStart);
            Assert.IsFalse(lit, "Anglo asli dipadamkan");
            Assert.LessOrEqual(took, 10f);
        }

        // Review akhir I2: ayunan harus tetap terjadi SESUDAH jadwal memungut pertama (5 dtk) yang dilewati.
        [UnityTest]
        public IEnumerator NoLitTarget_KeepsSwinging()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 1.2f, 0f));
            var boss = Spawn(new Vector2(X, 0f));
            var swing = boss.GetComponent<ArcSwing>();
            float t0 = Time.time;
            int after = 0;
            swing.Finished += () => { if (Time.time > t0 + 5.5f) after++; };
            while (Time.time < t0 + 10f)
            {
                player.transform.position = (Vector2)boss.transform.position + new Vector2(1.2f, 0f); // pemain tetap dalam jangkauan galah
                yield return null;
            }
            yield return new ExitPlayMode();
            Assert.Greater(after, 0, "tetap mengayun galah setelah memungut dilewati");
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Phase2_SummonsTwoPelitaOnce()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 30f, 30f));
            var boss = Spawn(new Vector2(X, 0f));
            yield return null;
            boss.Enemy.TakeHit(new HitInfo(80f, Element.None, false, boss.transform.position)); // 64/144
            yield return SkillPlayModeTests.WaitGameSeconds(1.1f);
            boss.Enemy.TakeHit(new HitInfo(30f, Element.None, false, boss.transform.position));
            yield return null;
            int summoned = boss.Summoned.Count;
            string kind = summoned > 0 ? boss.Summoned[0].Definition.displayName : "";
            yield return new ExitPlayMode();
            Assert.AreEqual(2, summoned, "2 Pelita Sesat, sekali");
            Assert.AreEqual("Pelita Sesat", kind);
        }

        [UnityTest]
        public IEnumerator Death_BreaksRemainingLanterns_FlamesFlyToTorches()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 30f, 30f));
            var boss = Spawn(new Vector2(X, 0f));
            yield return null;
            var lanterns = Lanterns(boss);
            SkillHit(lanterns[0], lanterns[0].transform.position);
            bool allBroken = false;
            int embers = -1;
            boss.Defeated += b => { allBroken = lanterns.All(l => l.Broken); embers = b.ExtraEmbers.Count; };
            boss.Enemy.TakeHit(new HitInfo(999f, Element.None, false, boss.transform.position));
            yield return null;
            int flamesLeft = Object.FindObjectsByType<LightSourceBehaviour>(FindObjectsSortMode.None)
                .Count(s => s.name.StartsWith("FreeFlame"));
            yield return new ExitPlayMode();
            Assert.IsTrue(allBroken, "lentera tersisa pecah sebelum Defeated");
            Assert.AreEqual(3, embers, "tiga nyala curian menjadi asal bara roh");
            Assert.AreEqual(0, flamesLeft, "nyala bebas terbang ke obor");
        }

        [Test]
        public void Prefab_ValuesMatchSpec()
        {
            var go = Prefab;
            Assert.IsNotNull(go, "jalankan menu Runecrypt/M4c/Build Mini Boss");
            var enemy = go.GetComponent<Enemy>();
            Assert.AreEqual(144f, enemy.Definition.maxHp);
            Assert.IsTrue(enemy.Definition.ignoresKnockback);
            var boss = go.GetComponent<MiniBoss>();
            CollectionAssert.AreEqual(new[] { 0.5f }, boss.Definition.phaseThresholds);
            Assert.AreEqual("Pemungut Sumbu", boss.Definition.displayName);
            var swing = new SerializedObject(go.GetComponent<ArcSwing>());
            Assert.AreEqual(0.6f, swing.FindProperty("telegraph").floatValue, 1e-4f);
            Assert.AreEqual(1.8f, swing.FindProperty("radius").floatValue, 1e-4f);
            Assert.AreEqual(120f, swing.FindProperty("angle").floatValue, 1e-4f);
            var lob = new SerializedObject(go.GetComponent<LobStrike>());
            Assert.AreEqual(0.8f, lob.FindProperty("telegraph").floatValue, 1e-4f);
            Assert.AreEqual(1.5f, lob.FindProperty("radius").floatValue, 1e-4f);
            Assert.AreEqual(0.5f, new SerializedObject(go.GetComponent<LightSnuffer>()).FindProperty("telegraph").floatValue, 1e-4f);
            var brain = new SerializedObject(go.GetComponent<PemungutBrain>());
            Assert.AreEqual(2f, brain.FindProperty("minRange").floatValue, 1e-4f);
            Assert.AreEqual(4f, brain.FindProperty("maxRange").floatValue, 1e-4f);
            Assert.AreEqual(10f, brain.FindProperty("snuffInterval").floatValue, 1e-4f);
            Assert.AreEqual(1f, brain.FindProperty("staggerSeconds").floatValue, 1e-4f);
            Assert.AreEqual(2.5f, lob.FindProperty("cooldown").floatValue, 1e-4f);
            Assert.AreEqual(1.4f, brain.FindProperty("phase2LobCooldown").floatValue, 1e-4f);
            Assert.AreEqual(5f, enemy.Definition.controlCooldown, 1e-4f);
            OssuariumPlayModeTests.AssertPattern(brain, "lanternVolley", count: 3, waves: 2, fan: 24f, aim: true);
            OssuariumPlayModeTests.AssertPattern(brain, "flameSpiral", count: 4, waves: 24, fan: 360f, aim: false, spin: -11f);
            var origins = new SerializedObject(brain.FindProperty("lanternVolley").objectReferenceValue).FindProperty("origins");
            Assert.AreEqual(3, origins.arraySize, "semburan keluar dari ketiga lentera");
            var lanterns = go.GetComponentsInChildren<BreakablePart>(true);
            Assert.AreEqual(3, lanterns.Length, "3 lentera");
            foreach (var l in lanterns)
            {
                var so = new SerializedObject(l);
                Assert.AreEqual(6f, so.FindProperty("hp").floatValue, 1e-4f);
                var flame = (GameObject)so.FindProperty("freeFlamePrefab").objectReferenceValue;
                Assert.AreEqual(2f, flame.GetComponentInChildren<LightSourceBehaviour>().Radius, 1e-4f);
            }
        }
    }
}

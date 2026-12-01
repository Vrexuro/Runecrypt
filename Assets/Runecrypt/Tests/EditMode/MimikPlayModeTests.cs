using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Runecrypt.Tests
{
    // M3b Task 6 (Docs/plans/2026-12-01-m3b-sisi-petir.md): Mimik, peti tidur sementara, dan hadiah relic.
    // Peti tidur adalah pengganti sementara peti boss (M5).
    public class MimikPlayModeTests
    {
        const float X = 100f;

        static Enemy MakeMimic(Vector2 pos)
        {
            var d = ScriptableObject.CreateInstance<EnemyDefinition>();
            d.maxHp = 36f; d.moveSpeed = 1f;
            var go = new GameObject("TestMimik") { layer = LayerMask.NameToLayer("Enemies") };
            go.SetActive(false);
            go.transform.position = pos;
            go.AddComponent<Rigidbody2D>().gravityScale = 0f;
            go.AddComponent<CircleCollider2D>().radius = 0.4f;
            var enemy = go.AddComponent<Enemy>();
            var so = new SerializedObject(enemy);
            so.FindProperty("definition").objectReferenceValue = d;
            so.FindProperty("lightRules").objectReferenceValue = ScriptableObject.CreateInstance<LightRules>();
            so.ApplyModifiedPropertiesWithoutUndo();
            var brain = go.AddComponent<HopBrain>();
            var bso = new SerializedObject(brain);
            bso.FindProperty("marker").objectReferenceValue = new GameObject("Marker").AddComponent<SpriteRenderer>();
            bso.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            return enemy;
        }

        static IEnumerator WaitUntilOrTimeout(Func<bool> done, float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        static IEnumerator WaitGameSeconds(float seconds)
        {
            float target = Time.time + seconds;
            yield return WaitUntilOrTimeout(() => Time.time >= target, seconds * 3f + 2f);
        }

        [UnityTest]
        public IEnumerator Mimic_HopsTowardPlayer()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var mimic = MakeMimic(new Vector2(X + 2.5f, 0f));
            var brain = mimic.GetComponent<HopBrain>();
            float d0 = Vector2.Distance(mimic.transform.position, player.transform.position);
            yield return WaitUntilOrTimeout(() => brain.Phase == HopPhase.Mark && brain.MarkerShown, 2f);
            bool marked = brain.MarkerShown;
            yield return WaitGameSeconds(0.8f);
            float d1 = Vector2.Distance(mimic.transform.position, player.transform.position);
            yield return new ExitPlayMode();
            Assert.IsTrue(marked, "tanda pendaratan tampil sebelum lompat");
            Assert.Less(d1, d0 - 1f, "melompat mendekati pemain");
        }

        [UnityTest]
        public IEnumerator Mimic_StunnedDuringMark_NoJump_MarkerHidden()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var mimic = MakeMimic(new Vector2(X + 2.5f, 0f));
            var brain = mimic.GetComponent<HopBrain>();
            yield return WaitUntilOrTimeout(() => brain.Phase == HopPhase.Mark && brain.MarkerShown, 2f);
            bool marked = brain.MarkerShown;
            mimic.Stun(Time.time + 3f);
            yield return null;
            bool hidden = !brain.MarkerShown;
            Vector2 p0 = mimic.transform.position;
            yield return WaitGameSeconds(0.8f);
            Vector2 p1 = mimic.transform.position;
            yield return new ExitPlayMode();
            Assert.IsTrue(marked);
            Assert.IsTrue(hidden, "stun menyembunyikan tanda");
            Assert.AreEqual(p0.x, p1.x, 0.05f, "tidak melompat selama stun");
        }

        static MimicSleeper MakeSleeper(Vector2 pos, Enemy template)
        {
            var go = new GameObject("MimicSleeper");
            go.SetActive(false);
            go.transform.position = pos;
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<BoxCollider2D>().size = new Vector2(0.9f, 0.8f);
            var sleeper = go.AddComponent<MimicSleeper>();
            var so = new SerializedObject(sleeper);
            so.FindProperty("mimicPrefab").objectReferenceValue = template;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            return sleeper;
        }

        static int ActiveEnemies() => Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;

        [UnityTest]
        public IEnumerator Mimic_Sleeper_WakesWhenPlayerNear_OrFireHit()
        {
            yield return new EnterPlayMode();
            var template = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 200f, 0f), 36f);
            template.gameObject.SetActive(false);
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 10f));
            var a = MakeSleeper(new Vector2(X, 0f), template);
            var b = MakeSleeper(new Vector2(X + 20f, 20f), template);
            yield return WaitGameSeconds(0.2f);
            bool aSleeping = a != null;
            int before = ActiveEnemies();
            var body = player.GetComponent<Rigidbody2D>();
            body.position = new Vector2(X + 1f, 0f);
            player.transform.position = new Vector2(X + 1f, 0f);
            yield return WaitUntilOrTimeout(() => a == null, 2f);
            bool aWoke = a == null;
            int afterNear = ActiveEnemies();
            var woken = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).FirstOrDefault();
            Vector2 wokenPos = woken != null ? (Vector2)woken.transform.position : Vector2.zero;
            b.TakeHit(new HitInfo(3f, Element.Fire, false, new Vector2(X + 19f, 20f)));
            yield return WaitUntilOrTimeout(() => b == null, 2f);
            bool bWoke = b == null;
            int afterHit = ActiveEnemies();
            yield return new ExitPlayMode();
            Assert.IsTrue(aSleeping, "peti tidur selama pemain jauh");
            Assert.AreEqual(0, before);
            Assert.IsTrue(aWoke, "pemain dalam 1,5 tile membangunkan Mimik");
            Assert.AreEqual(1, afterNear);
            Assert.AreEqual(X, wokenPos.x, 0.05f, "Mimik muncul di posisi peti");
            Assert.IsTrue(bWoke, "tembakan api membangunkan Mimik");
            Assert.AreEqual(2, afterHit);
        }

        static RelicDefinition[] Pool() =>
            Enumerable.Range(0, 3).Select(i =>
            {
                var r = ScriptableObject.CreateInstance<RelicDefinition>();
                r.name = "TestRelic" + i;
                return r;
            }).ToArray();

        static void SpawnReward(RelicDefinition[] pool, RelicPickup pickupTemplate)
        {
            var go = new GameObject("ChestReward");
            go.SetActive(false);
            go.transform.position = new Vector2(X, 50f);
            var reward = go.AddComponent<ChestReward>();
            var so = new SerializedObject(reward);
            var list = so.FindProperty("relicPool");
            list.arraySize = pool.Length;
            for (int i = 0; i < pool.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = pool[i];
            so.FindProperty("pickupPrefab").objectReferenceValue = pickupTemplate;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
        }

        static RelicPickup MakePickupTemplate()
        {
            var go = new GameObject("PickupTemplate");
            go.SetActive(false);
            go.transform.position = new Vector2(X + 300f, 0f);
            go.AddComponent<CircleCollider2D>().isTrigger = true;
            return go.AddComponent<RelicPickup>();
        }

        static RelicPickup[] LivePickups() => Object.FindObjectsByType<RelicPickup>(FindObjectsSortMode.None);

        [UnityTest]
        public IEnumerator Mimic_Death_DropsUnownedRelic_FromChestStream()
        {
            yield return new EnterPlayMode();
            var pool = Pool();
            var template = MakePickupTemplate();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var seed = RunSeed.New();

            Run.ForceNextSeed(seed);
            Run.BeginNext();
            SpawnReward(pool, template);
            yield return WaitUntilOrTimeout(() => LivePickups().Length == 1, 2f);
            var first = LivePickups().Select(p => p.Relic).FirstOrDefault();
            foreach (var p in LivePickups()) Object.Destroy(p.gameObject);
            yield return null;

            Run.ForceNextSeed(seed);
            Run.BeginNext();
            SpawnReward(pool, template);
            yield return WaitUntilOrTimeout(() => LivePickups().Length == 1, 2f);
            var second = LivePickups().Select(p => p.Relic).FirstOrDefault();
            foreach (var p in LivePickups()) Object.Destroy(p.gameObject);
            yield return null;

            player.AddRelic(pool[0]);
            player.AddRelic(pool[1]);
            SpawnReward(pool, template);
            yield return WaitUntilOrTimeout(() => LivePickups().Length == 1, 2f);
            var unowned = LivePickups().Select(p => p.Relic).FirstOrDefault();
            Run.ResetForTests();
            yield return new ExitPlayMode();
            Assert.IsNotNull(first, "Mimik menjatuhkan relic");
            Assert.Contains(first, pool);
            Assert.AreSame(first, second, "seed sama, relic sama (stream chest)");
            Assert.AreSame(pool[2], unowned, "hanya relic yang belum dimiliki");
        }

        [UnityTest]
        public IEnumerator Mimic_Death_AllRelicsOwned_HealsFull()
        {
            yield return new EnterPlayMode();
            var pool = Pool();
            var template = MakePickupTemplate();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            foreach (var r in pool) player.AddRelic(r);
            yield return null;
            player.Health.TakeDamage(2f);
            float hurt = player.Health.Current;
            SpawnReward(pool, template);
            yield return WaitGameSeconds(0.2f);
            int pickups = LivePickups().Length;
            float healed = player.Health.Current;
            float max = player.Health.Max;
            yield return new ExitPlayMode();
            Assert.Less(hurt, max);
            Assert.AreEqual(0, pickups, "tidak ada relic tersisa");
            Assert.AreEqual(max, healed, 1e-4f, "diganti pemulihan HP penuh (GDD §6.4)");
        }
    }
}

using System;
using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Runecrypt.Tests
{
    // M3b Task 4 (Docs/plans/2026-12-01-m3b-sisi-petir.md): Jubah Guntur, teleport dan kilatan bertelegraph.
    public class JubahGunturPlayModeTests
    {
        const float X = 100f;

        static LightningBolt AddBolt(Transform parent)
        {
            var go = new GameObject("Bolt");
            go.SetActive(false);
            go.transform.SetParent(parent, false);
            var bolt = go.AddComponent<LightningBolt>();
            var so = new SerializedObject(bolt);
            so.FindProperty("telegraphLine").objectReferenceValue = new GameObject("Telegraph").AddComponent<SpriteRenderer>();
            so.FindProperty("boltLine").objectReferenceValue = new GameObject("BoltLine").AddComponent<SpriteRenderer>();
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            return bolt;
        }

        internal static Enemy MakeRobe(Vector2 pos, float drift = 0.2f, ReactionDefinition reaction = null)
        {
            var d = ScriptableObject.CreateInstance<EnemyDefinition>();
            d.maxHp = 100f; d.moveSpeed = 0f; d.element = Element.Lightning;
            var go = new GameObject("TestRobe") { layer = LayerMask.NameToLayer("Enemies") };
            go.SetActive(false);
            go.transform.position = pos;
            go.AddComponent<Rigidbody2D>().gravityScale = 0f;
            go.AddComponent<CircleCollider2D>().radius = 0.4f;
            var enemy = go.AddComponent<Enemy>(); // dulu: RequireComponent di BlinkBrain akan menambah Enemy kedua
            var brain = go.AddComponent<BlinkBrain>();
            var so = new SerializedObject(enemy);
            so.FindProperty("definition").objectReferenceValue = d;
            so.FindProperty("lightRules").objectReferenceValue = ScriptableObject.CreateInstance<LightRules>();
            if (reaction != null)
            {
                var book = so.FindProperty("reactionBook");
                book.arraySize = 1;
                book.GetArrayElementAtIndex(0).objectReferenceValue = reaction;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            var bso = new SerializedObject(brain);
            bso.FindProperty("drift").floatValue = drift;
            bso.FindProperty("bolt").objectReferenceValue = AddBolt(go.transform);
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

        static void Box(Vector2 pos, string layer, Vector2 size)
        {
            var go = new GameObject("Block") { layer = LayerMask.NameToLayer(layer) };
            go.transform.position = pos;
            go.AddComponent<BoxCollider2D>().size = size;
        }

        [UnityTest]
        public IEnumerator JubahGuntur_BoltHitsPlayerOnlyAfterTelegraph()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var robe = MakeRobe(new Vector2(X + 3f, 0f));
            var brain = robe.GetComponent<BlinkBrain>();
            yield return WaitUntilOrTimeout(() => brain.Phase == BlinkPhase.Telegraph, 3f);
            bool telegraphed = brain.Phase == BlinkPhase.Telegraph;
            float dist = Vector2.Distance(robe.transform.position, player.transform.position);
            float hp0 = player.Health.Current;
            yield return WaitGameSeconds(0.45f);
            float hpTelegraph = player.Health.Current;
            yield return WaitUntilOrTimeout(() => brain.Phase == BlinkPhase.Recover, 2f);
            float hpAfter = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.IsTrue(telegraphed);
            Assert.AreEqual(4f, dist, 0.05f, "teleport ke 4 tile dari pemain");
            Assert.AreEqual(hp0, hpTelegraph, 1e-4f, "tidak ada damage selama telegraph");
            Assert.AreEqual(hp0 - 1f, hpAfter, 1e-4f, "kilatan memberi 1 damage");
        }

        [UnityTest]
        public IEnumerator JubahGuntur_StunnedDuringTelegraph_NoBolt_LineHidden()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var robe = MakeRobe(new Vector2(X + 3f, 0f));
            var brain = robe.GetComponent<BlinkBrain>();
            var bolt = robe.GetComponentInChildren<LightningBolt>();
            yield return WaitUntilOrTimeout(() => brain.Phase == BlinkPhase.Telegraph, 3f);
            bool shown = bolt.TelegraphShown;
            float hp0 = player.Health.Current;
            robe.Stun(Time.time + 3f);
            yield return null;
            bool hidden = !bolt.TelegraphShown;
            yield return WaitGameSeconds(1.2f);
            float hp1 = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.IsTrue(shown, "garis telegraph tampil");
            Assert.IsTrue(hidden, "stun menyembunyikan telegraph");
            Assert.AreEqual(hp0, hp1, 1e-4f, "kilatan batal");
        }

        [UnityTest]
        public IEnumerator JubahGuntur_BoltStopsAtWall_AndIgnoresEnemies()
        {
            yield return new EnterPlayMode();
            var holder = new GameObject("Holder");
            var bolt = AddBolt(holder.transform);
            var blocked = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 5f, 20f));
            Box(new Vector2(X + 2.5f, 20f), "Walls", new Vector2(0.5f, 3f));
            var enemy = LightBurstPlayModeTests.MakeEnemyOnLayer(new Vector2(X + 1.5f, 20f), 100f);
            yield return new WaitForFixedUpdate();
            float blockedHp0 = blocked.Health.Current;
            bolt.Fire(new Vector2(X, 20f), Vector2.right);
            float blockedHp1 = blocked.Health.Current;
            float enemyHp = enemy.CurrentHp;
            Object.Destroy(blocked.gameObject);
            yield return null;
            var open = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 5f, 30f));
            yield return new WaitForFixedUpdate();
            float openHp0 = open.Health.Current;
            bolt.Fire(new Vector2(X, 30f), Vector2.right);
            float openHp1 = open.Health.Current;
            yield return new ExitPlayMode();
            Assert.AreEqual(blockedHp0, blockedHp1, 1e-4f, "kilatan berhenti di dinding");
            Assert.AreEqual(100f, enemyHp, 1e-4f, "kilatan tidak melukai musuh");
            Assert.AreEqual(openHp0 - 1f, openHp1, 1e-4f, "tanpa dinding pemain kena");
        }

        [UnityTest]
        public IEnumerator JubahGuntur_AllCandidatesBlocked_StaysInPlace()
        {
            yield return new EnterPlayMode();
            Vector2 p = new Vector2(X, 0f), start = new Vector2(X + 3f, 0f);
            CryptKitPlayModeTests.MakePlayer(p);
            foreach (var c in BlinkTarget.Candidates(p, start, 4f, false)) Box(c, "Props", new Vector2(0.9f, 0.9f));
            var robe = MakeRobe(start);
            var brain = robe.GetComponent<BlinkBrain>();
            yield return WaitUntilOrTimeout(() => brain.Phase == BlinkPhase.Telegraph, 3f);
            bool telegraphed = brain.Phase == BlinkPhase.Telegraph;
            Vector2 pos = robe.transform.position;
            yield return new ExitPlayMode();
            Assert.IsTrue(telegraphed);
            Assert.AreEqual(start.x, pos.x, 0.05f, "tetap di tempat, tidak masuk ke props");
            Assert.AreEqual(start.y, pos.y, 0.05f);
        }

        [UnityTest]
        public IEnumerator JubahGuntur_FireHit_SpawnsLightBurst()
        {
            yield return new EnterPlayMode();
            var robe = MakeRobe(new Vector2(X, 40f), 5f, LightBurstPlayModeTests.MakeDef());
            yield return null;
            robe.TakeHit(new HitInfo(3f, Element.Fire, false, new Vector2(X - 1f, 40f)));
            int bursts = Object.FindObjectsByType<LightBurst>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length - 1;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, bursts, "Jubah Guntur terkena api memicu Ledakan Cahaya");
        }
    }
}

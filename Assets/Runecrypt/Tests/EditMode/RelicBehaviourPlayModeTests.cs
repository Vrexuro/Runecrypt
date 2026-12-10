using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Relic berperilaku (spec M4b-2a §5): prefab perilaku dan event Dashed.
    public class RelicBehaviourPlayModeTests
    {
        const float X = 300f;

        class Marker : MonoBehaviour { }

        static RelicDefinition RelicWith(GameObject behaviour)
        {
            var r = ScriptableObject.CreateInstance<RelicDefinition>();
            r.displayName = "Test";
            r.behaviour = behaviour;
            return r;
        }

        [UnityTest]
        public IEnumerator AddRelic_SpawnsBehaviourAsChild()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var prefab = new GameObject("Behaviour");
            prefab.AddComponent<Marker>();
            prefab.SetActive(false); // templat di scene, bukan aset; salinannya diaktifkan
            player.AddRelic(RelicWith(prefab));
            var markers = player.GetComponentsInChildren<Marker>(true);
            bool active = markers.Length == 1 && markers[0].gameObject.activeSelf;
            Vector3 local = markers.Length == 1 ? markers[0].transform.localPosition : Vector3.one;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, markers.Length);
            Assert.IsTrue(active);
            Assert.AreEqual(Vector3.zero, local);
        }

        [UnityTest]
        public IEnumerator RelicWithoutBehaviour_SpawnsNothing()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            int before = player.transform.childCount;
            player.AddRelic(RelicWith(null));
            int after = player.transform.childCount;
            yield return new ExitPlayMode();
            Assert.AreEqual(before, after);
        }

        [UnityTest]
        public IEnumerator Dash_RaisesDashedOnceWithStartAndEnd()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            int count = 0;
            Vector2 start = default, end = default;
            player.Dashed += (s, e) => { count++; start = s; end = e; };
            yield return new WaitForFixedUpdate();
            player.StartDash(Vector2.right);
            float giveUp = Time.realtimeSinceStartup + 5f;
            float t0 = Time.time;
            while (Time.time < t0 + 0.6f && Time.realtimeSinceStartup < giveUp) yield return null;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, count);
            Assert.AreEqual(X, start.x, 0.05f);
            Assert.Greater(end.x, start.x + 1f);
        }

        // ---------- Task 4: Rantai Nyala ----------
        static Enemy E(Vector2 pos, float hp = 100f) => ProgressionPlayModeTests.MakeEnemy(pos, ProgressionPlayModeTests.Def(hp, 0));

        static void Lamp(Vector2 pos, float radius) =>
            new GameObject("Lamp") { transform = { position = pos } }.AddComponent<LightSourceBehaviour>().Radius = radius;

        static void Chain() => new GameObject("BurnChain").AddComponent<BurnChain>();

        static void Kill(Enemy e) => e.TakeHit(new HitInfo(999f, Element.None, false, (Vector2)e.transform.position + Vector2.left));

        static IEnumerator Settle()
        {
            yield return null;
            Physics2D.SyncTransforms();
        }

        [UnityTest]
        public IEnumerator BurnChain_BurningDeathSpreadsToNearestLit()
        {
            yield return new EnterPlayMode();
            Lamp(new Vector2(X, 0f), 6f);
            Chain();
            var a = E(new Vector2(X + 1f, 0f));
            var near = E(new Vector2(X + 3f, 0f));
            var far = E(new Vector2(X + 4.5f, 0f));
            yield return Settle();
            a.ApplyBurn(3f, 1f);
            Kill(a);
            bool nearBurns = near.IsBurning, farBurns = far.IsBurning;
            yield return new ExitPlayMode();
            Assert.IsTrue(nearBurns, "musuh terang terdekat tertular");
            Assert.IsFalse(farBurns, "hanya satu sasaran");
        }

        [UnityTest]
        public IEnumerator BurnChain_UnlitEnemyNotChosen()
        {
            yield return new EnterPlayMode();
            Lamp(new Vector2(X, 0f), 1.5f);
            Chain();
            var a = E(new Vector2(X + 1f, 0f));
            var dark = E(new Vector2(X + 3.5f, 0f));
            yield return Settle();
            a.ApplyBurn(3f, 1f);
            Kill(a);
            bool burns = dark.IsBurning;
            yield return new ExitPlayMode();
            Assert.IsFalse(burns);
        }

        [UnityTest]
        public IEnumerator BurnChain_OutOfRangeNotChosen()
        {
            yield return new EnterPlayMode();
            Lamp(new Vector2(X, 0f), 8f);
            Chain();
            var a = E(new Vector2(X + 1f, 0f));
            var b = E(new Vector2(X + 6f, 0f));
            yield return Settle();
            a.ApplyBurn(3f, 1f);
            Kill(a);
            bool burns = b.IsBurning;
            yield return new ExitPlayMode();
            Assert.IsFalse(burns, "5 tile, di luar radius 4");
        }

        [UnityTest]
        public IEnumerator BurnChain_NoOtherEnemy_DoesNothing()
        {
            yield return new EnterPlayMode();
            Lamp(new Vector2(X, 0f), 6f);
            Chain();
            var a = E(new Vector2(X + 1f, 0f));
            yield return Settle();
            a.ApplyBurn(3f, 1f);
            Kill(a);
            yield return null;
            yield return new ExitPlayMode();
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator BurnChain_NotBurning_DoesNotSpread()
        {
            yield return new EnterPlayMode();
            Lamp(new Vector2(X, 0f), 6f);
            Chain();
            var a = E(new Vector2(X + 1f, 0f));
            var b = E(new Vector2(X + 2f, 0f));
            yield return Settle();
            Kill(a);
            bool burns = b.IsBurning;
            yield return new ExitPlayMode();
            Assert.IsFalse(burns);
        }

        [UnityTest]
        public IEnumerator BurnChain_CollapsedEnemyDoesNotSpread()
        {
            yield return new EnterPlayMode();
            Lamp(new Vector2(X, 0f), 6f);
            Chain();
            var a = E(new Vector2(X + 1f, 0f));
            var b = E(new Vector2(X + 2f, 0f));
            yield return Settle();
            a.ApplyBurn(3f, 1f);
            a.Collapse();
            bool burns = b.IsBurning;
            yield return new ExitPlayMode();
            Assert.IsFalse(burns);
        }

        [UnityTest]
        public IEnumerator BurnChain_KilledByLastBurnTick_StillSpreads()
        {
            yield return new EnterPlayMode();
            Lamp(new Vector2(X, 0f), 6f);
            Chain();
            var a = E(new Vector2(X + 1f, 0f), hp: 2f);
            var b = E(new Vector2(X + 2f, 0f));
            yield return Settle();
            a.ApplyBurn(1f, 5f); // satu tick di akhir durasi, dan tick itu membunuh
            float t0 = Time.time, giveUp = Time.realtimeSinceStartup + 5f;
            while (a.CurrentHp > 0f && Time.time < t0 + 2f && Time.realtimeSinceStartup < giveUp) yield return null;
            bool dead = a.CurrentHp <= 0f, burns = b.IsBurning;
            yield return new ExitPlayMode();
            Assert.IsTrue(dead, "tick Terbakar membunuh");
            Assert.IsTrue(burns);
        }

        // ---------- Task 5: Tengkorak Pijar ----------
        [UnityTest]
        public IEnumerator OrbitSkull_HitsEnemyOncePerCooldown()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var skullGo = new GameObject("OrbitSkull");
            skullGo.SetActive(false);
            var skull = skullGo.AddComponent<OrbitSkull>();
            var so = new UnityEditor.SerializedObject(skull);
            so.FindProperty("period").floatValue = 10000f; // praktis diam di kanan pemain
            so.ApplyModifiedPropertiesWithoutUndo();
            skullGo.transform.SetParent(player.transform, false);
            skullGo.SetActive(true);
            var enemy = E(new Vector2(X + 1.5f, 0f));
            int hits = 0;
            enemy.Damaged += _ => hits++;
            float t0 = Time.time, giveUp = Time.realtimeSinceStartup + 5f;
            while (Time.time < t0 + 1.1f && Time.realtimeSinceStartup < giveUp) yield return null;
            float hp = enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(3, hits, "kena pada 0; 0,5; 1,0 detik");
            Assert.Less(hp, 100f);
            Assert.GreaterOrEqual(hp, 100f - 3 * 3f * 1.25f - 1e-3f, "3 damage per sentuhan (+25% kalau terang)");
        }

        // ---------- Task 6: Sayap Jelaga ----------
        static FirePatch PatchTemplate()
        {
            var go = new GameObject("FirePatchTemplate");
            go.SetActive(false);
            go.transform.position = new Vector2(X + 500f, 0f);
            return go.AddComponent<FirePatch>();
        }

        static FirePatch Patch(Vector2 pos)
        {
            var go = new GameObject("FirePatch");
            go.transform.position = pos;
            return go.AddComponent<FirePatch>();
        }

        static IEnumerator Wait(float seconds)
        {
            float t0 = Time.time, giveUp = Time.realtimeSinceStartup + seconds + 4f;
            while (Time.time < t0 + seconds && Time.realtimeSinceStartup < giveUp) yield return null;
        }

        [UnityTest]
        public IEnumerator FirePatch_HitsEveryHalfSecond_ThenExpires()
        {
            yield return new EnterPlayMode();
            var enemy = E(new Vector2(X, 0f));
            yield return Settle();
            var patch = Patch(new Vector2(X, 0f));
            yield return Wait(2.3f);
            bool gone = patch == null;
            int hits = gone ? -1 : patch.Hits;
            float hp = enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.IsTrue(gone, "petak hilang setelah 2 detik");
            Assert.Less(hp, 100f - 4 * 2f + 1e-3f, "4 tick x 2 damage, ditambah Terbakar");
        }

        [UnityTest]
        public IEnumerator FirePatch_CountsFourHits()
        {
            yield return new EnterPlayMode();
            E(new Vector2(X, 0f));
            yield return Settle();
            var patch = Patch(new Vector2(X, 0f));
            yield return Wait(1.9f);
            int hits = patch != null ? patch.Hits : -1;
            yield return new ExitPlayMode();
            Assert.AreEqual(4, hits, "kena pada 0; 0,5; 1,0; 1,5 detik");
        }

        [UnityTest]
        public IEnumerator FirePatch_IgnoresPlayer()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            float before = player.Health.Current;
            yield return Settle();
            Patch(new Vector2(X, 0f));
            yield return Wait(1f);
            float after = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.AreEqual(before, after, 1e-4f);
        }

        [UnityTest]
        public IEnumerator DashTrail_LeavesThreePatchesAlongDash()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var template = PatchTemplate();
            var trailGo = new GameObject("DashTrail");
            trailGo.SetActive(false);
            var trail = trailGo.AddComponent<DashTrail>();
            var so = new UnityEditor.SerializedObject(trail);
            so.FindProperty("patchPrefab").objectReferenceValue = template;
            so.ApplyModifiedPropertiesWithoutUndo();
            trailGo.transform.SetParent(player.transform, false);
            trailGo.SetActive(true);
            yield return new WaitForFixedUpdate();
            player.StartDash(Vector2.right);
            yield return Wait(0.6f);
            var patches = Object.FindObjectsByType<FirePatch>(FindObjectsSortMode.None);
            int live = 0;
            bool between = true;
            foreach (var p in patches)
            {
                if (p == template) continue;
                live++;
                float x = p.transform.position.x;
                between &= x > X && x < player.transform.position.x;
            }
            yield return new ExitPlayMode();
            Assert.AreEqual(3, live);
            Assert.IsTrue(between, "petak di antara titik awal dan akhir dash");
        }

        // ---------- Review akhir ----------
        static OrbitSkull StillSkull(PlayerController player)
        {
            var go = new GameObject("OrbitSkull");
            go.SetActive(false);
            var skull = go.AddComponent<OrbitSkull>();
            var so = new UnityEditor.SerializedObject(skull);
            so.FindProperty("period").floatValue = 10000f;
            so.ApplyModifiedPropertiesWithoutUndo();
            return skull;
        }

        // C1: tengkorak membunuh musuh (Enemy.Active berubah) saat masih menelusuri daftar.
        [UnityTest]
        public IEnumerator OrbitSkull_KillingHit_WithSecondEnemy_NoException()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var a = E(new Vector2(X + 1.5f, 0f), hp: 1f);
            var b = E(new Vector2(X + 1.5f, 0.1f), hp: 1f);
            var skull = StillSkull(player);
            skull.transform.SetParent(player.transform, false);
            skull.gameObject.SetActive(true);
            yield return Wait(0.3f);
            bool bothDead = a.CurrentHp <= 0f && b.CurrentHp <= 0f;
            yield return new ExitPlayMode();
            Assert.IsTrue(bothDead, "kedua musuh kena dalam satu frame tanpa exception");
        }

        // I1: satu pukulan petak api menghapus beberapa musuh dari Enemy.Active sekaligus.
        [UnityTest]
        public IEnumerator FirePatch_HitRemovesSeveralEnemies_NoException()
        {
            yield return new EnterPlayMode();
            var a = E(new Vector2(X, 0f), hp: 50f);
            var b = E(new Vector2(X, 0.1f), hp: 1f);
            System.Action<Enemy> collapse = e => { if (e == b && a.CurrentHp > 0f) a.TakeHit(new HitInfo(999f, Element.None, false, new Vector2(X - 1f, 0f))); };
            Enemy.AnyDied += collapse;
            yield return Settle();
            Patch(new Vector2(X, 0f));
            yield return Wait(0.2f);
            Enemy.AnyDied -= collapse;
            bool bothDead = a.CurrentHp <= 0f && b.CurrentHp <= 0f;
            yield return new ExitPlayMode();
            Assert.IsTrue(bothDead);
        }

        // I2: setelah pemain mati, perilaku relic berhenti.
        [UnityTest]
        public IEnumerator RelicBehaviour_StopsWhenPlayerDies()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var template = StillSkull(player);
            player.AddRelic(RelicWith(template.gameObject));
            player.Health.TakeDamage(999f);
            var enemy = E(new Vector2(X + 1.5f, 0f));
            yield return Wait(0.6f);
            float hp = enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(100f, hp, 1e-4f, "tengkorak tidak melukai setelah pemain mati");
        }

        // M1: dash yang terputus pindah ruangan (pemain dipindah lewat pintu) tidak mengirim jalur dash.
        [UnityTest]
        public IEnumerator Dash_TeleportedMidDash_DoesNotRaiseDashed()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            int count = 0;
            player.Dashed += (s, e) => count++;
            yield return new WaitForFixedUpdate();
            player.StartDash(Vector2.right);
            yield return new WaitForFixedUpdate();
            player.GetComponent<Rigidbody2D>().position = new Vector2(X + 40f, 0f);
            player.transform.position = new Vector2(X + 40f, 0f);
            yield return Wait(0.6f);
            yield return new ExitPlayMode();
            Assert.AreEqual(0, count);
        }
    }
}

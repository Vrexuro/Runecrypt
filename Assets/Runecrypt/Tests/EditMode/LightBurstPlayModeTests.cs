using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M3b Task 2 (Docs/plans/2026-12-01-m3b-sisi-petir.md): reaksi Ledakan Cahaya dan stat Gema Guntur.
    public class LightBurstPlayModeTests
    {
        const float X = 100f;

        internal static ReactionDefinition MakeDef()
        {
            var d = ScriptableObject.CreateInstance<ReactionDefinition>();
            d.displayName = "Ledakan Cahaya";
            d.elementA = Element.Fire; d.elementB = Element.Lightning;
            d.radius = 3f; d.damagePerTick = 10f; d.stunDuration = 0.5f; d.roomFlashDuration = 1.5f;
            var prefab = new GameObject("LightBurstPrefab");
            prefab.SetActive(false);
            prefab.AddComponent<LightBurst>();
            d.effectPrefab = prefab;
            return d;
        }

        internal static Enemy MakeEnemyOnLayer(Vector2 pos, float hp)
        {
            var e = ProjectilePlayModeTests.MakeEnemy(pos, hp);
            e.gameObject.layer = LayerMask.NameToLayer("Enemies");
            return e;
        }

        static LightBurst Burst(ReactionDefinition def, Vector2 pos)
        {
            var go = ReactionSpawner.Spawn(def, pos);
            go.SetActive(true);
            return go.GetComponent<LightBurst>();
        }

        // Prefab uji tidak aktif dan salinannya juga, jadi hitung termasuk yang tidak aktif, dikurangi prefab itu sendiri.
        static int Bursts() => Object.FindObjectsByType<LightBurst>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length - 1;

        [UnityTest]
        public IEnumerator LightBurst_DamagesAndStunsEnemiesInRadius_NotOutside()
        {
            yield return new EnterPlayMode();
            var inside = MakeEnemyOnLayer(new Vector2(X + 2.9f, 0f), 100f);
            var outside = MakeEnemyOnLayer(new Vector2(X - 3.6f, 0f), 100f);
            yield return new WaitForFixedUpdate();
            Burst(MakeDef(), new Vector2(X, 0f));
            float inHp = inside.CurrentHp, outHp = outside.CurrentHp;
            bool inStun = inside.IsStunnedOrBlind, outStun = outside.IsStunnedOrBlind;
            yield return new ExitPlayMode();
            Assert.LessOrEqual(inHp, 90f, "musuh di 2,9 tile kena 10 (atau 12,5 kalau Tersingkap)");
            Assert.IsTrue(inStun, "musuh di dalam radius stun");
            Assert.AreEqual(100f, outHp, 1e-4f, "musuh di luar radius tidak kena");
            Assert.IsFalse(outStun);
        }

        [UnityTest]
        public IEnumerator LightBurst_DoesNotHurtPlayer()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 1f, 0f));
            yield return new WaitForFixedUpdate();
            float before = player.Health.Current;
            Burst(MakeDef(), new Vector2(X, 0f));
            float after = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.AreEqual(before, after, 1e-4f, "reaksi tidak melukai pemain (GDD §5.1)");
        }

        [UnityTest]
        public IEnumerator LightBurst_HitOnLightningEnemy_DoesNotChainReact()
        {
            yield return new EnterPlayMode();
            var def = MakeDef();
            var robe = MakeEnemyOnLayer(new Vector2(X + 1f, 0f), 100f);
            robe.Definition.element = Element.Lightning;
            var so = new SerializedObject(robe);
            var book = so.FindProperty("reactionBook");
            book.arraySize = 1;
            book.GetArrayElementAtIndex(0).objectReferenceValue = def;
            so.ApplyModifiedPropertiesWithoutUndo();
            yield return new WaitForFixedUpdate();
            Burst(def, new Vector2(X, 0f));
            int count = Bursts();
            float hp = robe.CurrentHp;
            yield return new ExitPlayMode();
            Assert.Less(hp, 100f, "Jubah tetap terluka");
            Assert.AreEqual(1, count, "ledakan tidak memicu ledakan kedua dari musuh petir");
        }

        [UnityTest]
        public IEnumerator LightBurst_GemaGuntur_RadiusPlusOne_FlashPlusOne()
        {
            yield return new EnterPlayMode();
            RoomFlashPlayModeTests.MakeFlash();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 30f));
            player.Stats.Add(new[]
            {
                new StatMod { stat = Stat.LightBurstRadius, op = StatOp.Add, value = 1f },
                new StatMod { stat = Stat.LightBurstDuration, op = StatOp.Add, value = 1f },
            });
            var far = MakeEnemyOnLayer(new Vector2(X + 3.8f, 0f), 100f);
            yield return new WaitForFixedUpdate();
            var burst = Burst(MakeDef(), new Vector2(X, 0f));
            float radius = burst.Radius, flash = burst.FlashSeconds;
            float hp = far.CurrentHp;
            float t0 = Time.time;
            float giveUp = Time.realtimeSinceStartup + 8f;
            while (Time.time < t0 + 2.3f && Time.realtimeSinceStartup < giveUp) yield return null;
            bool activeAt23 = RoomFlash.IsActive;
            while (Time.time < t0 + 2.6f && Time.realtimeSinceStartup < giveUp) yield return null;
            bool activeAt26 = RoomFlash.IsActive;
            yield return new ExitPlayMode();
            Assert.AreEqual(4f, radius, 1e-4f);
            Assert.AreEqual(2.5f, flash, 1e-4f);
            Assert.Less(hp, 100f, "musuh di 3,8 tile kena dengan Gema Guntur");
            Assert.IsTrue(activeAt23, "terang +1 dtk");
            Assert.IsFalse(activeAt26);
        }

        // M4b-2a: Kilat Mentari, damage Ledakan Cahaya +50%.
        [UnityTest]
        public IEnumerator SolarFlash_BurstDamagePlusHalf()
        {
            yield return new EnterPlayMode();
            RoomFlashPlayModeTests.MakeFlash();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 30f));
            player.Stats.Add(new[] { new StatMod { stat = Stat.LightBurstDamage, op = StatOp.Percent, value = 0.5f } });
            var def = MakeDef();
            var burst = Burst(def, new Vector2(X, 0f));
            float damage = burst.Damage, expected = def.damagePerTick * 1.5f;
            yield return new ExitPlayMode();
            Assert.AreEqual(expected, damage, 1e-4f);
        }
    }
}

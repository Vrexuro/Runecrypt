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
    // XP dari musuh dan upgrade ke stat pemain (spec M4b-1 §5.1, §5.4, §7; rencana Task 2).
    public class ProgressionPlayModeTests
    {
        internal static EnemyDefinition Def(float hp, int xp)
        {
            var d = ScriptableObject.CreateInstance<EnemyDefinition>();
            d.maxHp = hp; d.moveSpeed = 0f; d.xp = xp;
            return d;
        }

        internal static Enemy MakeEnemy(Vector2 pos, EnemyDefinition def)
        {
            var go = new GameObject("TestEnemy");
            go.SetActive(false);
            go.transform.position = pos;
            go.AddComponent<Rigidbody2D>().gravityScale = 0f;
            go.AddComponent<CircleCollider2D>().radius = 0.4f;
            var enemy = go.AddComponent<Enemy>();
            var so = new SerializedObject(enemy);
            so.FindProperty("definition").objectReferenceValue = def;
            so.FindProperty("lightRules").objectReferenceValue = ScriptableObject.CreateInstance<LightRules>();
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            return enemy;
        }

        static PlayerController MakePlayer(Vector2 pos, LightSourceBehaviour lamp = null)
        {
            new GameObject("Cam") { tag = "MainCamera" }.AddComponent<Camera>();
            var go = new GameObject("Player");
            go.SetActive(false);
            go.transform.position = pos;
            go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            go.AddComponent<CircleCollider2D>().radius = 0.35f;
            var player = go.AddComponent<PlayerController>();
            if (lamp != null)
            {
                var so = new SerializedObject(player);
                so.FindProperty("lightSource").objectReferenceValue = lamp;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            go.SetActive(true);
            return player;
        }

        static UpgradeDefinition Up(Stat s, StatOp op, float v)
        {
            var u = ScriptableObject.CreateInstance<UpgradeDefinition>();
            u.displayName = "Test";
            u.mods = new[] { new StatMod { stat = s, op = op, value = v } };
            return u;
        }

        static void Kill(Enemy e) => e.TakeHit(new HitInfo(999f, Element.Fire, false, (Vector2)e.transform.position + Vector2.left));

        [UnityTest]
        public IEnumerator KillingEnemy_GivesDefinitionXp()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer(new Vector2(-50f, 0f));
            var levels = new List<int>();
            player.LeveledUp += levels.Add;
            Kill(MakeEnemy(Vector2.zero, Def(5f, 8)));
            int level = player.Progress.Level;
            yield return new ExitPlayMode();

            Assert.AreEqual(2, level);
            CollectionAssert.AreEqual(new[] { 2 }, levels);
        }

        [UnityTest]
        public IEnumerator CollapsedMinion_GivesNoXp()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer(new Vector2(-50f, 0f));
            MakeEnemy(Vector2.zero, Def(5f, 5)).Collapse();
            int xp = player.Progress.Xp, level = player.Progress.Level;
            yield return new ExitPlayMode();

            Assert.AreEqual(0, xp, "minion yang runtuh bersama mini boss tidak memberi XP");
            Assert.AreEqual(1, level);
        }

        [UnityTest]
        public IEnumerator TakeUpgrade_AppliesStatsAndSpendsPoint()
        {
            yield return new EnterPlayMode();
            var lampGo = new GameObject("Lamp");
            var lamp = lampGo.AddComponent<LightSourceBehaviour>();
            var player = MakePlayer(new Vector2(-50f, 0f), lamp);
            float before = lamp.Radius;
            var up = Up(Stat.LightRadius, StatOp.Percent, 0.1f);
            player.SetUpgradePoolForTests(new List<UpgradeDefinition> { up });
            player.Progress.AddXp(8);
            player.Upgrades.Offer(new System.Random(1));
            bool took = player.TakeUpgrade(up);
            int points = player.Progress.Points;
            float after = lamp.Radius;
            yield return new ExitPlayMode();

            Assert.IsTrue(took);
            Assert.AreEqual(0, points);
            Assert.AreEqual(before * 1.1f, after, 1e-4f);
        }

        static UpgradeDefinition Heal2()
        {
            var u = ScriptableObject.CreateInstance<UpgradeDefinition>();
            u.displayName = "Living Flame"; u.heal = 2f; u.maxTier = 1;
            return u;
        }

        [UnityTest]
        public IEnumerator LivingFlame_HealsTwo()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer(new Vector2(-50f, 0f));
            var up = Heal2();
            player.SetUpgradePoolForTests(new List<UpgradeDefinition> { up });
            player.Progress.AddXp(8);
            player.Upgrades.Offer(new System.Random(1));
            player.Health.TakeDamage(player.Health.Max - 2f);
            bool took = player.TakeUpgrade(up);
            float hp = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.IsTrue(took);
            Assert.AreEqual(4f, hp, 1e-4f);
        }

        [UnityTest]
        public IEnumerator LivingFlame_AtFullHpStaysAtMax()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer(new Vector2(-50f, 0f));
            var up = Heal2();
            player.SetUpgradePoolForTests(new List<UpgradeDefinition> { up });
            player.Progress.AddXp(8);
            player.Upgrades.Offer(new System.Random(1));
            bool took = player.TakeUpgrade(up);
            float hp = player.Health.Current, max = player.Health.Max;
            yield return new ExitPlayMode();
            Assert.IsTrue(took);
            Assert.AreEqual(max, hp, 1e-4f);
        }

        [UnityTest]
        public IEnumerator TakeUpgrade_FailsWithoutPoint()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer(new Vector2(-50f, 0f));
            var up = Up(Stat.Damage, StatOp.Percent, 0.1f);
            player.SetUpgradePoolForTests(new List<UpgradeDefinition> { up });
            player.Upgrades.Offer(new System.Random(1));
            bool took = player.TakeUpgrade(up);
            int tier = player.Upgrades.TierOf(up);
            yield return new ExitPlayMode();

            Assert.IsFalse(took);
            Assert.AreEqual(0, tier);
        }

        [UnityTest]
        public IEnumerator ExposedDamage_RaisesLitHit()
        {
            yield return new EnterPlayMode();
            var lampGo = new GameObject("Lamp");
            lampGo.AddComponent<LightSourceBehaviour>().Radius = 3f;
            var player = MakePlayer(new Vector2(-50f, 0f));
            player.Stats.Add(new[] { new StatMod { stat = Stat.ExposedDamage, op = StatOp.Add, value = 0.05f } });
            var enemy = MakeEnemy(new Vector2(1f, 0f), Def(100f, 0));
            yield return null;
            Physics2D.SyncTransforms();
            enemy.TakeHit(new HitInfo(10f, Element.Fire, false, new Vector2(0f, 0f)));
            float hp = enemy.CurrentHp;
            yield return new ExitPlayMode();

            Assert.AreEqual(87f, hp, 1e-3f, "terang: 10 × (1 + 0,25 + 0,05)");
        }

        [UnityTest]
        public IEnumerator BlazeCooldown_FloorsAtHalf()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer(new Vector2(-50f, 0f));
            var up = Up(Stat.BlazeCooldown, StatOp.Percent, -0.9f);
            player.SetUpgradePoolForTests(new List<UpgradeDefinition> { up });
            player.Progress.AddXp(8);
            player.Upgrades.Offer(new System.Random(1));
            player.TakeUpgrade(up);
            float cd = player.BlazeCooldownSeconds;
            yield return new ExitPlayMode();

            Assert.AreEqual(3f, cd, 1e-4f, "dasar 6 detik, batas bawah 50%");
        }
    }
}

using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5b Task 5: Sang Guru tiga fase (spec M5b §8).
    public class GuruPlayModeTests
    {
        const float X = 700f;

        static void Hit(Enemy e, float dmg) => e.TakeHit(new HitInfo(dmg, Element.None, false, (Vector2)e.transform.position + Vector2.left));

        static (MiniBoss boss, GuruBrain brain, LobStrike slam) MakeGuru(Vector2 pos)
        {
            var def = ScriptableObject.CreateInstance<EnemyDefinition>();
            def.maxHp = 100f; def.moveSpeed = 0f; def.ignoresKnockback = true;
            var mb = ScriptableObject.CreateInstance<MiniBossDefinition>();
            mb.displayName = "Test Guru"; mb.phaseThresholds = new[] { 0.66f, 0.33f }; mb.phaseInvulnerable = 0f; mb.introSeconds = 0f;
            var go = new GameObject("Guru");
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
            var slam = go.AddComponent<LobStrike>();
            slam.Cooldown = 2f;
            var brain = go.AddComponent<GuruBrain>();
            var rso = new SerializedObject(brain);
            rso.FindProperty("slam").objectReferenceValue = slam;
            rso.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            boss.BeginIntro(Time.time);
            return (boss, brain, slam);
        }

        [UnityTest]
        public IEnumerator Phase1_DimsPlayer()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _, _) = MakeGuru(new Vector2(X, 0f));
            yield return null;
            float before = player.LightRadiusScale;
            Hit(boss.Enemy, 40f);
            yield return null;
            float after = player.LightRadiusScale;
            yield return new ExitPlayMode();
            Assert.AreEqual(1f, before, 1e-4f);
            Assert.AreEqual(0.8f, after, 1e-4f);
        }

        [UnityTest]
        public IEnumerator Phase2_RemovesGuruDimmer()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _, _) = MakeGuru(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 40f);
            yield return null;
            Hit(boss.Enemy, 30f);
            yield return null;
            float after = player.LightRadiusScale;
            yield return new ExitPlayMode();
            Assert.AreEqual(1f, after, 1e-4f);
        }

        [UnityTest]
        public IEnumerator Death_RemovesOnlyGuruDimmer()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            player.SetDimmer(LightDimmers.Curse, 0.8f);
            var (boss, _, _) = MakeGuru(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 40f);
            yield return null;
            float during = player.LightRadiusScale;
            Hit(boss.Enemy, 999f);
            yield return null;
            float after = player.LightRadiusScale;
            yield return new ExitPlayMode();
            Assert.AreEqual(0.64f, during, 1e-4f, "kutukan x fase Sumbu");
            Assert.AreEqual(0.8f, after, 1e-4f, "kutukan tetap setelah guru mati");
        }

        [UnityTest]
        public IEnumerator Phase2_FasterCooldowns()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, 20f));
            var (boss, _, slam) = MakeGuru(new Vector2(X, 0f));
            yield return null;
            Hit(boss.Enemy, 40f);
            yield return null;
            Hit(boss.Enemy, 30f);
            float cd = slam.Cooldown;
            yield return new ExitPlayMode();
            Assert.AreEqual(2f * 0.65f, cd, 1e-4f);
        }
    }
}

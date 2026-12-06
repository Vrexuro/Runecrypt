using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M3s2 Task 3: Bintang Runtuh (spec Efek Skill §5.4). Scene test kosong: objek di x >= 1500, y = 200.
    public class StarPlayModeTests
    {
        const float X = 1500f, Y = 200f;

        static FallingStar Star()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<FallingStar>("Assets/Runecrypt/Prefabs/Skill_BintangRuntuh.prefab");
            Assert.IsNotNull(prefab, "prefab Skill_BintangRuntuh");
            var s = Object.Instantiate(prefab);
            s.gameObject.SetActive(true);
            return s;
        }

        static SkillCast CastTo(Vector2 origin, Vector2 target, PlayerController caster = null) => new SkillCast
        {
            Caster = caster, Origin = origin, Aim = (target - origin).normalized, Target = target,
            BurnDuration = 2f, BurnDamagePerTick = 1f,
        };

        [UnityTest]
        public IEnumerator Star_HitsInsideRadiusAfterDelay()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X, Y), t = o + new Vector2(4f, 0f);
            var inside = ProjectilePlayModeTests.MakeEnemy(t, 50f);
            var outside = ProjectilePlayModeTests.MakeEnemy(t + new Vector2(0f, 2.5f), 50f);
            Star().Begin(CastTo(o, t));
            yield return SkillPlayModeTests.WaitGameSeconds(0.6f);
            float early = inside.CurrentHp;
            yield return SkillPlayModeTests.WaitGameSeconds(0.25f);
            float hit = inside.CurrentHp, miss = outside.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(50f, early, 1e-3f, "belum jatuh pada 0,6 dtk");
            Assert.AreEqual(36f, hit, 1e-3f, "14 setelah 0,75 dtk");
            Assert.AreEqual(50f, miss, 1e-3f, "2,5 tile dari pusat: di luar radius 2");
        }

        [UnityTest]
        public IEnumerator Star_LeavesEmberPatchAtCenter()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X + 20f, Y), t = o + new Vector2(3f, 0f);
            Star().Begin(CastTo(o, t));
            yield return SkillPlayModeTests.WaitGameSeconds(0.85f);
            var patch = Object.FindFirstObjectByType<EmberPatch>();
            float dist = patch != null ? Vector2.Distance(patch.transform.position, t) : 99f;
            bool lit = LightFieldHost.Field.IsLit(t + new Vector2(1f, 0f));
            yield return new ExitPlayMode();
            Assert.Less(dist, 0.2f, "Bara di tengah kawah");
            Assert.IsTrue(lit, "Bara menerangi sekitar kawah");
        }

        [UnityTest]
        public IEnumerator Star_TargetBehindWall_LandsBeforeWall()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X + 40f, Y), t = o + new Vector2(6f, 0f);
            var wall = new GameObject("Wall") { layer = LayerMask.NameToLayer("Walls") };
            wall.transform.position = o + new Vector2(3f, 0f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.5f, 6f);
            Physics2D.SyncTransforms();
            var s = Star();
            s.Begin(CastTo(o, t));
            float landed = Vector2.Distance(s.ImpactPoint, o);
            yield return new ExitPlayMode();
            Assert.Less(landed, 2.75f, "jatuh di sisi dekat dinding");
        }

        [UnityTest]
        public IEnumerator Star_NeverHurtsPlayerAndLightsBrazier()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X + 60f, Y), t = o + new Vector2(3f, 0f);
            var player = CryptKitPlayModeTests.MakePlayer(t);
            var brazier = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Brazier.prefab"),
                t + new Vector2(1f, 0f), Quaternion.identity).GetComponent<Brazier>();
            yield return null;
            Star().Begin(CastTo(o, t));
            yield return SkillPlayModeTests.WaitGameSeconds(0.9f);
            float hp = player.Health.Current, max = player.Health.Max;
            bool lit = brazier.IsLit;
            yield return new ExitPlayMode();
            Assert.AreEqual(max, hp, 1e-3f, "tanpa friendly fire");
            Assert.IsTrue(lit, "Anglo dalam radius menyala");
        }

        // Review Focus 4: pemain mati saat meteor sedang ditandai.
        [UnityTest]
        public IEnumerator Star_PlayerDiesDuringMark_StillLands()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X + 80f, Y), t = o + new Vector2(3f, 0f);
            var player = CryptKitPlayModeTests.MakePlayer(o);
            var enemy = ProjectilePlayModeTests.MakeEnemy(t, 50f);
            Star().Begin(CastTo(o, t, player));
            yield return SkillPlayModeTests.WaitGameSeconds(0.3f);
            player.Health.TakeDamage(999f);
            yield return SkillPlayModeTests.WaitGameSeconds(0.6f);
            float hp = enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(36f, hp, 1e-3f);
        }

        // Review Focus 5: lima hit sekaligus tidak menjumlahkan hit-stop.
        [UnityTest]
        public IEnumerator Star_FiveHits_HitStopNotStacked()
        {
            yield return new EnterPlayMode();
            var services = new GameObject("Services");
            services.AddComponent<HitStop>();
            services.AddComponent<FeedbackPlayer>();
            Vector2 o = new Vector2(X + 100f, Y), t = o + new Vector2(3f, 0f);
            for (int i = 0; i < 5; i++) ProjectilePlayModeTests.MakeEnemy(t + new Vector2(0.3f * (i - 2), 0.2f * (i % 2)), 50f);
            Star().Begin(CastTo(o, t));
            yield return SkillPlayModeTests.WaitGameSeconds(0.7f);
            float stopped = 0f, until = Time.realtimeSinceStartup + 0.5f;
            while (Time.realtimeSinceStartup < until)
            {
                if (Time.timeScale == 0f) stopped += Time.unscaledDeltaTime;
                yield return null;
            }
            Time.timeScale = 1f;
            yield return new ExitPlayMode();
            Assert.Greater(stopped, 0.03f, "ada hit-stop");
            Assert.Less(stopped, 0.15f, "tidak dijumlahkan");
        }
    }
}

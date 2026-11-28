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
    // M3s2 Task 10: Naga Timur (spec Efek Skill §5.4). Scene test kosong: objek di x >= 1500, y = 500.
    public class DragonPlayModeTests
    {
        const float X = 1500f, Y = 500f;

        static EmberDragon Summon(Vector2 origin, Vector2 aim)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<EmberDragon>("Assets/Runecrypt/Prefabs/Skill_NagaTimur.prefab");
            Assert.IsNotNull(prefab, "prefab Skill_NagaTimur");
            var d = Object.Instantiate(prefab, origin, Quaternion.identity);
            d.gameObject.SetActive(true);
            d.Begin(new SkillCast { Origin = origin, Aim = aim, Target = origin + aim * 4.5f, BurnDuration = 0f, BurnDamagePerTick = 0f });
            return d;
        }

        // Menunggu sampai salah satu musuh pertama kali kehilangan HP; mengembalikan indeksnya (-1 bila tidak ada).
        static IEnumerator FirstBitten(IList<Enemy> enemies, float seconds, System.Action<int> result)
        {
            float until = Time.time + seconds, giveUp = Time.realtimeSinceStartup + seconds * 3f + 2f;
            while (Time.time < until && Time.realtimeSinceStartup < giveUp)
            {
                for (int i = 0; i < enemies.Count; i++)
                    if (enemies[i] != null && enemies[i].CurrentHp < 50f) { result(i); yield break; }
                yield return null;
            }
            result(-1);
        }

        [UnityTest]
        public IEnumerator Dragon_PrefersLitEnemyOverNearerDark()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X, Y);
            var dark = ProjectilePlayModeTests.MakeEnemy(o + new Vector2(2f, 0f), 50f);
            var lit = ProjectilePlayModeTests.MakeEnemy(o + new Vector2(-4f, 0f), 50f); // dalam jangkauan tali kekang
            var patch = Object.Instantiate(AssetDatabase.LoadAssetAtPath<EmberPatch>("Assets/Runecrypt/Prefabs/EmberPatch.prefab"), lit.transform.position, Quaternion.identity);
            patch.Init(5f);
            yield return null;
            Summon(o, Vector2.right);
            int first = -2;
            yield return FirstBitten(new[] { dark, lit }, 2.5f, i => first = i);
            yield return new ExitPlayMode();
            Assert.AreEqual(1, first, "musuh terang (di belakang) digigit lebih dulu daripada musuh gelap di depan");
        }

        // Review akhir Important 1: musuh terang di luar jangkauan tali kekang tidak boleh mengunci naga.
        [UnityTest]
        public IEnumerator Dragon_UnreachableLit_BitesReachableDark()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X + 150f, Y);
            var dark = ProjectilePlayModeTests.MakeEnemy(o + new Vector2(-2f, 0f), 50f);
            var farLit = ProjectilePlayModeTests.MakeEnemy(o + new Vector2(6.5f, 0f), 50f);
            var patch = Object.Instantiate(AssetDatabase.LoadAssetAtPath<EmberPatch>("Assets/Runecrypt/Prefabs/EmberPatch.prefab"), farLit.transform.position, Quaternion.identity);
            patch.Init(5f);
            yield return null;
            Summon(o, Vector2.right);
            int first = -2;
            yield return FirstBitten(new[] { dark, farLit }, 2.5f, i => first = i);
            yield return new ExitPlayMode();
            Assert.AreEqual(0, first, "musuh gelap yang terjangkau digigit, bukan musuh terang di luar tali kekang");
        }

        [UnityTest]
        public IEnumerator Dragon_NoLit_BitesNearestDark()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X + 30f, Y);
            var dark = ProjectilePlayModeTests.MakeEnemy(o + new Vector2(3f, 1f), 50f);
            Summon(o, Vector2.right);
            yield return SkillPlayModeTests.WaitGameSeconds(2f);
            float hp = dark.CurrentHp;
            yield return new ExitPlayMode();
            Assert.LessOrEqual(hp, 47f, "musuh gelap tetap dikejar bila tidak ada yang terang (3 per gigitan)");
        }

        // Review Focus 2: sasaran mati di tengah kejaran.
        [UnityTest]
        public IEnumerator Dragon_TargetDies_RetargetsWithoutError()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X + 60f, Y);
            var a = ProjectilePlayModeTests.MakeEnemy(o + new Vector2(2f, 0f), 50f);
            var b = ProjectilePlayModeTests.MakeEnemy(o + new Vector2(2f, 3f), 50f);
            Summon(o, Vector2.right);
            int first = -2;
            yield return FirstBitten(new[] { a, b }, 2f, i => first = i);
            var victim = first == 0 ? a : b;
            var other = first == 0 ? b : a;
            victim.gameObject.SetActive(false);
            yield return SkillPlayModeTests.WaitGameSeconds(1.5f);
            float otherHp = other.CurrentHp;
            yield return new ExitPlayMode();
            Assert.GreaterOrEqual(first, 0, "gigitan pertama terjadi");
            Assert.Less(otherHp, 50f, "pindah ke musuh lain");
        }

        // Review Focus 3: tidak ada musuh sama sekali.
        [UnityTest]
        public IEnumerator Dragon_NoEnemies_StaysInRoomAndDies()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X + 90f, Y);
            var d = Summon(o, Vector2.right);
            float maxDist = 0f, until = Time.time + 3.6f, giveUp = Time.realtimeSinceStartup + 12f;
            while (d != null && Time.time < until && Time.realtimeSinceStartup < giveUp)
            {
                maxDist = Mathf.Max(maxDist, Vector2.Distance(d.HeadPosition, o));
                yield return null;
            }
            yield return SkillPlayModeTests.WaitGameSeconds(0.2f);
            bool gone = d == null;
            yield return new ExitPlayMode();
            Assert.LessOrEqual(maxDist, 5.8f, "tetap dalam jangkauan 5 tile dari pemain (terlihat di layar)");
            Assert.IsTrue(gone, "hilang setelah 3,2 dtk + akhir");
        }

        [UnityTest]
        public IEnumerator Dragon_DoesNotHitProps()
        {
            yield return new EnterPlayMode();
            Vector2 o = new Vector2(X + 120f, Y);
            var brazier = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Brazier.prefab"),
                o + new Vector2(2f, 0f), Quaternion.identity).GetComponent<Brazier>();
            yield return null;
            Summon(o, Vector2.right);
            yield return SkillPlayModeTests.WaitGameSeconds(1.5f);
            bool lit = brazier.IsLit;
            yield return new ExitPlayMode();
            Assert.IsFalse(lit, "naga hanya menggigit musuh sasarannya");
        }
    }
}

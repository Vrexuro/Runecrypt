using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M3s2 Task 4: Cakram Bara (spec Efek Skill §5.4). Scene test kosong: objek di x >= 1500, y = 300.
    public class DiscPlayModeTests
    {
        const float X = 1500f, Y = 300f;

        static CinderDisc Throw(PlayerController player, Vector2 aim)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<CinderDisc>("Assets/Runecrypt/Prefabs/Skill_CakramBara.prefab");
            Assert.IsNotNull(prefab, "prefab Skill_CakramBara");
            var d = Object.Instantiate(prefab, player.transform.position, Quaternion.identity);
            d.gameObject.SetActive(true);
            d.Begin(new SkillCast
            {
                Caster = player, Origin = player.transform.position, Aim = aim,
                // Tanpa Terbakar supaya HP hanya mencerminkan dua lintasan cakram.
                Target = (Vector2)player.transform.position + aim * 4.5f, BurnDuration = 0f, BurnDamagePerTick = 0f,
            });
            return d;
        }

        [UnityTest]
        public IEnumerator Disc_HitsSameEnemyOutAndBack()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, Y));
            var enemy = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 3f, Y), 50f);
            var disc = Throw(player, Vector2.right);
            yield return SkillPlayModeTests.WaitGameSeconds(1.5f);
            float hp = enemy.CurrentHp;
            bool caught = disc == null;
            yield return new ExitPlayMode();
            Assert.AreEqual(42f, hp, 1e-3f, "4 saat pergi + 4 saat kembali");
            Assert.IsTrue(caught, "kembali ke tangan");
        }

        [UnityTest]
        public IEnumerator Disc_StopsAtWallThenReturns()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 20f, Y));
            var wall = new GameObject("Wall") { layer = LayerMask.NameToLayer("Walls") };
            wall.transform.position = new Vector2(X + 22f, Y);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.5f, 6f);
            Physics2D.SyncTransforms();
            var enemy = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 24f, Y), 50f);
            var disc = Throw(player, Vector2.right);
            yield return SkillPlayModeTests.WaitGameSeconds(1.5f);
            float hp = enemy.CurrentHp;
            bool caught = disc == null;
            yield return new ExitPlayMode();
            Assert.AreEqual(50f, hp, 1e-3f, "musuh di balik dinding utuh");
            Assert.IsTrue(caught);
        }

        // Review Focus 3: tidak ada musuh.
        [UnityTest]
        public IEnumerator Disc_NoEnemies_ReturnsToHand()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 40f, Y));
            var disc = Throw(player, Vector2.up);
            yield return SkillPlayModeTests.WaitGameSeconds(1.5f);
            bool caught = disc == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(caught);
        }

        [UnityTest]
        public IEnumerator Disc_PlayerFarAway_DiesAtMaxLife()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 60f, Y));
            var disc = Throw(player, Vector2.right);
            yield return SkillPlayModeTests.WaitGameSeconds(0.2f);
            player.transform.position = new Vector2(X + 160f, Y);
            yield return SkillPlayModeTests.WaitGameSeconds(2.4f);
            bool gone = disc == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(gone, "hancur paling lambat 2,6 dtk");
        }

        [UnityTest]
        public IEnumerator Disc_BreaksUrn()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 80f, Y));
            var urn = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/AshUrn.prefab"),
                new Vector2(X + 83f, Y), Quaternion.identity).GetComponent<AshUrn>();
            yield return null;
            Throw(player, Vector2.right);
            yield return SkillPlayModeTests.WaitGameSeconds(0.6f);
            bool broken = urn.IsBroken;
            yield return new ExitPlayMode();
            Assert.IsTrue(broken, "Guci pecah");
        }
    }
}

using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M3s2 Task 5: Busur Arang menahan busur bara, Tembakan Sempurna, panah menancap (spec Efek Skill §5.4).
    // Scene test kosong: objek di x >= 1500, y = 400.
    public class BowPlayModeTests
    {
        const float X = 1500f, Y = 400f;

        static CharcoalBow Bow()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<CharcoalBow>("Assets/Runecrypt/Prefabs/Skill_BusurArang.prefab");
            Assert.IsNotNull(prefab, "prefab Skill_BusurArang");
            return Object.Instantiate(prefab);
        }

        static SkillCast Cast(Vector2 origin, Vector2 aim, float held) => new SkillCast
        {
            Origin = origin, Aim = aim, Target = origin + aim * 4.5f, HeldSeconds = held, BurnDuration = 0f, BurnDamagePerTick = 0f,
        };

        IEnumerator ReleaseAt(float held, float y, System.Action<float> hp)
        {
            var enemy = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 3f, y), 50f);
            var bow = Bow();
            bow.Begin(Cast(new Vector2(X, y), Vector2.right, 0f));
            bow.Release(Cast(new Vector2(X, y), Vector2.right, held));
            yield return ProjectilePlayModeTests.Steps(40);
            hp(enemy.CurrentHp);
        }

        [UnityTest]
        public IEnumerator Bow_ReleaseInPerfectWindow_Deals18()
        {
            yield return new EnterPlayMode();
            float hp = 0f;
            yield return ReleaseAt(1.05f, Y, v => hp = v);
            yield return new ExitPlayMode();
            Assert.AreEqual(32f, hp, 1e-3f, "Tembakan Sempurna 12 x 1,5");
        }

        [UnityTest]
        public IEnumerator Bow_ReleaseLate_Deals12()
        {
            yield return new EnterPlayMode();
            float hp = 0f;
            yield return ReleaseAt(1.3f, Y + 5f, v => hp = v);
            yield return new ExitPlayMode();
            Assert.AreEqual(38f, hp, 1e-3f, "lewat jendela: 12");
        }

        [UnityTest]
        public IEnumerator Bow_HoldRotatesBowToAim()
        {
            yield return new EnterPlayMode();
            var bow = Bow();
            bow.Begin(Cast(new Vector2(X, Y + 10f), Vector2.right, 0f));
            bow.Hold(Cast(new Vector2(X, Y + 10f), Vector2.up, 0.5f));
            var arm = bow.transform.Find("Bow");
            Vector3 right = arm != null ? arm.right : Vector3.zero;
            yield return new ExitPlayMode();
            Assert.IsNotNull(arm, "anak Bow");
            Assert.AreEqual(0f, Vector2.Distance(right, Vector2.up), 1e-3f, "busur menunjuk ke arah bidik");
        }

        static Fireball Arrow(Vector2 pos, Vector2 dir)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<Fireball>("Assets/Runecrypt/Prefabs/CharcoalArrow.prefab");
            var a = Object.Instantiate(prefab, pos, Quaternion.identity);
            a.gameObject.SetActive(true);
            a.Launch(dir, new ShotStats { Damage = 4f, Speed = 14f, Range = 12f, Size = 1f, LightScale = 1f, Count = 1, Pierce = 999 });
            return a;
        }

        [UnityTest]
        public IEnumerator Arrow_HitsWall_SpawnsEmberPatch()
        {
            yield return new EnterPlayMode();
            var wall = new GameObject("Wall") { layer = LayerMask.NameToLayer("Walls") };
            wall.transform.position = new Vector2(X + 23f, Y + 20f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.5f, 4f);
            Physics2D.SyncTransforms();
            Arrow(new Vector2(X + 20f, Y + 20f), Vector2.right);
            yield return SkillPlayModeTests.WaitGameSeconds(0.5f);
            var patch = Object.FindFirstObjectByType<EmberPatch>();
            float dist = patch != null ? Mathf.Abs(patch.transform.position.x - (X + 22.75f)) : 99f;
            yield return new ExitPlayMode();
            Assert.Less(dist, 0.5f, "Bara di dinding");
        }

        [UnityTest]
        public IEnumerator Arrow_RangeEnd_NoEmberPatch()
        {
            yield return new EnterPlayMode();
            Arrow(new Vector2(X + 40f, Y + 30f), Vector2.right);
            yield return SkillPlayModeTests.WaitGameSeconds(1.2f);
            int patches = Object.FindObjectsByType<EmberPatch>(FindObjectsSortMode.None).Length;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, patches, "jarak habis tanpa dinding: tanpa Bara");
        }
    }
}

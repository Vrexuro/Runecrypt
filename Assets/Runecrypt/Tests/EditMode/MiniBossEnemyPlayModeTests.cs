using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M4c Task 3: kebutuhan umum mini boss di Enemy, Anglo, dan Bara (spec M4c §5.2, §5.4).
    public class MiniBossEnemyPlayModeTests
    {
        const float X = 100f;

        static HitInfo Fire(float damage, Vector2 from) => new HitInfo(damage, Element.Fire, false, from);

        [UnityTest]
        public IEnumerator Invulnerable_IgnoresDamage_ButFlashes()
        {
            yield return new EnterPlayMode();
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 12f);
            int damaged = 0;
            e.Damaged += _ => damaged++;
            e.SetInvulnerable(Time.time + 1f);
            bool flagged = e.IsInvulnerable;
            e.TakeHit(Fire(3f, new Vector2(X - 1f, 0f)));
            float hp = e.CurrentHp;
            yield return new ExitPlayMode();
            Assert.IsTrue(flagged);
            Assert.AreEqual(12f, hp, 1e-4f);
            Assert.AreEqual(0, damaged);
        }

        // Spike tanpa stun-lock: stun/buta kedua dalam jendela controlCooldown ditolak.
        [UnityTest]
        public IEnumerator ControlCooldown_SecondStunInWindow_Ignored()
        {
            yield return new EnterPlayMode();
            var boss = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 12f);
            boss.Definition.controlCooldown = 5f;
            var plain = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 5f), 12f);
            foreach (var e in new[] { boss, plain }) e.Stun(Time.time + 0.1f);
            float end = Time.realtimeSinceStartup + 0.25f;
            while (Time.realtimeSinceStartup < end) yield return null;
            foreach (var e in new[] { boss, plain }) e.Stun(Time.time + 2f);
            bool bossStunned = boss.IsStunnedOrBlind, plainStunned = plain.IsStunnedOrBlind;
            yield return new ExitPlayMode();
            Assert.IsFalse(bossStunned, "stun kedua dalam 5 detik ditolak");
            Assert.IsTrue(plainStunned, "musuh biasa tetap bisa di-stun ulang");
        }

        [UnityTest]
        public IEnumerator IgnoresKnockback_VelocityUnchanged()
        {
            yield return new EnterPlayMode();
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 12f);
            e.Definition.ignoresKnockback = true;
            var body = e.GetComponent<Rigidbody2D>();
            e.TakeHit(Fire(3f, new Vector2(X - 1f, 0f)));
            Vector2 v = body.linearVelocity;
            yield return ProjectilePlayModeTests.Steps(5);
            float x = body.position.x;
            yield return new ExitPlayMode();
            Assert.AreEqual(Vector2.zero, v);
            Assert.AreEqual(X, x, 1e-3f);
        }

        [UnityTest]
        public IEnumerator HpRatio_And_Damaged_Event()
        {
            yield return new EnterPlayMode();
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 12f);
            Enemy seen = null;
            float ratioAtEvent = -1f;
            e.Damaged += d => { seen = d; ratioAtEvent = d.HpRatio; };
            e.TakeHit(Fire(3f, new Vector2(X - 1f, 0f)));
            float ratio = e.HpRatio, hp = e.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreSame(e, seen);
            Assert.Less(ratio, 1f);
            Assert.AreEqual(hp / 12f, ratio, 1e-4f);
            Assert.AreEqual(ratio, ratioAtEvent, 1e-4f, "event setelah damage diterapkan");
        }

        [UnityTest]
        public IEnumerator Collapse_RaisesAnyDiedOnce()
        {
            yield return new EnterPlayMode();
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 12f);
            int died = 0;
            System.Action<Enemy> onDied = d => { if (d == e) died++; };
            Enemy.AnyDied += onDied;
            e.Collapse();
            e.Collapse();
            yield return null;
            Enemy.AnyDied -= onDied;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, died);
        }

        internal static Brazier MakeBrazier(Vector2 pos)
        {
            var go = new GameObject("TestBrazier");
            go.SetActive(false);
            go.transform.position = pos;
            var fire = new GameObject("Fire");
            fire.transform.SetParent(go.transform, false);
            fire.AddComponent<LightSourceBehaviour>().Radius = 2.5f;
            var b = go.AddComponent<Brazier>();
            var so = new SerializedObject(b);
            so.FindProperty("fire").objectReferenceValue = fire;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            return b;
        }

        [UnityTest]
        public IEnumerator Brazier_Extinguish_TurnsOffLightAndCanRelight()
        {
            yield return new EnterPlayMode();
            var pos = new Vector2(X, 20f);
            var b = MakeBrazier(pos);
            b.TakeHit(Fire(3f, pos));
            bool litFirst = b.IsLit && LightFieldHost.Field.IsLit(pos);
            b.Extinguish();
            bool offAfter = !b.IsLit && !LightFieldHost.Field.IsLit(pos);
            b.TakeHit(Fire(3f, pos));
            bool relit = b.IsLit && LightFieldHost.Field.IsLit(pos);
            yield return new ExitPlayMode();
            Assert.IsTrue(litFirst, "menyala oleh api");
            Assert.IsTrue(offAfter, "padam dan cahaya aturan hilang");
            Assert.IsTrue(relit, "bisa dinyalakan lagi");
        }

        [UnityTest]
        public IEnumerator EmberPatch_Snuff_RemovesLightSource()
        {
            yield return new EnterPlayMode();
            var pos = new Vector2(X, 40f);
            var go = new GameObject("TestEmber");
            go.SetActive(false);
            go.transform.position = pos;
            var src = go.AddComponent<LightSourceBehaviour>();
            var patch = go.AddComponent<EmberPatch>();
            var so = new SerializedObject(patch);
            so.FindProperty("lightSource").objectReferenceValue = src;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            patch.Init(10f);
            bool litBefore = LightFieldHost.Field.IsLit(pos);
            patch.Snuff();
            bool litAfter = LightFieldHost.Field.IsLit(pos);
            yield return null;
            bool gone = go == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(litBefore);
            Assert.IsFalse(litAfter, "cahaya aturan padam seketika");
            Assert.IsTrue(gone, "Bara hilang");
        }
    }
}

using System.Collections;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Otak uji: hanya meneruskan arah seruduk (otak Ossuarium di Task 8 melakukan hal yang sama saat Busy).
    public class TestChargeBrain : MonoBehaviour, IEnemyBrain
    {
        public Vector2 Steer(in EnemyContext c) =>
            GetComponent<ChargeAttack>().TrySteer(out var d) ? d : Vector2.zero;
    }

    // M4c Task 4: komponen serangan boss yang dipakai ulang (spec M4c §5.3–5.5, Review Focus 4 dan 5).
    public class BossAttackPlayModeTests
    {
        const float X = 100f;

        static T Add<T>(Enemy e, params (string field, object value)[] fields) where T : MonoBehaviour
        {
            var go = e.gameObject;
            bool was = go.activeSelf;
            go.SetActive(false);
            var c = go.AddComponent<T>();
            var so = new SerializedObject(c);
            foreach (var (field, value) in fields)
            {
                var p = so.FindProperty(field);
                if (value is float f) p.floatValue = f;
                else if (value is int i) p.intValue = i;
                else if (value is bool b) p.boolValue = b;
                else p.objectReferenceValue = (Object)value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(was);
            return c;
        }

        static SpriteRenderer Line(Enemy e)
        {
            var go = new GameObject("Telegraph");
            go.transform.SetParent(e.transform, false);
            var r = go.AddComponent<SpriteRenderer>();
            r.enabled = false;
            return r;
        }

        static GameObject Wall(Vector2 pos)
        {
            var go = new GameObject("TestWall") { layer = LayerMask.NameToLayer("Walls") };
            go.transform.position = pos;
            go.AddComponent<BoxCollider2D>().size = new Vector2(1f, 4f);
            return go;
        }

        static PlayerController Player(Vector2 pos) => CryptKitPlayModeTests.MakePlayer(pos);

        // ---------- Seruduk ----------
        static ChargeAttack Charger(Vector2 pos, out Enemy e)
        {
            e = ProjectilePlayModeTests.MakeEnemy(pos, 120f, speed: 2f);
            e.Definition.ignoresKnockback = true;
            var charge = Add<ChargeAttack>(e, ("telegraph", 0.8f), ("maxRoll", 1.5f), ("daze", 1f), ("rollMultiplier", 4f));
            var so = new SerializedObject(charge);
            so.FindProperty("telegraphLine").objectReferenceValue = Line(e);
            so.ApplyModifiedPropertiesWithoutUndo();
            e.gameObject.AddComponent<TestChargeBrain>();
            return charge;
        }

        [UnityTest]
        public IEnumerator Charge_StopsAtWall_ThenDazed()
        {
            yield return new EnterPlayMode();
            Player(new Vector2(X + 8f, 0f));
            Wall(new Vector2(X + 4f, 0f));
            var charge = Charger(new Vector2(X, 0f), out var e);
            yield return new WaitForFixedUpdate();
            float t0 = Time.time;
            charge.Begin(t0);
            bool shown = charge.TelegraphShown;
            yield return FloorDirectorPlayModeTests.Until(() => charge.Dazed, 5f);
            float dazedAt = Time.time - t0, x = e.transform.position.x;
            bool dazed = charge.Dazed;
            yield return FloorDirectorPlayModeTests.Until(() => !charge.Busy, 3f);
            bool busy = charge.Busy;
            yield return new ExitPlayMode();
            Assert.IsTrue(shown, "garis telegraph tampil");
            Assert.IsTrue(dazed, "pusing setelah menabrak");
            Assert.Less(dazedAt, 0.8f + 1.2f, "berhenti karena dinding, bukan batas gelinding");
            Assert.Greater(x, X + 1.5f, "benar-benar menggelinding");
            Assert.Less(x, X + 4f, "tidak menembus dinding");
            Assert.IsFalse(busy, "selesai setelah pusing");
        }

        [UnityTest]
        public IEnumerator Charge_EndsAfterMaxRoll_InOpenSpace()
        {
            yield return new EnterPlayMode();
            Player(new Vector2(X + 60f, 0f));
            var charge = Charger(new Vector2(X, 0f), out var e);
            int finished = 0;
            charge.Finished += () => finished++;
            yield return new WaitForFixedUpdate();
            float t0 = Time.time;
            charge.Begin(t0);
            yield return FloorDirectorPlayModeTests.Until(() => charge.Dazed, 5f);
            float dazedAt = Time.time - t0, x = e.transform.position.x;
            yield return FloorDirectorPlayModeTests.Until(() => !charge.Busy, 3f);
            yield return new ExitPlayMode();
            Assert.AreEqual(0.8f + 1.5f, dazedAt, 0.25f, "batas gelinding 1,5 dtk mengakhiri seruduk");
            Assert.Greater(x, X + 5f);
            Assert.Less(x, X + 16f, "±1,5 dtk × 8 tile/dtk × gelap +20%");
            Assert.AreEqual(1, finished);
        }

        [UnityTest]
        public IEnumerator Charge_CancelledByStun_HidesTelegraph()
        {
            yield return new EnterPlayMode();
            Player(new Vector2(X + 8f, 0f));
            var charge = Charger(new Vector2(X, 0f), out var e);
            int finished = 0;
            charge.Finished += () => finished++;
            yield return new WaitForFixedUpdate();
            charge.Begin(Time.time);
            yield return null;
            bool shownBefore = charge.TelegraphShown;
            e.Stun(Time.time + 2f);
            yield return null;
            yield return null;
            bool busy = charge.Busy, shown = charge.TelegraphShown, dazed = charge.Dazed;
            yield return new ExitPlayMode();
            Assert.IsTrue(shownBefore);
            Assert.IsFalse(busy, "stun membatalkan seruduk yang ditelegraph");
            Assert.IsFalse(shown, "garis disembunyikan");
            Assert.IsFalse(dazed);
            Assert.AreEqual(1, finished);
        }

        // ---------- Tembakan melingkar ----------
        static EnemyShot ShotTemplate()
        {
            var go = new GameObject("ShotTemplate");
            go.SetActive(false);
            go.transform.position = new Vector2(X + 200f, 0f);
            go.AddComponent<Rigidbody2D>().gravityScale = 0f;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.1f;
            return go.AddComponent<EnemyShot>();
        }

        [UnityTest]
        public IEnumerator RadialBurst_Fires8Shots()
        {
            yield return new EnterPlayMode();
            Player(new Vector2(X + 30f, 30f));
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 120f);
            var burst = Add<RadialBurst>(e, ("count", 8), ("telegraph", 0.5f), ("shotPrefab", ShotTemplate()));
            float t0 = Time.time;
            burst.Begin(t0);
            yield return null;
            int early = Object.FindObjectsByType<EnemyShot>(FindObjectsSortMode.None).Length;
            yield return FloorDirectorPlayModeTests.Until(() => !burst.Busy, 3f);
            float took = Time.time - t0;
            yield return new WaitForFixedUpdate();
            var shots = Object.FindObjectsByType<EnemyShot>(FindObjectsSortMode.None);
            Vector2 sum = Vector2.zero;
            int moving = 0;
            foreach (var s in shots)
            {
                var v = s.GetComponent<Rigidbody2D>().linearVelocity;
                if (v.sqrMagnitude > 0.01f) moving++;
                sum += v.normalized;
            }
            yield return new ExitPlayMode();
            Assert.AreEqual(0, early, "belum menembak selama telegraph");
            Assert.GreaterOrEqual(took, 0.45f);
            Assert.AreEqual(8, shots.Length);
            Assert.AreEqual(8, moving);
            Assert.Less(sum.magnitude, 0.01f, "arah tersebar rata melingkar");
        }

        // Spike jarak jauh: kipas terarah ke pemain, beberapa gelombang.
        [UnityTest]
        public IEnumerator RadialBurst_AimedFan_FiresCountTimesWaves_TowardPlayer()
        {
            yield return new EnterPlayMode();
            var player = Player(new Vector2(X, 10f));
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 120f);
            var burst = Add<RadialBurst>(e, ("count", 3), ("waves", 2), ("waveGap", 0.1f), ("fanAngle", 30f), ("aimAtPlayer", true),
                ("telegraph", 0.1f), ("shotPrefab", ShotTemplate()));
            burst.Begin(Time.time);
            yield return FloorDirectorPlayModeTests.Until(() => !burst.Busy, 3f);
            yield return new WaitForFixedUpdate();
            var dirs = Object.FindObjectsByType<EnemyShot>(FindObjectsSortMode.None)
                .Select(s => s.GetComponent<Rigidbody2D>().linearVelocity).Where(v => v.sqrMagnitude > 0.01f).ToList();
            yield return new ExitPlayMode();
            Assert.AreEqual(6, dirs.Count, "3 tembakan x 2 gelombang");
            Assert.IsTrue(dirs.All(v => Vector2.Angle(v, Vector2.up) <= 15.5f), "semua dalam kipas 30 derajat ke arah pemain");
        }

        // ---------- Ayunan galah ----------
        [UnityTest]
        public IEnumerator ArcSwing_HitsPlayerInsideArc_NotBehind()
        {
            yield return new EnterPlayMode();
            var player = Player(new Vector2(X + 1.2f, 0f));
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 144f);
            var swing = Add<ArcSwing>(e, ("radius", 1.8f), ("angle", 120f), ("telegraph", 0.6f), ("cooldown", 0f));
            float hp0 = player.Health.Current;

            swing.Begin(Time.time); // arah dikunci ke kanan
            player.transform.position = new Vector2(X - 1.2f, 0f); // pindah ke belakang selama telegraph
            yield return FloorDirectorPlayModeTests.Until(() => !swing.Busy, 3f);
            float hpBehind = player.Health.Current;

            player.transform.position = new Vector2(X + 1.2f, 0.5f);
            swing.Begin(Time.time);
            yield return null;
            float hpDuring = player.Health.Current;
            yield return FloorDirectorPlayModeTests.Until(() => !swing.Busy, 3f);
            float hpFront = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.AreEqual(hp0, hpBehind, 1e-4f, "di belakang busur tidak kena");
            Assert.AreEqual(hp0, hpDuring, 1e-4f, "tidak kena selama telegraph");
            Assert.AreEqual(hp0 - 1f, hpFront, 1e-4f, "di dalam busur kena 1 HP");
        }

        // ---------- Lemparan ke titik ----------
        [UnityTest]
        public IEnumerator LobStrike_HitsOnlyInsideRadius_AfterTelegraph()
        {
            yield return new EnterPlayMode();
            var target = new Vector2(X + 5f, 0f);
            var player = Player(target);
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 144f);
            var lob = Add<LobStrike>(e, ("radius", 1.5f), ("telegraph", 0.8f), ("cooldown", 0f));
            float hp0 = player.Health.Current;

            lob.Begin(Time.time);
            player.transform.position = target + new Vector2(1.7f, 0f); // keluar lingkaran
            yield return FloorDirectorPlayModeTests.Until(() => !lob.Busy, 3f);
            float hpOutside = player.Health.Current;

            player.transform.position = target;
            lob.Begin(Time.time);
            player.transform.position = target + new Vector2(1.2f, 0f); // masih di dalam
            yield return SkillPlayModeTests.WaitGameSeconds(0.4f);
            float hpMid = player.Health.Current;
            yield return FloorDirectorPlayModeTests.Until(() => !lob.Busy, 3f);
            float hpInside = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.AreEqual(hp0, hpOutside, 1e-4f, "di luar 1,5 tile tidak kena");
            Assert.AreEqual(hp0, hpMid, 1e-4f, "tidak kena sebelum telegraph habis");
            Assert.AreEqual(hp0 - 1f, hpInside, 1e-4f);
        }

        // ---------- Pemadam ----------
        [UnityTest]
        public IEnumerator Snuffer_NoTarget_SkipsWithoutError()
        {
            yield return new EnterPlayMode();
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 144f);
            var snuffer = Add<LightSnuffer>(e, ("telegraph", 0.5f));
            int finished = 0;
            snuffer.Finished += () => finished++;
            bool has = snuffer.HasTarget(out _);
            snuffer.Begin(Time.time);
            yield return null;
            bool busy = snuffer.Busy;
            yield return new ExitPlayMode();
            Assert.IsFalse(has);
            Assert.IsFalse(busy, "tanpa sasaran langsung selesai");
            Assert.AreEqual(1, finished);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Snuffer_TargetRelitMidway_StillEndsCleanly()
        {
            yield return new EnterPlayMode();
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 144f);
            var snuffer = Add<LightSnuffer>(e, ("telegraph", 0.5f), ("cooldown", 0f));
            var pos = new Vector2(X + 3f, 0f);
            var brazier = MiniBossEnemyPlayModeTests.MakeBrazier(pos);
            var fire = new HitInfo(3f, Element.Fire, false, pos);
            brazier.TakeHit(fire);
            bool has = snuffer.HasTarget(out var at);

            // Anglo padam di tengah jalan lalu dinyalakan lagi oleh pemain: tetap dipadamkan di akhir.
            snuffer.Begin(Time.time);
            brazier.Extinguish();
            yield return null;
            brazier.TakeHit(fire);
            yield return FloorDirectorPlayModeTests.Until(() => !snuffer.Busy, 3f);
            bool litAfter = brazier.IsLit || LightFieldHost.Field.IsLit(pos);

            // Sasaran Bara habis di tengah jalan: selesai tanpa error.
            var ember = new GameObject("TestEmber");
            ember.transform.position = pos;
            ember.AddComponent<LightSourceBehaviour>().Radius = 1.5f;
            ember.AddComponent<EmberPatch>();
            snuffer.Begin(Time.time);
            Object.Destroy(ember);
            yield return FloorDirectorPlayModeTests.Until(() => !snuffer.Busy, 3f);
            bool busy = snuffer.Busy;
            yield return new ExitPlayMode();
            Assert.IsTrue(has);
            Assert.AreEqual(pos, at);
            Assert.IsFalse(litAfter, "Anglo yang menyala lagi tetap dipadamkan");
            Assert.IsFalse(busy);
            LogAssert.NoUnexpectedReceived();
        }

        // ---------- Lentera ----------
        static GameObject FlameTemplate()
        {
            var go = new GameObject("FreeFlame");
            go.SetActive(false);
            go.transform.position = new Vector2(X + 300f, 0f);
            go.AddComponent<LightSourceBehaviour>().Radius = 2f;
            return go;
        }

        static BreakablePart Lantern(Vector2 pos, Transform parent = null)
        {
            var go = new GameObject("Lantern");
            go.SetActive(false);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.AddComponent<CircleCollider2D>().radius = 0.25f;
            var part = go.AddComponent<BreakablePart>();
            var so = new SerializedObject(part);
            so.FindProperty("freeFlamePrefab").objectReferenceValue = FlameTemplate();
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            return part;
        }

        static void Shoot(Vector2 from, Vector2 dir)
        {
            ProjectilePlayModeTests.MakeFireball(from).Launch(dir, new ShotStats
            {
                Damage = 3f, Speed = 12f, Range = 7f, Size = 1f, LightScale = 1f, BurnDuration = 2f, BurnDamagePerTick = 1f, Count = 1,
            });
        }

        [UnityTest]
        public IEnumerator Breakable_TwoFireballs_Breaks_AndLeavesLightSource()
        {
            yield return new EnterPlayMode();
            var pos = new Vector2(X + 3f, 0f);
            var part = Lantern(pos);
            int broke = 0;
            part.Broke += _ => broke++;
            Shoot(new Vector2(X, 0f), Vector2.right);
            yield return ProjectilePlayModeTests.Steps(20);
            bool afterOne = part.Broken;
            Shoot(new Vector2(X, 0f), Vector2.right);
            yield return ProjectilePlayModeTests.Steps(20);
            bool afterTwo = part.Broken;
            bool lit = LightFieldHost.Field.IsLit(pos);
            yield return new ExitPlayMode();
            Assert.IsFalse(afterOne, "satu bola api belum cukup");
            Assert.IsTrue(afterTwo, "dua bola api memecahkan lentera");
            Assert.AreEqual(1, broke);
            Assert.IsTrue(lit, "nyala bebas menjadi sumber cahaya aturan");
        }

        [UnityTest]
        public IEnumerator Breakable_SkillHit_BreaksAtOnce()
        {
            yield return new EnterPlayMode();
            var pos = new Vector2(X + 3f, 0f);
            var part = Lantern(pos);
            int broke = 0;
            part.Broke += _ => broke++;
            part.TakeHit(new HitInfo(4f, Element.Fire, false, pos));
            part.TakeHit(new HitInfo(4f, Element.Fire, false, pos));
            bool broken = part.Broken;
            yield return new ExitPlayMode();
            Assert.IsTrue(broken);
            Assert.AreEqual(1, broke, "pecah sekali saja");
        }

        [UnityTest]
        public IEnumerator Breakable_Hit_DoesNotDamageOwner()
        {
            yield return new EnterPlayMode();
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 3f, 0f), 144f);
            var part = Lantern(new Vector2(X + 3f, 2f), e.transform);
            yield return new WaitForFixedUpdate();
            Shoot(new Vector2(X, 2f), Vector2.right);
            yield return ProjectilePlayModeTests.Steps(20);
            float hp = e.CurrentHp;
            bool broken = part.Broken;
            yield return new ExitPlayMode();
            Assert.AreEqual(144f, hp, 1e-4f, "damage ke lentera tidak mengurangi HP pemilik");
            Assert.IsFalse(broken, "satu bola api: lentera retak, belum pecah");
        }
    }
}

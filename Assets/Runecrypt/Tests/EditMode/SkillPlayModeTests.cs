using System.Collections;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Efek uji: mencatat panggilan, bisa diatur sebagai skill yang ditahan.
    public class TestSkillEffect : SkillEffect
    {
        public static int Begun, Released, Cancelled, HoldCount;
        public static SkillCast Last;
        public bool held;
        public float move = 1f;

        public override bool IsHeld => held;
        public override float MoveMultiplier => move;
        public override void Begin(in SkillCast c) { Begun++; Last = c; if (!held) Destroy(gameObject); }
        public override void Hold(in SkillCast c) { HoldCount++; Last = c; }
        public override void Release(in SkillCast c) { Released++; Last = c; Destroy(gameObject); }
        public override void Cancel() { Cancelled++; base.Cancel(); }

        public static void ResetCounts() { Begun = Released = Cancelled = HoldCount = 0; Last = default; }
    }

    // M3s Skill Senjata (Docs/plans/2026-11-26-m3s-skill-senjata.md). Scene test kosong: objek di x >= 700.
    public class SkillPlayModeTests
    {
        const float X = 700f;

        static SkillDefinition TestSkill(bool held = false, float move = 1f, float cooldown = 2f, string name = "Uji")
        {
            var template = new GameObject("SkillTemplate");
            template.SetActive(false);
            var fx = template.AddComponent<TestSkillEffect>();
            fx.held = held;
            fx.move = move;
            var def = ScriptableObject.CreateInstance<SkillDefinition>();
            def.displayName = name;
            def.cooldown = cooldown;
            def.effectPrefab = template;
            return def;
        }

        internal static IEnumerator WaitGameSeconds(float seconds)
        {
            float target = Time.time + seconds;
            float giveUp = Time.realtimeSinceStartup + seconds * 3f + 2f;
            while (Time.time < target && Time.realtimeSinceStartup < giveUp) yield return null;
        }

        // ---------- Task 2: slot dan tombol ----------
        [UnityTest]
        public IEnumerator PressSkill_UsesSkillAndStartsCooldown()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            player.Skills.TryAdd(TestSkill(cooldown: 2f));
            float now = Time.time;
            bool used = player.PressSkill(0, now);
            int begun = TestSkillEffect.Begun;
            Vector2 aim = TestSkillEffect.Last.Aim;
            bool readyNow = player.Skills.IsReady(0, now), readyLater = player.Skills.IsReady(0, now + 2.01f);
            yield return new ExitPlayMode();
            Assert.IsTrue(used);
            Assert.AreEqual(1, begun);
            Assert.AreEqual(Vector2.right, aim, "arah bidik saat ini");
            Assert.IsFalse(readyNow, "cooldown mulai saat dipakai");
            Assert.IsTrue(readyLater);
        }

        [UnityTest]
        public IEnumerator PressSkill_EmptySlotDoesNothing()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            bool used = player.PressSkill(1, Time.time);
            yield return new ExitPlayMode();
            Assert.IsFalse(used);
            Assert.AreEqual(0, TestSkillEffect.Begun);
        }

        [UnityTest]
        public IEnumerator HeldSkill_SlowsMoveUntilRelease_CooldownStartsOnRelease()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            player.Skills.TryAdd(TestSkill(held: true, move: 0.5f));
            float t0 = Time.time;
            player.PressSkill(0, t0);
            float slowed = player.MoveMultiplier;
            bool readyWhileHeld = player.Skills.IsReady(0, t0);
            player.ReleaseSkill(0, t0 + 0.3f);
            float afterRelease = player.MoveMultiplier;
            float heldSeconds = TestSkillEffect.Last.HeldSeconds;
            bool readyAfter = player.Skills.IsReady(0, t0 + 0.3f);
            yield return new ExitPlayMode();
            Assert.AreEqual(0.5f, slowed, 1e-4f, "gerak 50% saat mengisi");
            Assert.IsTrue(readyWhileHeld, "cooldown belum mulai selama ditahan");
            Assert.AreEqual(1, TestSkillEffect.Released);
            Assert.AreEqual(0.3f, heldSeconds, 1e-3f);
            Assert.AreEqual(1f, afterRelease, 1e-4f);
            Assert.IsFalse(readyAfter, "cooldown mulai saat dilepas");
        }

        // Review Focus 2: skill yang ditahan terputus karena ditukar.
        [UnityTest]
        public IEnumerator HeldSkill_CancelledOnSwap_RestoresMoveAndStartsCooldown()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var bow = TestSkill(held: true, move: 0.5f, cooldown: 5f, name: "Busur");
            var other = TestSkill(name: "Lain");
            player.Skills.TryAdd(bow);
            float t0 = Time.time;
            player.PressSkill(0, t0);
            var old = player.SwapSkill(0, other, t0 + 0.2f);
            float move = player.MoveMultiplier;
            bool lockedUntilRelease = !player.PressSkill(0, t0 + 0.3f);
            player.ReleaseSkill(0, t0 + 0.4f);
            bool usableAfterRelease = player.PressSkill(0, t0 + 0.5f);
            player.SwapSkill(0, bow, t0 + 0.6f);
            bool bowReady = player.Skills.IsReady(0, t0 + 1f);
            yield return new ExitPlayMode();
            Assert.AreSame(bow, old);
            Assert.AreEqual(1, TestSkillEffect.Cancelled, "efek yang ditahan dibatalkan");
            Assert.AreEqual(1f, move, 1e-4f, "gerak kembali normal");
            Assert.IsTrue(lockedUntilRelease, "tombol yang baru menukar tidak langsung memakai skill");
            Assert.IsTrue(usableAfterRelease);
            Assert.IsFalse(bowReady, "cooldown Busur tetap berjalan setelah dibatalkan");
        }

        // ---------- Task 3: pickup skill dan hadiah ruangan ----------
        static SkillPickup MakePickup(SkillDefinition s, Vector2 pos)
        {
            var go = new GameObject("SkillPickup");
            go.transform.position = pos;
            go.AddComponent<BoxCollider2D>().isTrigger = true;
            var p = go.AddComponent<SkillPickup>();
            p.Init(s);
            return p;
        }

        [UnityTest]
        public IEnumerator SkillPickup_AutoTakesIntoEmptySlot()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var s = TestSkill();
            var pickup = MakePickup(s, new Vector2(X, 0f));
            pickup.Touch(player);
            yield return null;
            bool gone = pickup == null;
            var slot0 = player.Skills.Get(0);
            yield return new ExitPlayMode();
            Assert.AreSame(s, slot0);
            Assert.IsTrue(gone, "pickup hilang setelah diambil");
        }

        // Review Focus 1: Q/E di atas pickup dengan slot penuh menukar, tidak memakai; tombol terkunci sampai dilepas.
        [UnityTest]
        public IEnumerator SkillPickup_FullSlots_SetsUnderfootAndSwapDropsOld()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            SkillDefinition a = TestSkill(name: "A"), b = TestSkill(name: "B"), c = TestSkill(name: "C");
            player.Skills.TryAdd(a);
            player.Skills.TryAdd(b);
            var pickup = MakePickup(c, new Vector2(X, 0f));
            pickup.Touch(player);
            bool underfoot = player.SkillUnderfoot == pickup;
            float now = Time.time;
            bool castOnSwap = player.PressSkill(0, now);
            var slot0 = player.Skills.Get(0);
            var dropped = pickup.Skill;
            bool castWhileLocked = player.PressSkill(0, now + 0.1f);
            player.ReleaseSkill(0, now + 0.2f);
            pickup.Leave(player);
            bool castAfterRelease = player.PressSkill(0, now + 0.3f);
            bool underfootCleared = player.SkillUnderfoot == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(underfoot, "slot penuh: pickup menunggu tombol tukar");
            Assert.IsFalse(castOnSwap, "menukar, bukan memakai");
            Assert.AreSame(c, slot0);
            Assert.AreSame(a, dropped, "skill lama jatuh di tempat");
            Assert.IsFalse(castWhileLocked);
            Assert.IsTrue(castAfterRelease);
            Assert.IsTrue(underfootCleared);
            Assert.AreEqual(1, TestSkillEffect.Begun, "hanya satu pemakaian: setelah tombol dilepas");
        }

        [UnityTest]
        public IEnumerator SkillPickup_VanishesOnRoomStarted()
        {
            yield return new EnterPlayMode();
            var pickup = MakePickup(TestSkill(), new Vector2(X + 5f, 0f));
            bool listed = SkillPickup.OnFloor.Contains(pickup);
            RoomEvents.RaiseStarted();
            yield return null;
            bool gone = pickup == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(listed, "tercatat di lantai");
            Assert.IsTrue(gone, "hilang saat ruangan berikutnya dimulai");
        }

        static ArenaDirector MakeRewardDirector(SkillDefinition pooled)
        {
            var go = new GameObject("Director");
            go.SetActive(false);
            var director = go.AddComponent<ArenaDirector>();
            var relicTemplate = new GameObject("RelicPickupTemplate").AddComponent<RelicPickup>();
            relicTemplate.transform.position = new Vector2(X + 300f, 0f);
            var skillTemplate = MakePickup(null, new Vector2(X + 300f, 5f));
            var relic = ScriptableObject.CreateInstance<RelicDefinition>();
            var so = new UnityEditor.SerializedObject(director);
            var prefabs = so.FindProperty("enemyPrefabs");
            prefabs.arraySize = 1;
            prefabs.GetArrayElementAtIndex(0).objectReferenceValue = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 400f, 0f), 5f);
            var relics = so.FindProperty("relicPool");
            relics.arraySize = 1;
            relics.GetArrayElementAtIndex(0).objectReferenceValue = relic;
            so.FindProperty("relicPickupPrefab").objectReferenceValue = relicTemplate;
            var skills = so.FindProperty("skillPool");
            skills.arraySize = 1;
            skills.GetArrayElementAtIndex(0).objectReferenceValue = pooled;
            so.FindProperty("skillPickupPrefab").objectReferenceValue = skillTemplate;
            so.FindProperty("pickupPoint").vector2Value = new Vector2(X + 10f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            return director;
        }

        // Review Focus 4: pool skill habis -> ruangan ganjil memberi relic.
        [UnityTest]
        public IEnumerator ArenaDirector_OddRoomGivesSkill_PoolExhaustedFallsBackToRelic()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var s = TestSkill(name: "Satu");
            var director = MakeRewardDirector(s);
            yield return null; // Start: pemain terhubung
            var first = director.SpawnReward(1);
            bool skillOnFloor = SkillPickup.OnFloor.Any(p => p.Skill == s && p.transform.position.x > X + 9f);
            var second = director.SpawnReward(3); // skill satu-satunya sedang tergeletak -> relic
            bool relicSpawned = director.CurrentRelicPickup != null;
            yield return new ExitPlayMode();
            Assert.AreEqual(RewardKind.Skill, first);
            Assert.IsTrue(skillOnFloor);
            Assert.AreEqual(RewardKind.Relic, second, "pool habis: jatuh ke relic");
            Assert.IsTrue(relicSpawned);
        }

        // ---------- Task 4: Semburan Api dan Sabit Bara ----------
        static SkillCast CastAt(Vector2 origin, Vector2 aim) =>
            new SkillCast { Origin = origin, Aim = aim, BurnDuration = 2f, BurnDamagePerTick = 1f };

        static T Effect<T>() where T : SkillEffect => new GameObject(typeof(T).Name).AddComponent<T>();

        static EnemyShot Shard(Vector2 pos)
        {
            var go = new GameObject("Shard");
            go.transform.position = pos;
            go.AddComponent<Rigidbody2D>().gravityScale = 0f;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.15f;
            return go.AddComponent<EnemyShot>();
        }

        [UnityTest]
        public IEnumerator FlameSpray_HitsInsideConeOnly()
        {
            yield return new EnterPlayMode();
            var front = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 2f, 0f), 50f);
            var behind = ProjectilePlayModeTests.MakeEnemy(new Vector2(X - 2f, 0f), 50f);
            var far = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 4f, 0f), 50f);
            var wide = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 1f, 1.5f), 50f); // 56 derajat dari bidikan
            Effect<FlameSpray>().Begin(CastAt(new Vector2(X, 0f), Vector2.right));
            float f = front.CurrentHp, b = behind.CurrentHp, fa = far.CurrentHp, w = wide.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(45f, f, 1e-3f, "kerucut depan: 5");
            Assert.AreEqual(50f, b, 1e-3f, "belakang");
            Assert.AreEqual(50f, fa, 1e-3f, "di luar jarak 3");
            Assert.AreEqual(50f, w, 1e-3f, "di luar kerucut 60 derajat");
        }

        [UnityTest]
        public IEnumerator FlameSpray_FireTriggersSteamOnFrostPuddle()
        {
            yield return new EnterPlayMode();
            Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/FrostPuddle.prefab"),
                new Vector2(X + 2f, 0f), Quaternion.identity);
            yield return null;
            Effect<FlameSpray>().Begin(CastAt(new Vector2(X, 0f), Vector2.right));
            int clouds = Object.FindObjectsByType<SteamCloud>(FindObjectsSortMode.None).Length;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, clouds, "skill berelemen api memicu Uap");
        }

        [UnityTest]
        public IEnumerator EmberScythe_DestroysShardsInArcOnly()
        {
            yield return new EnterPlayMode();
            var front = Shard(new Vector2(X + 1f, 0.5f));
            var back = Shard(new Vector2(X - 1f, 0f));
            var enemy = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 1.2f, -0.5f), 50f);
            Effect<EmberScythe>().Begin(CastAt(new Vector2(X, 0f), Vector2.right));
            yield return WaitGameSeconds(0.15f); // M3s2: ancang-ancang 0,08 dtk
            bool frontGone = front == null, backAlive = back != null;
            float hp = enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.IsTrue(frontGone, "serpih di depan dihancurkan");
            Assert.IsTrue(backAlive, "serpih di belakang tetap");
            Assert.AreEqual(43f, hp, 1e-3f, "tebasan: 7");
        }

        // M3s2 (spec Efek Skill §5.4): damage Sabit baru keluar setelah ancang-ancang 0,08 dtk.
        [UnityTest]
        public IEnumerator EmberScythe_DamageAfterWindup()
        {
            yield return new EnterPlayMode();
            var enemy = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 1.2f, 40f), 50f);
            Effect<EmberScythe>().Begin(new SkillCast { Origin = new Vector2(X, 40f), Aim = Vector2.right });
            float right = enemy.CurrentHp;
            yield return WaitGameSeconds(0.15f);
            float after = enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(50f, right, 1e-3f, "belum kena tepat setelah ditekan");
            Assert.AreEqual(43f, after, 1e-3f, "7 setelah ancang-ancang");
        }

        // Review Focus 3: satu sasaran dengan dua collider kena sekali, benda ikut kena, pemain tidak.
        [UnityTest]
        public IEnumerator Skills_HitEachTargetOnceAndNeverPlayer()
        {
            yield return new EnterPlayMode();
            var enemy = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 2f, 0f), 50f);
            var extra = new GameObject("ExtraCollider");
            extra.transform.SetParent(enemy.transform, false);
            extra.AddComponent<BoxCollider2D>().size = new Vector2(0.5f, 0.5f);
            Effect<FlameSpray>().Begin(CastAt(new Vector2(X, 0f), Vector2.right));
            float enemyHp = enemy.CurrentHp;

            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 20f));
            float playerHp = player.Health.Current;
            var brazier = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Brazier.prefab"),
                new Vector2(X + 1.5f, 20f), Quaternion.identity).GetComponent<Brazier>();
            yield return null;
            Effect<EmberScythe>().Begin(CastAt(new Vector2(X, 20f), Vector2.right));
            yield return WaitGameSeconds(0.15f); // M3s2: ancang-ancang 0,08 dtk
            bool lit = brazier.IsLit;
            float playerAfter = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.AreEqual(45f, enemyHp, 1e-3f, "dua collider, satu pukulan");
            Assert.IsTrue(lit, "skill api menyalakan Anglo");
            Assert.AreEqual(playerHp, playerAfter, 1e-3f, "tidak pernah mengenai pemain");
        }

        // ---------- Task 5: Lentera Terbang dan Busur Arang ----------
        static FloatingLantern MakeLantern()
        {
            var go = new GameObject("FloatingLantern");
            go.SetActive(false);
            var light = new GameObject("Light");
            light.transform.SetParent(go.transform, false);
            light.AddComponent<LightSourceBehaviour>();
            var lantern = go.AddComponent<FloatingLantern>();
            go.SetActive(true);
            return lantern;
        }

        [UnityTest]
        public IEnumerator Lantern_LightRevealsEnemyNearby()
        {
            yield return new EnterPlayMode();
            var lantern = MakeLantern();
            lantern.Begin(CastAt(new Vector2(X, 40f), Vector2.right));
            yield return WaitGameSeconds(0.5f);
            Vector2 at = lantern.transform.position;
            bool near = LightFieldHost.Field.IsLit(at + Vector2.up * 2f);
            bool far = LightFieldHost.Field.IsLit(at + Vector2.up * 5f);
            bool moved = at.x > X + 0.5f;
            yield return new ExitPlayMode();
            Assert.IsTrue(moved, "lentera melayang ke arah bidikan");
            Assert.IsTrue(near, "cahaya aturan radius 3,5: musuh 2 tile dari lentera Tersingkap");
            Assert.IsFalse(far);
        }

        // Review Focus 5: tick lentera tidak mendapat bonus dari cahayanya sendiri.
        [UnityTest]
        public IEnumerator Lantern_TickIgnoresOwnLight()
        {
            yield return new EnterPlayMode();
            var enemy = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 0.3f, 60f), 50f);
            var lantern = MakeLantern();
            lantern.Begin(CastAt(new Vector2(X, 60f), Vector2.right));
            float hp = enemy.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(48f, hp, 1e-3f, "tick pertama: 2, bukan 2,5");
        }

        // Review akhir Important 1: lentera yang menabrak Anglo (layer Props) tetap menyalakannya sebelum hancur.
        [UnityTest]
        public IEnumerator Lantern_HittingBrazier_LightsItBeforeBreaking()
        {
            yield return new EnterPlayMode();
            var brazier = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Brazier.prefab"),
                new Vector2(X + 1.6f, 120f), Quaternion.identity).GetComponent<Brazier>();
            yield return null;
            var lantern = MakeLantern();
            lantern.Begin(CastAt(new Vector2(X, 120f), Vector2.right));
            yield return WaitGameSeconds(1.2f);
            bool lit = brazier.IsLit, lanternGone = lantern == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(lanternGone, "lentera berhenti di benda padat");
            Assert.IsTrue(lit, "Anglo menyala oleh lentera");
        }

        static CharcoalBow MakeBow(out Fireball template)
        {
            template = ProjectilePlayModeTests.MakeFireball(new Vector2(X + 500f, 0f), withLight: true);
            template.gameObject.SetActive(false);
            var bow = Effect<CharcoalBow>();
            var so = new UnityEditor.SerializedObject(bow);
            so.FindProperty("arrowPrefab").objectReferenceValue = template;
            so.ApplyModifiedPropertiesWithoutUndo();
            return bow;
        }

        [UnityTest]
        public IEnumerator Bow_ReleaseAfterOneSecondDeals12AndPierces()
        {
            yield return new EnterPlayMode();
            var a = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 3f, 80f), 50f);
            var b = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 5f, 80f), 50f);
            var bow = MakeBow(out _);
            var cast = CastAt(new Vector2(X, 80f), Vector2.right);
            bow.Begin(cast);
            bool held = bow.IsHeld;
            float move = bow.MoveMultiplier;
            cast.HeldSeconds = 1.3f; // M3s2: lewat jendela Tembakan Sempurna (1,00-1,15), jadi tetap 12
            bow.Release(cast);
            yield return ProjectilePlayModeTests.Steps(40);
            float ha = a.CurrentHp, hb = b.CurrentHp;
            yield return new ExitPlayMode();
            Assert.IsTrue(held);
            Assert.AreEqual(0.5f, move, 1e-4f);
            Assert.AreEqual(38f, ha, 1e-3f, "isi penuh: 12, cahaya anak panah sendiri tidak menambah");
            Assert.AreEqual(38f, hb, 1e-3f, "menembus semua musuh");
        }

        // Review Focus 2: Busur yang dibatalkan tidak menembak.
        [UnityTest]
        public IEnumerator Bow_CancelDoesNotFire()
        {
            yield return new EnterPlayMode();
            var bow = MakeBow(out _);
            bow.Begin(CastAt(new Vector2(X, 100f), Vector2.right));
            bow.Cancel();
            yield return null;
            int arrows = Object.FindObjectsByType<Fireball>(FindObjectsSortMode.None).Length;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, arrows);
        }

        [Test]
        public void InputActions_HaveSkillBindings()
        {
            var c = new RunecryptControls();
            var s1 = c.Gameplay.Skill1.bindings.Select(b => b.path).ToList();
            var s2 = c.Gameplay.Skill2.bindings.Select(b => b.path).ToList();
            Object.DestroyImmediate(c.asset); // Dispose memakai Destroy, tidak boleh di edit mode
            CollectionAssert.IsSupersetOf(s1, new[] { "<Keyboard>/q", "<Gamepad>/leftTrigger" });
            CollectionAssert.IsSupersetOf(s2, new[] { "<Keyboard>/e", "<Gamepad>/leftShoulder" });
        }
    }
}

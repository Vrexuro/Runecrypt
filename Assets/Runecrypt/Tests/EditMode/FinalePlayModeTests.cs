using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using static Runecrypt.Tests.FloorDirectorPlayModeTests;

namespace Runecrypt.Tests
{
    // M5b Task 6: akhir arena boss, Gerbang Segel, Ruang Terdalam, sang guru (spec M5b §1, §6, §7).
    public class FinalePlayModeTests
    {
        static CutsceneDefinition Scene(string id, float seconds)
        {
            var d = ScriptableObject.CreateInstance<CutsceneDefinition>();
            d.id = id;
            d.steps = new List<CutsceneStep> { new WaitStep { seconds = seconds } };
            return d;
        }

        static T Template<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            go.SetActive(false);
            go.transform.position = new Vector2(-990f, 0f);
            return go.AddComponent<T>();
        }

        static (FloorDirector d, FinaleDirector f) MakeFinale(float fusion = 0.2f, float ending = 0.2f, SealedGate gate = null)
        {
            FinaleDirector finale = null;
            var d = Make(configure: f =>
            {
                f.ConfigureFinalBoss(MiniTemplate());
                finale = f.gameObject.AddComponent<FinaleDirector>();
                var chest = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/BossChest.prefab").GetComponent<BossChest>();
                finale.Configure(Scene("fusion", fusion), Scene("ending", ending), MiniTemplate(), chest,
                    gate != null ? gate : Template<SealedGate>("GateTemplate"), Template<Furnace>("FurnaceTemplate"));
            });
            return (d, finale);
        }

        static IEnumerator BeatPemadam(FloorDirector d)
        {
            d.EnterRoom(d.Layout.Boss, DoorSide.Up);
            yield return Until(() => d.ActiveMiniBoss != null && !d.ActiveMiniBoss.InIntro, 6f);
            if (d.ActiveMiniBoss != null) Kill(d.ActiveMiniBoss.Enemy);
            yield return Until(() => RunSession.Current.PemadamDown, 3f);
        }

        static SealedGate Gate() => Object.FindObjectsByType<SealedGate>(FindObjectsSortMode.None).FirstOrDefault(g => g.name != "GateTemplate");

        static IEnumerator Descend(FinaleDirector f)
        {
            Gate().Interact(PlayerController.Instance);
            yield return Until(() => f.Guru != null && f.Guru.gameObject.activeSelf && !f.Guru.InIntro, 8f); // kebal selama intro
        }

        [UnityTest]
        public IEnumerator PemadamDown_DoesNotEndRun_SpawnsChestAndGate()
        {
            yield return new EnterPlayMode();
            var (d, f) = MakeFinale();
            yield return null;
            yield return BeatPemadam(d);
            yield return null;
            bool over = RunSession.Current.IsOver;
            int chests = Object.FindObjectsByType<BossChest>(FindObjectsSortMode.None).Length;
            int gates = Object.FindObjectsByType<SealedGate>(FindObjectsSortMode.None).Count(g => g.name != "GateTemplate");
            bool lit = f.ArenaFurnace != null && f.ArenaFurnace.Lit;
            bool done = d.FloorDone;
            yield return new ExitPlayMode();
            Assert.IsFalse(over, "run belum selesai");
            Assert.IsFalse(done);
            Assert.AreEqual(1, chests);
            Assert.AreEqual(1, gates);
            Assert.IsTrue(lit, "tungku arena menyala");
        }

        [Test]
        public void GateCell_AgainstTopWall_AndClearOfTheTopDoor()
        {
            foreach (bool topDoor in new[] { false, true })
            {
                var cell = FinaleDirector.GateCell(topDoor);
                Assert.AreEqual(RoomMap.Height - 3, cell.y, "menempel ke dinding atas");
                // Gerbang 4 petak di sekitar x+1; pintu atas di x 14-15.
                if (topDoor) Assert.Greater(cell.x - 1, 16, "tidak menutupi pintu masuk");
            }
        }

        // Gerbang dan peti muncul di tempat tetap; pemain yang sedang berdiri di situ dipindah ke depannya.
        [UnityTest]
        public IEnumerator RealGate_AndChest_NeverTrapThePlayer([Values(true, false)] bool onGate)
        {
            yield return new EnterPlayMode();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/SealedGate.prefab").GetComponent<SealedGate>();
            var (d, f) = MakeFinale(gate: prefab);
            yield return null;
            d.EnterRoom(d.Layout.Boss, DoorSide.Down);
            yield return Until(() => d.ActiveMiniBoss != null && !d.ActiveMiniBoss.InIntro, 6f);
            var player = PlayerController.Instance;
            var floor = d.CurrentInstance.WorldRect;
            player.transform.position = onGate ? floor.min + new Vector2(15f, 14.5f) : floor.min + new Vector2(11.5f, 11.5f);
            Physics2D.SyncTransforms();
            Kill(d.ActiveMiniBoss.Enemy);
            yield return Until(() => Gate() != null, 3f);
            yield return null;
            var gate = Gate();
            bool early = gate.CanInteract;
            yield return Until(() => gate.CanInteract, 4f);
            bool open = gate.CanInteract, loop = gate.GetComponent<SpriteFlipbook>().enabled;
            Vector2 at = player.transform.position;
            var chest = Object.FindFirstObjectByType<BossChest>().GetComponent<Collider2D>();
            float top = gate.GetComponent<SpriteRenderer>().bounds.max.y;
            bool trapped = gate.GetComponent<Collider2D>().OverlapPoint(at) || chest.OverlapPoint(at);
            bool onFloor = at.y < floor.yMax - 1f && at.y > floor.yMin + 1f;
            yield return new ExitPlayMode();
            Assert.IsFalse(early, "masih tersegel saat muncul");
            Assert.IsTrue(open);
            Assert.IsTrue(loop);
            Assert.IsFalse(trapped);
            Assert.AreEqual(floor.yMax - 1f, top, 0.05f, "puncak gerbang menyentuh dinding dan tidak terpotong");
            Assert.IsTrue(onFloor, "pemain tetap di dalam ruangan");
        }

        [UnityTest]
        public IEnumerator Gate_MovesPlayerToDeepest_AndPlaysFusion()
        {
            yield return new EnterPlayMode();
            var (d, f) = MakeFinale(fusion: 1f);
            yield return null;
            yield return BeatPemadam(d);
            Gate().Interact(PlayerController.Instance);
            yield return Until(() => CutscenePlayer.IsPlaying, 4f);
            bool playing = CutscenePlayer.IsPlaying;
            bool inside = f.Deepest.WorldRect.Contains(PlayerController.Instance.transform.position);
            bool guruWaits = f.Guru == null || !f.Guru.gameObject.activeSelf;
            yield return Until(() => f.Guru != null && f.Guru.gameObject.activeSelf, 6f);
            bool guruActive = f.Guru != null && f.Guru.gameObject.activeSelf;
            yield return new ExitPlayMode();
            Assert.IsTrue(playing, "cutscene penyatuan");
            Assert.IsTrue(inside, "pemain di Ruang Terdalam");
            Assert.IsTrue(guruWaits, "guru belum bertarung selama cutscene");
            Assert.IsTrue(guruActive, "guru aktif setelah cutscene");
        }

        [UnityTest]
        public IEnumerator Gate_RemovesLeftoverEnemies_WithoutKills()
        {
            yield return new EnterPlayMode();
            var (d, f) = MakeFinale();
            yield return null;
            yield return BeatPemadam(d);
            var arena = d.CurrentInstance.WorldRect;
            var mimic = ProjectilePlayModeTests.MakeEnemy(arena.center + Vector2.left * 3f, hp: 50f);
            yield return null;
            int kills = RunSession.Current.Kills;
            yield return Descend(f);
            bool gone = mimic == null;
            int left = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Count(e => arena.Contains(e.transform.position));
            int after = RunSession.Current.Kills;
            yield return new ExitPlayMode();
            Assert.IsTrue(gone, "Mimik dihapus");
            Assert.AreEqual(0, left);
            Assert.AreEqual(kills, after, "tidak dihitung kill");
        }

        [UnityTest]
        public IEnumerator GuruDefeated_PlaysEnding_ThenWins()
        {
            yield return new EnterPlayMode();
            var (d, f) = MakeFinale(ending: 5f);
            yield return null;
            yield return BeatPemadam(d);
            yield return Descend(f);
            Kill(f.Guru.Enemy);
            yield return Until(() => CutscenePlayer.IsPlaying, 4f);
            CutscenePlayer.SkipHeldOverride = false;
            yield return null;
            CutscenePlayer.SkipHeldOverride = true;
            yield return Until(() => RunSession.Current.IsOver, 4f);
            CutscenePlayer.SkipHeldOverride = null;
            var r = RunSession.Current.Result;
            bool over = RunSession.Current.IsOver;
            bool lit = f.LastFurnace != null && f.LastFurnace.Lit;
            bool done = d.FloorDone;
            yield return new ExitPlayMode();
            Assert.IsTrue(over);
            Assert.IsTrue(r.won);
            Assert.AreEqual("CLEAR", r.result);
            Assert.IsTrue(lit, "tungku terakhir menyala");
            Assert.IsTrue(done, "FloorCompleted setelah guru kalah");
        }

        [UnityTest]
        public IEnumerator DeathDuringFusion_SingleFallen()
        {
            yield return new EnterPlayMode();
            var (d, f) = MakeFinale(fusion: 5f);
            yield return null;
            yield return BeatPemadam(d);
            int ended = 0;
            RunSession.Current.Ended += _ => ended++;
            Gate().Interact(PlayerController.Instance);
            yield return Until(() => CutscenePlayer.IsPlaying, 4f);
            PlayerController.Instance.Health.TakeDamage(999f);
            yield return Until(() => !CutscenePlayer.IsPlaying, 2f);
            yield return null;
            var r = RunSession.Current.Result;
            bool playing = CutscenePlayer.IsPlaying;
            bool guruIdle = f.Guru == null || !f.Guru.gameObject.activeSelf;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, ended);
            Assert.IsFalse(r.won);
            Assert.AreEqual("BOSS", r.result);
            Assert.IsFalse(playing, "cutscene berhenti");
            Assert.IsTrue(guruIdle);
        }

        [UnityTest]
        public IEnumerator Clock_StopsAfterGuruDefeated()
        {
            yield return new EnterPlayMode();
            var (d, f) = MakeFinale(ending: 1f);
            yield return null;
            yield return BeatPemadam(d);
            yield return Descend(f);
            Kill(f.Guru.Enemy);
            yield return Until(() => CutscenePlayer.IsPlaying, 4f);
            float atEnding = RunSession.Current.Seconds;
            yield return Until(() => RunSession.Current.IsOver, 4f);
            float final = RunSession.Current.Result.seconds;
            yield return new ExitPlayMode();
            Assert.AreEqual(atEnding, final, 0.05f, "jam berhenti saat guru kalah");
        }

        // Jalur debug Ke Ruang Terdalam: tanpa ruang bersih dan tanpa Sang Pemadam, skor = 1000 + bonus waktu + musuh.
        [UnityTest]
        public IEnumerator DirectDescend_Score_HasNoRoomOrPemadamPoints()
        {
            yield return new EnterPlayMode();
            var (_, f) = MakeFinale();
            yield return null;
            f.StartCoroutine(f.EnterDeepest());
            yield return Until(() => f.Guru != null && f.Guru.gameObject.activeSelf && !f.Guru.InIntro, 8f);
            Kill(f.Guru.Enemy);
            yield return Until(() => RunSession.Current.IsOver, 6f);
            var r = RunSession.Current.Result;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, r.roomsCleared);
            Assert.IsFalse(r.pemadamDown);
            Assert.AreEqual(RunScore.Compute(0, false, r.kills, r.seconds, true), r.score);
        }

        // Kedua cutscene asli tanpa skip, dengan anchor dan lampu nyata: VICTORY, tungku menyala, cahaya global naik.
        [UnityTest]
        public IEnumerator FullFinale_Watched_EndsInVictory()
        {
            yield return new EnterPlayMode();
            var global = new GameObject("Global Light 2D").AddComponent<UnityEngine.Rendering.Universal.Light2D>();
            global.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Global;
            global.intensity = 0.3f;
            FinaleDirector f = null;
            var d = Make(configure: fd =>
            {
                fd.ConfigureFinalBoss(MiniTemplate());
                f = fd.gameObject.AddComponent<FinaleDirector>();
                var chest = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/BossChest.prefab").GetComponent<BossChest>();
                f.Configure(CutsceneContentTests.Load("Penyatuan"), CutsceneContentTests.Load("Penutup"), MiniTemplate(), chest,
                    Template<SealedGate>("GateTemplate"), AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Furnace.prefab").GetComponent<Furnace>());
                GameObject P(string n) => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/" + n + ".prefab");
                f.ConfigureArt(P("GuruDark"), P("PemadamSmoke"), P("GuruFree"),
                    new[] { P("Fx/BoneAbsorb"), P("Fx/WickAbsorb"), P("Fx/DarkBurst"), P("Fx/EmberHandover") },
                    new[] { P("RemnantOssuarium"), P("RemnantPemungut") });
            });
            yield return null;
            yield return BeatPemadam(d);
            Gate().Interact(PlayerController.Instance);
            yield return Until(() => f.Guru != null && f.Guru.gameObject.activeSelf && !f.Guru.InIntro, 35f); // penyatuan ±21 dtk
            bool guruUp = f.Guru != null && f.Guru.gameObject.activeSelf;
            Vector2 fell = Vector2.zero;
            if (guruUp)
            {
                f.Guru.transform.position += new Vector3(-4f, -3f); // kalah jauh dari tempat ia muncul
                fell = f.Guru.transform.position;
                Kill(f.Guru.Enemy);
            }
            yield return Until(() => RunSession.Current.IsOver, 45f);
            bool won = RunSession.Current.IsOver && RunSession.Current.Result.won;
            bool lit = f.LastFurnace != null && f.LastFurnace.Lit;
            float light = global.intensity;
            bool free = f.Context != null && f.Context.Actors.TryGetValue("guru_free", out var g) && g != null && g.activeSelf;
            Vector2 freeAt = free ? (Vector2)f.Context.Actors["guru_free"].transform.position : Vector2.zero;
            yield return new ExitPlayMode();
            Assert.IsTrue(guruUp, "guru aktif setelah penyatuan");
            Assert.IsTrue(won, "VICTORY");
            Assert.IsTrue(lit, "tungku terakhir menyala");
            Assert.Greater(light, 0.3f, "cahaya global naik");
            Assert.IsTrue(free, "sang guru bebas berlutut");
            Assert.Less(Vector2.Distance(fell, freeAt), 0.6f, "sang guru bebas di tempat ia kalah");
        }

        // Foto user 7 dan 8: pemain berdiri di atas sang guru. Posisinya di samping, tetap di dalam ruangan.
        [TestCase(15f, 10f, 14f, 10f)]
        [TestCase(2f, 10f, 5f, 10f)]
        [TestCase(28f, 3f, 25f, 3f)]
        public void BesideGuru_NeverOverlaps_AndStaysInside(float gx, float gy, float px, float py)
        {
            var room = new Rect(0f, 0f, 30f, 17f);
            var at = FinaleDirector.BesideGuru(new Vector2(gx, gy), new Vector2(px, py), room);
            Assert.GreaterOrEqual(Mathf.Abs(at.x - gx), 2.5f);
            Assert.IsTrue(at.x > 1.4f && at.x < 28.6f && at.y >= 2f, at.ToString());
        }

        // Kotak ungu polos diganti gambar lajur yang diulang, dengan tepi seperti Ossuarium.
        [Test]
        public void GuruCharge_UsesDrawnLane()
        {
            var charge = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/SangGuru.prefab").GetComponent<ChargeAttack>();
            var so = new SerializedObject(charge);
            var lane = (SpriteRenderer)so.FindProperty("telegraphLine").objectReferenceValue;
            Assert.AreEqual("dark_lane_0", lane.sprite.name);
            Assert.AreEqual(SpriteDrawMode.Tiled, lane.drawMode);
            Assert.AreEqual(3, so.FindProperty("laneEdges").arraySize);
        }

        [Test]
        public void DeepestLayout_ParsesAsDeepest_WithFourBraziers()
        {
            Assert.AreEqual(RoomKind.Deepest, RoomLayoutDefinition.KindFromName("khusus_terdalam"));
            var map = RoomMap.Parse(File.ReadAllText(Path.Combine(Application.dataPath, "Runecrypt/Data/Rooms/Maps/khusus_terdalam.txt")));
            int braziers = 0;
            for (int y = 0; y < RoomMap.Height; y++)
                for (int x = 0; x < RoomMap.Width; x++)
                    if (map[x, y] == RoomCell.Brazier) braziers++;
            Assert.AreEqual(4, braziers);
            Assert.GreaterOrEqual(RoomClearance.MinGap(map), RoomClearance.Required);
        }
    }
}

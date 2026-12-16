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

namespace Runecrypt.Tests
{
    // M4a Task 6: pengatur lantai (spec M4a §6.1, §6.4–6.6, §6.9; Review Focus 1–5).
    public class FloorDirectorPlayModeTests
    {
        static RoomLayoutDefinition Def(string file, RoomKind kind, RoomTier tier = RoomTier.Easy)
        {
            var d = ScriptableObject.CreateInstance<RoomLayoutDefinition>();
            d.map = new TextAsset(File.ReadAllText(Path.Combine(Application.dataPath, "Runecrypt/Data/Rooms/Maps", file + ".txt")));
            d.kind = kind;
            d.tier = tier;
            d.displayName = file;
            d.title = "Test " + file; // subjudul kartu ruangan (spec HUD Inggris §7.1)
            return d;
        }

        internal static FloorDirector Make(int enemyRooms = 2, float fade = 0.05f, System.Action<FloorDirector> configure = null, bool arena = false)
        {
            CryptKitPlayModeTests.MakePlayer(new Vector2(-500f, 0f));
            var template = ProjectilePlayModeTests.MakeEnemy(new Vector2(-900f, 0f), hp: 5f);
            var go = new GameObject("Floor");
            go.SetActive(false);
            var d = go.AddComponent<FloorDirector>();
            d.Configure(new FloorSpec { enemyRooms = enemyRooms },
                new[]
                {
                    Def("khusus_awal", RoomKind.Start), Def("khusus_harta", RoomKind.Treasure), Def("khusus_boss", RoomKind.Boss),
                    Def("mudah_kapel_empat_pilar", RoomKind.Enemy), Def("mudah_galeri_nisan", RoomKind.Enemy),
                    Def("sedang_ruang_terbelah", RoomKind.Enemy, RoomTier.Medium),
                    Def("khusus_terdalam", RoomKind.Deepest), // hanya di-stamp bila ada FinaleDirector
                }.Concat(arena ? new[] { Def("arena_pelataran_anglo", RoomKind.Arena) } : new RoomLayoutDefinition[0]).ToArray(),
                RoomStamperPlayModeTests.TestPalette(), new List<Enemy> { template },
                AssetDatabase.FindAssets("t:RelicDefinition").Select(g => AssetDatabase.LoadAssetAtPath<RelicDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToList(),
                AssetDatabase.FindAssets("t:SkillDefinition").Select(g => AssetDatabase.LoadAssetAtPath<SkillDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToList(),
                AssetDatabase.LoadAssetAtPath<RelicPickup>("Assets/Runecrypt/Prefabs/RelicPickup.prefab"),
                AssetDatabase.LoadAssetAtPath<SkillPickup>("Assets/Runecrypt/Prefabs/SkillPickup.prefab"),
                fade, waveDelay: 0.2f);
            configure?.Invoke(d);
            go.SetActive(true);
            return d;
        }

        internal static IEnumerator Until(System.Func<bool> done, float seconds = 8f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        internal static FloorRoom FirstOf(FloorDirector d, RoomKind kind) =>
            d.Layout.Rooms.Where(r => r.Kind == kind).OrderBy(r => r.Distance).First();

        // Bunuh semua musuh gelombang sampai ruangan bersih.
        internal static IEnumerator ClearCurrent(FloorDirector d)
        {
            int before = d.Progress.Cleared;
            float end = Time.realtimeSinceStartup + 15f;
            while (d.Progress.Cleared == before && Time.realtimeSinceStartup < end)
            {
                foreach (var e in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Where(e => e.enabled && e.transform.position.x > -800f))
                    e.TakeHit(new HitInfo(999f, Element.None, false, e.transform.position));
                yield return null;
            }
        }

        // Peta Lentera Task 2: HUD perlu tahu kapan ruang bersih.
        [UnityTest]
        public IEnumerator RoomCleared_FiresOnceWithRoom()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            var fired = new List<FloorRoom>();
            d.RoomCleared += r => fired.Add(r);
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterAndClear(d, room);
            yield return null;
            var current = d.Current;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, fired.Count, "dipanggil sekali");
            Assert.AreSame(room, fired[0]);
            Assert.AreSame(current, fired[0]);
        }

        [UnityTest]
        public IEnumerator Door_LocksOnArrivalBeforeFirstWave()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            bool locked = d.CurrentInstance.Gates.All(g => g.Locked);
            int aliveAtArrival = d.Alive;
            yield return new ExitPlayMode();
            Assert.IsTrue(locked, "semua pintu terkunci begitu tiba");
            Assert.AreEqual(0, aliveAtArrival, "gelombang pertama belum muncul");
        }

        [UnityTest]
        public IEnumerator RoomDone_UnlocksDoors()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            yield return ClearCurrent(d);
            var boss = d.Layout.Boss;
            bool open = d.CurrentInstance.Gates.Where(g => d.Layout.At(room.Cell + FloorLayout.Step(g.Side)) != boss).All(g => !g.Locked);
            int cleared = d.Progress.Cleared;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, cleared);
            Assert.IsTrue(open, "pintu terbuka setelah ruangan bersih");
        }

        [UnityTest]
        public IEnumerator ClearedRoom_ReentryIsQuiet()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            yield return ClearCurrent(d);
            int waves = 0, starts = 0;
            d.WaveStarted += (_, __) => waves++;
            System.Action onStart = () => starts++;
            RoomEvents.Started += onStart;
            d.EnterRoom(d.Layout.Start, DoorSide.Up);
            yield return Until(() => d.Current == d.Layout.Start && !d.Transitioning);
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            float settle = Time.realtimeSinceStartup + 0.6f;
            while (Time.realtimeSinceStartup < settle) yield return null;
            RoomEvents.Started -= onStart;
            bool unlocked = d.CurrentInstance.Gates.Any(g => !g.Locked);
            yield return new ExitPlayMode();
            Assert.AreEqual(0, waves, "tidak ada gelombang baru");
            Assert.AreEqual(0, starts, "tidak ada RoomEvents.Started");
            Assert.IsTrue(unlocked);
        }

        [UnityTest]
        public IEnumerator BossDoor_LockedUntilAllEnemyRoomsCleared()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            var boss = d.Layout.Boss;
            var neighbor = d.Layout.Exits(boss).First().other;
            d.EnterRoom(neighbor, DoorSide.Up);
            yield return Until(() => d.Current == neighbor && !d.Transitioning);
            if (neighbor.Kind == RoomKind.Enemy) yield return ClearCurrent(d);
            var toBoss = d.CurrentInstance.Gates.First(g => d.Layout.At(neighbor.Cell + FloorLayout.Step(g.Side)) == boss);
            bool lockedBefore = toBoss.Locked;
            while (!d.Progress.BossUnlocked) d.Progress.MarkCleared();
            d.RefreshGates();
            bool openAfter = !toBoss.Locked;
            yield return new ExitPlayMode();
            Assert.IsTrue(lockedBefore, "pintu boss terkunci sebelum semua ruang musuh bersih");
            Assert.IsTrue(openAfter, "pintu boss terbuka setelahnya");
        }

        [UnityTest]
        public IEnumerator Treasure_TakingOneRemovesOther()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            d.EnterRoom(FirstOf(d, RoomKind.Treasure), DoorSide.Up);
            yield return Until(() => d.Current.Kind == RoomKind.Treasure && !d.Transitioning);
            var relic = Object.FindFirstObjectByType<RelicPickup>();
            var skillBefore = Object.FindFirstObjectByType<SkillPickup>();
            Object.Destroy(relic.gameObject); // diambil
            yield return null;
            yield return null;
            bool skillGone = Object.FindFirstObjectByType<SkillPickup>() == null;
            yield return new ExitPlayMode();
            Assert.IsNotNull(skillBefore, "ada tumpuan skill");
            Assert.IsTrue(skillGone, "tumpuan lain lenyap");
        }

        // Peti ruang harta (spec 2026-12-16 §4). Prefab polos supaya tes tidak bergantung pada builder.
        static TreasureChest ChestTemplate()
        {
            var go = new GameObject("TreasureChest");
            go.transform.position = new Vector2(-970f, 0f);
            go.AddComponent<SpriteRenderer>();
            go.SetActive(false);
            return go.AddComponent<TreasureChest>();
        }

        static int Live<T>() where T : Component => Object.FindObjectsByType<T>(FindObjectsSortMode.None).Length;

        static IEnumerator Enter(FloorDirector d, FloorRoom room)
        {
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
        }

        [UnityTest]
        public IEnumerator TreasureChest_HidesRewardsUntilOpened()
        {
            yield return new EnterPlayMode();
            var d = Make(configure: f => f.ConfigureTreasureChest(ChestTemplate()));
            yield return null;
            yield return Enter(d, FirstOf(d, RoomKind.Treasure));
            int chests = Live<TreasureChest>(), before = Live<RelicPickup>() + Live<SkillPickup>();
            var chest = Object.FindFirstObjectByType<TreasureChest>();
            if (chest != null) chest.Interact(PlayerController.Instance);
            yield return null;
            int relics = Live<RelicPickup>(), skills = Live<SkillPickup>();
            bool closed = chest != null && chest.CanInteract;
            var relic = Object.FindFirstObjectByType<RelicPickup>();
            bool inFront = relic != null && relic.transform.position.y < chest.transform.position.y - 1f;
            if (relic != null) Object.Destroy(relic.gameObject);
            yield return null;
            yield return null;
            int skillsAfter = Live<SkillPickup>();
            yield return new ExitPlayMode();
            Assert.AreEqual(1, chests);
            Assert.AreEqual(0, before, "hadiah belum terlihat");
            Assert.AreEqual(1, relics);
            Assert.AreEqual(1, skills);
            Assert.IsFalse(closed, "tidak bisa dibuka dua kali");
            Assert.IsTrue(inFront, "hadiah di depan peti");
            Assert.AreEqual(0, skillsAfter, "ambil satu, yang lain lenyap");
        }

        [UnityTest]
        public IEnumerator TreasureChest_LeaveUnopened_StillClosed()
        {
            yield return new EnterPlayMode();
            var d = Make(configure: f => f.ConfigureTreasureChest(ChestTemplate()));
            yield return null;
            var treasure = FirstOf(d, RoomKind.Treasure);
            yield return Enter(d, treasure);
            yield return Enter(d, d.Layout.Start);
            yield return Enter(d, treasure);
            int chests = Live<TreasureChest>(), before = Live<RelicPickup>() + Live<SkillPickup>();
            var chest = Object.FindFirstObjectByType<TreasureChest>();
            bool closed = chest != null && chest.CanInteract;
            if (chest != null) chest.Interact(PlayerController.Instance);
            yield return null;
            int relics = Live<RelicPickup>(), skills = Live<SkillPickup>();
            yield return new ExitPlayMode();
            Assert.AreEqual(1, chests);
            Assert.AreEqual(0, before);
            Assert.IsTrue(closed);
            Assert.AreEqual(1, relics);
            Assert.AreEqual(1, skills);
        }

        [UnityTest]
        public IEnumerator Treasure_LeaveAndReturn_BothStay()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            var treasure = FirstOf(d, RoomKind.Treasure);
            d.EnterRoom(treasure, DoorSide.Up);
            yield return Until(() => d.Current == treasure && !d.Transitioning);
            d.EnterRoom(d.Layout.Start, DoorSide.Up);
            yield return Until(() => d.Current == d.Layout.Start && !d.Transitioning);
            d.EnterRoom(treasure, DoorSide.Up);
            yield return Until(() => d.Current == treasure && !d.Transitioning);
            int relics = Object.FindObjectsByType<RelicPickup>(FindObjectsSortMode.None).Length;
            int skills = Object.FindObjectsByType<SkillPickup>(FindObjectsSortMode.None).Length;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, relics);
            Assert.AreEqual(1, skills);
        }

        [UnityTest]
        public IEnumerator Death_DuringFade_ShowsDeathScreen()
        {
            yield return new EnterPlayMode();
            var d = Make(fade: 0.6f);
            yield return null;
            d.EnterRoom(FirstOf(d, RoomKind.Enemy), DoorSide.Up);
            yield return null;
            PlayerController.Instance.Health.TakeDamage(999f);
            yield return Until(() => !d.Transitioning, 3f);
            bool dead = d.PlayerDead, transitioning = d.Transitioning;
            float scale = Time.timeScale;
            yield return new ExitPlayMode();
            Assert.IsTrue(dead, "layar tumbang");
            Assert.IsFalse(transitioning, "peredupan selesai walau waktu berhenti");
            Assert.AreEqual(0f, scale);
        }

        [UnityTest]
        public IEnumerator OnlyCurrentRoomLive()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            int liveOthers = d.Instances.Count(i => i != d.CurrentInstance && i.transform.childCount > 0 && i.transform.GetChild(0).gameObject.activeSelf);
            bool currentLive = d.CurrentInstance.transform.GetChild(0).gameObject.activeSelf;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, liveOthers);
            Assert.IsTrue(currentLive);
        }

        [UnityTest]
        public IEnumerator SameSeed_SameFloorAndLayouts()
        {
            yield return new EnterPlayMode();
            var a = Make();
            yield return null;
            var cellsA = a.Layout.Rooms.Select(r => (r.Cell, r.Kind)).ToList();
            var namesA = a.LayoutNames.ToList();
            var seed = Run.Seed;
            Object.Destroy(a.gameObject);
            Object.Destroy(PlayerController.Instance.gameObject);
            yield return null;
            Run.ForceNextSeed(seed);
            var b = Make();
            yield return null;
            var cellsB = b.Layout.Rooms.Select(r => (r.Cell, r.Kind)).ToList();
            var namesB = b.LayoutNames.ToList();
            yield return new ExitPlayMode();
            CollectionAssert.AreEqual(cellsA, cellsB);
            CollectionAssert.AreEqual(namesA, namesB);
        }
        // ---------- Ruangan terang (spec 2026-12-03) ----------
        static WallScript TestScript()
        {
            var script = ScriptableObject.CreateInstance<WallScript>();
            script.lines = Enumerable.Range(1, 10).Select(i => "baris " + i).ToArray();
            return script;
        }

        static FloorDirector MakeLit(int depth = 1, bool arena = false)
        {
            var d = Make(arena: arena, configure: f => f.ConfigureIllumination(
                AssetDatabase.LoadAssetAtPath<WallTorch>("Assets/Runecrypt/Prefabs/WallTorch.prefab"),
                AssetDatabase.LoadAssetAtPath<EmberSpirit>("Assets/Runecrypt/Prefabs/EmberSpirit.prefab"),
                TestScript(), depth));
            return d;
        }

        internal static IEnumerator EnterAndClear(FloorDirector d, FloorRoom room)
        {
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            yield return ClearCurrent(d);
        }

        [UnityTest]
        public IEnumerator EnemyRooms_HaveFourTorches_OthersNone()
        {
            yield return new EnterPlayMode();
            var d = MakeLit();
            yield return null;
            var wrong = d.Layout.Rooms.Where(r => (d.IlluminationOf(r) != null) != (r.Kind == RoomKind.Enemy)).ToList();
            var counts = d.Layout.Rooms.Where(r => r.Kind == RoomKind.Enemy).Select(r => d.IlluminationOf(r).TorchCount).ToList();
            yield return new ExitPlayMode();
            Assert.IsEmpty(wrong, "hanya ruang musuh yang punya obor");
            Assert.IsTrue(counts.All(c => c == 4), "4 obor per ruang musuh");
        }

        // Review Focus 3: baris dipilih dari hitungan ruangan bersih.
        [UnityTest]
        public IEnumerator ClearedRoom_ShowsLineForClearCount()
        {
            yield return new EnterPlayMode();
            var d = MakeLit();
            yield return null;
            var rooms = d.Layout.Rooms.Where(r => r.Kind == RoomKind.Enemy).OrderBy(r => r.Distance).ToList();
            yield return EnterAndClear(d, rooms[0]);
            yield return EnterAndClear(d, rooms[1]);
            string first = d.IlluminationOf(rooms[0]).Line, second = d.IlluminationOf(rooms[1]).Line;
            yield return new ExitPlayMode();
            Assert.AreEqual("baris 1", first);
            Assert.AreEqual("baris 2", second);
        }

        // Review Focus 2: keluar di tengah urutan lalu kembali.
        [UnityTest]
        public IEnumerator LeaveMidSequence_ReturnFullyLit()
        {
            yield return new EnterPlayMode();
            var d = MakeLit();
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterAndClear(d, room);
            bool doneAtClear = d.IlluminationOf(room).Done;
            d.EnterRoom(d.Layout.Start, DoorSide.Up);
            yield return Until(() => d.Current == d.Layout.Start && !d.Transitioning);
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            var glow = d.IlluminationOf(room);
            bool done = glow.Done;
            int torches = glow.LitTorches;
            string line = glow.Line;
            yield return new ExitPlayMode();
            Assert.IsFalse(doneAtClear, "prasyarat: urutan masih berjalan saat pemain pergi");
            Assert.IsTrue(done, "kembali: sudah terang penuh");
            Assert.AreEqual(4, torches);
            Assert.AreEqual("baris 1", line);
        }

        // Review Focus 5: musuh di luar gelombang tidak menjadi asal bara.
        [UnityTest]
        public IEnumerator Embers_OnlyFromWaveEnemies()
        {
            yield return new EnterPlayMode();
            var d = MakeLit();
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            Vector2 outsiderAt = d.CurrentInstance.CellCenter(new Vector2Int(2, 2));
            var outsider = ProjectilePlayModeTests.MakeEnemy(outsiderAt, hp: 5f);
            outsider.TakeHit(new HitInfo(999f, Element.None, false, outsiderAt));
            yield return ClearCurrent(d);
            bool counted = d.FallenInRoom.Any(p => Vector2.Distance(p, outsiderAt) < 0.1f);
            int fallen = d.FallenInRoom.Count;
            yield return new ExitPlayMode();
            Assert.Greater(fallen, 0, "musuh gelombang tercatat");
            Assert.IsFalse(counted, "musuh luar gelombang tidak tercatat");
        }

        [UnityTest]
        public IEnumerator Depth2_LightsWithoutWriting()
        {
            yield return new EnterPlayMode();
            var d = MakeLit(depth: 2);
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterAndClear(d, room);
            var glow = d.IlluminationOf(room);
            yield return Until(() => glow.Done, 10f);
            bool done = glow.Done;
            string line = glow.Line;
            yield return new ExitPlayMode();
            Assert.IsTrue(done, "lapisan dalam tetap menyala");
            Assert.IsNull(line, "tanpa tulisan");
        }
        // ---------- M4c Task 6: slot mini boss ----------
        internal static MiniBoss MiniTemplate()
        {
            var b = MiniBossPlayModeTests.MakeBoss(new Vector2(-950f, 0f), hp: 20f);
            b.gameObject.SetActive(false);
            return b;
        }

        // Ruang musuh berikutnya menjadi slot ke-5: empat ruangan dianggap sudah bersih.
        internal static IEnumerator EnterMiniSlot(FloorDirector d, FloorRoom room)
        {
            for (int i = 0; i < 4; i++) d.Progress.MarkCleared();
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
        }

        internal static void Kill(Enemy e) => e.TakeHit(new HitInfo(999f, Element.None, false, e.transform.position));

        // M5a Task 5: ruang boss memunculkan Sang Pemadam lewat jalur mini boss; kalah → lantai selesai dan run menang.
        [UnityTest]
        public IEnumerator BossRoom_SpawnsFinalBoss_AndClearCompletesFloor()
        {
            yield return new EnterPlayMode();
            var d = Make(configure: f => f.ConfigureFinalBoss(MiniTemplate()));
            yield return null;
            int waves = 0;
            d.WaveStarted += (_, __) => waves++;
            d.EnterRoom(d.Layout.Boss, DoorSide.Up);
            yield return Until(() => d.ActiveMiniBoss != null && !d.ActiveMiniBoss.InIntro, 6f);
            var boss = d.ActiveMiniBoss;
            bool sameRoom = boss != null && d.CurrentInstance.WorldRect.Contains(boss.transform.position);
            if (boss != null) Kill(boss.Enemy);
            yield return Until(() => d.FloorDone, 3f);
            bool done = d.FloorDone;
            bool won = RunSession.Current != null && RunSession.Current.IsOver && RunSession.Current.Result.won;
            yield return new ExitPlayMode();
            Assert.IsNotNull(boss, "boss akhir muncul");
            Assert.IsTrue(sameRoom);
            Assert.AreEqual(0, waves, "tanpa gelombang");
            Assert.IsTrue(done, "lantai selesai");
            Assert.IsTrue(won, "run menang");
        }

        [UnityTest]
        public IEnumerator BossRoom_WithoutFinalBoss_KeepsOldWave()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            int waves = 0;
            d.WaveStarted += (_, __) => waves++;
            d.EnterRoom(d.Layout.Boss, DoorSide.Up);
            yield return Until(() => waves > 0, 5f);
            bool noBoss = d.ActiveMiniBoss == null;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, waves);
            Assert.IsTrue(noBoss);
        }

        [UnityTest]
        public IEnumerator MiniBossSlot_SpawnsBoss_NoWaves()
        {
            yield return new EnterPlayMode();
            var d = Make(configure: f => f.ConfigureMiniBosses(new List<MiniBoss> { MiniTemplate() }));
            yield return null;
            int waves = 0, started = 0;
            d.WaveStarted += (_, __) => waves++;
            d.MiniBossStarted += _ => started++;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterMiniSlot(d, room);
            yield return Until(() => d.ActiveMiniBoss != null, 5f);
            var boss = d.ActiveMiniBoss;
            bool intro = boss != null && boss.InIntro;
            bool inside = boss != null && d.CurrentInstance.WorldRect.Contains(boss.transform.position);
            float settle = Time.realtimeSinceStartup + 0.5f;
            while (Time.realtimeSinceStartup < settle) yield return null;
            bool locked = d.CurrentInstance.Gates.All(g => g.Locked);
            yield return new ExitPlayMode();
            Assert.IsNotNull(boss, "mini boss muncul");
            Assert.AreEqual(1, started);
            Assert.IsTrue(intro, "mulai dengan intro (kebal)");
            Assert.IsTrue(inside, "di dalam ruangan");
            Assert.AreEqual(0, waves, "tanpa gelombang");
            Assert.IsTrue(locked, "pintu terkunci selama pertarungan");
        }

        [UnityTest]
        public IEnumerator MiniBossDefeated_ClearsRoom_LightsTorches_ShowsLineForClearCount()
        {
            yield return new EnterPlayMode();
            var d = MakeLit();
            d.ConfigureMiniBosses(new List<MiniBoss> { MiniTemplate() });
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterMiniSlot(d, room);
            yield return Until(() => d.ActiveMiniBoss != null && !d.ActiveMiniBoss.InIntro, 6f);
            var boss = d.ActiveMiniBoss;
            boss.ExtraEmbers.Add(d.CurrentInstance.CellCenter(new Vector2Int(3, 3)));
            Vector2 at = boss.transform.position;
            Kill(boss.Enemy);
            yield return null;
            int cleared = d.Progress.Cleared;
            bool fromBoss = d.FallenInRoom.Any(p => Vector2.Distance(p, at) < 0.1f);
            int fallen = d.FallenInRoom.Count;
            string line = d.IlluminationOf(room).Line;
            bool open = d.CurrentInstance.Gates.Any(g => !g.Locked);
            yield return new ExitPlayMode();
            Assert.AreEqual(5, cleared, "ruangan bersih saat mini boss mati");
            Assert.IsTrue(fromBoss, "bara roh dari tempat mini boss tumbang");
            Assert.AreEqual(2, fallen, "ditambah titik ExtraEmbers");
            Assert.AreEqual("baris 5", line);
            Assert.IsTrue(open);
        }

        [UnityTest]
        public IEnumerator EmptyMiniBossList_FallsBackToHeavyWaves()
        {
            yield return new EnterPlayMode();
            var d = Make(configure: f => f.ConfigureMiniBosses(new List<MiniBoss> { null }));
            yield return null;
            int waves = 0;
            d.WaveStarted += (_, __) => waves++;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterMiniSlot(d, room);
            yield return Until(() => waves > 0, 5f);
            var boss = d.ActiveMiniBoss;
            yield return new ExitPlayMode();
            Assert.Greater(waves, 0, "gelombang seperti biasa");
            Assert.IsNull(boss);
        }

        [UnityTest]
        public IEnumerator PlayerDiesDuringMiniBoss_NoClear_ShowsDeathText()
        {
            yield return new EnterPlayMode();
            var d = Make(configure: f => f.ConfigureMiniBosses(new List<MiniBoss> { MiniTemplate() }));
            yield return null;
            int completed = 0;
            d.FloorCompleted += () => completed++;
            yield return EnterMiniSlot(d, FirstOf(d, RoomKind.Enemy));
            yield return Until(() => d.ActiveMiniBoss != null, 5f);
            PlayerController.Instance.Health.TakeDamage(999f);
            yield return null;
            bool dead = d.PlayerDead;
            int cleared = d.Progress.Cleared;
            bool bossStays = d.ActiveMiniBoss != null;
            yield return new ExitPlayMode();
            Assert.IsTrue(dead, "layar tumbang");
            Assert.AreEqual(4, cleared, "ruangan tidak bersih");
            Assert.IsTrue(bossStays);
            Assert.AreEqual(0, completed);
        }

        // ---------- Peti mini boss (spec 2026-12-16) ----------
        static BossChest[] Chests() => Object.FindObjectsByType<BossChest>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        static FloorDirector MakeWithChest() => Make(arena: true, configure: f =>
        {
            f.ConfigureMiniBosses(new List<MiniBoss> { MiniTemplate() });
            f.ConfigureMiniChest(AssetDatabase.LoadAssetAtPath<BossChest>("Assets/Runecrypt/Prefabs/BossChest.prefab"));
        });

        [UnityTest]
        public IEnumerator MiniBossDefeated_SpawnsOneChest()
        {
            yield return new EnterPlayMode();
            var d = MakeWithChest();
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterMiniSlot(d, room);
            yield return Until(() => d.ActiveMiniBoss != null && !d.ActiveMiniBoss.InIntro, 6f);
            int before = Chests().Length;
            Vector2 player = PlayerController.Instance.transform.position, boss = d.ActiveMiniBoss.transform.position;
            Kill(d.ActiveMiniBoss.Enemy);
            yield return null;
            var chests = Chests();
            int after = chests.Length;
            bool child = after == 1 && chests[0].transform.parent == d.CurrentInstance.transform;
            Vector2 at = after == 1 ? (Vector2)chests[0].transform.position : player;
            d.EnterRoom(d.Layout.Start, DoorSide.Up);
            yield return Until(() => d.Current == d.Layout.Start && !d.Transitioning);
            int activeAway = Chests().Count(c => c.gameObject.activeInHierarchy);
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            int back = Chests().Length;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, before);
            Assert.AreEqual(1, after);
            Assert.IsTrue(child, "milik ruangan");
            Assert.Greater(Vector2.Distance(at, player), 2f, "tidak di atas pemain");
            Assert.Greater(Vector2.Distance(at, boss), 2f, "tidak di atas hati yang jatuh");
            Assert.AreEqual(0, activeAway, "tidur saat pemain pergi");
            Assert.AreEqual(1, back, "tidak bertambah saat kembali");
        }

        [UnityTest]
        public IEnumerator WaveRoom_SpawnsNoChest()
        {
            yield return new EnterPlayMode();
            var d = MakeWithChest();
            yield return null;
            yield return EnterAndClear(d, FirstOf(d, RoomKind.Enemy));
            yield return null;
            int chests = Chests().Length;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, chests);
        }

        [UnityTest]
        public IEnumerator MiniChest_SameSeed_SameOutcomes_BossChestUnchanged()
        {
            yield return new EnterPlayMode();
            var d = MakeWithChest();
            yield return null;
            yield return EnterMiniSlot(d, FirstOf(d, RoomKind.Enemy));
            yield return Until(() => d.ActiveMiniBoss != null && !d.ActiveMiniBoss.InIntro, 6f);
            Kill(d.ActiveMiniBoss.Enemy);
            yield return null;
            var fresh = new RunRandom(Run.Random.Seed);
            var chests = Chests();
            bool same = chests.Length == 1 && chests[0].Outcome == BossChestRoll.Roll(fresh.Stream("minichest"));
            int usedBoss = Run.Random.Stream("bosschest").Next(), freshBoss = fresh.Stream("bosschest").Next();
            int usedMini = Run.Random.Stream("minichest").Next(), freshMini = fresh.Stream("minichest").Next();
            yield return new ExitPlayMode();
            Assert.IsTrue(same, "isi dari stream minichest");
            Assert.AreEqual(freshMini, usedMini, "tepat satu undian per peti");
            Assert.AreEqual(freshBoss, usedBoss, "undian peti boss tidak bergeser");
        }

        [UnityTest]
        public IEnumerator PlayerDead_NoMiniChest()
        {
            yield return new EnterPlayMode();
            var d = MakeWithChest();
            yield return null;
            yield return EnterMiniSlot(d, FirstOf(d, RoomKind.Enemy));
            yield return Until(() => d.ActiveMiniBoss != null && !d.ActiveMiniBoss.InIntro, 6f);
            var boss = d.ActiveMiniBoss.Enemy;
            PlayerController.Instance.Health.TakeDamage(999f);
            Kill(boss);
            yield return null;
            int chests = Chests().Length;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, chests);
        }

        [UnityTest]
        public IEnumerator SummonedAdds_DoNotBlockClear()
        {
            yield return new EnterPlayMode();
            var d = Make(configure: f => f.ConfigureMiniBosses(new List<MiniBoss> { MiniTemplate() }));
            var add = ProjectilePlayModeTests.MakeEnemy(new Vector2(-960f, 0f), hp: 5f);
            add.gameObject.SetActive(false);
            yield return null;
            yield return EnterMiniSlot(d, FirstOf(d, RoomKind.Enemy));
            yield return Until(() => d.ActiveMiniBoss != null && !d.ActiveMiniBoss.InIntro, 6f);
            var boss = d.ActiveMiniBoss;
            int summoned = boss.Summon(add, 2);
            var adds = boss.Summoned.ToList();
            Kill(boss.Enemy);
            yield return null;
            int cleared = d.Progress.Cleared, fallen = d.FallenInRoom.Count;
            bool addsGone = adds.All(a => a == null || !a.enabled);
            yield return new ExitPlayMode();
            Assert.AreEqual(2, summoned);
            Assert.AreEqual(5, cleared, "musuh panggilan tidak menahan ruangan");
            Assert.IsTrue(addsGone, "ikut runtuh");
            Assert.AreEqual(1, fallen, "musuh panggilan tidak menjadi asal bara");
        }

        // Arena mini boss (spec 2026-12-06): ruang slot mini boss dicetak ulang sebagai arena saat pemain tiba.
        static IEnumerator EnterSlotRoom(FloorDirector d, FloorRoom room, int cleared)
        {
            while (d.Progress.Cleared < cleared) d.Progress.MarkCleared();
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
        }

        [UnityTest]
        public IEnumerator MiniBossSlotRoom_UsesArenaLayout()
        {
            yield return new EnterPlayMode();
            var d = Make(arena: true);
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterSlotRoom(d, room, 4);
            string name = d.LayoutNameOf(room);
            yield return new ExitPlayMode();
            StringAssert.StartsWith("arena ", name);
        }

        [UnityTest]
        public IEnumerator NormalRoom_KeepsItsLayout()
        {
            yield return new EnterPlayMode();
            var d = Make(arena: true);
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterSlotRoom(d, room, 0);
            string name = d.LayoutNameOf(room);
            yield return new ExitPlayMode();
            Assert.IsFalse(name.StartsWith("arena "), name);
        }

        [UnityTest]
        public IEnumerator ArenaSwap_KeepsOpenSidesAndGates()
        {
            yield return new EnterPlayMode();
            var d = Make(arena: true);
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterSlotRoom(d, room, 4);
            var sides = d.Layout.Exits(room).Select(e => e.side).ToList();
            int gates = d.CurrentInstance.Gates.Count();
            bool allPresent = sides.All(s => d.CurrentInstance.Gate(s) != null);
            yield return new ExitPlayMode();
            Assert.AreEqual(sides.Count, gates);
            Assert.IsTrue(allPresent, "setiap sisi exit punya pintu");
        }

        [UnityTest]
        public IEnumerator NoArenaLayouts_KeepsOriginalLayout()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterSlotRoom(d, room, 4);
            string name = d.LayoutNameOf(room);
            yield return new ExitPlayMode();
            Assert.IsFalse(name.StartsWith("arena "), name);
        }

        [UnityTest]
        public IEnumerator MiniBossSlotRoom_SwapsOnlyOnce()
        {
            yield return new EnterPlayMode();
            var d = Make(arena: true);
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterSlotRoom(d, room, 4);
            var first = d.CurrentInstance;
            d.EnterRoom(d.Layout.Start, DoorSide.Up);
            yield return Until(() => d.Current == d.Layout.Start && !d.Transitioning);
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            bool same = first == d.CurrentInstance;
            yield return new ExitPlayMode();
            Assert.IsTrue(same, "arena tidak dicetak ulang dua kali");
        }

        // Review akhir arena: obor dan cahaya ruangan dipasang ulang pada arena, lalu menyala saat arena bersih.
        [UnityTest]
        public IEnumerator ArenaSwap_ReattachesIllumination_AndLightsOnClear()
        {
            yield return new EnterPlayMode();
            var d = MakeLit(arena: true);
            yield return null;
            var room = FirstOf(d, RoomKind.Enemy);
            yield return EnterSlotRoom(d, room, 4);
            var glow = d.IlluminationOf(room);
            bool onArena = glow != null && glow.transform.parent == d.CurrentInstance.transform;
            int torches = glow != null ? glow.TorchCount : 0;
            yield return ClearCurrent(d);
            yield return Until(() => glow != null && glow.Done, 10f);
            bool done = glow != null && glow.Done;
            yield return new ExitPlayMode();
            Assert.IsTrue(onArena, "illumination menempel pada instance arena yang baru");
            Assert.AreEqual(4, torches);
            Assert.IsTrue(done, "arena bersih menjadi terang");
        }
    }
}


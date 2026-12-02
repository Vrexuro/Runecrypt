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
            return d;
        }

        internal static FloorDirector Make(int enemyRooms = 2, float fade = 0.05f)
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
                },
                RoomStamperPlayModeTests.TestPalette(), new List<Enemy> { template },
                AssetDatabase.FindAssets("t:RelicDefinition").Select(g => AssetDatabase.LoadAssetAtPath<RelicDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToList(),
                AssetDatabase.FindAssets("t:SkillDefinition").Select(g => AssetDatabase.LoadAssetAtPath<SkillDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToList(),
                AssetDatabase.LoadAssetAtPath<RelicPickup>("Assets/Runecrypt/Prefabs/RelicPickup.prefab"),
                AssetDatabase.LoadAssetAtPath<SkillPickup>("Assets/Runecrypt/Prefabs/SkillPickup.prefab"),
                fade, waveDelay: 0.2f);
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
        static IEnumerator ClearCurrent(FloorDirector d)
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
    }
}

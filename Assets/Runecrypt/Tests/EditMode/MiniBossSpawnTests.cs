using System.IO;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M4c Task 2: titik muncul mini boss yang lapang (spec M4c §5.1, Review Focus 4).
    public class MiniBossSpawnTests
    {
        // Ruangan kosong 30x17 berdinding, lalu sel-sel tertentu diganti. y dihitung dari bawah seperti RoomMap.
        static RoomMap Room(params (int x, int y, char c)[] cells)
        {
            var rows = new char[RoomMap.Height][];
            for (int r = 0; r < RoomMap.Height; r++)
            {
                rows[r] = new char[RoomMap.Width];
                for (int x = 0; x < RoomMap.Width; x++)
                    rows[r][x] = r == 0 || r == RoomMap.Height - 1 || x == 0 || x == RoomMap.Width - 1 ? '#' : '.';
            }
            foreach (var (x, y, c) in cells) rows[RoomMap.Height - 1 - y][x] = c;
            return RoomMap.Parse(string.Join("\n", rows.Select(r => new string(r))));
        }

        [Test]
        public void Pick_ReturnsFarthestClearSpawn()
        {
            var map = Room((27, 8, 'S'), (26, 8, 'P'), (15, 8, 'S'));
            Assert.AreEqual(new Vector2Int(15, 8), MiniBossSpawn.Pick(map, new Vector2(1, 8)));
        }

        [Test]
        public void Pick_FallsBackToFarthest_WhenNoneClear()
        {
            var map = Room((27, 8, 'S'), (26, 8, 'P'), (15, 8, 'S'), (14, 8, 'P'));
            Assert.AreEqual(new Vector2Int(27, 8), MiniBossSpawn.Pick(map, new Vector2(1, 8)));
        }

        // Peti mini boss tidak boleh muncul di atas pemain atau di atas hati penuh yang jatuh di tempat mini boss tumbang.
        [Test]
        public void PickChest_AllArenas_ClearAndAwayFromBoth()
        {
            var files = Directory.GetFiles(Path.Combine(Application.dataPath, "Runecrypt/Data/Rooms/Maps"), "arena_*.txt");
            Assert.AreEqual(3, files.Length);
            foreach (var file in files)
            {
                var map = RoomMap.Parse(File.ReadAllText(file));
                foreach (var player in map.Spawns)
                    foreach (var boss in map.Spawns)
                    {
                        var pick = MiniBossSpawn.PickChest(map, player, boss);
                        string at = $"{Path.GetFileName(file)} pemain {player} boss {boss}: {pick}";
                        Assert.IsTrue(MiniBossSpawn.IsClear(map, pick, 1), at);
                        Assert.GreaterOrEqual(Vector2.Distance(pick, player), 3f, at);
                        Assert.GreaterOrEqual(Vector2.Distance(pick, boss), 3f, at);
                    }
            }
        }

        [Test]
        public void AllArchetypes_AllMirrors_HaveClearSpawn()
        {
            var dir = Path.Combine(Application.dataPath, "Runecrypt/Data/Rooms/Maps");
            var files = Directory.GetFiles(dir, "*.txt").Where(f => !Path.GetFileName(f).StartsWith("khusus_")).ToArray();
            Assert.AreEqual(13, files.Length, "10 arketipe ruang musuh + 3 arena mini boss");
            int checkedDoors = 0;
            foreach (var file in files)
            {
                var source = RoomMap.Parse(File.ReadAllText(file));
                foreach (var (fx, fy) in new[] { (false, false), (true, false), (false, true), (true, true) })
                {
                    var map = source.Mirror(fx, fy);
                    foreach (DoorSide side in System.Enum.GetValues(typeof(DoorSide)))
                        foreach (var door in map.DoorCells(side))
                        {
                            var pick = MiniBossSpawn.Pick(map, door);
                            Assert.IsTrue(MiniBossSpawn.IsClear(map, pick, 1),
                                $"{Path.GetFileName(file)} cermin({fx},{fy}) pintu {door}: spawn {pick} tidak lapang");
                            checkedDoors++;
                        }
                }
            }
            Assert.Greater(checkedDoors, 0);
        }
    }
}

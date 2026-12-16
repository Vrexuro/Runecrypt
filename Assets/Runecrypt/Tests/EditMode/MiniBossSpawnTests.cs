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

        // Peti mini boss: terlihat di layar (kamera +-10 x 5,6 petak), tidak di atas pemain, tidak menutupi hati yang
        // jatuh di tempat mini boss tumbang, dan tidak menyumbat pintu.
        [Test]
        public void PickChest_AllArenas_ClearNearAndOffTheDoors()
        {
            var files = Directory.GetFiles(Path.Combine(Application.dataPath, "Runecrypt/Data/Rooms/Maps"), "arena_*.txt");
            Assert.AreEqual(3, files.Length);
            foreach (var file in files)
            {
                var map = RoomMap.Parse(File.ReadAllText(file));
                var doors = System.Enum.GetValues(typeof(DoorSide)).Cast<DoorSide>().SelectMany(map.DoorCells).ToArray();
                var cells = Enumerable.Range(1, RoomMap.Width - 2).SelectMany(x => Enumerable.Range(1, RoomMap.Height - 2)
                    .Select(y => new Vector2Int(x, y))).Where(c => map.IsWalkable(c.x, c.y)).ToArray();
                foreach (var player in cells)
                    foreach (var boss in map.Spawns.Append(player))
                    {
                        var pick = MiniBossSpawn.PickChest(map, player, boss);
                        string at = $"{Path.GetFileName(file)} pemain {player} boss {boss}: {pick}";
                        Assert.IsTrue(MiniBossSpawn.IsClear(map, pick, 1), at);
                        Assert.GreaterOrEqual(Vector2.Distance(pick, player), 3f, at);
                        Assert.GreaterOrEqual(Vector2.Distance(pick, boss), 3f, at);
                        Assert.LessOrEqual(Mathf.Abs(pick.x - player.x), 9, at);
                        Assert.LessOrEqual(Mathf.Abs(pick.y - player.y), 5, at);
                        Assert.GreaterOrEqual(pick.y, 3, at + " hadiah 1,3 petak di depan peti menyentuh tembok");
                        Assert.IsTrue(doors.All(d => Vector2.Distance(pick, d) >= 4f), at);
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

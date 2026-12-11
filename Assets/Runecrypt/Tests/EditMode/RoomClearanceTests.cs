using System.IO;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // Arena mini boss (spec 2026-12-06): celah antar gugus objek minimal 3 petak di arena dan ruang boss.
    public class RoomClearanceTests
    {
        static string Dir => Path.Combine(Application.dataPath, "Runecrypt/Data/Rooms/Maps");

        // Cincin tembok dengan pintu di keempat sisi; put mengisi sel (x, baris dari atas).
        static RoomMap Room(params (int x, int row, char c)[] put)
        {
            var rows = new char[RoomMap.Height][];
            for (int r = 0; r < RoomMap.Height; r++)
            {
                rows[r] = new char[RoomMap.Width];
                for (int x = 0; x < RoomMap.Width; x++)
                    rows[r][x] = r == 0 || r == RoomMap.Height - 1 || x == 0 || x == RoomMap.Width - 1 ? '#' : '.';
            }
            rows[0][14] = rows[0][15] = rows[RoomMap.Height - 1][14] = rows[RoomMap.Height - 1][15] = 'D';
            for (int r = 7; r <= 9; r++) rows[r][0] = rows[r][RoomMap.Width - 1] = 'D';
            rows[8][8] = rows[8][20] = 'S'; // peta sah butuh titik spawn
            foreach (var (x, row, c) in put) rows[row][x] = c;
            return RoomMap.Parse(string.Join("\n", rows.Select(r => new string(r))));
        }

        [Test]
        public void MinGap_PillarTwoCellsFromWall_Is2()
        {
            Assert.AreEqual(2, RoomClearance.MinGap(Room((3, 8, 'P'))));
        }

        [Test]
        public void MinGap_EmptyRoomWithDoors_IsMax()
        {
            Assert.AreEqual(int.MaxValue, RoomClearance.MinGap(Room()));
        }

        [Test]
        public void MinGap_SpawnAndPuddleAreNotObstacles()
        {
            Assert.AreEqual(int.MaxValue, RoomClearance.MinGap(Room((1, 3, 'S'), (1, 12, '~'))));
        }

        [Test]
        public void ArenaAndBossMaps_HaveRequiredGap()
        {
            var arenas = Directory.GetFiles(Dir, "arena_*.txt");
            Assert.GreaterOrEqual(arenas.Length, 3);
            foreach (var file in arenas.Append(Path.Combine(Dir, "khusus_boss.txt")).Append(Path.Combine(Dir, "khusus_terdalam.txt")))
                Assert.GreaterOrEqual(RoomClearance.MinGap(RoomMap.Parse(File.ReadAllText(file))), RoomClearance.Required, file);
        }

        [Test]
        public void ArenaMaps_HaveBrazierAndFourSpawns()
        {
            foreach (var file in Directory.GetFiles(Dir, "arena_*.txt"))
            {
                var map = RoomMap.Parse(File.ReadAllText(file));
                bool brazier = false;
                for (int y = 0; y < RoomMap.Height; y++)
                    for (int x = 0; x < RoomMap.Width; x++)
                        brazier |= map[x, y] == RoomCell.Brazier;
                Assert.IsTrue(brazier, file);
                Assert.GreaterOrEqual(map.Spawns.Count, 4, file);
            }
        }
    }
}

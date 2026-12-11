using System.IO;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M4a Task 4: semua peta ruangan sah di keempat cermin (spec M4a §6.3, §6.9).
    public class RoomContentTests
    {
        static string Dir => Path.Combine(Application.dataPath, "Runecrypt/Data/Rooms/Maps");

        static string[] Files() => Directory.Exists(Dir) ? Directory.GetFiles(Dir, "*.txt") : new string[0];

        [Test]
        public void Maps_Exist()
        {
            var names = Files().Select(Path.GetFileNameWithoutExtension).ToList();
            foreach (var n in new[] { "khusus_awal", "khusus_harta", "khusus_boss" }) CollectionAssert.Contains(names, n);
            Assert.GreaterOrEqual(names.Count(n => !n.StartsWith("khusus_")), 3, "minimal 3 ruang musuh");
        }

        [Test]
        public void AllMaps_ValidInAllMirrors()
        {
            foreach (var file in Files())
            {
                string name = Path.GetFileNameWithoutExtension(file);
                var map = RoomMap.Parse(File.ReadAllText(file));
                bool spawns = name != "khusus_awal" && name != "khusus_harta" && name != "khusus_terdalam"; // Ruang Terdalam: tanpa gelombang
                foreach (var (fx, fy) in new[] { (false, false), (true, false), (false, true), (true, true) })
                    CollectionAssert.IsEmpty(RoomRules.Validate(map.Mirror(fx, fy), spawns), $"{name} cermin {fx},{fy}");
            }
        }

        [Test]
        public void EnemyMaps_Have1To2Urns_AndAtMostOneLightningPillar()
        {
            foreach (var file in Files())
            {
                string name = Path.GetFileNameWithoutExtension(file);
                if (name.StartsWith("khusus_") || name.StartsWith("arena_")) continue; // arena: aturan celah sendiri (RoomClearanceTests)
                var map = RoomMap.Parse(File.ReadAllText(file));
                int urns = 0, pillars = 0;
                for (int y = 0; y < RoomMap.Height; y++)
                    for (int x = 0; x < RoomMap.Width; x++)
                    {
                        if (map[x, y] == RoomCell.Urn) urns++;
                        if (map[x, y] == RoomCell.LightningPillar) pillars++;
                    }
                Assert.That(urns, Is.InRange(1, 2), name + ": guci");
                if (name != "sulit_lingkar_tiang") Assert.LessOrEqual(pillars, 1, name + ": Tiang Petir");
            }
        }

        // Arena mini boss: peta berawalan arena_ menjadi layout Arena, bukan ruang musuh (dipakai M4aFloorBuilder).
        [Test]
        public void KindFromName_ArenaPrefix_IsArena()
        {
            Assert.AreEqual(RoomKind.Arena, RoomLayoutDefinition.KindFromName("arena_pelataran_anglo"));
            Assert.AreEqual(RoomKind.Boss, RoomLayoutDefinition.KindFromName("khusus_boss"));
            Assert.AreEqual(RoomKind.Start, RoomLayoutDefinition.KindFromName("khusus_awal"));
            Assert.AreEqual(RoomKind.Treasure, RoomLayoutDefinition.KindFromName("khusus_harta"));
            Assert.AreEqual(RoomKind.Enemy, RoomLayoutDefinition.KindFromName("sulit_salib_makam"));
        }

        [Test]
        public void TreasureMap_PedestalTilesAreFloor()
        {
            var map = RoomMap.Parse(File.ReadAllText(Path.Combine(Dir, "khusus_harta.txt")));
            Assert.AreEqual(RoomCell.Floor, map[12, 8]);
            Assert.AreEqual(RoomCell.Floor, map[17, 8]);
        }
    }
}

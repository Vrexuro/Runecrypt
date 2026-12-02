using System;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M4a Task 1: peta ruangan dari teks dan aturan tata letak (spec M4a §6.3, laporan riset aturan 1–5, 8).
    public class RoomMapTests
    {
        // Kapel Empat Pilar dari laporan riset, ditambah 2 titik spawn di tengah kiri dan kanan.
        internal const string Kapel =
            "##############DD##############\n" +
            "#............................#\n" +
            "#...S....................S...#\n" +
            "#............................#\n" +
            "#......PPP..........PPP......#\n" +
            "#......PPP~........~PPP......#\n" +
            "#......PPP..........PPP......#\n" +
            "D...........n....n...........D\n" +
            "D........S...A.........S.....D\n" +
            "D...........n....n...........D\n" +
            "#......PPP..........PPP......#\n" +
            "#..K...PPP..........PPP...T..#\n" +
            "#......PPP..........PPP......#\n" +
            "#............................#\n" +
            "#...S....................S...#\n" +
            "#............................#\n" +
            "##############DD##############\n";

        static string Replace(string map, int row, int col, char c)
        {
            var lines = map.Split('\n');
            var chars = lines[row].ToCharArray();
            chars[col] = c;
            lines[row] = new string(chars);
            return string.Join("\n", lines);
        }

        [Test]
        public void Parse_RejectsWrongSize()
        {
            var lines = Kapel.Split('\n');
            lines[3] = lines[3].Substring(1); // 29 kolom
            Assert.Throws<FormatException>(() => RoomMap.Parse(string.Join("\n", lines)));
        }

        [Test]
        public void Parse_RowZeroIsTop()
        {
            var map = RoomMap.Parse(Kapel);
            Assert.AreEqual(RoomCell.Wall, map[3, 16], "baris teks 0 = y 16");
            Assert.AreEqual(RoomCell.Spawn, map[4, 14], "baris teks 2 = y 14");
            Assert.AreEqual(RoomCell.LightningPillar, map[26, 5], "baris teks 11 = y 5");
        }

        [Test]
        public void Mirror_KeepsDoorsInPlace()
        {
            var map = RoomMap.Parse(Kapel);
            var up = new[] { new Vector2Int(14, 16), new Vector2Int(15, 16) };
            CollectionAssert.AreEquivalent(up, map.DoorCells(DoorSide.Up));
            CollectionAssert.AreEquivalent(up, map.Mirror(true, true).DoorCells(DoorSide.Up));
            CollectionAssert.AreEquivalent(map.DoorCells(DoorSide.Left), map.Mirror(true, false).DoorCells(DoorSide.Left));
        }

        [Test]
        public void Mirror_FlipsContent()
        {
            var map = RoomMap.Parse(Kapel);
            Assert.AreEqual(RoomCell.IceCrystal, map[3, 5]);
            Assert.AreEqual(RoomCell.IceCrystal, map.Mirror(true, false)[26, 5]);
            Assert.AreEqual(RoomCell.IceCrystal, map.Mirror(false, true)[3, 11]);
        }

        [Test]
        public void Validate_KapelIsValid_InAllMirrors()
        {
            var map = RoomMap.Parse(Kapel);
            foreach (var (fx, fy) in new[] { (false, false), (true, false), (false, true), (true, true) })
                CollectionAssert.IsEmpty(RoomRules.Validate(map.Mirror(fx, fy), requireSpawns: true), $"cermin {fx},{fy}");
        }

        [Test]
        public void Validate_FlagsUnreachableSpawn()
        {
            // Spawn kiri atas (baris 2 kolom 4) dikurung pilar.
            var s = Kapel;
            foreach (var (r, c) in new[] { (1, 3), (1, 4), (1, 5), (2, 3), (2, 5), (3, 3), (3, 4), (3, 5) }) s = Replace(s, r, c, 'P');
            var errors = RoomRules.Validate(RoomMap.Parse(s), requireSpawns: true);
            Assert.IsTrue(errors.Any(e => e.Contains("spawn")), string.Join("; ", errors));
        }

        [Test]
        public void Validate_FlagsBlockedDoorZone()
        {
            var errors = RoomRules.Validate(RoomMap.Parse(Replace(Kapel, 8, 2, 'P')), requireSpawns: true); // 2 tile dari pintu kiri
            Assert.IsTrue(errors.Any(e => e.Contains("pintu")), string.Join("; ", errors));
        }

        [Test]
        public void Validate_FlagsSpawnNearDoor()
        {
            var errors = RoomRules.Validate(RoomMap.Parse(Replace(Kapel, 8, 5, 'S')), requireSpawns: true); // 5 tile dari pintu kiri
            Assert.IsTrue(errors.Any(e => e.Contains("spawn")), string.Join("; ", errors));
        }

        [Test]
        public void Validate_FlagsDoorSlotNotDoor()
        {
            var errors = RoomRules.Validate(RoomMap.Parse(Replace(Kapel, 0, 14, '#')), requireSpawns: true);
            Assert.IsTrue(errors.Any(e => e.Contains("pintu")), string.Join("; ", errors));
        }
    }
}

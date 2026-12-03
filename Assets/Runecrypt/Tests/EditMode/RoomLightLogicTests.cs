using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.Tests
{
    // Ruangan terang (spec 2026-12-03 §5.2, §5.6): posisi obor di tembok atas dan baris tulisan dinding.
    public class RoomLightLogicTests
    {
        static RoomMap KapelWith(int row, int col, char c)
        {
            var rows = RoomMapTests.Kapel.Split('\n');
            var chars = rows[row].ToCharArray();
            chars[col] = c;
            rows[row] = new string(chars);
            return RoomMap.Parse(string.Join("\n", rows));
        }

        [Test]
        public void Slots_DefaultRoomGetsFourAtPreferredX()
        {
            var xs = TorchSlots.Pick(RoomMap.Parse(RoomMapTests.Kapel)).Select(s => s.x).ToArray();
            CollectionAssert.AreEqual(new[] { 4, 9, 20, 25 }, xs);
        }

        [Test]
        public void Slots_SkipDoorGap()
        {
            var slots = TorchSlots.Pick(RoomMap.Parse(RoomMapTests.Kapel));
            Assert.IsTrue(slots.All(s => s.y == RoomMap.Height - 1), "di baris tembok atas");
            Assert.IsFalse(slots.Any(s => s.x >= 13 && s.x <= 16), "tidak di celah pintu atas atau sampingnya");
        }

        [Test]
        public void Slots_ShiftAwayFromOverhang()
        {
            var map = KapelWith(1, 4, '#'); // baris teks 1 = y 15: tembok menjorok di bawah x 4
            var xs = TorchSlots.Pick(map).Select(s => s.x).ToArray();
            Assert.AreEqual(4, xs.Length, "tetap 4 obor");
            CollectionAssert.DoesNotContain(xs, 4);
            CollectionAssert.Contains(xs, 3, "geser ke sel layak terdekat, kiri dulu bila seri");
        }

        [Test]
        public void Slots_OnlyAboveFloor()
        {
            var map = KapelWith(1, 9, 'P');
            foreach (var s in TorchSlots.Pick(map))
            {
                Assert.AreEqual(RoomCell.Wall, map[s.x, s.y]);
                var below = map[s.x, s.y - 1];
                Assert.IsTrue(below != RoomCell.Wall && below != RoomCell.Pillar, $"x {s.x}: di atas lantai");
            }
        }

        [Test]
        public void Script_LineForClearCount()
        {
            var script = ScriptableObject.CreateInstance<WallScript>();
            script.lines = Enumerable.Range(1, 10).Select(i => "baris " + i).ToArray();
            Assert.AreEqual("baris 1", script.Line(1));
            Assert.AreEqual("baris 10", script.Line(10));
        }

        [Test]
        public void Script_OutOfRangeIsNull()
        {
            var script = ScriptableObject.CreateInstance<WallScript>();
            script.lines = Enumerable.Range(1, 10).Select(i => "baris " + i).ToArray();
            Assert.IsNull(script.Line(0));
            Assert.IsNull(script.Line(11));
            script.lines = new string[0];
            Assert.IsNull(script.Line(1));
        }

        // Semua peta ruang musuh asli dan keempat cerminnya: minimal 2 obor, semuanya di atas lantai dan jauh dari pintu.
        [Test]
        public void Slots_RealMapsAndMirrors()
        {
            var defs = AssetDatabase.FindAssets("t:RoomLayoutDefinition")
                .Select(g => AssetDatabase.LoadAssetAtPath<RoomLayoutDefinition>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(d => d.kind == RoomKind.Enemy).ToList();
            Assert.GreaterOrEqual(defs.Count, 10, "10 peta ruang musuh");
            foreach (var def in defs)
                foreach (bool fx in new[] { false, true })
                    foreach (bool fy in new[] { false, true })
                    {
                        var map = def.Map.Mirror(fx, fy);
                        var slots = TorchSlots.Pick(map);
                        Assert.GreaterOrEqual(slots.Count, 2, $"{def.name} fx={fx} fy={fy}");
                        foreach (var s in slots)
                        {
                            Assert.AreEqual(RoomCell.Wall, map[s.x, s.y], def.name);
                            var below = map[s.x, s.y - 1];
                            Assert.IsTrue(below != RoomCell.Wall && below != RoomCell.Pillar, $"{def.name} x {s.x}");
                            Assert.IsFalse(s.x >= 13 && s.x <= 16, $"{def.name} x {s.x}");
                        }
                    }
        }
    }
}

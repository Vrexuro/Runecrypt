using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;

namespace Runecrypt.Tests
{
    // M4a Task 2: generator lantai ala Isaac (spec M4a §6.2).
    public class FloorGeneratorTests
    {
        static void AssertValid(FloorLayout f, FloorSpec spec, string label)
        {
            int treasures = f.Rooms.Count(r => r.Kind == RoomKind.Treasure);
            Assert.That(treasures, Is.InRange(1, 2), label);
            Assert.AreEqual(1 + spec.enemyRooms + treasures + 1, f.Rooms.Count, label + ": jumlah ruangan");
            Assert.AreEqual(spec.enemyRooms, f.Rooms.Count(r => r.Kind == RoomKind.Enemy), label);
            Assert.AreEqual(RoomKind.Start, f.Start.Kind, label);
            Assert.AreEqual(RoomKind.Boss, f.Boss.Kind, label);
            Assert.IsTrue(f.Rooms.All(r => r.Cell.x >= 0 && r.Cell.y >= 0 && r.Cell.x < spec.gridSize && r.Cell.y < spec.gridSize), label + ": di dalam grid");

            // Semua terhubung dari Start, dan Distance = jarak BFS.
            var dist = new Dictionary<FloorRoom, int> { [f.Start] = 0 };
            var q = new Queue<FloorRoom>(new[] { f.Start });
            while (q.Count > 0)
            {
                var r = q.Dequeue();
                foreach (var (_, other) in f.Exits(r))
                    if (!dist.ContainsKey(other)) { dist[other] = dist[r] + 1; q.Enqueue(other); }
            }
            Assert.AreEqual(f.Rooms.Count, dist.Count, label + ": semua terhubung");
            foreach (var r in f.Rooms) Assert.AreEqual(dist[r], r.Distance, label + ": Distance");

            Assert.AreEqual(1, f.Exits(f.Boss).Count(), label + ": boss di ujung buntu");
            Assert.AreEqual(f.Rooms.Max(r => r.Distance), f.Boss.Distance, label + ": boss terjauh");
            Assert.GreaterOrEqual(f.Boss.Distance, spec.minBossDistance, label);
            foreach (var t in f.Rooms.Where(r => r.Kind == RoomKind.Treasure))
                Assert.AreEqual(1, f.Exits(t).Count(), label + ": harta di ujung buntu");
        }

        [Test]
        public void Generate_1000Seeds_AllValid()
        {
            var spec = new FloorSpec();
            int fallbacks = 0;
            for (int seed = 0; seed < 1000; seed++)
            {
                var f = FloorGenerator.Generate(new System.Random(seed), spec);
                if (f.IsFallback) fallbacks++;
                AssertValid(f, spec, "seed " + seed);
            }
            Assert.AreEqual(0, fallbacks, "tidak ada seed yang jatuh ke lantai cadangan");
        }

        [Test]
        public void Generate_SameSeed_SameLayout()
        {
            var a = FloorGenerator.Generate(new System.Random(42), new FloorSpec());
            var b = FloorGenerator.Generate(new System.Random(42), new FloorSpec());
            CollectionAssert.AreEqual(a.Rooms.Select(r => (r.Cell, r.Kind)), b.Rooms.Select(r => (r.Cell, r.Kind)));
        }

        [Test]
        public void Generate_SecondTreasure_Near10Percent()
        {
            int two = 0;
            for (int seed = 0; seed < 1000; seed++)
                if (FloorGenerator.Generate(new System.Random(seed), new FloorSpec()).Rooms.Count(r => r.Kind == RoomKind.Treasure) == 2) two++;
            Assert.That(two, Is.InRange(50, 150));
        }

        [Test]
        public void Generate_FallbackWhenSpecImpossible()
        {
            var f = FloorGenerator.Generate(new System.Random(1), new FloorSpec { enemyRooms = 60 });
            Assert.IsTrue(f.IsFallback);
            AssertValid(f, new FloorSpec(), "cadangan");
        }

        [Test]
        public void Exits_AreMutualWithOppositeSides()
        {
            var f = FloorGenerator.Generate(new System.Random(7), new FloorSpec());
            foreach (var r in f.Rooms)
                foreach (var (side, other) in f.Exits(r))
                    Assert.IsTrue(f.Exits(other).Any(e => e.other == r && e.side == FloorLayout.Opposite(side)));
        }
    }
}

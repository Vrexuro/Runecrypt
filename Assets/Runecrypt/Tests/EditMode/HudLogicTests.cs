using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M4a Task 7: logika HUD dan minimap (spec M4a §6.7).
    public class HudLogicTests
    {
        static FloorLayout Floor() => FloorGenerator.Generate(new System.Random(5), new FloorSpec());

        static FloorRoom EnemyNeighborOfStart(FloorLayout f) => f.Exits(f.Start).Select(e => e.other).First(r => r.Kind == RoomKind.Enemy);

        [Test]
        public void Minimap_StartIsCurrent_NeighborsSeen_RestHidden()
        {
            var f = Floor();
            var m = new MinimapModel(f);
            m.Enter(f.Start);
            Assert.IsTrue(m.IsCurrent(f.Start));
            foreach (var (_, n) in f.Exits(f.Start)) Assert.AreEqual(MapCellState.Seen, m.StateOf(n));
            var far = f.Rooms.First(r => r.Distance >= 2 && r.Kind != RoomKind.Boss);
            Assert.AreEqual(MapCellState.Hidden, m.StateOf(far));
            Assert.IsFalse(m.IsDrawn(far));
        }

        // ---------- Peta Lentera (spec 2026-12-08 §5) ----------
        [Test]
        public void Start_IsClearedOnEnter()
        {
            var f = Floor();
            var m = new MinimapModel(f);
            m.Enter(f.Start);
            Assert.AreEqual(MapCellState.Cleared, m.StateOf(f.Start));
            Assert.IsTrue(m.IsCurrent(f.Start));
        }

        [Test]
        public void EnemyRoom_VisitedThenCleared()
        {
            var f = Floor();
            var m = new MinimapModel(f);
            m.Enter(f.Start);
            var room = EnemyNeighborOfStart(f);
            m.Enter(room);
            Assert.AreEqual(MapCellState.Visited, m.StateOf(room));
            Assert.IsTrue(m.IsCurrent(room));
            Assert.IsFalse(m.IsCurrent(f.Start));
            m.MarkCleared(room);
            Assert.AreEqual(MapCellState.Cleared, m.StateOf(room));
        }

        [Test]
        public void Treasure_ClearedOnEnter_IconWhenSeen()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                var f = FloorGenerator.Generate(new System.Random(seed), new FloorSpec());
                var t = f.Rooms.First(r => r.Kind == RoomKind.Treasure);
                var path = PathTo(f, t);
                if (path.Count < 3) continue; // butuh harta yang tersembunyi dulu
                var m = new MinimapModel(f);
                m.Enter(f.Start);
                Assert.AreEqual(MapIcon.None, m.IconOf(t, false), "tersembunyi = tanpa ikon");
                foreach (var r in path.Take(path.Count - 1)) m.Enter(r);
                Assert.AreEqual(MapCellState.Seen, m.StateOf(t));
                Assert.AreEqual(MapIcon.Treasure, m.IconOf(t, false));
                m.Enter(t);
                Assert.AreEqual(MapCellState.Cleared, m.StateOf(t));
                return;
            }
            Assert.Fail("tidak ada seed dengan ruang harta berjarak >= 2");
        }

        [Test]
        public void BossSeal_DimFromStart_OpenWhenUnlocked()
        {
            var f = Floor();
            var m = new MinimapModel(f);
            m.Enter(f.Start);
            Assert.AreEqual(MapCellState.Hidden, m.StateOf(f.Boss));
            Assert.IsTrue(m.IsDrawn(f.Boss), "segel boss digambar sejak awal");
            Assert.AreEqual(MapIcon.SealDim, m.IconOf(f.Boss, false));
            Assert.AreEqual(MapIcon.SealOpen, m.IconOf(f.Boss, true));
            foreach (var r in PathTo(f, f.Boss).Take(PathTo(f, f.Boss).Count - 1)) m.Enter(r);
            Assert.AreEqual(MapIcon.Seal, m.IconOf(f.Boss, false), "terlihat = tengkorak penuh");
        }

        [Test]
        public void MiniBoss_IconOnlyAfterStart()
        {
            var f = Floor();
            var m = new MinimapModel(f);
            m.Enter(f.Start);
            var room = EnemyNeighborOfStart(f);
            m.Enter(room);
            Assert.AreEqual(MapIcon.None, m.IconOf(room, false));
            m.MarkMiniBoss(room);
            Assert.AreEqual(MapIcon.MiniBoss, m.IconOf(room, false));
            m.MarkCleared(room);
            Assert.AreEqual(MapIcon.MiniBoss, m.IconOf(room, false));
        }

        [Test]
        public void Links_ShownWhenOneVisited_LitWhenBothCleared()
        {
            var f = Floor();
            var m = new MinimapModel(f);
            m.Enter(f.Start);
            var room = EnemyNeighborOfStart(f);
            Assert.IsTrue(m.ShowLink(f.Start, room), "awal dikunjungi, tetangga terlihat");
            Assert.IsFalse(m.LinkLit(f.Start, room));
            m.Enter(room);
            m.MarkCleared(room);
            Assert.IsTrue(m.LinkLit(f.Start, room));
            var far = f.Exits(room).Select(e => e.other).FirstOrDefault(r => r != f.Start);
            if (far != null)
            {
                var beyond = f.Exits(far).Select(e => e.other).FirstOrDefault(r => r != room);
                if (beyond != null && beyond.Kind != RoomKind.Boss) Assert.IsFalse(m.ShowLink(far, beyond), "dua ruang belum dikunjungi tidak disambung");
            }
        }

        [Test]
        public void InCell_MapsCornersAndCenter()
        {
            var room = new Rect(0f, 0f, 30f, 17f);
            var dot = new Vector2Int(2, 2);
            Assert.AreEqual(new Vector2Int(1, 1), MapMath.InCell(new Vector2(0f, 0f), room, new Vector2Int(12, 7), dot));
            Assert.AreEqual(new Vector2Int(9, 4), MapMath.InCell(new Vector2(30f, 17f), room, new Vector2Int(12, 7), dot));
            Assert.AreEqual(new Vector2Int(21, 12), MapMath.InCell(new Vector2(30f, 17f), room, new Vector2Int(24, 15), dot));
            Assert.AreEqual(new Vector2Int(5, 3), MapMath.InCell(new Vector2(15f, 8.5f), room, new Vector2Int(12, 7), dot));
        }

        [Test]
        public void InCell_ClampsOutsidePositions()
        {
            var room = new Rect(60f, 34f, 30f, 17f);
            Assert.AreEqual(new Vector2Int(1, 4), MapMath.InCell(new Vector2(55f, 80f), room, new Vector2Int(12, 7), new Vector2Int(2, 2)));
        }

        // Jalur ruang dari awal ke tujuan (pohon, BFS lewat Distance).
        static System.Collections.Generic.List<FloorRoom> PathTo(FloorLayout f, FloorRoom target)
        {
            var path = new System.Collections.Generic.List<FloorRoom> { target };
            var r = target;
            while (r != f.Start)
            {
                r = f.Exits(r).Select(e => e.other).First(o => o.Distance == r.Distance - 1);
                path.Insert(0, r);
            }
            return path;
        }

        [Test]
        public void Hearts_FromHealth()
        {
            Assert.AreEqual(3, HeartMath.Count(6f));
            Assert.AreEqual(HeartState.Full, HeartMath.State(5f, 0));
            Assert.AreEqual(HeartState.Full, HeartMath.State(5f, 1));
            Assert.AreEqual(HeartState.Half, HeartMath.State(5f, 2));
            Assert.AreEqual(HeartState.Empty, HeartMath.State(2f, 1));
            Assert.AreEqual(HeartState.Empty, HeartMath.State(0f, 0));
        }
    }
}

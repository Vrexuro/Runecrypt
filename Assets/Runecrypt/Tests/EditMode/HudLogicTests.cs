using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;

namespace Runecrypt.Tests
{
    // M4a Task 7: logika HUD dan minimap (spec M4a §6.7).
    public class HudLogicTests
    {
        static FloorLayout Floor() => FloorGenerator.Generate(new System.Random(5), new FloorSpec());

        [Test]
        public void Minimap_StartIsCurrent_NeighborsSeen_RestHidden()
        {
            var f = Floor();
            var m = new MinimapModel(f);
            m.Enter(f.Start);
            Assert.AreEqual(MapCellState.Current, m.StateOf(f.Start));
            foreach (var (_, n) in f.Exits(f.Start)) Assert.AreEqual(MapCellState.Seen, m.StateOf(n));
            var far = f.Rooms.First(r => r.Distance >= 2);
            Assert.AreEqual(MapCellState.Hidden, m.StateOf(far));
        }

        [Test]
        public void Minimap_LeftRoomBecomesVisited()
        {
            var f = Floor();
            var m = new MinimapModel(f);
            m.Enter(f.Start);
            var next = f.Exits(f.Start).First().other;
            m.Enter(next);
            Assert.AreEqual(MapCellState.Visited, m.StateOf(f.Start));
            Assert.AreEqual(MapCellState.Current, m.StateOf(next));
        }

        [Test]
        public void Minimap_HiddenRoomsHideKind()
        {
            var f = Floor();
            var m = new MinimapModel(f);
            m.Enter(f.Start);
            Assert.IsFalse(m.ShowKind(f.Boss), "boss jauh belum terlihat");
            foreach (var (_, n) in f.Exits(f.Start)) Assert.IsTrue(m.ShowKind(n));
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

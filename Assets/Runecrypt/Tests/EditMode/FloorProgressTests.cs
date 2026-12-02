using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;

namespace Runecrypt.Tests
{
    // M4a Task 3: jadwal lantai (spec M4a §6.1, §6.5) dan kantong layout (§6.2).
    public class FloorProgressTests
    {
        [Test]
        public void Plan_WavesByRoom()
        {
            var p = new FloorProgress();
            for (int room = 1; room <= 10; room++)
            {
                Assert.AreEqual(room <= 3 ? 2 : 3, p.PlanNext().Waves, "ruang " + room);
                p.MarkCleared();
            }
        }

        [Test]
        public void Plan_MiniBossSlots_At5And10()
        {
            var p = new FloorProgress();
            var slots = new List<int>();
            for (int room = 1; room <= 10; room++)
            {
                if (p.PlanNext().MiniBossSlot) slots.Add(room);
                p.MarkCleared();
            }
            CollectionAssert.AreEqual(new[] { 5, 10 }, slots);
        }

        [Test]
        public void Plan_FirstRoomSizes()
        {
            var plan = new FloorProgress().PlanNext();
            Assert.AreEqual(3, plan.WaveSize(1));
            Assert.AreEqual(4, plan.WaveSize(2));
        }

        [Test]
        public void Plan_SizeCappedAt8()
        {
            var p = new FloorProgress();
            for (int i = 0; i < 9; i++) p.MarkCleared();
            Assert.AreEqual(8, p.PlanNext().WaveSize(3));
        }

        [Test]
        public void Plan_MiniBossSlotIsHeavier()
        {
            var p = new FloorProgress();
            for (int i = 0; i < 3; i++) p.MarkCleared();
            int before = p.PlanNext().WaveSize(1);
            p.MarkCleared();
            Assert.Greater(p.PlanNext().WaveSize(1), before * 1.3f);
        }

        [Test]
        public void Boss_UnlocksAfter10()
        {
            var p = new FloorProgress();
            for (int i = 0; i < 9; i++) p.MarkCleared();
            Assert.IsFalse(p.BossUnlocked);
            Assert.AreEqual(10, p.RoomNumber);
            p.MarkCleared();
            Assert.IsTrue(p.BossUnlocked);
            Assert.AreEqual(10, p.RoomNumber, "HUD tidak melewati 10/10");
        }

        static List<(string, RoomTier)> Items() => Enumerable.Range(0, 10)
            .Select(i => ("L" + i, i < 3 ? RoomTier.Easy : i < 7 ? RoomTier.Medium : RoomTier.Hard)).ToList();

        [Test]
        public void Bag_NoRepeatUntilExhausted()
        {
            var bag = new LayoutBag<string>(Items(), new System.Random(3));
            var seen = new HashSet<string>();
            for (int room = 1; room <= 10; room++) Assert.IsTrue(seen.Add(bag.Next(room, out _, out _)), "ruang " + room);
        }

        [Test]
        public void Bag_SameSeedSameSequence()
        {
            var a = new LayoutBag<string>(Items(), new System.Random(9));
            var b = new LayoutBag<string>(Items(), new System.Random(9));
            for (int room = 1; room <= 12; room++)
            {
                var x = a.Next(room, out bool ax, out bool ay);
                var y = b.Next(room, out bool bx, out bool by);
                Assert.AreEqual((x, ax, ay), (y, bx, by));
            }
        }

        [Test]
        public void WaveSchedule_CustomSize_UsedPerRoom()
        {
            var s = new WaveSchedule(2, 4, 12, 8, w => 10 * w);
            Assert.AreEqual(10, s.NextWaveSize());
            s.AdvanceWave(10);
            Assert.AreEqual(20, s.NextWaveSize());
        }
    }
}

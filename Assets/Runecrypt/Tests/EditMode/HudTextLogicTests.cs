using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // Logika HUD Relikui Makam (spec HUD Inggris §7, §11; rencana Task 2).
    public class HudTextLogicTests
    {
        [Test]
        public void Roman_Values()
        {
            Assert.AreEqual("I", Roman.Of(1));
            Assert.AreEqual("III", Roman.Of(3));
            Assert.AreEqual("IV", Roman.Of(4));
            Assert.AreEqual("IX", Roman.Of(9));
            Assert.AreEqual("X", Roman.Of(10));
        }

        [Test]
        public void RoomCardText_Enemy()
        {
            var c = RoomCardText.For(RoomKind.Enemy, 3, "Gallery of Graves", false);
            Assert.AreEqual(("ROOM III", "GALLERY OF GRAVES"), c.Value);
        }

        [Test]
        public void RoomCardText_Special()
        {
            Assert.AreEqual(("THE THRESHOLD", (string)null), RoomCardText.For(RoomKind.Start, 1, "The Threshold", false).Value);
            Assert.AreEqual(("TREASURY", (string)null), RoomCardText.For(RoomKind.Treasure, 1, "Treasury", false).Value);
            Assert.AreEqual(("SEALED SANCTUM", (string)null), RoomCardText.For(RoomKind.Boss, 10, "Sealed Sanctum", false).Value);
        }

        [Test]
        public void RoomCardText_ArenaReturnsNull()
        {
            Assert.IsNull(RoomCardText.For(RoomKind.Enemy, 5, "Brazier Court", true));
        }

        static void Run(CenterQueue q, float seconds) { for (float t = 0f; t < seconds - 1e-4f; t += 0.02f) q.Tick(0.02f); }

        [Test]
        public void CenterQueue_OneAtATime()
        {
            var q = new CenterQueue();
            q.Push(CenterKind.Room);
            Run(q, 0.1f);
            q.Push(CenterKind.Wave);
            Run(q, 0.48f);
            Assert.AreEqual(CenterKind.Room, q.Current, "kartu ruangan tampil minimal 0,6 detik");
            Run(q, 0.24f); // 0,82 dtk: batas 0,8 + satu frame (penjumlahan float 0,02 tidak tepat 0,8)
            Assert.AreEqual(CenterKind.Wave, q.Current, "banner gelombang muncul paling lambat 0,8 detik");
        }

        [Test]
        public void CenterQueue_ClearedReplacesWave()
        {
            var q = new CenterQueue();
            q.Push(CenterKind.Wave);
            Run(q, 0.3f);
            q.Push(CenterKind.Cleared);
            Run(q, 0.2f);
            Assert.AreEqual(CenterKind.Cleared, q.Current);
        }

        [Test]
        public void CenterQueue_SerialChangesBetweenSameKind()
        {
            var q = new CenterQueue();
            q.Push(CenterKind.Room);
            int first = q.Serial;
            q.Push(CenterKind.Room);
            Run(q, 1f);
            Assert.AreEqual(CenterKind.Room, q.Current);
            Assert.AreNotEqual(first, q.Serial, "kartu ruangan kedua terdeteksi sebagai elemen baru");
        }

        [Test]
        public void CenterQueue_EndsEmpty()
        {
            var q = new CenterQueue();
            q.Push(CenterKind.Room);
            Run(q, 3f);
            Assert.IsNull(q.Current);
            Assert.AreEqual(0f, q.Alpha);
        }

        static readonly Rect Group = new Rect(0f, 0f, 60f, 20f);

        [Test]
        public void HudFade_Free() => Assert.AreEqual(1f, HudFade.Target(Group, new Rect[0]));

        [Test]
        public void HudFade_PivotInside() => Assert.AreEqual(0.4f, HudFade.Target(Group, new[] { new Rect(10f, 5f, 4f, 4f) }));

        [Test]
        public void HudFade_BoundsOverlapWithoutPivotInside()
        {
            // musuh besar: pusat (90, 10) jauh di luar grup + 4 px, tetapi tepi kirinya (58) masuk grup
            Assert.AreEqual(0.4f, HudFade.Target(Group, new[] { new Rect(58f, 0f, 64f, 20f) }));
        }

        [Test]
        public void HudFade_PadCounts()
        {
            Assert.AreEqual(0.4f, HudFade.Target(Group, new[] { new Rect(63f, 5f, 4f, 4f) }), "3 px di luar");
            Assert.AreEqual(1f, HudFade.Target(Group, new[] { new Rect(65f, 5f, 4f, 4f) }), "5 px di luar");
        }
    }
}

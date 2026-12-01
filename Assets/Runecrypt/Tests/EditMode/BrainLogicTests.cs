using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M3a: logika murni otak musuh (siklus menukik Pelita Sesat, penjaga jarak Biarawan Beku).
    public class BrainLogicTests
    {
        // Hover 1,4 + Windup 0,35 + Dive 0,45 + Retreat 0,6 (keputusan Claude, rencana M3a Task 3).
        static SwoopCycle Cycle()
        {
            var s = new SwoopCycle(1.4f, 0.35f, 0.45f, 0.6f, 3f, 0.8f);
            s.Reset(0f);
            return s;
        }

        [Test]
        public void Swoop_HoversThenDivesAtLockedDirection()
        {
            var s = Cycle();
            Assert.AreEqual(Vector2.zero, s.Tick(0.5f, Vector2.right));
            Assert.AreEqual(SwoopPhase.Hover, s.Phase);
            Assert.AreEqual(Vector2.zero, s.Tick(1.5f, Vector2.right * 5f), "ancang-ancang: diam");
            Assert.AreEqual(SwoopPhase.Windup, s.Phase);
            s.Tick(1.7f, Vector2.up * 5f); // pemain pindah selama ancang-ancang
            Vector2 dive = s.Tick(1.8f, Vector2.up * 5f);
            Assert.AreEqual(SwoopPhase.Dive, s.Phase);
            Assert.AreEqual(3f, dive.x, 1e-4f, "arah dikunci di awal ancang-ancang");
            Assert.AreEqual(0f, dive.y, 1e-4f);
        }

        [Test]
        public void Swoop_DiveSpeedIsTripled()
        {
            var s = Cycle();
            s.Tick(1.5f, new Vector2(3f, 4f));
            Assert.AreEqual(3f, s.Tick(1.8f, new Vector2(3f, 4f)).magnitude, 1e-4f);
        }

        [Test]
        public void Swoop_RetreatsAwayFromPlayer()
        {
            var s = Cycle();
            s.Tick(1.5f, Vector2.right);
            s.Tick(1.8f, Vector2.right);
            Vector2 back = s.Tick(2.3f, Vector2.right * 2f);
            Assert.AreEqual(SwoopPhase.Retreat, s.Phase);
            Assert.Less(back.x, 0f, "menjauhi pemain");
            Assert.AreEqual(0.8f, back.magnitude, 1e-4f);
        }

        [Test]
        public void Swoop_ResetReturnsToHover()
        {
            var s = Cycle();
            s.Tick(1.5f, Vector2.right);
            s.Tick(1.8f, Vector2.right);
            s.Reset(1.9f);
            Assert.AreEqual(SwoopPhase.Hover, s.Phase);
            Assert.AreEqual(Vector2.zero, s.Tick(2.0f, Vector2.right));
        }

        // Biarawan Beku: jarak nyaman 4-6 tile (keputusan Claude, rencana M3a Task 4).
        [Test]
        public void RangeKeeper_TooCloseBacksAway() => Assert.AreEqual(-1f, RangeKeeper.Direction(2f, 4f, 6f));

        [Test]
        public void RangeKeeper_TooFarApproaches() => Assert.AreEqual(1f, RangeKeeper.Direction(8f, 4f, 6f));

        [Test]
        public void RangeKeeper_InBandHolds()
        {
            Assert.AreEqual(0f, RangeKeeper.Direction(4f, 4f, 6f));
            Assert.AreEqual(0f, RangeKeeper.Direction(5f, 4f, 6f));
            Assert.AreEqual(0f, RangeKeeper.Direction(6f, 4f, 6f));
        }

        // ---------- M3b Task 4: Jubah Guntur ----------
        // Drift 1,6 + Telegraph 0,6 (GDD) + Strike 0,15 + Recover 0,8.
        [Test]
        public void BlinkCycle_PhasesInOrder_TelegraphLastsExactly0_6()
        {
            var c = new BlinkCycle(1.6f, 0.6f, 0.15f, 0.8f);
            c.Reset(0f);
            Assert.IsFalse(c.Tick(1.0f, out _));
            Assert.AreEqual(BlinkPhase.Drift, c.Phase);
            Assert.IsTrue(c.Tick(1.6f, out var e1));
            Assert.AreEqual(BlinkPhase.Telegraph, e1, "teleport dan kunci arah saat masuk Telegraph");
            Assert.IsFalse(c.Tick(2.19f, out _), "telegraph belum habis");
            Assert.AreEqual(BlinkPhase.Telegraph, c.Phase);
            Assert.IsTrue(c.Tick(2.2f, out var e2));
            Assert.AreEqual(BlinkPhase.Strike, e2, "kilatan tepat 0,6 dtk setelah telegraph");
            Assert.IsFalse(c.Tick(2.36f, out _));
            Assert.AreEqual(BlinkPhase.Recover, c.Phase);
            Assert.IsFalse(c.Tick(3.16f, out _));
            Assert.AreEqual(BlinkPhase.Drift, c.Phase, "siklus berulang");
            c.Reset(5f);
            Assert.IsFalse(c.Tick(6.5f, out _), "Reset memulai drift dari awal");
        }

        [Test]
        public void BlinkCycle_LongFrame_DoesNotSkipTelegraphEvent()
        {
            var c = new BlinkCycle(1.6f, 0.6f, 0.15f, 0.8f);
            c.Reset(0f);
            Assert.IsTrue(c.Tick(2.5f, out var e1));
            Assert.AreEqual(BlinkPhase.Telegraph, e1, "frame panjang tetap memberi Telegraph dulu");
            Assert.IsTrue(c.Tick(2.5f, out var e2));
            Assert.AreEqual(BlinkPhase.Strike, e2);
        }

        [Test]
        public void BlinkTarget_Candidates_AreAtDistance_AndAlternateSides()
        {
            var a = BlinkTarget.Candidates(Vector2.zero, new Vector2(3f, 0f), 4f, false);
            var b = BlinkTarget.Candidates(Vector2.zero, new Vector2(3f, 0f), 4f, true);
            Assert.AreEqual(4, a.Length);
            foreach (var p in a) Assert.AreEqual(4f, p.magnitude, 1e-4f, "semua sejauh 4 tile dari pemain");
            Assert.AreEqual(0f, a[0].x, 1e-4f, "dua kandidat pertama tegak lurus arah ke pemain");
            Assert.AreEqual(0f, a[1].x, 1e-4f);
            Assert.AreEqual(-a[0].y, a[1].y, 1e-4f, "kiri dan kanan");
            Assert.AreEqual(a[0], b[1], "flip menukar sisi pertama");
            Assert.AreEqual(a[1], b[0]);
            Assert.AreEqual(new Vector2(4f, 0f), a[2], "lalu sisi Jubah sendiri");
            Assert.AreEqual(new Vector2(-4f, 0f), a[3], "lalu belakang pemain");
            var same = BlinkTarget.Candidates(Vector2.zero, Vector2.zero, 4f, false);
            Assert.AreEqual(4, same.Length);
            foreach (var p in same) Assert.AreEqual(4f, p.magnitude, 1e-4f, "posisi sama dengan pemain tetap valid");
        }

        // ---------- M3b Task 6: Mimik (perilaku di MimicPlayModeTests) ----------
        // Mark 0,4 + Jump 0,35, tiga kali, lalu Rest 1,2 (GDD); lompatan paling jauh 3 tile.
        [Test]
        public void HopCycle_ThreeHopsThenRest1_2()
        {
            var h = new HopCycle(0.4f, 0.35f, 1.2f, 3, 3f);
            h.Reset(0f);
            Vector2 self = Vector2.zero, player = new Vector2(2f, 0f);
            Assert.AreEqual(Vector2.zero, h.Tick(0.1f, self, player, 1f));
            Assert.AreEqual(HopPhase.Mark, h.Phase);
            Assert.AreEqual(player, h.LockedTarget, "tanda di posisi pemain saat Mark");
            Vector2 v = h.Tick(0.5f, self, player, 1f);
            Assert.AreEqual(HopPhase.Jump, h.Phase);
            Assert.AreEqual(2f / 0.35f, v.x, 1e-3f, "mendarat tepat di tanda pada akhir lompatan");
            h.Tick(0.8f, self, player, 1f);
            Assert.AreEqual(HopPhase.Mark, h.Phase, "lompatan kedua");
            h.Tick(1.2f, self, player, 1f);
            h.Tick(1.6f, self, player, 1f);
            h.Tick(2.0f, self, player, 1f);
            Assert.AreEqual(HopPhase.Jump, h.Phase, "lompatan ketiga");
            Assert.AreEqual(Vector2.zero, h.Tick(2.3f, self, player, 1f));
            Assert.AreEqual(HopPhase.Rest, h.Phase, "diam setelah 3 lompatan");
            h.Tick(3.4f, self, player, 1f);
            Assert.AreEqual(HopPhase.Rest, h.Phase, "diam 1,2 dtk");
            h.Tick(3.5f, self, player, 1f);
            Assert.AreEqual(HopPhase.Mark, h.Phase, "siklus berulang");
        }

        [Test]
        public void HopCycle_TargetClampedToMaxDistance()
        {
            var h = new HopCycle(0.4f, 0.35f, 1.2f, 3, 3f);
            h.Reset(0f);
            h.Tick(0.1f, Vector2.zero, new Vector2(10f, 0f), 2f);
            Assert.AreEqual(new Vector2(3f, 0f), h.LockedTarget);
            Vector2 v = h.Tick(0.5f, Vector2.zero, new Vector2(10f, 0f), 2f);
            Assert.AreEqual(3f / 0.35f / 2f, v.x, 1e-3f, "dalam satuan moveSpeed");
        }
    }
}

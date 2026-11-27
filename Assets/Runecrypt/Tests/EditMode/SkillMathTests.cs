using System.Collections.Generic;
using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M3s2 Task 1: logika murni efek skill (spec Efek Skill §5.4, §8).
    public class SkillMathTests
    {
        [TestCase(1.00f, 18f)]
        [TestCase(1.15f, 18f)]
        [TestCase(1.16f, 12f)]
        [TestCase(0.5f, 8f)]
        [TestCase(3f, 12f)]
        public void ChargeShot_PerfectWindow(float held, float expected) =>
            Assert.AreEqual(expected, ChargeShot.Damage(held, 4f, 12f, 1f, 0.15f, 1.5f), 1e-4f);

        [Test]
        public void ChargeShot_IsPerfect()
        {
            Assert.IsTrue(ChargeShot.IsPerfect(1.1f, 1f, .15f));
            Assert.IsFalse(ChargeShot.IsPerfect(.99f, 1f, .15f));
            Assert.IsFalse(ChargeShot.IsPerfect(1.2f, 1f, .15f));
        }

        [Test]
        public void AimSelector_FromMouse_OnlyWhenMouseUsed()
        {
            Vector2 mouse = new Vector2(5f, 0f), pos = Vector2.zero, last = Vector2.right;
            Assert.IsFalse(AimSelector.Select(Vector2.up, Vector2.zero, mouse, pos, last).FromMouse, "stik");
            Assert.IsFalse(AimSelector.Select(Vector2.zero, Vector2.left, mouse, pos, last).FromMouse, "panah");
            Assert.IsTrue(AimSelector.Select(Vector2.zero, Vector2.zero, mouse, pos, last).FromMouse, "mouse");
        }

        static int Pick(Vector2[] pts, bool[] lit, bool[] rest = null, float range = 7f) =>
            DragonTargeting.Pick(Vector2.zero, pts, lit, rest ?? new bool[pts.Length], range);

        [Test]
        public void Dragon_LitBeatsNearerDark() =>
            Assert.AreEqual(1, Pick(new[] { new Vector2(1, 0), new Vector2(5, 0) }, new[] { false, true }));

        [Test]
        public void Dragon_SkipsResting() =>
            Assert.AreEqual(1, Pick(new[] { new Vector2(2, 0), new Vector2(4, 0) }, new[] { true, true }, new[] { true, false }));

        [Test]
        public void Dragon_NoLit_PicksNearestDark() =>
            Assert.AreEqual(1, Pick(new[] { new Vector2(30, 0), new Vector2(20, 0) }, new[] { false, false }));

        [Test]
        public void Dragon_LitOutOfRange_FallsBackToDark() =>
            Assert.AreEqual(1, Pick(new[] { new Vector2(9, 0), new Vector2(3, 0) }, new[] { true, false }));

        [Test]
        public void Dragon_Empty_ReturnsMinusOne() =>
            Assert.AreEqual(-1, Pick(new Vector2[0], new bool[0]));

        [Test]
        public void TargetPoint_ClampsToMinAndMax()
        {
            Vector2 o = new Vector2(10, 0), f = Vector2.up;
            Assert.AreEqual(new Vector2(11.5f, 0), TargetPoint.Clamp(o, new Vector2(10.5f, 0), f, 1.5f, 7f));
            Assert.AreEqual(new Vector2(17f, 0), TargetPoint.Clamp(o, new Vector2(20f, 0), f, 1.5f, 7f));
            Assert.AreEqual(new Vector2(14f, 0), TargetPoint.Clamp(o, new Vector2(14f, 0), f, 1.5f, 7f));
            Assert.AreEqual(new Vector2(10f, 1.5f), TargetPoint.Clamp(o, o, f, 1.5f, 7f));
        }
    }
}

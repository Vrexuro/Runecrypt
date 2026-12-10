using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // Posisi orbit Tengkorak Pijar (spec M4b-2a §5).
    public class OrbitTests
    {
        [Test]
        public void Offset_AtZero_IsRight() =>
            Assert.That(Vector2.Distance(new Vector2(1.5f, 0f), Orbit.Offset(0f, 1.5f, 2f)), Is.LessThan(1e-4f));

        [Test]
        public void Offset_QuarterPeriod_IsUp() =>
            Assert.That(Vector2.Distance(new Vector2(0f, 1.5f), Orbit.Offset(0.5f, 1.5f, 2f)), Is.LessThan(1e-4f));

        [Test]
        public void Offset_KeepsRadius([Values(0.1f, 0.7f, 1.3f, 5f)] float t) =>
            Assert.AreEqual(1.5f, Orbit.Offset(t, 1.5f, 2f).magnitude, 1e-4f);
    }
}

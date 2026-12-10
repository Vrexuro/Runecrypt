using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // Titik jejak api dash Sayap Jelaga (spec M4b-2a §5).
    public class TrailPointsTests
    {
        [Test]
        public void ThreePoints_BetweenEnds()
        {
            var p = TrailPoints.Along(Vector2.zero, new Vector2(4f, 0f), 3);
            Assert.AreEqual(3, p.Length);
            for (int i = 0; i < 3; i++) Assert.AreEqual(new Vector2(i + 1f, 0f), p[i]);
        }

        [Test]
        public void ZeroLength_AllAtStart()
        {
            var start = new Vector2(2f, 5f);
            foreach (var p in TrailPoints.Along(start, start, 3)) Assert.AreEqual(start, p);
        }
    }
}

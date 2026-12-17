using System.Collections.Generic;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M5c-2 Task 1: aturan lewati dan waktu teks cerita (spec §6).
    public class StoryLogicTests
    {
        [Test]
        public void SkipGate_IgnoresHeldStartKey_ThenSkipsOncePerPress()
        {
            var g = new SkipGate(0.5f);
            Assert.IsFalse(g.Tick(0.6f, true), "Enter dari START masih tertekan");
            Assert.IsFalse(g.Tick(0.1f, false));
            Assert.IsTrue(g.Tick(0.1f, true));
            Assert.IsFalse(g.Tick(0.1f, true), "hanya sekali per tekanan");
        }

        [Test]
        public void SkipGate_GuardBlocksEarlyPress()
        {
            var g = new SkipGate(0.5f);
            g.Tick(0.1f, false);
            Assert.IsFalse(g.Tick(0.1f, true));
            Assert.IsFalse(g.Tick(0.6f, true), "tekanan awal yang terus ditahan tidak dihitung");
        }

        [Test]
        public void LineAt_PicksLineInsideItsTime()
        {
            var d = ScriptableObject.CreateInstance<StoryDefinition>();
            d.lines = new List<StoryLine> { new StoryLine { from = 1f, to = 3f, text = "a" }, new StoryLine { from = 4f, to = 5f, text = "b" } };
            Assert.AreEqual("", d.LineAt(0.5));
            Assert.AreEqual("a", d.LineAt(1.0));
            Assert.AreEqual("", d.LineAt(3.0));
            Assert.AreEqual("b", d.LineAt(4.5));
        }
    }
}

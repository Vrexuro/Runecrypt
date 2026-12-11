using System.IO;
using NUnit.Framework;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M5a Task 1: skor, leaderboard, input nama, kursor menu (spec M5a §5–§7).
    public class RunLogicTests
    {
        string dir;

        [SetUp] public void SetUp()
        {
            dir = Path.Combine(Application.temporaryCachePath, "RunLogicTests");
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
            Directory.CreateDirectory(dir);
        }

        [TearDown] public void TearDown() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }

        static LeaderboardEntry E(string name, int score, float seconds = 100f) =>
            new LeaderboardEntry { name = name, score = score, seconds = seconds, result = "ROOM 1" };

        // M5b §11: 100 per ruang bersih (maks 10), +500 Sang Pemadam, +1000 menang, 10 per musuh, bonus waktu saat menang.
        [Test] public void Score_Lost_RoomsAndKills() => Assert.AreEqual(4 * 100 + 7 * 10, RunScore.Compute(4, false, 7, 900f, false));
        [Test] public void Score_PemadamDownLost() => Assert.AreEqual(1000 + 500, RunScore.Compute(10, true, 0, 2000f, false));
        [Test] public void Score_Won() => Assert.AreEqual(1000 + 500 + 1000 + 300 + 50, RunScore.Compute(10, true, 5, 1200.4f, true));
        [Test] public void Score_SlowWinClampsToZero() => Assert.AreEqual(1000 + 500 + 1000, RunScore.Compute(10, true, 0, 2000f, true));
        [Test] public void Score_RoomsCapped() => Assert.AreEqual(1000, RunScore.Compute(12, false, 0, 0f, false));

        [Test]
        public void Outcome_Texts()
        {
            Assert.AreEqual("CLEAR", RunOutcome.Text(true, true, 10));
            Assert.AreEqual("BOSS", RunOutcome.Text(false, true, 10));
            Assert.AreEqual("ROOM 4", RunOutcome.Text(false, false, 3));
            Assert.AreEqual("ROOM 10", RunOutcome.Text(false, false, 10));
        }

        [Test]
        public void Leaderboard_OldSchema_MovesToBak()
        {
            string path = Path.Combine(dir, "lb_old.json");
            File.WriteAllText(path, "{\"entries\":[{\"name\":\"ABC\",\"score\":5,\"depth\":1}]}");
            var b = Leaderboard.Load(path);
            Assert.AreEqual(0, b.Entries.Count);
            Assert.IsTrue(File.Exists(path + ".bak"));
        }

        [Test]
        public void Leaderboard_SaveLoad_KeepsResult()
        {
            string path = Path.Combine(dir, "lb_v2.json");
            var b = new Leaderboard();
            b.Add(new LeaderboardEntry { name = "ABC", score = 10, seconds = 5f, result = "CLEAR" });
            b.Save(path);
            var c = Leaderboard.Load(path);
            Assert.AreEqual(1, c.Entries.Count);
            Assert.AreEqual("CLEAR", c.Entries[0].result);
            Assert.IsFalse(File.Exists(path + ".bak"));
        }

        [Test]
        public void Leaderboard_SortsByScoreThenTime()
        {
            var b = new Leaderboard();
            b.Add(E("AAA", 500, 300f));
            b.Add(E("BBB", 900, 300f));
            b.Add(E("CCC", 500, 200f));
            CollectionAssert.AreEqual(new[] { "BBB", "CCC", "AAA" }, new[] { b.Entries[0].name, b.Entries[1].name, b.Entries[2].name });
        }

        [Test]
        public void Leaderboard_KeepsTenAndReturnsMinusOneWhenOut()
        {
            var b = new Leaderboard();
            for (int i = 0; i < 10; i++) b.Add(E("AAA", 100 + i));
            Assert.AreEqual(-1, b.Add(E("LOW", 50)));
            Assert.AreEqual(0, b.Add(E("TOP", 999)));
            Assert.AreEqual(Leaderboard.Max, b.Entries.Count);
            Assert.AreEqual(101, b.Entries[9].score, "yang terendah terbuang");
        }

        [Test]
        public void Leaderboard_RoundTripsFile()
        {
            string path = Path.Combine(dir, "lb.json");
            var b = new Leaderboard();
            b.Add(E("RUN", 1234, 456f));
            b.Save(path);
            var c = Leaderboard.Load(path);
            Assert.AreEqual(1, c.Entries.Count);
            Assert.AreEqual("RUN", c.Entries[0].name);
            Assert.AreEqual(1234, c.Entries[0].score);
            Assert.IsFalse(File.Exists(path + ".tmp"));
        }

        [Test]
        public void Leaderboard_CorruptFile_EmptyAndBackup()
        {
            string path = Path.Combine(dir, "lb.json");
            File.WriteAllText(path, "{ not json ");
            var b = Leaderboard.Load(path);
            Assert.AreEqual(0, b.Entries.Count);
            Assert.IsTrue(File.Exists(path + ".bak"));
        }

        [Test]
        public void Leaderboard_MissingFile_Empty() => Assert.AreEqual(0, Leaderboard.Load(Path.Combine(dir, "none.json")).Entries.Count);

        [Test]
        public void NameEntry_UpWrapsAtoZ()
        {
            var n = new NameEntry("AAA");
            n.Down();
            Assert.AreEqual("ZAA", n.Name);
            n.Up();
            Assert.AreEqual("AAA", n.Name);
        }

        [Test]
        public void NameEntry_TypeFillsAndAdvances()
        {
            var n = new NameEntry("AAA");
            Assert.IsTrue(n.Type('w'));
            Assert.IsTrue(n.Type('S'));
            Assert.AreEqual("WSA", n.Name);
            Assert.AreEqual(2, n.Cursor);
        }

        [Test]
        public void NameEntry_RejectsNonLetter()
        {
            var n = new NameEntry("AAA");
            Assert.IsFalse(n.Type('7'));
            Assert.AreEqual("AAA", n.Name);
            Assert.AreEqual(0, n.Cursor);
        }

        [Test]
        public void NameEntry_BackMovesLeft()
        {
            var n = new NameEntry("ABC");
            n.Right();
            n.Right();
            n.Back();
            Assert.AreEqual(1, n.Cursor);
            n.Left();
            n.Left();
            Assert.AreEqual(0, n.Cursor, "tidak kurang dari 0");
        }

        [Test]
        public void NameEntry_BadInitialBecomesAAA()
        {
            Assert.AreEqual("AAA", new NameEntry(null).Name);
            Assert.AreEqual("AAA", new NameEntry("a1").Name);
            Assert.AreEqual("XYZ", new NameEntry("xyz").Name);
        }

        [Test]
        public void MenuCursor_SkipsDisabled()
        {
            var m = new MenuCursor(4, i => i != 2);
            m.Next();
            m.Next();
            Assert.AreEqual(3, m.Index);
            m.Prev();
            Assert.AreEqual(1, m.Index);
        }

        [Test]
        public void MenuCursor_Wraps()
        {
            var m = new MenuCursor(3, _ => true);
            m.Prev();
            Assert.AreEqual(2, m.Index);
            m.Next();
            Assert.AreEqual(0, m.Index);
        }
    }
}

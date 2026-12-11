using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5a Task 7: layar akhir, nama 3 huruf, simpan leaderboard (spec M5a §6, §7).
    public class EndScreenPlayModeTests
    {
        static IEnumerator Realtime(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        static string TempBoard() => Path.Combine(Path.GetTempPath(), "runecrypt_test_board_" + System.Guid.NewGuid().ToString("N") + ".json");

        static (RunSession, EndScreen) Make(string path, System.Action done = null)
        {
            var s = new GameObject("Run").AddComponent<RunSession>();
            var e = new GameObject("EndScreen").AddComponent<EndScreen>();
            e.LeaderboardPath = path;
            e.OnDone = done ?? (() => { });
            e.Bind(s);
            return (s, e);
        }

        // M5b §11: baris DEPTH diganti RESULT.
        [UnityTest]
        public IEnumerator Stats_ShowResultNotDepth()
        {
            yield return new EnterPlayMode();
            var (s, e) = Make(TempBoard());
            yield return null;
            s.Finish(false);
            yield return Realtime(1.3f);
            string stats = e.StatsText;
            yield return new ExitPlayMode();
            StringAssert.Contains("RESULT ROOM 1", stats);
            StringAssert.DoesNotContain("DEPTH", stats);
        }

        [UnityTest]
        public IEnumerator PlayerDies_ShowsFallen()
        {
            yield return new EnterPlayMode();
            var (s, e) = Make(TempBoard());
            yield return null;
            s.Finish(false);
            bool early = e.Shown;
            yield return Realtime(1.3f);
            bool shown = e.Shown;
            string title = e.TitleText;
            bool open = EndScreen.IsOpen;
            yield return new ExitPlayMode();
            Assert.IsFalse(early, "muncul ±1 dtk kemudian");
            Assert.IsTrue(shown && open);
            Assert.AreEqual("FALLEN", title);
        }

        [UnityTest]
        public IEnumerator BossDefeated_ShowsVictory_AndFreezesWorld()
        {
            yield return new EnterPlayMode();
            var (s, e) = Make(TempBoard());
            yield return null;
            s.Finish(true);
            yield return Realtime(1.3f);
            string title = e.TitleText;
            float scale = Time.timeScale;
            yield return new ExitPlayMode();
            Assert.AreEqual("VICTORY", title);
            Assert.AreEqual(0f, scale, "dunia berhenti di layar akhir");
        }

        [UnityTest]
        public IEnumerator TypingNameAndConfirm_SavesEntryAndSetsHighlight()
        {
            yield return new EnterPlayMode();
            string oldName = PlayerPrefs.GetString("lastName", null); // jangan mengubah nama terakhir di laptop ini
            string path = TempBoard();
            int done = 0;
            var (s, e) = Make(path, () => done++);
            yield return null;
            s.Finish(true);
            yield return Realtime(1.3f);
            e.Name.Type('x'); e.Name.Type('y'); e.Name.Type('z');
            e.Submit();
            var board = Leaderboard.Load(path);
            int rank = RunResult.HighlightRank;
            File.Delete(path);
            if (oldName == null) PlayerPrefs.DeleteKey("lastName"); else PlayerPrefs.SetString("lastName", oldName);
            yield return new ExitPlayMode();
            Assert.AreEqual(1, board.Entries.Count);
            Assert.AreEqual("XYZ", board.Entries[0].name);
            Assert.IsTrue(board.Entries[0].won);
            Assert.AreEqual(0, rank);
            Assert.AreEqual(1, done, "kembali ke judul sekali");
        }

        [UnityTest]
        public IEnumerator Submit_TwiceSavesOnce()
        {
            yield return new EnterPlayMode();
            string path = TempBoard();
            var (s, e) = Make(path);
            yield return null;
            s.Finish(false);
            yield return Realtime(1.3f);
            string oldName = PlayerPrefs.GetString("lastName", null);
            e.Submit();
            e.Submit();
            if (oldName == null) PlayerPrefs.DeleteKey("lastName"); else PlayerPrefs.SetString("lastName", oldName);
            int n = Leaderboard.Load(path).Entries.Count;
            File.Delete(path);
            yield return new ExitPlayMode();
            Assert.AreEqual(1, n);
        }

        // Review akhir M5a: tombol dash/tembak yang masih ditekan saat panel muncul tidak langsung menyimpan nama.
        [UnityTest]
        public IEnumerator Input_IgnoredBrieflyAfterShow()
        {
            yield return new EnterPlayMode();
            var (s, e) = Make(TempBoard());
            yield return null;
            s.Finish(false);
            yield return EndScreenWait(e);
            bool readyAtShow = e.InputReady;
            yield return Realtime(0.7f);
            bool readyLater = e.InputReady;
            yield return new ExitPlayMode();
            Assert.IsFalse(readyAtShow);
            Assert.IsTrue(readyLater);
        }

        static IEnumerator EndScreenWait(EndScreen e)
        {
            float end = Time.realtimeSinceStartup + 3f;
            while (!e.Shown && Time.realtimeSinceStartup < end) yield return null;
        }

        // Start gamepad milik Jeda; Restart debug hanya R keyboard (tidak me-restart run pengunjung di booth).
        [Test]
        public void Restart_HasNoGamepadBinding()
        {
            var c = new RunecryptControls();
            foreach (var b in c.Gameplay.Restart.bindings) StringAssert.DoesNotContain("Gamepad", b.path);
            Object.DestroyImmediate(c.asset); // Dispose memanggil Destroy, tidak boleh di Edit mode
        }

        [Test]
        public void NoOnGuiPromptRemains()
        {
            Assert.IsNull(typeof(FloorDirector).GetMethod("OnGUI", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public));
        }
    }
}

using System.Collections;
using System.IO;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5a Task 8: layar judul dan tampilan leaderboard (spec M5a §5, §7).
    public class TitlePlayModeTests
    {
        static string TempBoard() => Path.Combine(Path.GetTempPath(), "runecrypt_title_board_" + System.Guid.NewGuid().ToString("N") + ".json");

        static TitleMenu MakeMenu(string path)
        {
            var m = new GameObject("Title").AddComponent<TitleMenu>();
            m.LeaderboardPath = path;
            return m;
        }

        [UnityTest]
        public IEnumerator Title_SettingsIsSelectable()
        {
            yield return new EnterPlayMode();
            var m = MakeMenu(TempBoard());
            yield return null;
            int a = m.Selected;
            m.Move(1);
            int b = m.Selected;
            m.Move(1);
            int c = m.Selected;
            m.Move(1);
            int d = m.Selected;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, a, "START");
            Assert.AreEqual(1, b, "LEADERBOARD");
            Assert.AreEqual(2, c, "SETTINGS");
            Assert.AreEqual(3, d, "QUIT");
        }

        [UnityTest]
        public IEnumerator Title_StartCallsLoadFloor()
        {
            yield return new EnterPlayMode();
            var m = MakeMenu(TempBoard());
            int n = 0;
            m.LoadFloor = () => n++;
            yield return null;
            m.Choose(0);
            yield return new ExitPlayMode();
            Assert.AreEqual(1, n);
        }

        [UnityTest]
        public IEnumerator Title_StoryWithoutClip_StillLoadsFloorOnce()
        {
            yield return new EnterPlayMode();
            var m = MakeMenu(TempBoard());
            int n = 0;
            m.LoadFloor = () => n++;
            m.Story = ScriptableObject.CreateInstance<StoryDefinition>();
            yield return null;
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"\[Story\]"));
            m.Choose(0);
            m.Choose(0);
            float end = Time.realtimeSinceStartup + 1f;
            while (Time.realtimeSinceStartup < end) yield return null;
            bool playing = StoryPlayer.IsPlaying;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, n);
            Assert.IsFalse(playing);
        }

        [UnityTest]
        public IEnumerator Title_AfterRun_ShowsLeaderboardWithHighlight()
        {
            yield return new EnterPlayMode();
            string path = TempBoard();
            var board = Leaderboard.Load(path);
            board.Add(new LeaderboardEntry { name = "AAA", score = 900, result = "CLEAR", seconds = 100f });
            board.Add(new LeaderboardEntry { name = "BBB", score = 500, result = "ROOM 3", seconds = 100f });
            board.Save(path);
            RunResult.Last = new RunResultData { score = 500 };
            RunResult.HighlightRank = 1;
            var m = MakeMenu(path);
            yield return null;
            yield return null;
            bool shown = m.LeaderboardShown;
            int hi = m.Board.Highlight;
            string text = m.Board.Text;
            bool cleared = RunResult.Last == null;
            File.Delete(path);
            yield return new ExitPlayMode();
            Assert.IsTrue(shown, "judul membuka leaderboard setelah run");
            Assert.AreEqual(1, hi);
            StringAssert.Contains("BBB", text);
            Assert.IsTrue(cleared, "hanya sekali");
        }

        [UnityTest]
        public IEnumerator LeaderboardView_EmptyShowsNoRecords()
        {
            yield return new EnterPlayMode();
            var m = MakeMenu(TempBoard());
            yield return null;
            m.Choose(1);
            bool shown = m.LeaderboardShown;
            string text = m.Board.Text;
            yield return new ExitPlayMode();
            Assert.IsTrue(shown);
            StringAssert.Contains("NO RECORDS YET", text);
        }

        [Test]
        public void BuildSettings_TitleFirstFloorSecond()
        {
            var scenes = EditorBuildSettings.scenes;
            Assert.GreaterOrEqual(scenes.Length, 2);
            StringAssert.EndsWith("Scenes/Judul.unity", scenes[0].path);
            StringAssert.EndsWith("Scenes/M4_Lantai.unity", scenes[1].path);
            Assert.IsTrue(scenes[0].enabled && scenes[1].enabled);
        }
    }
}

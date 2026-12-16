using System.Collections;
using System.IO;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5c-1 Task 6: panel SETTINGS di judul dan jeda (spec §7).
    public class SettingsPlayModeTests
    {
        static readonly string[] Keys = { "volume.music", "volume.sfx" };

        [SetUp] public void Save()
        {
            foreach (var k in Keys) { SessionState.SetInt("test." + k, PlayerPrefs.GetInt(k, -1)); PlayerPrefs.SetInt(k, 8); }
            GameAudio.Reload();
        }

        [TearDown] public void Restore()
        {
            foreach (var k in Keys)
            {
                int v = SessionState.GetInt("test." + k, -1);
                if (v < 0) PlayerPrefs.DeleteKey(k); else PlayerPrefs.SetInt(k, v);
            }
            GameAudio.Reload();
        }

        static SettingsPanel MakePanel()
        {
            var root = new GameObject("Root");
            MenuKit.Canvas(root, 10);
            var p = root.AddComponent<SettingsPanel>();
            p.Build(root.transform);
            p.Show();
            return p;
        }

        [UnityTest] public IEnumerator Adjust_ChangesOnlySelectedRow()
        {
            yield return new EnterPlayMode();
            var p = MakePanel();
            int first = p.Row;
            p.Adjust(1);
            int music = GameAudio.MusicLevel, sound = GameAudio.SfxLevel;
            p.Move(1);
            p.Adjust(-1);
            int music2 = GameAudio.MusicLevel, sound2 = GameAudio.SfxLevel;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, first);
            Assert.AreEqual((9, 8), (music, sound), "MUSIC naik");
            Assert.AreEqual((9, 7), (music2, sound2), "SOUND turun");
        }

        [UnityTest] public IEnumerator Adjust_StopsAtZeroAndTen()
        {
            yield return new EnterPlayMode();
            var p = MakePanel();
            for (int i = 0; i < 15; i++) p.Adjust(1);
            int top = GameAudio.MusicLevel;
            for (int i = 0; i < 15; i++) p.Adjust(-1);
            int bottom = GameAudio.MusicLevel;
            p.SetStep(1, 4);
            int set = GameAudio.SfxLevel;
            p.SetStep(1, 1);
            p.SetStep(1, 1); // klik kotak pertama lagi: senyap
            int mute = GameAudio.SfxLevel;
            yield return new ExitPlayMode();
            Assert.AreEqual(10, top);
            Assert.AreEqual(0, bottom);
            Assert.AreEqual(4, set);
            Assert.AreEqual(0, mute);
        }

        [UnityTest] public IEnumerator SavedSteps_SurviveReload()
        {
            yield return new EnterPlayMode();
            var p = MakePanel();
            p.SetStep(0, 3);
            p.SetStep(1, 6);
            GameAudio.Reload();
            int music = GameAudio.MusicLevel, sound = GameAudio.SfxLevel;
            yield return new ExitPlayMode();
            Assert.AreEqual((3, 6), (music, sound));
        }

        [UnityTest] public IEnumerator Title_SettingsOpensPanel_BackReturnsToMenu()
        {
            yield return new EnterPlayMode();
            var m = new GameObject("Title").AddComponent<TitleMenu>();
            m.LeaderboardPath = Path.Combine(Path.GetTempPath(), "runecrypt_settings_none.json");
            yield return null;
            m.Choose(2);
            bool open = m.SettingsShown;
            m.CloseSettings();
            bool closed = !m.SettingsShown;
            int selected = m.Selected;
            yield return new ExitPlayMode();
            Assert.IsTrue(open);
            Assert.IsTrue(closed);
            Assert.AreEqual(0, selected);
        }

        [UnityTest] public IEnumerator Pause_SettingsOpens_BackReturnsToPause_TimeStaysStopped()
        {
            yield return new EnterPlayMode();
            var m = new GameObject("PauseMenu").AddComponent<PauseMenu>();
            yield return null;
            m.Open();
            m.Choose(1);
            bool open = m.SettingsShown;
            m.CloseSettings();
            bool stillPaused = PauseMenu.IsOpen && !m.SettingsShown;
            float scale = Time.timeScale;
            m.Choose(1);
            m.Close();
            m.Open();
            bool fresh = !m.SettingsShown;
            m.Close();
            yield return new ExitPlayMode();
            Assert.IsTrue(open);
            Assert.IsTrue(stillPaused, "Back menutup panel, bukan jeda");
            Assert.AreEqual(0f, scale);
            Assert.IsTrue(fresh, "jeda berikutnya mulai dari menunya sendiri");
        }
    }
}

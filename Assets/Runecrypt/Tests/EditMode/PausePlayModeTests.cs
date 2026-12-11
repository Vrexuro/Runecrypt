using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5a Task 6: menu jeda, SceneFlow, dan vignette Kelaparan (spec M5a §4, §6).
    public class PausePlayModeTests
    {
        static PauseMenu MakeMenu() => new GameObject("PauseMenu").AddComponent<PauseMenu>();

        static void SetUpgradeOpen(bool on) =>
            typeof(UpgradePanel).GetProperty("IsOpen").SetValue(null, on);

        [UnityTest]
        public IEnumerator Pause_StopsTimeAndResumeRestores()
        {
            yield return new EnterPlayMode();
            var m = MakeMenu();
            yield return null;
            bool opened = m.Open();
            float pausedScale = Time.timeScale;
            bool paused = GamePause.IsPaused, open = PauseMenu.IsOpen;
            m.Close();
            float resumed = Time.timeScale;
            bool after = GamePause.IsPaused || PauseMenu.IsOpen;
            yield return new ExitPlayMode();
            Assert.IsTrue(opened);
            Assert.AreEqual(0f, pausedScale);
            Assert.IsTrue(paused && open);
            Assert.AreEqual(1f, resumed);
            Assert.IsFalse(after);
        }

        [UnityTest]
        public IEnumerator Pause_BlockedWhileUpgradeOpen()
        {
            yield return new EnterPlayMode();
            var m = MakeMenu();
            yield return null;
            SetUpgradeOpen(true);
            bool opened = m.Open();
            SetUpgradeOpen(false);
            yield return new ExitPlayMode();
            Assert.IsFalse(opened);
        }

        [UnityTest]
        public IEnumerator Pause_BlockedAfterRunEnded()
        {
            yield return new EnterPlayMode();
            var s = new GameObject("Run").AddComponent<RunSession>();
            var m = MakeMenu();
            yield return null;
            s.Finish(false);
            bool opened = m.Open();
            yield return new ExitPlayMode();
            Assert.IsFalse(opened);
        }

        [UnityTest]
        public IEnumerator SceneFlow_ResetsState()
        {
            yield return new EnterPlayMode();
            var m = MakeMenu();
            yield return null;
            m.Open();
            SceneFlow.ResetState();
            float scale = Time.timeScale;
            bool still = GamePause.IsPaused || PauseMenu.IsOpen;
            yield return new ExitPlayMode();
            Assert.AreEqual(1f, scale);
            Assert.IsFalse(still);
        }

        [UnityTest]
        public IEnumerator Hunger_ShowsVignette()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(440f, 20f));
            var v = new GameObject("Vignette").AddComponent<HungerVignette>();
            var (boss, _) = PemadamPlayModeTests.MakeBoss(new Vector2(420f, 0f));
            yield return null;
            bool before = v.Shown;
            boss.Enemy.TakeHit(new HitInfo(70f, Element.None, false, (Vector2)boss.transform.position + Vector2.left));
            yield return null;
            bool during = v.Shown;
            Object.Destroy(boss.gameObject);
            yield return null;
            bool after = v.Shown;
            yield return new ExitPlayMode();
            Assert.IsFalse(before);
            Assert.IsTrue(during, "vignette muncul di fase Kelaparan");
            Assert.IsFalse(after, "hilang saat boss selesai");
        }
    }
}

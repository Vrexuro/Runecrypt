using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5a Task 2: jam run, hitungan musuh, hasil run sekali saja (spec M5a §7).
    public class RunSessionPlayModeTests
    {
        const float X = 340f;

        static IEnumerator Realtime(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        static RunSession Session() => new GameObject("RunSession").AddComponent<RunSession>();

        [UnityTest]
        public IEnumerator Clock_StopsWhilePaused()
        {
            yield return new EnterPlayMode();
            var s = Session();
            yield return Realtime(0.3f);
            float running = s.Seconds;
            GamePause.IsPaused = true;
            float at = s.Seconds;
            yield return Realtime(0.3f);
            float paused = s.Seconds;
            GamePause.IsPaused = false;
            yield return new ExitPlayMode();
            Assert.Greater(running, 0.1f, "jam berjalan");
            Assert.AreEqual(at, paused, 1e-4f, "jam berhenti selama jeda");
        }

        [UnityTest]
        public IEnumerator Kills_CountsEveryEnemyDeath()
        {
            yield return new EnterPlayMode();
            var s = Session();
            var a = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 1f);
            var b = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 3f, 0f), 1f);
            yield return null;
            a.TakeHit(new HitInfo(99f, Element.None, false, new Vector2(X - 1f, 0f)));
            b.TakeHit(new HitInfo(99f, Element.None, false, new Vector2(X + 2f, 0f)));
            yield return null;
            int kills = s.Kills;
            yield return new ExitPlayMode();
            Assert.AreEqual(2, kills);
        }

        [UnityTest]
        public IEnumerator Finish_OnlyOnce_WinFirstWins()
        {
            yield return new EnterPlayMode();
            var s = Session();
            int raised = 0;
            s.Ended += _ => raised++;
            s.Finish(true);
            s.Finish(false);
            bool won = s.Result.won;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, raised);
            Assert.IsTrue(won);
        }

        [UnityTest]
        public IEnumerator Result_ScoreUsesRunScore()
        {
            yield return new EnterPlayMode();
            var s = Session();
            yield return Realtime(0.2f);
            s.Finish(false);
            var r = s.Result;
            bool carried = RunResult.Last.HasValue && RunResult.Last.Value.score == r.score;
            yield return new ExitPlayMode();
            Assert.AreEqual(RunScore.Compute(r.depth, r.kills, r.seconds, r.won), r.score);
            Assert.AreEqual(1, r.depth);
            Assert.IsFalse(string.IsNullOrEmpty(r.seed));
            Assert.IsTrue(carried, "hasil dibawa ke scene judul");
        }
    }
}

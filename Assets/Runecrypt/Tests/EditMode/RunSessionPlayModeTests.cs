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

        // Review akhir M5a: panggilan boss tidak dihitung, supaya skor tidak bisa di-farm dengan menunda boss.
        [UnityTest]
        public IEnumerator Kills_IgnoreSummons()
        {
            yield return new EnterPlayMode();
            CryptKitPlayModeTests.MakePlayer(new Vector2(470f, 20f));
            var s = Session();
            var (boss, _) = PemadamPlayModeTests.MakeBoss(new Vector2(450f, 0f), summonEvery: 0.2f);
            yield return Realtime(0.4f);
            int summoned = boss.Summoned.Count;
            foreach (var e in new System.Collections.Generic.List<Enemy>(boss.Summoned)) FloorDirectorPlayModeTests.Kill(e);
            yield return null;
            int kills = s.Kills;
            yield return new ExitPlayMode();
            Assert.Greater(summoned, 0);
            Assert.AreEqual(0, kills);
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

        // M5b §9: jam run berhenti selama cutscene.
        [UnityTest]
        public IEnumerator Clock_HeldDoesNotAdvance()
        {
            yield return new EnterPlayMode();
            var s = Session();
            s.ClockHeld = true;
            yield return Realtime(0.3f);
            float held = s.Seconds;
            yield return new ExitPlayMode();
            Assert.Less(held, 0.05f);
        }

        [UnityTest]
        public IEnumerator Result_UsesProgressFields()
        {
            yield return new EnterPlayMode();
            var s = Session();
            s.RoomsCleared = 10; s.ReachedBoss = true; s.PemadamDown = true;
            yield return null;
            s.Finish(false);
            var r = s.Result;
            yield return new ExitPlayMode();
            Assert.AreEqual("BOSS", r.result);
            Assert.AreEqual(10, r.roomsCleared);
            Assert.IsTrue(r.pemadamDown);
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
            Assert.AreEqual(RunScore.Compute(r.roomsCleared, r.pemadamDown, r.kills, r.seconds, r.won), r.score);
            Assert.AreEqual("ROOM 1", r.result);
            Assert.IsFalse(string.IsNullOrEmpty(r.seed));
            Assert.IsTrue(carried, "hasil dibawa ke scene judul");
        }
    }
}

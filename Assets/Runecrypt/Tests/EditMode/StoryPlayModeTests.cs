using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5c-2 Task 2: pemutar cerita dengan video asli (spec §6).
    public class StoryPlayModeTests
    {
        static int done;

        static StoryPlayer Begin(System.Func<bool> held, float timeout = 10f)
        {
            done = 0;
            var p = new GameObject("Story").AddComponent<StoryPlayer>();
            p.Held = held;
            p.PrepareTimeout = timeout;
            p.Play(AssetDatabase.LoadAssetAtPath<StoryDefinition>(StoryContentTests.AssetPath), () => done++);
            return p;
        }

        static IEnumerator Realtime(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest]
        public IEnumerator Story_SkipPress_LoadsFloorOnce()
        {
            yield return new EnterPlayMode();
            bool down = true;
            Begin(() => down);
            yield return Realtime(0.7f);
            bool heldIgnored = StoryPlayer.IsPlaying;
            down = false;
            yield return Realtime(0.2f);
            down = true;
            yield return Realtime(0.2f);
            down = false;
            yield return Realtime(0.2f);
            down = true;
            yield return Realtime(0.2f);
            int n = done;
            bool playing = StoryPlayer.IsPlaying;
            yield return new ExitPlayMode();
            Assert.IsTrue(heldIgnored, "tombol START yang masih tertekan tidak melewati cerita");
            Assert.AreEqual(1, n, "dua tekanan tetap memuat lantai sekali");
            Assert.IsFalse(playing);
        }

        [UnityTest]
        public IEnumerator Story_PrepareTimeout_LoadsFloorOnce()
        {
            yield return new EnterPlayMode();
            LogAssert.Expect(LogType.Warning, new Regex(@"\[Story\]"));
            Begin(() => false, 0f);
            yield return Realtime(0.5f);
            int n = done;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, n);
        }

        // Video siap tetapi gambarnya berhenti tanpa error (tinjauan akhir M5c-2): pengunjung tidak menunggu layar hitam 51 dtk.
        [UnityTest]
        public IEnumerator Story_PictureStalls_LoadsFloorOnce()
        {
            yield return new EnterPlayMode();
            LogAssert.Expect(LogType.Warning, new Regex(@"\[Story\]"));
            var p = Begin(() => false);
            float limit = Time.realtimeSinceStartup + 15f;
            while (p.Video.frame < 1 && done == 0 && Time.realtimeSinceStartup < limit) yield return null;
            int before = done;
            p.Video.Pause();
            limit = Time.realtimeSinceStartup + 6f;
            while (done == 0 && Time.realtimeSinceStartup < limit) yield return null;
            int n = done;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, before);
            Assert.AreEqual(1, n);
        }

        [UnityTest]
        public IEnumerator Story_ShowsPictureAndCaption_ThenFinishes()
        {
            yield return new EnterPlayMode();
            var p = Begin(() => false);
            float limit = Time.realtimeSinceStartup + 15f;
            while (p.Caption.text == "" && done == 0 && Time.realtimeSinceStartup < limit) yield return null;
            string first = p.Caption.text;
            double at = p.Video.time;
            string expected = AssetDatabase.LoadAssetAtPath<StoryDefinition>(StoryContentTests.AssetPath).lines[0].text;
            p.Video.time = p.Video.length - 0.5;
            limit = Time.realtimeSinceStartup + 10f;
            while (done == 0 && Time.realtimeSinceStartup < limit) yield return null;
            yield return Realtime(0.3f);
            int n = done;
            yield return new ExitPlayMode();
            Assert.AreEqual(expected, first);
            Assert.AreEqual(1.0, at, 0.5);
            Assert.AreEqual(1, n, "cerita habis memuat lantai sekali");
        }
    }
}

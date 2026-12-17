using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Langkah uji: mencatat Play dan Complete, menunggu sejumlah detik nyata.
    [System.Serializable]
    public class RecordStep : CutsceneStep
    {
        public string name;
        public float seconds;
        public static readonly List<string> Log = new List<string>();

        public RecordStep(string name, float seconds = 0f) { this.name = name; this.seconds = seconds; }

        public override IEnumerator Play(CutsceneContext c)
        {
            Log.Add("play:" + name);
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime) yield return null;
            Log.Add("done:" + name);
        }

        public override void Complete(CutsceneContext c) => Log.Add("complete:" + name);
    }

    // M5b Task 3: pemutar cutscene berbasis data (spec M5b §9).
    public class CutscenePlayModeTests
    {
        static IEnumerator Realtime(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        static CutsceneDefinition Def(string id, params CutsceneStep[] steps)
        {
            var d = ScriptableObject.CreateInstance<CutsceneDefinition>();
            d.id = id;
            d.steps = new List<CutsceneStep>(steps);
            return d;
        }

        // Runner EditMode tidak menunggu Coroutine yang di-yield: tunggu sampai pemutar selesai.
        static IEnumerator RunToEnd(CutscenePlayer p, CutsceneDefinition d, CutsceneContext c)
        {
            p.StartCoroutine(p.Run(d, c));
            float end = Time.realtimeSinceStartup + 5f;
            while (CutscenePlayer.IsPlaying && Time.realtimeSinceStartup < end) yield return null;
        }

        static CutscenePlayer Player() => new GameObject("Cutscene").AddComponent<CutscenePlayer>();

        // Review akhir M5b: tembakan yang masih terbang tidak boleh membunuh pemain yang terkunci cutscene (penutup → FALLEN).
        [UnityTest]
        public IEnumerator Player_IgnoresHits_DuringCutscene()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(700f, 0f));
            var p = Player();
            yield return null;
            p.StartCoroutine(p.Run(Def("hit", new RecordStep("A", 3f)), new CutsceneContext()));
            yield return null;
            float before = player.Health.Current;
            player.TakeHit(new HitInfo(1f, Element.None, false, player.transform.position));
            float during = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.AreEqual(before, during, "kebal selama cutscene");
        }

        [SetUp] public void SetUp() { RecordStep.Log.Clear(); CutscenePlayer.ResetStatics(); }

        [UnityTest]
        public IEnumerator Runs_StepsInOrder()
        {
            yield return new EnterPlayMode();
            var p = Player();
            yield return RunToEnd(p, Def("a", new RecordStep("A"), new RecordStep("B", 0.1f), new RecordStep("C")), new CutsceneContext());
            var log = string.Join(",", RecordStep.Log);
            bool playing = CutscenePlayer.IsPlaying;
            yield return new ExitPlayMode();
            Assert.AreEqual("play:A,done:A,play:B,done:B,play:C,done:C", log);
            Assert.IsFalse(playing);
        }

        [UnityTest]
        public IEnumerator Skip_CompletesRemaining()
        {
            yield return new EnterPlayMode();
            var p = Player();
            p.StartCoroutine(p.Run(Def("b", new RecordStep("A"), new RecordStep("B", 10f), new RecordStep("C")), new CutsceneContext()));
            yield return Realtime(CutscenePlayer.SkipGuard + 0.1f);
            CutscenePlayer.SkipHeldOverride = true;
            yield return Realtime(CutscenePlayer.HoldToSkip + 0.2f);
            CutscenePlayer.SkipHeldOverride = null;
            var log = string.Join(",", RecordStep.Log);
            bool playing = CutscenePlayer.IsPlaying;
            yield return new ExitPlayMode();
            Assert.AreEqual("play:A,done:A,play:B,complete:B,complete:C", log);
            Assert.IsFalse(playing);
        }

        // M5c-2: cutscene peti dilewati dengan sekali tekan; cutscene lain tetap harus ditahan.
        static IEnumerator Tap()
        {
            CutscenePlayer.SkipHeldOverride = false;
            yield return Realtime(CutscenePlayer.SkipGuard + 0.1f);
            CutscenePlayer.TapOverride = true;
            yield return null;
            yield return null;
            CutscenePlayer.TapOverride = null;
            CutscenePlayer.SkipHeldOverride = null;
        }

        [UnityTest]
        public IEnumerator TapToSkip_OnePress_CompletesAllSteps()
        {
            yield return new EnterPlayMode();
            var p = Player();
            var def = Def("tap", new RecordStep("A", 10f), new RecordStep("B"));
            def.tapToSkip = true;
            CutscenePlayer.TapOverride = true; // tekanan pembuka peti sendiri: di dalam jeda pengaman
            p.StartCoroutine(p.Run(def, new CutsceneContext()));
            yield return null;
            yield return null;
            bool early = CutscenePlayer.IsPlaying;
            CutscenePlayer.TapOverride = false;
            string hint = p.SkipRoot.GetComponentInChildren<UnityEngine.UI.Text>(true).text;
            yield return Tap();
            var log = string.Join(",", RecordStep.Log);
            bool playing = CutscenePlayer.IsPlaying, skipped = p.Skipped;
            yield return new ExitPlayMode();
            Assert.IsTrue(early, "setengah detik pertama diabaikan");
            Assert.AreEqual("play:A,complete:A,complete:B", log);
            Assert.IsTrue(skipped);
            Assert.IsFalse(playing);
            Assert.AreEqual("PRESS TO SKIP", hint);
        }

        [UnityTest]
        public IEnumerator TapToSkip_Off_PressDoesNotSkip()
        {
            yield return new EnterPlayMode();
            var p = Player();
            p.StartCoroutine(p.Run(Def("notap", new RecordStep("A", 5f)), new CutsceneContext()));
            yield return Tap();
            bool playing = CutscenePlayer.IsPlaying;
            string hint = p.SkipRoot.GetComponentInChildren<UnityEngine.UI.Text>(true).text;
            yield return new ExitPlayMode();
            Assert.IsTrue(playing);
            Assert.AreEqual("HOLD TO SKIP", hint);
        }

        [UnityTest]
        public IEnumerator ActorShake_EndsUpright()
        {
            yield return new EnterPlayMode();
            var go = new GameObject("Shaken");
            var ctx = new CutsceneContext();
            ctx.Actors["a"] = go;
            var step = new ActorShakeStep { actor = "a", seconds = 0.3f, degrees = 8f };
            var play = step.Play(ctx);
            float most = 0f, end = Time.realtimeSinceStartup + 3f;
            while (play.MoveNext() && Time.realtimeSinceStartup < end)
            {
                most = Mathf.Max(most, Mathf.Abs(Mathf.DeltaAngle(0f, go.transform.eulerAngles.z)));
                yield return null;
            }
            float watched = go.transform.eulerAngles.z;
            go.transform.rotation = Quaternion.Euler(0f, 0f, 5f);
            step.Complete(ctx);
            float skipped = go.transform.eulerAngles.z;
            yield return new ExitPlayMode();
            Assert.Greater(most, 2f);
            Assert.AreEqual(0f, watched, 1e-3f);
            Assert.AreEqual(0f, skipped, 1e-3f);
        }

        // Review Focus 5: tombol yang ditahan sejak awal tidak langsung melewati cutscene.
        [UnityTest]
        public IEnumerator Skip_IgnoredDuringGuard()
        {
            yield return new EnterPlayMode();
            var p = Player();
            CutscenePlayer.SkipHeldOverride = true;
            p.StartCoroutine(p.Run(Def("c", new RecordStep("A", 3f)), new CutsceneContext()));
            yield return Realtime(CutscenePlayer.SkipGuard - 0.1f);
            CutscenePlayer.SkipHeldOverride = null;
            yield return Realtime(0.8f);
            bool playing = CutscenePlayer.IsPlaying;
            yield return new ExitPlayMode();
            Assert.IsTrue(playing);
        }

        [UnityTest]
        public IEnumerator Pause_HoldsPlayback()
        {
            yield return new EnterPlayMode();
            var menu = new GameObject("PauseMenu").AddComponent<PauseMenu>();
            var p = Player();
            p.StartCoroutine(p.Run(Def("d", new RecordStep("A", 0.3f)), new CutsceneContext()));
            yield return null;
            menu.Open();
            yield return Realtime(0.6f);
            bool doneWhilePaused = RecordStep.Log.Contains("done:A");
            menu.Close();
            yield return Realtime(0.5f);
            bool doneAfter = RecordStep.Log.Contains("done:A");
            yield return new ExitPlayMode();
            Assert.IsFalse(doneWhilePaused);
            Assert.IsTrue(doneAfter);
        }

        [UnityTest]
        public IEnumerator Watched_PlaysShortSteps()
        {
            yield return new EnterPlayMode();
            var p = Player();
            var def = Def("e", new RecordStep("Long"));
            def.shortSteps = new List<CutsceneStep> { new RecordStep("Short") };
            yield return RunToEnd(p, def, new CutsceneContext());
            RecordStep.Log.Clear();
            yield return RunToEnd(p, def, new CutsceneContext());
            var log = string.Join(",", RecordStep.Log);
            yield return new ExitPlayMode();
            Assert.AreEqual("play:Short,done:Short", log);
        }

        [UnityTest]
        public IEnumerator Clock_HeldWhilePlaying()
        {
            yield return new EnterPlayMode();
            var s = new GameObject("RunSession").AddComponent<RunSession>();
            var p = Player();
            p.StartCoroutine(p.Run(Def("f", new RecordStep("A", 0.3f)), new CutsceneContext()));
            yield return null;
            bool held = s.ClockHeld;
            yield return Realtime(0.5f);
            bool after = s.ClockHeld;
            yield return new ExitPlayMode();
            Assert.IsTrue(held);
            Assert.IsFalse(after);
        }

        // Review Focus 1: pemain tumbang di tengah cutscene → pemutar berhenti dan melepas semuanya.
        [UnityTest]
        public IEnumerator PlayerDeath_StopsAndReleases()
        {
            yield return new EnterPlayMode();
            var s = new GameObject("RunSession").AddComponent<RunSession>();
            var p = Player();
            p.StartCoroutine(p.Run(Def("g", new LetterboxStep { show = true, seconds = 0.1f }, new RecordStep("A", 5f), new RecordStep("B")), new CutsceneContext()));
            yield return Realtime(0.3f);
            bool shownBefore = p.LetterboxShown;
            s.Finish(false);
            yield return Realtime(0.2f);
            bool playing = CutscenePlayer.IsPlaying;
            bool shown = p.LetterboxShown;
            bool ranB = RecordStep.Log.Contains("play:B") || RecordStep.Log.Contains("complete:B");
            yield return new ExitPlayMode();
            Assert.IsTrue(shownBefore);
            Assert.IsFalse(playing);
            Assert.IsFalse(shown);
            Assert.IsFalse(ranB);
        }

        // Review Focus 5: skip di tengah tween cahaya meninggalkan nilai akhir.
        [UnityTest]
        public IEnumerator LightTween_SkipLeavesFinalValue()
        {
            yield return new EnterPlayMode();
            var light = new GameObject("L").AddComponent<Light2D>();
            light.intensity = 0.1f;
            var ctx = new CutsceneContext();
            ctx.Lights["global"] = light;
            var p = Player();
            p.StartCoroutine(p.Run(Def("h", new LightTweenStep { light = "global", intensity = 1.2f, color = Color.white, seconds = 10f }), ctx));
            yield return Realtime(CutscenePlayer.SkipGuard + 0.1f);
            CutscenePlayer.SkipHeldOverride = true;
            yield return Realtime(CutscenePlayer.HoldToSkip + 0.2f);
            CutscenePlayer.SkipHeldOverride = null;
            float v = light.intensity;
            yield return new ExitPlayMode();
            Assert.AreEqual(1.2f, v, 1e-4f);
        }

        [UnityTest]
        public IEnumerator Invoke_FiresEvenWhenSkipped()
        {
            yield return new EnterPlayMode();
            var ctx = new CutsceneContext();
            int fired = 0;
            ctx.Invoked += k => { if (k == "spawn") fired++; };
            var p = Player();
            p.StartCoroutine(p.Run(Def("i", new RecordStep("A", 10f), new InvokeStep { key = "spawn" }), ctx));
            yield return Realtime(CutscenePlayer.SkipGuard + 0.1f);
            CutscenePlayer.SkipHeldOverride = true;
            yield return Realtime(CutscenePlayer.HoldToSkip + 0.2f);
            CutscenePlayer.SkipHeldOverride = null;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, fired);
        }

        // Review Focus 2.
        // Semua langkah di dalamnya maju bersama, dan skip menyelesaikan semuanya.
        [Test]
        public void Parallel_RunsTogether_AndCompletesAll()
        {
            var ctx = new CutsceneContext();
            var play = new ParallelStep(new RecordStep("A", 0.01f), new RecordStep("B", 0.01f)).Play(ctx);
            play.MoveNext();
            CollectionAssert.AreEqual(new[] { "play:A", "play:B" }, RecordStep.Log.GetRange(0, 2));
            RecordStep.Log.Clear();
            new ParallelStep(new RecordStep("A"), new RecordStep("B")).Complete(ctx);
            CollectionAssert.AreEqual(new[] { "complete:A", "complete:B" }, RecordStep.Log);
        }

        static Rect Screen(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        // Keluhan user: kotak dialog dan tulisan skip terpotong bingkai, nama pembicara di luar kotak.
        [UnityTest]
        public IEnumerator LineBox_StaysInsideTheFrame()
        {
            yield return new EnterPlayMode();
            var p = Player();
            var face = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
            p.Letterbox = 1f;
            p.StartCoroutine(p.Run(Def("box", new LetterboxStep { seconds = 0f }, new RecordStep("A", 9f)), new CutsceneContext()));
            p.ShowLine("Guru", "Halo", face);
            yield return Realtime(0.7f); // lewat jeda pengaman: tulisan skip sudah tampil
            Canvas.ForceUpdateCanvases();
            Rect box = Screen(p.LineBox), tab = Screen(p.NameTab), skip = Screen(p.SkipRoot);
            var bar = Screen((RectTransform)p.LineBox.parent.Find("Bottom"));
            var canvas = Screen((RectTransform)p.LineBox.parent);
            bool skipShown = p.SkipRoot.gameObject.activeSelf;
            bool hasFace = p.Portrait == face;
            p.ShowLine("", "Halo");
            bool noFace = p.Portrait == null && !p.NameTab.gameObject.activeSelf;
            yield return new ExitPlayMode();
            Assert.GreaterOrEqual(box.yMin, bar.yMax, "kotak di atas bar bawah");
            Assert.IsTrue(tab.Overlaps(box) && tab.xMin > box.xMin && tab.xMax < box.xMax, "nama menempel di kotak");
            Assert.IsTrue(skipShown);
            Assert.IsTrue(skip.xMax <= canvas.xMax && skip.yMin >= bar.yMin && skip.yMax <= bar.yMax, "skip di dalam bar bawah");
            Assert.IsTrue(hasFace);
            Assert.IsTrue(noFace, "tanpa pembicara dan potret");
        }

        // Keluhan user: benda melingkar yang melayang kaku. Potongan harus berangkat satu per satu dan sampai di tujuan.
        [UnityTest]
        public IEnumerator Particles_FlowOneByOne()
        {
            yield return new EnterPlayMode();
            var prefab = new GameObject("Fx");
            for (int i = 0; i < 4; i++) new GameObject("P" + i).transform.SetParent(prefab.transform, false);
            var ctx = new CutsceneContext();
            ctx.Prefabs["fx"] = prefab;
            foreach (var (k, x) in new[] { ("a", 0f), ("b", 10f) })
            {
                ctx.Anchors[k] = new GameObject(k).transform;
                ctx.Anchors[k].position = new Vector3(x, 0f);
            }
            var play = new ParticlesStep { prefab = "fx", from = "a", to = "b", seconds = 0.6f }.Play(ctx);
            float spread = 0f, reach = 0f;
            float end = Time.realtimeSinceStartup + 5f;
            while (play.MoveNext() && Time.realtimeSinceStartup < end)
            {
                var live = GameObject.Find("Fx(Clone)").transform;
                spread = Mathf.Max(spread, live.GetChild(0).position.x - live.GetChild(3).position.x);
                reach = Mathf.Max(reach, live.GetChild(0).position.x);
                yield return null;
            }
            yield return null;
            bool gone = GameObject.Find("Fx(Clone)") == null;
            yield return new ExitPlayMode();
            Assert.Greater(spread, 2f, "tidak bergerak sebagai satu gugus kaku");
            Assert.Greater(reach, 9f, "sampai di tujuan");
            Assert.IsTrue(gone);
        }

        [Test]
        public void PlayAgain_KeepsWatched_TitleClearsIt()
        {
            CutscenePlayer.MarkWatched("x");
            SceneFlow.ResetRun();
            Assert.IsTrue(CutscenePlayer.Watched("x"), "main lagi: versi pendek");
            SceneFlow.ResetState();
            Assert.IsFalse(CutscenePlayer.Watched("x"), "kembali ke judul: versi penuh");
        }

        [Test]
        public void ResetStatics_ClearsWatched()
        {
            CutscenePlayer.MarkWatched("x");
            CutscenePlayer.ResetStatics();
            Assert.IsFalse(CutscenePlayer.Watched("x"));
            Assert.IsFalse(CutscenePlayer.IsPlaying);
        }
    }
}

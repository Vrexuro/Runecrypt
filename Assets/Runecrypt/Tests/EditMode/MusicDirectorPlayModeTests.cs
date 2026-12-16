using System.Collections;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using static Runecrypt.Tests.FloorDirectorPlayModeTests;

namespace Runecrypt.Tests
{
    // M5c-1 Task 5: pemutar musik berlapis (spec §5, §6). Klip uji senyap; yang diuji jadwal dan volume, bukan bunyinya.
    public class MusicDirectorPlayModeTests
    {
        static MusicTrack Track(string name, params MusicLayer[] layers)
        {
            var t = ScriptableObject.CreateInstance<MusicTrack>();
            t.name = name;
            foreach (var l in layers) l.clip = AudioClip.Create(name + "_" + l.name, 44100, 1, 44100, false);
            t.layers = layers;
            return t;
        }

        static MusicLayer L(string name, MusicRole role = MusicRole.Always, int variant = 0, int min = 0, int max = 99) =>
            new MusicLayer { name = name, role = role, variant = variant, minPhase = min, maxPhase = max };

        static MusicTrack Crypt() => Track("crypt", L("a", MusicRole.Explore), L("b", MusicRole.Explore, 1), L("drums", MusicRole.Drums), L("strings", MusicRole.Strings));
        static MusicTrack BossTrack() => Track("boss", L("base"), L("theme", max: 0), L("heart", min: 1));

        static MusicDirector MakeDirector(bool title = false)
        {
            GameAudio.MusicLevel = 10;
            var go = new GameObject("Music");
            go.SetActive(false);
            var m = go.AddComponent<MusicDirector>();
            m.Configure(Track("title", L("main")), Crypt(), Track("dawn", L("main")), Track("fallen", L("main")), title);
            go.SetActive(true);
            return m;
        }

        static IEnumerator Real(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        [SetUp] public void Save() => SessionState.SetInt("test.volume.music", PlayerPrefs.GetInt("volume.music", -1));
        [TearDown] public void Restore()
        {
            int v = SessionState.GetInt("test.volume.music", -1);
            if (v < 0) PlayerPrefs.DeleteKey("volume.music"); else PlayerPrefs.SetInt("volume.music", v);
            GameAudio.Reload();
        }

        [UnityTest] public IEnumerator Layers_StartTogether()
        {
            yield return new EnterPlayMode();
            var m = MakeDirector();
            yield return null;
            string playing = m.Playing != null ? m.Playing.name : null;
            var clips = m.Sources.Select(s => s.clip.name).ToArray();
            bool loop = m.Sources.All(s => s.loop), started = m.Sources.All(s => s.isPlaying);
            double at = m.ScheduledAt, now = AudioSettings.dspTime;
            yield return new ExitPlayMode();
            Assert.AreEqual("crypt", playing);
            CollectionAssert.AreEqual(new[] { "crypt_a", "crypt_b", "crypt_drums", "crypt_strings" }, clips);
            Assert.IsTrue(loop);
            Assert.IsTrue(started, "PlayScheduled pada semua sumber, termasuk yang masih senyap");
            Assert.Greater(at, now - 1.0);
        }

        [UnityTest] public IEnumerator Combat_DoesNotRestartCrypt_AndWorksAtTimeScaleZero()
        {
            yield return new EnterPlayMode();
            var m = MakeDirector();
            yield return null;
            double at = m.ScheduledAt;
            Time.timeScale = 0f;
            m.State.locked = true;
            m.State.wave = 1;
            yield return Until(() => m.Sources[2].volume > 0.99f, 4f);
            float drums = m.Sources[2].volume, strings = m.Sources[3].volume;
            bool same = m.ScheduledAt == at;
            Time.timeScale = 1f;
            yield return new ExitPlayMode();
            Assert.Greater(drums, 0.99f, "gendang naik walau timeScale 0");
            Assert.AreEqual(0f, strings);
            Assert.IsTrue(same, "lagu tidak mulai ulang");
        }

        // Boss muncul ±1,15 dtk setelah masuk arena; musik harus sudah habis jauh sebelum itu.
        [UnityTest] public IEnumerator Arena_IsSilentWellBeforeBossSpawns()
        {
            yield return new EnterPlayMode();
            var m = MakeDirector();
            yield return Until(() => m.Sources.Count > 0 && m.Sources[0].volume > 0.99f, 4f);
            float before = m.Sources[0].volume;
            m.State.arena = true;
            yield return Real(0.75f);
            float after = m.GetComponents<AudioSource>().Sum(s => s.volume);
            yield return new ExitPlayMode();
            Assert.Greater(before, 0.99f);
            Assert.AreEqual(0f, after);
        }

        // [RF 3]
        [UnityTest] public IEnumerator BossPhase_WhilePaused_ResumesNewPhase()
        {
            yield return new EnterPlayMode();
            var m = MakeDirector();
            m.BossTrack = BossTrack();
            m.State.bossActive = true;
            yield return Until(() => m.Playing != null && m.Playing.name == "boss" && m.Sources[1].volume > 0.99f, 4f);
            float themeBefore = m.Sources[1].volume;
            m.State.paused = true;
            yield return Until(() => m.Sources[0].volume < 0.41f, 3f);
            float paused = m.Sources[0].volume;
            m.State.bossPhase = 1;
            yield return Real(0.2f);
            m.State.paused = false;
            yield return Until(() => m.Sources[2].volume > 0.99f && m.Sources[1].volume < 0.01f, 5f);
            float theme = m.Sources[1].volume, heart = m.Sources[2].volume, basis = m.Sources[0].volume;
            yield return new ExitPlayMode();
            Assert.Greater(themeBefore, 0.99f);
            Assert.AreEqual(0.4f, paused, 0.02f);
            Assert.Less(theme, 0.01f, "tema hilang");
            Assert.Greater(heart, 0.99f);
            Assert.Greater(basis, 0.99f, "volume penuh kembali");
        }

        // [RF 1] Unity menghentikan semua sumber saat perangkat audio berganti.
        [UnityTest] public IEnumerator AudioReset_RestartsSameTrack()
        {
            yield return new EnterPlayMode();
            var m = MakeDirector();
            yield return Until(() => m.Sources.Count > 0 && m.Sources[0].volume > 0.99f, 4f);
            foreach (var s in m.Sources) s.Stop();
            m.Restart();
            string playing = m.Playing.name;
            bool all = m.Sources.All(s => s.isPlaying);
            float volume = m.Sources[0].volume;
            yield return new ExitPlayMode();
            Assert.AreEqual("crypt", playing);
            Assert.IsTrue(all);
            Assert.Greater(volume, 0.99f);
        }

        // [RF 2] keluar di tengah boss lalu mulai lagi.
        [UnityTest] public IEnumerator DestroyMidBoss_LeavesNothingBehind()
        {
            yield return new EnterPlayMode();
            new GameObject("Feedback").AddComponent<FeedbackPlayer>();
            var big = ScriptableObject.CreateInstance<FeedbackProfile>();
            big.duck = 0.5f;
            var m = MakeDirector();
            m.BossTrack = BossTrack();
            m.State.bossActive = true;
            yield return Until(() => m.Playing != null && m.Playing.name == "boss", 2f);
            FeedbackPlayer.Play(big, Vector2.zero);
            Object.Destroy(m.gameObject);
            yield return null;
            FeedbackPlayer.Play(big, Vector2.zero); // tidak boleh memanggil director yang sudah hancur
            RoomEvents.RaiseStarted();
            int sources = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Count(s => s.clip != null);
            var next = MakeDirector();
            yield return null;
            string playing = next.Playing.name;
            float duck = next.Duck;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, sources, "tidak ada musik tersisa");
            Assert.AreEqual("crypt", playing);
            Assert.AreEqual(1f, duck);
        }

        [UnityTest] public IEnumerator NoTracks_NoErrors()
        {
            yield return new EnterPlayMode();
            var m = new GameObject("Music").AddComponent<MusicDirector>();
            yield return null;
            m.State.bossActive = true;
            yield return null;
            m.State.dead = true;
            yield return null;
            int n = m.Sources.Count;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, n);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator Ducked_LowersThenRecovers()
        {
            yield return new EnterPlayMode();
            new GameObject("Feedback").AddComponent<FeedbackPlayer>();
            var big = ScriptableObject.CreateInstance<FeedbackProfile>();
            big.duck = 0.5f;
            var m = MakeDirector();
            yield return null;
            FeedbackPlayer.Play(big, Vector2.zero);
            float low = m.Duck;
            yield return Until(() => m.Duck >= 1f, 2f);
            float back = m.Duck;
            yield return new ExitPlayMode();
            Assert.AreEqual(0.5f, low, 1e-4f);
            Assert.AreEqual(1f, back);
        }

        [UnityTest] public IEnumerator Fallen_PlaysOnce_AtFullVolumeWhilePaused()
        {
            yield return new EnterPlayMode();
            var m = MakeDirector();
            yield return null;
            m.State.dead = true;
            m.State.paused = true;
            yield return null;
            yield return null;
            string playing = m.Playing.name;
            double wait = m.ScheduledAt - AudioSettings.dspTime;
            yield return new ExitPlayMode();
            Assert.AreEqual("fallen", playing);
            Assert.Greater(wait, 0.1, "jeda sunyi sebelum Padam");
        }

        // Keadaan dibaca dari lantai sungguhan.
        [UnityTest] public IEnumerator Floor_DrivesState_ThroughRun()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            var m = MakeDirector();
            yield return null;
            bool calm = !m.State.locked && !m.State.arena;
            var room = FirstOf(d, RoomKind.Enemy);
            d.EnterRoom(room, DoorSide.Up);
            yield return Until(() => d.Current == room && !d.Transitioning);
            yield return null;
            bool locked = m.State.locked && !m.State.arena;
            yield return ClearCurrent(d);
            yield return null;
            bool released = !m.State.locked;
            int variantBefore = m.State.variant;
            for (int i = 0; i < 4; i++) d.Progress.MarkCleared();
            yield return null;
            int variantSameRoom = m.State.variant;
            yield return new ExitPlayMode();
            Assert.IsTrue(calm, "ruang awal tenang");
            Assert.IsTrue(locked, "terkunci saat bertarung");
            Assert.IsTrue(released);
            Assert.AreEqual(variantBefore, variantSameRoom, "variasi hanya berganti saat pindah ruangan");
        }

        [UnityTest] public IEnumerator MiniBoss_SilenceThenTrack_ThenQuietAgain()
        {
            yield return new EnterPlayMode();
            var boss = MiniTemplate();
            var def = boss.Definition;
            def.music = BossTrack();
            var d = Make(configure: f => f.ConfigureFinalBoss(boss));
            yield return null;
            var m = MakeDirector();
            d.EnterRoom(d.Layout.Boss, DoorSide.Up);
            yield return Until(() => d.Current == d.Layout.Boss);
            yield return null;
            bool silent = m.State.arena && m.Playing == null;
            yield return Until(() => d.ActiveMiniBoss != null && !d.ActiveMiniBoss.InIntro, 6f);
            yield return null;
            string during = m.Playing != null ? m.Playing.name : null;
            Kill(d.ActiveMiniBoss.Enemy);
            yield return Until(() => RunSession.Current.PemadamDown, 3f);
            yield return null;
            bool aftermath = m.State.aftermath && !m.State.bossActive;
            yield return new ExitPlayMode();
            Assert.IsTrue(silent, "sunyi sebelum boss muncul");
            Assert.AreEqual("boss", during);
            Assert.IsTrue(aftermath);
        }

        [UnityTest] public IEnumerator Title_PlaysTitleTrack()
        {
            yield return new EnterPlayMode();
            var m = MakeDirector(title: true);
            yield return null;
            string playing = m.Playing.name;
            yield return new ExitPlayMode();
            Assert.AreEqual("title", playing);
        }
    }
}

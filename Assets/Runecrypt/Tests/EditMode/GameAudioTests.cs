using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5c-1 Task 3: volume musik dan SFX (spec §6, §7).
    public class GameAudioTests
    {
        static readonly string[] Keys = { "volume.music", "volume.sfx" };

        // Disimpan di SessionState, bukan field: EnterPlayMode memuat ulang domain.
        [SetUp] public void Save()
        {
            foreach (var k in Keys) UnityEditor.SessionState.SetInt("test." + k, PlayerPrefs.GetInt(k, -1));
        }

        [TearDown] public void Restore()
        {
            foreach (var k in Keys)
            {
                int v = UnityEditor.SessionState.GetInt("test." + k, -1);
                if (v < 0) PlayerPrefs.DeleteKey(k); else PlayerPrefs.SetInt(k, v);
            }
            GameAudio.Reload();
        }

        [TestCase(0, 0f)] [TestCase(5, 0.25f)] [TestCase(10, 1f)]
        public void Gain_IsSquared(int step, float gain) => Assert.AreEqual(gain, VolumeScale.Gain(step), 1e-4f);

        [Test] public void Default_IsEight()
        {
            foreach (var k in Keys) PlayerPrefs.DeleteKey(k);
            GameAudio.Reload();
            Assert.AreEqual(8, GameAudio.MusicLevel);
            Assert.AreEqual(8, GameAudio.SfxLevel);
        }

        // [RF 5] nilai tersimpan yang rusak dijepit.
        [TestCase(900, 10)] [TestCase(-4, 0)]
        public void CorruptPrefs_AreClamped(int stored, int expected)
        {
            foreach (var k in Keys) PlayerPrefs.SetInt(k, stored);
            GameAudio.Reload();
            Assert.AreEqual(expected, GameAudio.MusicLevel);
            Assert.AreEqual(expected, GameAudio.SfxLevel);
        }

        [Test] public void Setter_SavesAndNotifies()
        {
            int calls = 0;
            void Count() => calls++;
            GameAudio.Changed += Count;
            GameAudio.MusicLevel = 3;
            GameAudio.Changed -= Count;
            GameAudio.Reload();
            Assert.AreEqual(3, GameAudio.MusicLevel);
            Assert.AreEqual(1, calls);
        }

        // [RF 4] bunyi penting tidak dicuri keramaian.
        [Test] public void ImportantVoice_NotStolenByCrowd()
        {
            var v = new VoiceLimiter(4, 4);
            int hurt = v.Acquire(1, 0f, 5f, important: true);
            for (int i = 0; i < 12; i++) Assert.AreNotEqual(hurt, v.Acquire(10 + i, 0.1f + i * 0.1f, 5f));
        }

        [Test] public void AllImportant_CrowdIsSkipped()
        {
            var v = new VoiceLimiter(2, 4);
            v.Acquire(1, 0f, 5f, important: true);
            v.Acquire(2, 0.1f, 5f, important: true);
            Assert.AreEqual(-1, v.Acquire(3, 0.2f, 5f));
            Assert.AreEqual(0, v.Acquire(4, 0.3f, 5f, important: true), "bunyi penting boleh mencuri yang tertua");
        }

        [Test] public void Important_StealsOrdinaryFirst()
        {
            var v = new VoiceLimiter(2, 4);
            v.Acquire(1, 0f, 5f, important: true);
            v.Acquire(2, 0.1f, 5f);
            Assert.AreEqual(1, v.Acquire(3, 0.2f, 5f, important: true));
        }

        [UnityTest] public IEnumerator SfxLevel_ReachesEverySource()
        {
            yield return new EnterPlayMode();
            GameAudio.SfxLevel = 10;
            var clip = AudioClip.Create("t", 44100, 1, 44100, false);
            var go = new GameObject("Feedback");
            go.AddComponent<SfxPlayer>();
            go.AddComponent<FeedbackPlayer>();
            var amb = new GameObject("Amb").AddComponent<AudioSource>();
            amb.volume = 0.5f;
            amb.gameObject.AddComponent<ScaledAudioSource>();
            yield return null;
            float full = amb.volume;
            GameAudio.SfxLevel = 5;
            float quarter = amb.volume;
            GameAudio.SfxLevel = 0;
            float mute = amb.volume;
            FeedbackPlayer.PlayClip(clip, 1f);
            float loudest = 0f;
            bool playing = false;
            foreach (var s in go.GetComponents<AudioSource>()) if (s.clip == clip) { playing = true; loudest = Mathf.Max(loudest, s.volume); }
            yield return new ExitPlayMode();
            Assert.AreEqual(0.5f, full, 1e-4f);
            Assert.AreEqual(0.125f, quarter, 1e-4f);
            Assert.AreEqual(0f, mute);
            Assert.IsTrue(playing, "PlayClip lewat SfxPlayer");
            Assert.AreEqual(0f, loudest);
        }

        [UnityTest] public IEnumerator Ducked_RaisedOnlyForDuckingProfiles()
        {
            yield return new EnterPlayMode();
            var go = new GameObject("Feedback");
            go.AddComponent<SfxPlayer>();
            go.AddComponent<FeedbackPlayer>();
            float got = -1f;
            int calls = 0;
            void On(float d) { got = d; calls++; }
            FeedbackPlayer.Ducked += On;
            var p = ScriptableObject.CreateInstance<FeedbackProfile>();
            FeedbackPlayer.Play(p, Vector2.zero);
            p.duck = 0.5f;
            FeedbackPlayer.Play(p, Vector2.zero);
            FeedbackPlayer.Ducked -= On;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, calls);
            Assert.AreEqual(0.5f, got);
        }

        [Test] public void PlayClip_WithoutPlayer_IsSafe() => Assert.DoesNotThrow(() => FeedbackPlayer.PlayClip(null, 1f));
    }
}

using NUnit.Framework;
using Runecrypt.Core;

namespace Runecrypt.Tests
{
    // M5c-1 Task 4: kapan musik berubah (spec §5).
    public class MusicScoreTests
    {
        static void AssertPick(MusicState s, MusicSlot slot, float gain, float fade, float delay)
        {
            var p = MusicScore.Pick(s);
            Assert.AreEqual(slot, p.slot);
            Assert.AreEqual(gain, p.gain, 1e-4f, "gain");
            Assert.AreEqual(fade, p.fadeOut, 1e-4f, "fadeOut");
            Assert.AreEqual(delay, p.delay, 1e-4f, "delay");
        }

        [Test] public void Default_IsCrypt() => AssertPick(new MusicState(), MusicSlot.Crypt, 1f, 1.5f, 0f);
        [Test] public void Title() => AssertPick(new MusicState { title = true }, MusicSlot.Title, 1f, 1f, 0f);
        [Test] public void TitleStory_IsSilent() => AssertPick(new MusicState { title = true, story = true }, MusicSlot.Silence, 0f, 1f, 0f);
        [Test] public void Arena_IsSilent() => AssertPick(new MusicState { arena = true }, MusicSlot.Silence, 0f, 0.4f, 0f);
        [Test] public void Deepest_IsSilent() => AssertPick(new MusicState { deepest = true, aftermath = true }, MusicSlot.Silence, 0f, 0.4f, 0f);
        [Test] public void BossActive_BeatsArena() => AssertPick(new MusicState { arena = true, bossActive = true }, MusicSlot.Boss, 1f, 0.5f, 0f);
        [Test] public void Aftermath_IsQuietCrypt() => AssertPick(new MusicState { aftermath = true }, MusicSlot.Crypt, 0.6f, 1f, 2f);
        [Test] public void Won_BeatsDeepest() => AssertPick(new MusicState { won = true, deepest = true }, MusicSlot.Dawn, 1f, 0.5f, 1.5f);
        [Test] public void DeadBeatsBossAndPause() => AssertPick(new MusicState { dead = true, bossActive = true, paused = true }, MusicSlot.Fallen, 1f, 0.3f, 0.3f);
        [Test] public void Pause_ScalesWithoutChangingSlot() => AssertPick(new MusicState { bossActive = true, paused = true }, MusicSlot.Boss, 0.4f, 0.5f, 0f);

        static MusicLayer L(MusicRole role, int variant = 0) => new MusicLayer { role = role, variant = variant, volume = 0.8f };

        [Test] public void Crypt_ExploreOnly_WhenUnlocked()
        {
            var s = new MusicState { variant = 1, wave = 3 };
            Assert.AreEqual(0f, MusicScore.Layer(L(MusicRole.Drums), s));
            Assert.AreEqual(0f, MusicScore.Layer(L(MusicRole.Strings), s));
            Assert.AreEqual(0.8f, MusicScore.Layer(L(MusicRole.Explore, 1), s));
            Assert.AreEqual(0f, MusicScore.Layer(L(MusicRole.Explore, 0), s));
            Assert.AreEqual(0.8f, MusicScore.Layer(L(MusicRole.Always), s));
        }

        [TestCase(0)] [TestCase(1)]
        public void Crypt_FirstWave_DrumsOnly(int wave)
        {
            var s = new MusicState { locked = true, wave = wave };
            Assert.AreEqual(0.8f, MusicScore.Layer(L(MusicRole.Drums), s));
            Assert.AreEqual(0f, MusicScore.Layer(L(MusicRole.Strings), s));
        }

        [Test] public void Crypt_SecondWave_AddsStrings()
        {
            var s = new MusicState { locked = true, wave = 2 };
            Assert.AreEqual(0.8f, MusicScore.Layer(L(MusicRole.Drums), s));
            Assert.AreEqual(0.8f, MusicScore.Layer(L(MusicRole.Strings), s));
        }

        [Test] public void BossLayer_RespectsPhaseRange()
        {
            var l = new MusicLayer { volume = 1f, minPhase = 0, maxPhase = 1 };
            Assert.AreEqual(1f, MusicScore.Layer(l, new MusicState { bossPhase = 0 }));
            Assert.AreEqual(1f, MusicScore.Layer(l, new MusicState { bossPhase = 1 }));
            Assert.AreEqual(0f, MusicScore.Layer(l, new MusicState { bossPhase = 2 }));
        }

        [TestCase(0, 0)] [TestCase(3, 0)] [TestCase(4, 1)] [TestCase(8, 2)] [TestCase(12, 0)]
        public void Variant_EveryFourRooms(int cleared, int v) => Assert.AreEqual(v, MusicScore.VariantFor(cleared));

        [Test] public void Fades_CombatInFast_OutSlow()
        {
            Assert.AreEqual(0.6f, MusicScore.FadeSeconds(MusicRole.Drums, true));
            Assert.AreEqual(0.6f, MusicScore.FadeSeconds(MusicRole.Strings, true));
            Assert.AreEqual(3f, MusicScore.FadeSeconds(MusicRole.Drums, false));
            Assert.AreEqual(1.5f, MusicScore.FadeSeconds(MusicRole.Explore, true));
            Assert.AreEqual(1.5f, MusicScore.FadeSeconds(MusicRole.Always, false));
        }
    }
}

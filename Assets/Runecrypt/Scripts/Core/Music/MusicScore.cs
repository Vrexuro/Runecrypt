namespace Runecrypt.Core
{
    public enum MusicSlot { Silence, Title, Crypt, Boss, Dawn, Fallen }

    public class MusicState
    {
        public bool title, story, dead, won, paused, locked, arena, aftermath, deepest, bossActive;
        public int wave, bossPhase, variant;
    }

    public struct MusicPick
    {
        public MusicSlot slot;
        public float gain, fadeOut, delay; // fadeOut: lagu sebelumnya menghilang; delay: sunyi sebelum lagu ini mulai

        public MusicPick(MusicSlot slot, float gain, float fadeOut, float delay = 0f)
        {
            this.slot = slot; this.gain = gain; this.fadeOut = fadeOut; this.delay = delay;
        }
    }

    // Semua aturan "kapan musik berubah" (tabel spec M5c-1 §5), tanpa Unity berjalan.
    public static class MusicScore
    {
        public const int Variants = 3;
        const int RoomsPerVariant = 4;
        const float PausedGain = 0.4f;

        public static int VariantFor(int cleared) => cleared / RoomsPerVariant % Variants;

        public static MusicPick Pick(MusicState s)
        {
            if (s.dead) return new MusicPick(MusicSlot.Fallen, 1f, 0.3f, 0.3f); // tumbang juga menyalakan jeda; jangan diredam
            var p = Playing(s);
            if (s.paused) p.gain *= PausedGain;
            return p;
        }

        static MusicPick Playing(MusicState s)
        {
            if (s.won) return new MusicPick(MusicSlot.Dawn, 1f, 0.5f, 1.5f);
            if (s.bossActive) return new MusicPick(MusicSlot.Boss, 1f, 0.5f);
            if (s.deepest || s.arena) return new MusicPick(MusicSlot.Silence, 0f, 0.4f); // sunyi sebelum boss = tanda bahaya; boss muncul ±1,15 dtk setelah masuk
            if (s.aftermath) return new MusicPick(MusicSlot.Crypt, 0.6f, 1f, 2f);
            if (s.story) return new MusicPick(MusicSlot.Silence, 0f, 1f); // cerita membawa musiknya sendiri
            if (s.title) return new MusicPick(MusicSlot.Title, 1f, 1f);
            return new MusicPick(MusicSlot.Crypt, 1f, 1.5f);
        }

        public static float Layer(MusicLayer l, MusicState s)
        {
            bool on = s.bossPhase >= l.minPhase && s.bossPhase <= l.maxPhase;
            switch (l.role)
            {
                case MusicRole.Explore: on &= l.variant == s.variant; break;
                case MusicRole.Drums: on &= s.locked; break;
                case MusicRole.Strings: on &= s.locked && s.wave >= 2; break;
            }
            return on ? l.volume : 0f;
        }

        public static float FadeSeconds(MusicRole role, bool rising) =>
            role == MusicRole.Drums || role == MusicRole.Strings ? (rising ? 0.6f : 3f) : 1.5f;
    }
}

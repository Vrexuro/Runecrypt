using System.Collections.Generic;

namespace Runecrypt.Core
{
    public enum CenterKind { Room, Wave, Cleared }

    // Antrean elemen tengah atas (spec HUD Inggris §7, §11.6): satu tampil dalam satu waktu.
    // Yang baru menunggu; yang lama dipercepat keluar (0,2 dtk) setelah tampil minimal 0,6 dtk. CLEARED langsung menggantikan WAVE.
    public class CenterQueue
    {
        public const float FadeIn = 0.25f, FadeOut = 0.35f, CutFade = 0.2f, MinShown = 0.6f;

        readonly Queue<CenterKind> waiting = new Queue<CenterKind>();
        float t, outStart, outLength;
        bool cut;

        public CenterKind? Current { get; private set; }
        public float Alpha { get; private set; }
        // Naik setiap kali elemen baru mulai tampil: dua kartu ruangan berturut-turut sama jenisnya tetapi beda isi.
        public int Serial { get; private set; }

        public static float Hold(CenterKind k) => k == CenterKind.Room ? 1.6f : k == CenterKind.Wave ? 1.4f : 1.2f;

        public void Push(CenterKind k)
        {
            if (k == CenterKind.Cleared)
            {
                // gelombang yang tertunda tidak relevan lagi setelah ruangan bersih
                var keep = new List<CenterKind>(waiting);
                waiting.Clear();
                foreach (var w in keep) if (w != CenterKind.Wave) waiting.Enqueue(w);
                if (Current == CenterKind.Wave) { Start(k); return; }
            }
            if (Current == null) { Start(k); return; }
            waiting.Enqueue(k);
        }

        public void Tick(float dt)
        {
            if (Current == null) return;
            t += dt;
            if (!cut && waiting.Count > 0)
            {
                float at = System.Math.Max(t, MinShown);
                if (at < outStart) { outStart = at; outLength = CutFade; cut = true; }
            }
            if (t >= outStart + outLength)
            {
                if (waiting.Count > 0) Start(waiting.Dequeue());
                else { Current = null; Alpha = 0f; }
                return;
            }
            Alpha = t < FadeIn ? t / FadeIn : t < outStart ? 1f : 1f - (t - outStart) / outLength;
        }

        void Start(CenterKind k)
        {
            Current = k;
            Serial++;
            t = 0f;
            cut = false;
            outStart = FadeIn + Hold(k);
            outLength = FadeOut;
            Alpha = 0f;
        }
    }
}

using UnityEngine;

namespace Runecrypt.Core
{
    public enum BlinkPhase { Drift, Telegraph, Strike, Recover }

    // Siklus Jubah Guntur (GDD §6.1, rencana M3b Task 4): mendekat pelan, teleport lalu telegraph 0,6 dtk
    // (arah dikunci), kilatan, jeda, ulang. Tick memberi tahu saat masuk Telegraph dan Strike, satu per panggilan,
    // supaya frame yang panjang tidak melewatkan teleport.
    public class BlinkCycle
    {
        readonly float[] durations;
        float phaseStart;

        public BlinkPhase Phase { get; private set; }

        public BlinkCycle(float drift, float telegraph, float strike, float recover)
        {
            const float Min = 0.01f; // durasi 0 dari Inspector akan membuat Tick berputar tanpa akhir
            durations = new[] { Mathf.Max(Min, drift), Mathf.Max(Min, telegraph), Mathf.Max(Min, strike), Mathf.Max(Min, recover) };
        }

        public bool Tick(float now, out BlinkPhase entered)
        {
            while (now >= phaseStart + durations[(int)Phase])
            {
                phaseStart += durations[(int)Phase];
                Phase = (BlinkPhase)(((int)Phase + 1) % durations.Length);
                if (Phase == BlinkPhase.Telegraph || Phase == BlinkPhase.Strike)
                {
                    entered = Phase;
                    return true;
                }
            }
            entered = Phase;
            return false;
        }

        // Saat stun, buta, atau baru muncul: mulai lagi dari mendekat.
        public void Reset(float now)
        {
            Phase = BlinkPhase.Drift;
            phaseStart = now;
        }
    }
}

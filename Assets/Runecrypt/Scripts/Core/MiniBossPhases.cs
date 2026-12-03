using System.Collections.Generic;

namespace Runecrypt.Core
{
    // Fase mini boss dari rasio HP (spec M4c §5.2). Batas menurun; rasio <= batas berarti sudah lewat.
    // Satu pukulan besar bisa melewati beberapa batas: semua fase yang dilewati dikembalikan berurutan.
    public class MiniBossPhases
    {
        readonly float[] thresholds;

        public MiniBossPhases(float[] thresholds) { this.thresholds = thresholds ?? new float[0]; }

        public int Phase { get; private set; }
        public int Count => thresholds.Length + 1;

        public List<int> Advance(float hpRatio)
        {
            var entered = new List<int>();
            while (Phase < thresholds.Length && hpRatio <= thresholds[Phase])
                entered.Add(++Phase);
            return entered;
        }
    }
}

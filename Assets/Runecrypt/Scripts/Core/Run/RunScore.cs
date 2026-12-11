using System;

namespace Runecrypt.Core
{
    // Skor run (GDD §4, spec M5a §7). Bonus Keluar Makam menyusul di M5b.
    public static class RunScore
    {
        public const int TimeBonusLimit = 1500; // detik; run ±20 menit (keputusan Claude)

        public static int Compute(int depth, int kills, float secondsToBoss, bool won)
        {
            int bonus = won ? Math.Max(0, TimeBonusLimit - (int)Math.Floor(secondsToBoss)) : 0;
            return depth * 1000 + kills * 10 + bonus;
        }
    }
}

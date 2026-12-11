using System;

namespace Runecrypt.Core
{
    // Skor run (spec M5b §11): kemajuan ruangan, Sang Pemadam, kemenangan atas sang guru, musuh, dan bonus waktu saat menang.
    public static class RunScore
    {
        public const int TimeBonusLimit = 1500; // detik; run ±20 menit (keputusan Claude)
        public const int MaxRooms = 10;

        public static int Compute(int roomsCleared, bool pemadamDown, int kills, float seconds, bool won)
        {
            int score = Math.Min(roomsCleared, MaxRooms) * 100 + (pemadamDown ? 500 : 0) + kills * 10;
            if (won) score += 1000 + Math.Max(0, TimeBonusLimit - (int)Math.Floor(seconds));
            return score;
        }
    }
}

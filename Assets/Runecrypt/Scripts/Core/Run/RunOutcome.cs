using System;

namespace Runecrypt.Core
{
    // Kolom RESULT di layar akhir dan leaderboard (spec M5b §11).
    public static class RunOutcome
    {
        public static string Text(bool won, bool reachedBoss, int roomsCleared)
        {
            if (won) return "CLEAR";
            if (reachedBoss) return "BOSS";
            return "ROOM " + Math.Min(roomsCleared + 1, RunScore.MaxRooms);
        }
    }
}

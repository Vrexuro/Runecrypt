using UnityEngine;

namespace Runecrypt.Core
{
    // Titik teleport Jubah Guntur (rencana M3b Task 4). Tanpa acak: kiri dan kanan tegak lurus arah ke pemain
    // (urutannya dibalik lewat flip supaya Jubah bergantian sisi), lalu sisi Jubah sendiri, lalu belakang pemain.
    // Semuanya sejauh `distance` dari pemain. Pemanggil memilih kandidat pertama yang bebas.
    public static class BlinkTarget
    {
        public static Vector2[] Candidates(Vector2 player, Vector2 self, float distance, bool flip)
        {
            Vector2 away = self - player;
            away = away.sqrMagnitude > 1e-6f ? away.normalized : Vector2.right;
            Vector2 side = new Vector2(-away.y, away.x);
            Vector2 a = player + side * distance, b = player - side * distance;
            return new[] { flip ? b : a, flip ? a : b, player + away * distance, player - away * distance };
        }
    }
}

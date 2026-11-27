using System.Collections.Generic;
using UnityEngine;

namespace Runecrypt.Core
{
    // Naga Timur (spec Efek Skill §5.4): musuh terang terdekat dalam litRange lebih dulu; kalau tidak ada,
    // musuh gelap terdekat tanpa batas jarak (keputusan user 27 Nov, pengecualian GDD §5.5 aturan 2).
    // Musuh yang "resting" (baru digigit) dilewati.
    public static class DragonTargeting
    {
        public static int Pick(Vector2 from, IReadOnlyList<Vector2> points, IReadOnlyList<bool> lit, IReadOnlyList<bool> resting, float litRange)
        {
            int bestLit = -1, bestAny = -1;
            float litSq = litRange * litRange, anySq = float.MaxValue;
            for (int i = 0; i < points.Count; i++)
            {
                if (resting[i]) continue;
                float sq = (points[i] - from).sqrMagnitude;
                if (lit[i] && sq <= litSq) { litSq = sq; bestLit = i; }
                if (sq < anySq) { anySq = sq; bestAny = i; }
            }
            return bestLit >= 0 ? bestLit : bestAny;
        }
    }
}

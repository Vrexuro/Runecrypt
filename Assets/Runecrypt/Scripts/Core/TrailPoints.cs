using UnityEngine;

namespace Runecrypt.Core
{
    // Titik rata di antara dua ujung, tanpa ujungnya sendiri (jejak dash Sayap Jelaga, spec M4b-2a §5):
    // ujung akhir bisa menempel dinding, jadi petak tidak pernah jatuh di dalam tembok.
    public static class TrailPoints
    {
        public static Vector2[] Along(Vector2 start, Vector2 end, int count)
        {
            var points = new Vector2[count];
            for (int i = 0; i < count; i++) points[i] = Vector2.Lerp(start, end, (i + 1f) / (count + 1f));
            return points;
        }
    }
}

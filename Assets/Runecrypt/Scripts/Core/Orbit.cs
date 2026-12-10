using UnityEngine;

namespace Runecrypt.Core
{
    // Posisi benda yang mengorbit (Tengkorak Pijar, spec M4b-2a §5): mulai di kanan, berputar berlawanan jarum jam.
    public static class Orbit
    {
        public static Vector2 Offset(float time, float radius, float period)
        {
            float a = 2f * Mathf.PI * time / period;
            return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
        }
    }
}

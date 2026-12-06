namespace Runecrypt.Core
{
    // Busur Arang (spec §5.3): damage naik linear dari min (tanpa isi) ke max (isi penuh).
    // M3s2 (spec Efek Skill §5.4): Tembakan Sempurna = max x pengali bila dilepas dalam jendela setelah penuh.
    public static class ChargeShot
    {
        public static float Damage(float held, float min = 4f, float max = 12f, float full = 1f)
        {
            float t = full > 0f ? System.Math.Min(1f, System.Math.Max(0f, held / full)) : 1f;
            return min + (max - min) * t;
        }

        public static float Damage(float held, float min, float max, float full, float perfectWindow, float perfectMultiplier) =>
            IsPerfect(held, full, perfectWindow) ? max * perfectMultiplier : Damage(held, min, max, full);

        // Toleransi kecil supaya batas jendela (mis. 1,15) tidak gugur karena pembulatan float.
        public static bool IsPerfect(float held, float full, float perfectWindow) =>
            perfectWindow > 0f && held >= full - 1e-5f && held <= full + perfectWindow + 1e-5f;
    }
}

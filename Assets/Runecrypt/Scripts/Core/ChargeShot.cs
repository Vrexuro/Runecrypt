namespace Runecrypt.Core
{
    // Busur Arang (spec §5.3): damage naik linear dari min (tanpa isi) ke max (isi penuh).
    public static class ChargeShot
    {
        public static float Damage(float held, float min = 4f, float max = 12f, float full = 1f)
        {
            float t = full > 0f ? System.Math.Min(1f, System.Math.Max(0f, held / full)) : 1f;
            return min + (max - min) * t;
        }
    }
}

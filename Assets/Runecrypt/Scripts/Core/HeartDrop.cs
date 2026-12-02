using System;

namespace Runecrypt.Core
{
    // Peluang hati dari guci ala Nuclear Throne (spec Pickup §5.1): makin terluka, makin sering.
    public static class HeartDrop
    {
        public static float Chance(float hp, float max) =>
            max <= 0f ? 0.2f : Math.Clamp(0.2f + 0.5f * (max - hp) / max, 0.2f, 0.7f);
    }

    // Satu per run. Setelah 3 gagal berturut-turut saat pemain terluka, guci berikutnya pasti menjatuhkan hati.
    public class HeartDropper
    {
        public const int PityAfter = 3;

        public int Failures { get; private set; }

        public bool Roll(float hp, float max, float roll01)
        {
            bool injured = hp < max;
            bool drop = (injured && Failures >= PityAfter) || Loot.Roll(HeartDrop.Chance(hp, max), roll01);
            if (drop) Failures = 0;
            else if (injured) Failures++;
            return drop;
        }
    }
}

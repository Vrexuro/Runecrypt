namespace Runecrypt.Core
{
    // Langkah volume 0–10 ke penguatan nyata. Kuadrat supaya tiap langkah terasa seimbang di telinga (spec M5c-1 §7).
    public static class VolumeScale
    {
        public const int Max = 10, Default = 8;
        public static int Clamp(int step) => step < 0 ? 0 : step > Max ? Max : step;
        public static float Gain(int step) { float x = Clamp(step) / (float)Max; return x * x; }
    }
}

namespace Runecrypt.Core
{
    // XP, level, dan poin upgrade (spec M4b-1 §5.1–5.3). Kurva disetel di XpToNext.
    public class PlayerProgress
    {
        public const int MaxLevel = 10;

        public static int XpToNext(int level) => 5 + 3 * level;

        public int Level { get; private set; } = 1;
        public int Xp { get; private set; }      // XP di dalam level sekarang
        public int Points { get; private set; }
        public bool IsMax => Level >= MaxLevel;
        public float Fill => IsMax ? 1f : (float)Xp / XpToNext(Level);

        // Mengembalikan jumlah level yang naik. Kelebihan XP terbawa ke level berikutnya.
        public int AddXp(int amount)
        {
            if (amount <= 0 || IsMax) return 0;
            Xp += amount;
            int gained = 0;
            while (!IsMax && Xp >= XpToNext(Level))
            {
                Xp -= XpToNext(Level);
                Level++;
                Points++;
                gained++;
            }
            if (IsMax) Xp = 0;
            return gained;
        }

        public bool SpendPoint()
        {
            if (Points <= 0) return false;
            Points--;
            return true;
        }
    }
}

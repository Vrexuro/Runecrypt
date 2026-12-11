namespace Runecrypt.Core
{
    public enum ChestOutcome { Reward, Mimic, Curse }

    // Undian peti boss (spec M5b §5): satu peti per run, tanpa pengaman.
    public static class BossChestRoll
    {
        public static ChestOutcome Roll(System.Random rng, int reward = 70, int mimic = 15, int curse = 15)
        {
            int r = rng.Next(reward + mimic + curse);
            if (r < reward) return ChestOutcome.Reward;
            return r < reward + mimic ? ChestOutcome.Mimic : ChestOutcome.Curse;
        }
    }
}

using System.Collections.Generic;

namespace Runecrypt.Core
{
    // Dipakai pickup arena (M2), ruang harta (M4), dan peti boss (M5).
    public static class RelicPicker
    {
        // Generik sejak M3s: dipakai juga untuk memilih skill senjata.
        public static T PickUnowned<T>(IReadOnlyList<T> pool, IReadOnlyCollection<T> owned, System.Random rng) where T : class
        {
            var candidates = new List<T>();
            foreach (var r in pool)
                if (r != null && !Contains(owned, r)) candidates.Add(r);
            return candidates.Count == 0 ? null : candidates[rng.Next(candidates.Count)];
        }

        public const int CommonWeight = 3, RareWeight = 1;

        // M4b-2a: relic Biasa : Langka = 3 : 1. Satu undian rng per pilihan, jadi urutan stream tetap per seed.
        public static RelicDefinition PickUnownedWeighted(IReadOnlyList<RelicDefinition> pool, IReadOnlyCollection<RelicDefinition> owned, System.Random rng)
        {
            var candidates = new List<RelicDefinition>();
            int total = 0;
            foreach (var r in pool)
                if (r != null && !Contains(owned, r)) { candidates.Add(r); total += Weight(r); }
            if (total == 0) return null;
            int roll = rng.Next(total);
            foreach (var r in candidates)
            {
                roll -= Weight(r);
                if (roll < 0) return r;
            }
            return null; // tidak tercapai
        }

        static int Weight(RelicDefinition r) => r.rarity == RelicRarity.Rare ? RareWeight : CommonWeight;

        static bool Contains<T>(IReadOnlyCollection<T> owned, T r) where T : class
        {
            foreach (var o in owned) if (o == r) return true;
            return false;
        }
    }
}

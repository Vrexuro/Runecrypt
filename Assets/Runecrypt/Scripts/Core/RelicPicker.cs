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

        static bool Contains<T>(IReadOnlyCollection<T> owned, T r) where T : class
        {
            foreach (var o in owned) if (o == r) return true;
            return false;
        }
    }
}

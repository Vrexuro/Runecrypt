using System.Collections.Generic;

namespace Runecrypt.Core
{
    // Kantong layout tanpa pengulangan per lantai (spec M4a §6.2), dengan cermin acak. Arketipe sulit lebih
    // sering di paruh kedua lantai (keputusan Claude, disetel saat playtest).
    public class LayoutBag<T>
    {
        readonly IList<(T item, RoomTier tier)> all;
        readonly List<(T item, RoomTier tier)> left = new List<(T, RoomTier)>();
        readonly System.Random rng;

        public LayoutBag(IList<(T item, RoomTier tier)> items, System.Random rng)
        {
            all = items;
            this.rng = rng;
        }

        static double Weight(RoomTier tier, int roomNumber) =>
            tier != RoomTier.Hard ? 1.0 : roomNumber > 5 ? 2.0 : roomNumber <= 3 ? 0.5 : 1.0;

        public T Next(int roomNumber, out bool flipX, out bool flipY)
        {
            if (left.Count == 0) left.AddRange(all);
            double total = 0;
            foreach (var e in left) total += Weight(e.tier, roomNumber);
            double roll = rng.NextDouble() * total;
            int pick = left.Count - 1;
            for (int i = 0; i < left.Count; i++)
            {
                roll -= Weight(left[i].tier, roomNumber);
                if (roll < 0) { pick = i; break; }
            }
            var chosen = left[pick].item;
            left.RemoveAt(pick);
            flipX = rng.Next(2) == 1;
            flipY = rng.Next(2) == 1;
            return chosen;
        }
    }
}

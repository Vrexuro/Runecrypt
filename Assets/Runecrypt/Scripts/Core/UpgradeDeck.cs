using System;
using System.Collections.Generic;

namespace Runecrypt.Core
{
    // Tingkat tiap upgrade dan tawaran 1 dari 3 (spec M4b-1 §5.4). Tawaran dikunci sampai salah satunya diambil.
    public class UpgradeDeck
    {
        public const int OfferSize = 3;

        readonly List<UpgradeDefinition> pool;
        readonly Dictionary<UpgradeDefinition, int> tiers = new Dictionary<UpgradeDefinition, int>();
        List<UpgradeDefinition> offer;

        public UpgradeDeck(IReadOnlyList<UpgradeDefinition> pool) =>
            this.pool = pool == null ? new List<UpgradeDefinition>() : new List<UpgradeDefinition>(pool);

        public int TierOf(UpgradeDefinition u) => u != null && tiers.TryGetValue(u, out var t) ? t : 0;
        public bool AnyLeft => pool.Exists(Open);
        public IReadOnlyList<UpgradeDefinition> CurrentOffer => offer;

        bool Open(UpgradeDefinition u) => u != null && TierOf(u) < u.maxTier;

        public IReadOnlyList<UpgradeDefinition> Offer(Random rng)
        {
            if (offer != null) return offer;
            var left = pool.FindAll(Open);
            var picked = new List<UpgradeDefinition>();
            while (picked.Count < OfferSize && left.Count > 0)
            {
                int i = rng.Next(left.Count);
                picked.Add(left[i]);
                left.RemoveAt(i);
            }
            if (picked.Count > 0) offer = picked; // tawaran kosong tidak dikunci
            return picked;
        }

        public bool Take(UpgradeDefinition u)
        {
            if (offer == null || u == null || !offer.Contains(u)) return false;
            tiers[u] = TierOf(u) + 1;
            offer = null;
            return true;
        }
    }
}

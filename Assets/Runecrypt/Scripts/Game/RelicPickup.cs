using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Relic yang tergeletak di lantai (GDD §4.3). Kartu info saat didekati; diambil dengan F, bukan sentuhan
    // (spec Pickup §5.3), supaya tidak terambil tanpa sengaja.
    public class RelicPickup : Interactable
    {
        [SerializeField] RelicDefinition relic;
        [SerializeField] FeedbackProfile pickupProfile;

        static readonly Color Gold = new Color32(0xFF, 0xCC, 0x66, 255);

        bool taken;

        public RelicDefinition Relic => relic;
        public void Init(RelicDefinition r) => relic = r;

        public override bool CanInteract => !taken && relic != null;

        public override PickupCardData Card => new PickupCardData
        {
            Title = relic != null ? relic.displayName : "",
            TitleColor = Gold,
            Kind = relic != null && relic.rarity == RelicRarity.Rare ? "RELIC · RARE" : "RELIC",
            Body = relic != null ? relic.description : "",
        };

        public override void Interact(PlayerController player)
        {
            if (!CanInteract || player.Health.IsDead) return;
            taken = true;
            player.AddRelic(relic);
            PickupFx.Relic(player, relic, transform.position, pickupProfile);
            Destroy(gameObject);
        }
    }
}

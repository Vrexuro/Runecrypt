using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Skill senjata yang tergeletak (spec Skill Senjata §5.2, spec Pickup §5.3–5.4). Kartu info saat didekati;
    // F membuka panel pilih slot. Skill lama dari slot yang dipilih jatuh di tempat (pickup ini berganti isi).
    // Hilang saat ruangan berikutnya dimulai, supaya pemain tidak menukar tanpa sengaja di tengah gelombang baru.
    public class SkillPickup : Interactable
    {
        [SerializeField] SkillDefinition skill;
        [SerializeField] SpriteRenderer icon;
        [SerializeField] SpriteRenderer glow;
        [SerializeField] FeedbackProfile pickupProfile;
        [SerializeField] FeedbackProfile takeProfile; // dipasang ke slot: hit-stop 60 ms + bunyi pasang (spec Pickup §5.5)

        static readonly List<SkillPickup> onFloor = new List<SkillPickup>();
        public static IReadOnlyList<SkillPickup> OnFloor => onFloor;

        public SkillDefinition Skill => skill;
        internal FeedbackProfile TakeProfile => takeProfile;

        public void Init(SkillDefinition s)
        {
            skill = s;
            Refresh();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            onFloor.Add(this);
            RoomEvents.Started += Vanish;
            Refresh();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            onFloor.Remove(this);
            RoomEvents.Started -= Vanish;
        }

        void Vanish() => Destroy(gameObject);

        public override bool CanInteract => skill != null;

        public override PickupCardData Card => new PickupCardData
        {
            Title = skill != null ? skill.displayName : "",
            TitleColor = skill != null ? RarityColor(skill.rarity) : Color.white,
            Kind = skill != null ? $"Skill · {RarityName(skill.rarity)} · cooldown {skill.cooldown:0.#} dtk" : "",
            Body = skill != null ? skill.description : "",
        };

        public override void Interact(PlayerController player) => SlotChooser.Open(this, player);

        // Dipanggil saat pemain memilih slot yang berisi: pickup ini kini berisi skill lama.
        internal void TakeSwap(SkillDefinition old)
        {
            skill = old;
            FeedbackPlayer.Play(pickupProfile, transform.position);
            Refresh();
        }

        // Umum abu-abu terang, Langka biru es, Epik jingga; tidak merah supaya tidak tertukar dengan mata musuh.
        internal static Color RarityColor(Rarity r) => r switch
        {
            Rarity.Rare => new Color32(0x9F, 0xD3, 0xE6, 255),
            Rarity.Epic => new Color32(0xFF, 0x8A, 0x3D, 255),
            _ => new Color32(0xD9, 0xD1, 0xBD, 255),
        };

        static string RarityName(Rarity r) => r switch { Rarity.Rare => "Langka", Rarity.Epic => "Epik", _ => "Umum" };

        void Refresh()
        {
            if (skill == null) return;
            if (icon != null) icon.sprite = skill.icon;
            if (glow != null) glow.color = RarityColor(skill.rarity);
        }
    }
}

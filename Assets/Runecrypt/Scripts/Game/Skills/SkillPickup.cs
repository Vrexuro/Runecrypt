using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Skill senjata yang tergeletak (spec Skill Senjata §5.2). Slot kosong: langsung masuk. Slot penuh: pemain
    // menukar dengan Q/E selama berdiri di atasnya, dan skill lama jatuh di tempat (pickup ini berganti isi).
    // Hilang saat ruangan berikutnya dimulai, supaya pemain tidak menukar tanpa sengaja di tengah gelombang baru.
    public class SkillPickup : MonoBehaviour
    {
        [SerializeField] SkillDefinition skill;
        [SerializeField] SpriteRenderer icon;
        [SerializeField] SpriteRenderer glow;
        [SerializeField] FeedbackProfile pickupProfile;

        static readonly List<SkillPickup> onFloor = new List<SkillPickup>();
        public static IReadOnlyList<SkillPickup> OnFloor => onFloor;

        public SkillDefinition Skill => skill;

        public void Init(SkillDefinition s)
        {
            skill = s;
            Refresh();
        }

        void OnEnable()
        {
            onFloor.Add(this);
            RoomEvents.Started += Vanish;
            Refresh();
        }

        void OnDisable()
        {
            onFloor.Remove(this);
            RoomEvents.Started -= Vanish;
        }

        void Vanish() => Destroy(gameObject);

        void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player != null) Touch(player);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player != null) Leave(player);
        }

        internal void Touch(PlayerController player)
        {
            if (skill == null || player.Health.IsDead) return;
            if (player.Skills.TryAdd(skill))
            {
                FeedbackPlayer.Play(pickupProfile, transform.position);
                if (player.SkillUnderfoot == this) player.SkillUnderfoot = null;
                Destroy(gameObject);
                return;
            }
            player.SkillUnderfoot = this;
        }

        internal void Leave(PlayerController player)
        {
            if (player.SkillUnderfoot == this) player.SkillUnderfoot = null;
        }

        // Dipanggil saat pemain menukar: pickup ini kini berisi skill lama.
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

        void Refresh()
        {
            if (skill == null) return;
            if (icon != null) icon.sprite = skill.icon;
            if (glow != null) glow.color = RarityColor(skill.rarity);
        }
    }
}

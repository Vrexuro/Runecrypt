using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Efek ambil bertingkat (spec Pickup §5.5): hati ringan, skill sedang, relic paling besar. Tanpa guncangan layar.
    // Semua aman tanpa HUD atau FeedbackPlayer di scene (test, arena lama).
    public static class PickupFx
    {
        const float SkillFly = 0.35f, SkillBanner = 1.2f;
        const float RelicFly = 0.4f, RelicBanner = 2f, RelicPose = 0.7f, RelicSkipAfter = 0.3f;
        const float RelicLightWiden = 1.5f, RelicLightSeconds = 0.6f;
        const float HpPerHeart = 2f; // 1 hati HUD = 2 HP (spec §5.8)

        static readonly Color Gold = new Color32(0xFF, 0xCC, 0x66, 255);

        public static void Heart(PlayerController player, Vector2 at, FeedbackProfile profile)
        {
            FeedbackPlayer.Play(profile, at);
            var hud = HudView.Instance;
            if (hud != null) hud.PulseHeart(Mathf.Max(0, Mathf.CeilToInt(player.Health.Current / HpPerHeart) - 1));
        }

        public static void Skill(SkillDefinition skill, int slot, Vector2 at, FeedbackProfile profile)
        {
            FeedbackPlayer.Play(profile, at); // hit-stop 60 ms + bunyi pasang
            var hud = HudView.Instance;
            if (hud == null) return;
            hud.FlyIcon(skill.icon, at, hud.SlotTarget(slot), SkillFly);
            hud.ShowItemBanner(skill.displayName, "", SkillPickup.RarityColor(skill.rarity), SkillBanner);
        }

        public static void Relic(PlayerController player, RelicDefinition relic, Vector2 at, FeedbackProfile profile)
        {
            FeedbackPlayer.Play(profile, at);
            player.BeginPose(RelicPose, RelicSkipAfter);
            player.WidenLight(RelicLightWiden, RelicLightSeconds);
            var hud = HudView.Instance;
            if (hud == null) return;
            hud.FlyIcon(relic.icon, at, hud.RelicTarget, RelicFly);
            hud.ShowItemBanner(relic.displayName, relic.description, Gold, RelicBanner);
        }

        // Dipanggil FloorDirector saat pindah ruangan.
        public static void ClearAll()
        {
            var hud = HudView.Instance;
            if (hud != null) hud.ClearFx();
            if (SlotChooser.Instance != null) SlotChooser.Instance.Cancel();
            var player = PlayerController.Instance;
            if (player != null) player.EndPose();
        }
    }
}

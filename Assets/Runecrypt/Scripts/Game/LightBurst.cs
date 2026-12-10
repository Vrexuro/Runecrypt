using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Ledakan Cahaya (GDD §5.1): sekali meledak, melukai dan men-stun musuh dalam radius, lalu seluruh ruangan
    // terang sesaat lewat RoomFlash. Tidak melukai pemain. Hit-nya berelemen None, jadi musuh petir yang
    // terkena tidak ikut meledak (tidak ada reaksi berantai).
    public class LightBurst : MonoBehaviour, IReactionEffect
    {
        [Tooltip("Lama visual cincin sebelum objek dihapus (efek ≤ 0,4 dtk, spec M2.6 §5.4).")]
        [SerializeField] float lifetime = 0.4f;

        // Setelah relic (Gema Guntur: +1 tile, +1 dtk), tanpa pemain pakai nilai definisi.
        internal float Radius { get; private set; }
        internal float FlashSeconds { get; private set; }
        internal float Damage { get; private set; }

        public void Init(ReactionDefinition def)
        {
            var stats = PlayerController.Instance != null ? PlayerController.Instance.Stats : null;
            Radius = stats != null ? stats.Get(Stat.LightBurstRadius, def.radius) : def.radius;
            FlashSeconds = stats != null ? stats.Get(Stat.LightBurstDuration, def.roomFlashDuration) : def.roomFlashDuration;
            Damage = stats != null ? stats.Get(Stat.LightBurstDamage, def.damagePerTick) : def.damagePerTick;
            if (def.radius > 0f) transform.localScale *= Radius / def.radius; // visual cincin ikut radius
            Vector2 pos = transform.position;
            // Kilat dulu: ledakan sendiri adalah sumber cahaya (GDD §5.5), jadi musuh yang kena sudah Tersingkap.
            RoomFlash.Trigger(FlashSeconds);
            float stunUntil = Time.time + def.stunDuration;
            var struck = new HashSet<Enemy>();
            foreach (var c in Physics2D.OverlapCircleAll(pos, Radius, LayerMask.GetMask("Enemies")))
            {
                var enemy = c.GetComponentInParent<Enemy>();
                if (enemy == null || !struck.Add(enemy)) continue;
                enemy.TakeHit(new HitInfo(Damage, Element.None, false, pos));
                enemy.Stun(stunUntil);
            }
            FeedbackPlayer.Play(def.spawnProfile, pos);
            Destroy(gameObject, lifetime);
        }
    }
}

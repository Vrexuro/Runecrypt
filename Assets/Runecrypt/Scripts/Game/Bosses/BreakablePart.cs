using System;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Lentera Pemungut (spec M4c §5.4): sasaran terpisah di tubuh boss. Damage mentah (tanpa bonus Tersingkap)
    // tidak diteruskan ke pemilik. Pecah oleh 2 bola api dasar (HP 6) atau satu hit ≥ 4, lalu meninggalkan nyala bebas.
    public class BreakablePart : MonoBehaviour, IDamageable
    {
        [SerializeField] float hp = 6f;
        [SerializeField] float instantBreakDamage = 4f;
        [Tooltip("Nyala bebas: Light2D + LightSourceBehaviour radius 2, dilepas dari boss.")]
        [SerializeField] GameObject freeFlamePrefab;
        [SerializeField] HitFlash hitFlash;
        [SerializeField] FeedbackProfile breakProfile;

        public bool Broken { get; private set; }
        public GameObject Flame { get; private set; }
        public event Action<BreakablePart> Broke;

        public void TakeHit(HitInfo hit)
        {
            if (Broken) return;
            hp -= hit.Damage;
            if (hit.Damage >= instantBreakDamage || hp <= 0f) Break();
            else if (hitFlash != null) hitFlash.Flash(Color.white, 0.6f, 0.08f);
        }

        // Juga dipanggil saat Pemungut mati (lentera tersisa pecah).
        public void Break()
        {
            if (Broken) return;
            Broken = true;
            Vector2 pos = transform.position;
            if (freeFlamePrefab != null)
            {
                Flame = Instantiate(freeFlamePrefab, pos, Quaternion.identity);
                Flame.SetActive(true);
            }
            FeedbackPlayer.Play(breakProfile, pos);
            gameObject.SetActive(false);
            Broke?.Invoke(this);
        }
    }
}

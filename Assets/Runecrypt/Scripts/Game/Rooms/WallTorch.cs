using Runecrypt.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    // Obor dinding ruang musuh (spec Ruangan Terang §5.2). Padam sejak awal; dinyalakan roh penjaga saat ruangan
    // bersih. Lampu obor hanya untuk tampilan; aturan cahaya ruangan diatur RoomIllumination.
    public class WallTorch : MonoBehaviour
    {
        [SerializeField] SpriteFlipbook flame;
        [SerializeField] Light2D torchLight;
        [SerializeField] FlareFade flash;
        [SerializeField] FeedbackProfile igniteProfile;

        public bool Lit { get; private set; }
        public bool Suppressed { get; private set; }

        // M5b: dipadamkan sementara oleh aura pintu boss; Lit tetap, nyala kembali saat dilepas.
        public void Suppress(bool on)
        {
            Suppressed = on;
            if (flame != null) flame.enabled = Lit && !on;
            if (torchLight != null) torchLight.enabled = Lit && !on;
        }

        public void Ignite()
        {
            if (Lit) return;
            SetLitInstant();
            if (flash != null) flash.gameObject.SetActive(true);
            FeedbackPlayer.Play(igniteProfile, transform.position);
        }

        public void SetLitInstant()
        {
            Lit = true;
            if (flame != null) flame.enabled = true;
            if (torchLight != null) torchLight.enabled = true;
        }
    }
}

using System.Collections;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    // Tungku (spec M5b §6–§7): mati sampai Light; menyala = flipbook api aktif dan Light2D naik dalam 1 dtk waktu nyata.
    public class Furnace : MonoBehaviour
    {
        [SerializeField] Sprite offSprite;
        [SerializeField] Light2D glow;
        [SerializeField] float glowIntensity = 1.2f, riseSeconds = 1f;

        [SerializeField] FeedbackProfile igniteProfile; // M5c-1: diam saat Light(instant: true)

        public bool Lit { get; private set; }

        void Awake()
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && offSprite != null) sr.sprite = offSprite;
            if (glow != null) glow.intensity = 0f;
        }

        public void Light(bool instant)
        {
            if (Lit) return;
            Lit = true;
            if (!instant) FeedbackPlayer.Play(igniteProfile, transform.position);
            if (TryGetComponent<SpriteFlipbook>(out var fb)) fb.enabled = true; // api berkedip; mati = flipbook nonaktif
            if (glow == null) return;
            if (instant || !isActiveAndEnabled) glow.intensity = glowIntensity;
            else StartCoroutine(Rise());
        }

        IEnumerator Rise()
        {
            for (float t = 0f; t < riseSeconds; t += Time.unscaledDeltaTime)
            {
                glow.intensity = glowIntensity * t / riseSeconds;
                yield return null;
            }
            glow.intensity = glowIntensity;
        }
    }
}

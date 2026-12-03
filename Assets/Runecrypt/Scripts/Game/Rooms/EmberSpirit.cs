using System;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Roh penjaga yang dibebaskan (spec Ruangan Terang §5.3): bara kecil naik dari tempat musuh tumbang, lalu
    // melengkung ke obornya. Unlit dan tanpa cahaya aturan.
    public class EmberSpirit : MonoBehaviour
    {
        const float RiseHeight = 0.5f, ArcHeight = 1.5f;

        [SerializeField] FeedbackProfile riseProfile;

        Vector2 from, top, to;
        float rise, flight, born;
        Action onArrive;
        bool flying;

        public void Fly(Vector2 from, Vector2 to, float rise, float flight, Action onArrive)
        {
            this.from = from;
            top = from + Vector2.up * RiseHeight;
            this.to = to;
            this.rise = rise;
            this.flight = flight;
            this.onArrive = onArrive;
            born = Time.time;
            flying = true;
            transform.position = from;
            FeedbackPlayer.Play(riseProfile, from);
        }

        void Update()
        {
            if (!flying) return;
            float age = Time.time - born;
            if (age < rise)
            {
                transform.position = Vector2.Lerp(from, top, age / rise);
                return;
            }
            float t = Mathf.Clamp01((age - rise) / flight);
            // Bezier kuadrat: titik kendali di atas tengah lintasan supaya bara melengkung, bukan lurus.
            Vector2 control = (top + to) * 0.5f + Vector2.up * ArcHeight;
            transform.position = (1 - t) * (1 - t) * top + 2 * (1 - t) * t * control + t * t * to;
            if (t < 1f) return;
            flying = false;
            onArrive?.Invoke();
            Destroy(gameObject);
        }
    }
}

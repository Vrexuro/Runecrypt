using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    // Bara (spec Efek Skill §5.3): sumber cahaya aturan kecil di lantai. Radius aturan tetap 1,5 selama hidup,
    // lalu objek hilang; Light2D dan sprite meredup di 30% umur terakhir supaya padamnya terlihat.
    public class EmberPatch : MonoBehaviour
    {
        [SerializeField] LightSourceBehaviour lightSource;
        [SerializeField] Light2D light2D;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] float radius = 1.5f;
        [SerializeField] float autoLife; // > 0: mulai sendiri (mis. panah tertancap yang dibuat Fireball)

        float born, life;

        void Start()
        {
            if (life <= 0f && autoLife > 0f) Init(autoLife);
        }

        public void Init(float lifeSeconds)
        {
            born = Time.time;
            life = Mathf.Max(0.01f, lifeSeconds);
            if (lightSource != null) lightSource.Radius = radius;
            Destroy(gameObject, life);
        }

        // Padam dan hilang sekarang (dipungut Pemungut Sumbu, spec M4c §5.4).
        public void Snuff()
        {
            if (lightSource != null) lightSource.enabled = false; // keluar dari LightField di frame ini juga
            Destroy(gameObject);
        }

        void Update()
        {
            if (life <= 0f) return;
            float k = (Time.time - born) / life;
            float f = k < 0.7f ? 1f : Mathf.Clamp01((1f - k) / 0.3f);
            if (light2D != null) light2D.intensity = f * (0.85f + 0.15f * Random.value);
            if (sprite != null) { var c = sprite.color; sprite.color = new Color(c.r, c.g, c.b, f); }
        }
    }
}

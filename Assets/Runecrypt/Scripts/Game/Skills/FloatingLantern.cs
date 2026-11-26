using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Lentera Terbang (spec §5.3): bola api lambat (2,5 tile/dtk, 6 tile) yang menjadi sumber cahaya aturan
    // radius 3,5 dan memberi 2 damage Api tiap 0,5 dtk ke yang disentuhnya. Cahayanya sendiri tidak ikut
    // menyingkap sasaran tick-nya (pola Fireball). Angka keputusan Claude.
    public class FloatingLantern : SkillEffect
    {
        [SerializeField] float speed = 2.5f, range = 6f;
        [SerializeField] float tickInterval = 0.5f, tickDamage = 2f, hitRadius = 0.6f;
        [SerializeField] float lightRadius = 3.5f;
        [SerializeField] FeedbackProfile castProfile;

        LightSourceBehaviour ownLight;
        SkillCast cast;
        Vector2 dir;
        float traveled, nextTick;
        int blockMask;
        bool flying;
        readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();

        public override void Begin(in SkillCast c)
        {
            cast = c;
            dir = c.Aim.sqrMagnitude > 0f ? c.Aim.normalized : Vector2.right;
            transform.position = c.Origin;
            blockMask = LayerMask.GetMask("Walls", "Props");
            ownLight = GetComponentInChildren<LightSourceBehaviour>();
            if (ownLight != null) ownLight.Radius = lightRadius;
            FeedbackPlayer.Play(castProfile, c.Origin);
            flying = true;
            nextTick = Time.time;
            Tick();
        }

        void Update()
        {
            if (!flying) return;
            float step = speed * Time.deltaTime;
            var hit = Physics2D.CircleCast(transform.position, 0.2f, dir, step, blockMask);
            if (hit.collider != null)
            {
                // Tick terakhir di titik tumbukan, supaya Anglo dan Guci yang ditabrak ikut kena (review akhir M3s).
                transform.position = hit.centroid;
                Tick();
                Destroy(gameObject);
                return;
            }
            transform.position += (Vector3)(dir * step);
            traveled += step;
            if (Time.time >= nextTick) Tick();
            if (traveled >= range) Destroy(gameObject);
        }

        void Tick()
        {
            nextTick = Time.time + tickInterval;
            Vector2 pos = transform.position;
            if (ownLight != null) ownLight.enabled = false; // cahaya sendiri tidak menyingkap sasaran tick ini
            struck.Clear();
            foreach (var col in Physics2D.OverlapCircleAll(pos, hitRadius))
            {
                var target = col.GetComponentInParent<IDamageable>();
                if (target == null || target is PlayerController || !struck.Add(target)) continue;
                target.TakeHit(new HitInfo(tickDamage, Element.Fire, true, pos, cast.BurnDuration, cast.BurnDamagePerTick));
            }
            if (ownLight != null) ownLight.enabled = true;
        }
    }
}

using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Sabit Bara (spec §5.3): tebasan setengah lingkaran radius 1,8, damage 7, menghancurkan serpih es musuh
    // di dalam tebasan. Knockback memakai knockback standar Enemy. Angka keputusan Claude.
    // M3s2 (spec Efek Skill §5.4): ancang-ancang 0,08 dtk, lalu pukulan sekali, sapuan berlapis 0,13 dtk yang
    // memudar 0,14 dtk sambil melebar, dan sayatan X di setiap sasaran.
    public class EmberScythe : SkillEffect
    {
        [SerializeField] float radius = 1.8f, arc = 180f, damage = 7f;
        [SerializeField] float castDelay = 0.08f, sweepSeconds = 0.13f, fadeSeconds = 0.14f;
        [SerializeField] FeedbackProfile castProfile, hitProfile;
        [SerializeField] SpriteRenderer sweep;
        [SerializeField] GameObject slashPrefab;

        SkillCast cast;
        float startedAt;
        bool struck;

        public override float CastDelay => castDelay;

        public override void Begin(in SkillCast c)
        {
            cast = c;
            transform.position = c.Origin;
            if (c.Aim.sqrMagnitude > 0f) transform.right = c.Aim;
            startedAt = Time.time;
            if (sweep != null) sweep.gameObject.SetActive(false);
            var pose = PoseOf(c);
            if (pose != null)
            {
                pose.Kick(new Vector2(-1f, 0f), 0.6f, castDelay + 0.04f);
                pose.SetHand(HandPose.Front, 1f);
            }
            if (castDelay <= 0f) Strike();
        }

        void Update()
        {
            float t = Time.time - startedAt;
            if (!struck && t >= castDelay) Strike();
            if (!struck) return;
            float since = t - castDelay;
            if (sweep != null && since > sweepSeconds)
            {
                float k = Mathf.Clamp01((since - sweepSeconds) / fadeSeconds);
                var col = sweep.color;
                sweep.color = new Color(col.r, col.g, col.b, 1f - k);
                sweep.transform.localScale = Vector3.one * (1f + 0.15f * k);
            }
            if (since >= sweepSeconds + fadeSeconds) Destroy(gameObject);
        }

        void Strike()
        {
            struck = true;
            FeedbackPlayer.Play(castProfile, cast.Origin);
            if (sweep != null) sweep.gameObject.SetActive(true);
            bool any = false;
            foreach (var col in SkillHits.Strike(cast, radius, arc, damage))
            {
                var shard = col.GetComponent<EnemyShot>();
                if (shard != null) { shard.Shatter(); continue; }
                var target = col.GetComponentInParent<IDamageable>();
                if (target == null || target is PlayerController) continue;
                any = true;
                if (slashPrefab != null) Destroy(Instantiate(slashPrefab, col.bounds.center, Quaternion.identity), 0.3f);
            }
            if (any) FeedbackPlayer.Play(hitProfile, cast.Origin + cast.Aim.normalized * radius * 0.6f);
            var pose = PoseOf(cast);
            if (pose != null)
            {
                pose.SetHand(HandPose.Hidden, 0f);
                pose.Kick(new Vector2(2f, 0f), 0f, 0.15f);
            }
        }
    }
}

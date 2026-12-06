using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Cakram Bara (spec Efek Skill §5.4): lempar 0,1 dtk, pergi 6 tile (ease-out, sedikit melengkung), berhenti di
    // dinding, tertahan 0,12 dtk, lalu kembali makin cepat ke tangan menembus dinding. 4 damage per lintasan ke setiap
    // IDamageable selain pemain (sekali saat pergi, sekali saat kembali). Hancur paling lambat 2,5 dtk.
    public class CinderDisc : SkillEffect
    {
        [SerializeField] float castDelay = 0.1f, range = 6f, outSeconds = 0.45f, sideOffset = 0.25f, holdSeconds = 0.12f;
        [SerializeField] float returnMaxSpeed = 20f, returnAccel = 56f, catchRadius = 0.3f, maxLife = 2.5f;
        [SerializeField] float damage = 4f, hitRadius = 0.45f, spinDegPerSec = 1490f;
        [SerializeField] FeedbackProfile throwProfile, hitProfile, catchProfile;
        [SerializeField] Transform visual;
        [SerializeField] GameObject breakFx;

        enum Phase { Wind, Out, Hold, Back }

        readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        SkillCast cast;
        Phase phase;
        Vector2 dir, outFrom, pos;
        float startedAt, phaseAt, speed;
        int wallMask;

        public override float CastDelay => castDelay;

        public override void Begin(in SkillCast c)
        {
            cast = c;
            dir = c.Aim.sqrMagnitude > 0f ? c.Aim.normalized : Vector2.right;
            wallMask = LayerMask.GetMask("Walls");
            startedAt = phaseAt = Time.time;
            phase = Phase.Wind;
            pos = c.Origin + dir * 0.4f;
            transform.position = pos;
            if (visual != null) visual.localScale = Vector3.one * 0.3f;
            var pose = PoseOf(c);
            if (pose != null)
            {
                pose.Kick(new Vector2(-2f, 0f), 0f, castDelay + 0.05f);
                pose.SetHand(HandPose.Front, 1f);
            }
        }

        Vector2 Hand => cast.Caster != null ? (Vector2)cast.Caster.transform.position : cast.Origin;

        void Update()
        {
            float now = Time.time, t = now - startedAt;
            if (t >= maxLife) { Break(); return; }
            if (visual != null) visual.Rotate(0f, 0f, -spinDegPerSec * Time.deltaTime);

            switch (phase)
            {
                case Phase.Wind:
                    pos = Hand + dir * 0.4f;
                    if (visual != null) visual.localScale = Vector3.one * Mathf.Lerp(0.3f, 1f, t / castDelay);
                    if (t >= castDelay)
                    {
                        phase = Phase.Out;
                        phaseAt = now;
                        outFrom = pos;
                        if (visual != null) visual.localScale = Vector3.one;
                        FeedbackPlayer.Play(throwProfile, pos);
                        var pose = PoseOf(cast);
                        if (pose != null) pose.SetHand(HandPose.Hidden, 0f);
                    }
                    break;
                case Phase.Out:
                {
                    float k = Mathf.Clamp01((now - phaseAt) / outSeconds);
                    float e = 1f - (1f - k) * (1f - k) * (1f - k);
                    Vector2 side = new Vector2(-dir.y, dir.x) * Mathf.Sin(Mathf.PI * k) * sideOffset;
                    Vector2 next = outFrom + dir * range * e + side;
                    var hit = Physics2D.CircleCast(pos, 0.2f, next - pos, (next - pos).magnitude, wallMask);
                    if (hit.collider != null) { pos = hit.centroid; ToHold(now); }
                    else
                    {
                        pos = next;
                        if (k >= 1f) ToHold(now);
                    }
                    Strike();
                    break;
                }
                case Phase.Hold:
                    if (now - phaseAt >= holdSeconds) { phase = Phase.Back; struck.Clear(); speed = 0f; }
                    break;
                case Phase.Back:
                {
                    speed = Mathf.Min(returnMaxSpeed, speed + returnAccel * Time.deltaTime);
                    Vector2 to = Hand - pos;
                    float d = to.magnitude;
                    if (d <= catchRadius + speed * Time.deltaTime) { Catch(); return; }
                    pos += to / d * speed * Time.deltaTime;
                    Strike();
                    break;
                }
            }
            transform.position = pos;
        }

        void ToHold(float now)
        {
            phase = Phase.Hold;
            phaseAt = now;
        }

        void Strike()
        {
            foreach (var col in Physics2D.OverlapCircleAll(pos, hitRadius))
            {
                var target = col.GetComponentInParent<IDamageable>();
                if (target == null || target is PlayerController || !struck.Add(target)) continue;
                target.TakeHit(new HitInfo(damage, Element.Fire, true, pos, cast.BurnDuration, cast.BurnDamagePerTick));
                FeedbackPlayer.Play(hitProfile, pos);
            }
        }

        void Catch()
        {
            FeedbackPlayer.Play(catchProfile, Hand);
            var pose = PoseOf(cast);
            if (pose != null) pose.Kick(new Vector2(1.5f, 0f), 0f, 0.1f);
            Destroy(gameObject);
        }

        void Break()
        {
            if (breakFx != null)
            {
                breakFx.transform.SetParent(null, true);
                breakFx.SetActive(true);
                Destroy(breakFx, 1f);
            }
            Destroy(gameObject);
        }
    }
}

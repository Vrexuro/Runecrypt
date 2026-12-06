using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Bintang Runtuh (spec Efek Skill §5.4): tangan terangkat 0,15 dtk, tanda di titik sasaran 0,6 dtk sementara
    // meteor jatuh (k²), lalu hantaman radius 2 tile (14 damage, Api, Terbakar) ke semua IDamageable selain pemain.
    // Sisa: kawah 3 dtk, lahar 2 dtk, dan Bara 2,5 dtk. Angka keputusan Claude dari mockup.
    public class FallingStar : SkillEffect
    {
        [SerializeField] float minRange = 1.5f, maxRange = 7f;
        [SerializeField] float raiseSeconds = 0.15f, markSeconds = 0.6f;
        [SerializeField] float radius = 2f, damage = 14f;
        [SerializeField] float craterSeconds = 3f, moltenSeconds = 2f, baraSeconds = 2.5f;
        [SerializeField] Vector2 fallFromPx = new Vector2(-90f, 150f);
        [SerializeField] FeedbackProfile impactProfile, markProfile;
        [SerializeField] EmberPatch emberPatchPrefab;
        [Header("Visual (anak prefab)")]
        [SerializeField] GameObject mark, shadow, meteor, impact;
        [SerializeField] SpriteRenderer crater;
        [SerializeField] Sprite craterCooled;

        const float PixelsPerUnit = 16f, WallMargin = 0.5f;
        static readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();

        SkillCast cast;
        float startedAt;
        bool landed, handLowered;

        public override float CastDelay => raiseSeconds + markSeconds;
        public Vector2 ImpactPoint { get; private set; }

        public override void Begin(in SkillCast c)
        {
            cast = c;
            ImpactPoint = PickImpact(c);
            transform.position = ImpactPoint;
            startedAt = Time.time;
            SetActive(mark, false); SetActive(shadow, false); SetActive(meteor, false); SetActive(impact, false);
            if (crater != null) crater.gameObject.SetActive(false);
            var pose = PoseOf(c);
            if (pose != null) pose.SetHand(HandPose.Raised, 1f);
        }

        // Dijepit ke [min, max] dari pemain, lalu berhenti sebelum dinding (Review Focus 1).
        Vector2 PickImpact(in SkillCast c)
        {
            Vector2 p = TargetPoint.Clamp(c.Origin, c.Target, c.Aim, minRange, maxRange);
            var hit = Physics2D.Linecast(c.Origin, p, LayerMask.GetMask("Walls"));
            if (hit.collider == null) return p;
            Vector2 dir = (p - c.Origin).normalized;
            return Vector2.Distance(c.Origin, hit.point) > WallMargin ? hit.point - dir * WallMargin : c.Origin;
        }

        void Update()
        {
            float t = Time.time - startedAt;
            if (!handLowered && t >= raiseSeconds)
            {
                handLowered = true;
                var pose = PoseOf(cast);
                if (pose != null) pose.SetHand(HandPose.Hidden, 0f);
                SetActive(mark, true); SetActive(shadow, true); SetActive(meteor, true);
                FeedbackPlayer.Play(markProfile, ImpactPoint); // desing jatuh selama tanda
            }
            if (!landed && t >= raiseSeconds)
            {
                float k = Mathf.Clamp01((t - raiseSeconds) / markSeconds);
                if (meteor != null) meteor.transform.position = ImpactPoint + fallFromPx / PixelsPerUnit * (1f - k * k);
                if (shadow != null) shadow.transform.localScale = Vector3.one * Mathf.Lerp(0.2f, 1f, k);
                if (t >= CastDelay) Land();
            }
            if (landed && crater != null)
            {
                float since = t - CastDelay;
                if (craterCooled != null && since >= moltenSeconds) crater.sprite = craterCooled;
                var col = crater.color;
                crater.color = new Color(col.r, col.g, col.b, Mathf.Clamp01((craterSeconds - since) / 1f));
                if (since >= craterSeconds) Destroy(gameObject);
            }
        }

        void Land()
        {
            landed = true;
            SetActive(mark, false); SetActive(shadow, false); SetActive(meteor, false); SetActive(impact, true);
            if (crater != null) crater.gameObject.SetActive(true);
            struck.Clear();
            foreach (var col in Physics2D.OverlapCircleAll(ImpactPoint, radius))
            {
                var target = col.GetComponentInParent<IDamageable>();
                if (target == null || target is PlayerController || !struck.Add(target)) continue;
                target.TakeHit(new HitInfo(damage, Element.Fire, true, ImpactPoint, cast.BurnDuration, cast.BurnDamagePerTick));
            }
            // Sekali per hantaman: hit-stop dan guncangan tidak menumpuk per sasaran (Review Focus 5).
            FeedbackPlayer.Play(impactProfile, ImpactPoint);
            if (emberPatchPrefab != null) Instantiate(emberPatchPrefab, ImpactPoint, Quaternion.identity).Init(baraSeconds);
            if (crater == null) Destroy(gameObject, 0.5f);
        }

        static void SetActive(GameObject go, bool on)
        {
            if (go != null) go.SetActive(on);
        }
    }
}

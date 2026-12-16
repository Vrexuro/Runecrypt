using System.Collections;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Seruduk Ossuarium (spec M4c §5.3 + addendum 3 Des 2026): lajur selebar tubuh sepanjang jarak gelinding nyata,
    // terpotong di penghalang pertama, terisi dari tubuh ke ujung selama telegraph; penuh = menggelinding lurus
    // sampai menabrak dinding atau benda padat (atau batas gelinding), lalu pusing. Gerak lewat otak: TrySteer.
    public class ChargeAttack : BossAttack
    {
        [SerializeField] float maxRoll = 1.5f, daze = 1f;
        [Tooltip("Kecepatan gelinding dalam satuan moveSpeed.")]
        [SerializeField] float rollMultiplier = 4f;
        [Tooltip("Isi lajur yang merambat (sprite polos), unlit, sorting order ≥ 9.")]
        [SerializeField] SpriteRenderer telegraphLine;
        [Tooltip("Tepi lajur: kiri, kanan, ujung. Garis tipis terang, tampil penuh sejak awal telegraph.")]
        [SerializeField] SpriteRenderer[] laneEdges = new SpriteRenderer[0];
        [SerializeField] float edgeThickness = 0.0625f;
        [Tooltip("Tanda benturan di titik berhenti, hanya bila lajur terpotong penghalang.")]
        [SerializeField] SpriteRenderer impactMark;
        [Tooltip("Getar mata selama telegraph (opsional); tubuh digerakkan fisika.")]
        [SerializeField] Transform shakeVisual;
        [SerializeField] float shakeAmount = 0.06f;
        [Tooltip("Saat menabrak dinding/benda padat: getar keras, hit-stop, debu dan puing (particlePrefab), dentum.")]
        [SerializeField] FeedbackProfile impactProfile;

        enum Step { None, Telegraph, Roll, Daze }
        Step step;
        Vector2 dir, laneStart, laneEnd;
        bool blocked, shaking;
        int blockMask;
        float castRadius = 0.4f, laneLength, fill;
        Vector3 restPos;

        public bool Dazed => step == Step.Daze;
        // Ossuarium fase 3 menggelinding lebih cepat; lajur ikut memanjang.
        public float SpeedScale { get; set; } = 1f;
        // Seruduk berturut-turut sebelum pusing (Ossuarium fase 3: 2). Seruduk susulan ditelegraph lebih singkat.
        public int Chain { get; set; } = 1;
        [SerializeField] float chainTelegraphScale = 0.6f, chainPause = 0.2f;
        internal bool TelegraphShown => telegraphLine != null && telegraphLine.enabled;
        internal float RollReach => enemy.TopSpeed * rollMultiplier * SpeedScale * maxRoll;
        internal float LaneLength => laneLength;
        internal Vector2 LaneEnd => laneEnd;
        internal float FillProgress => fill;

        protected override void Awake()
        {
            base.Awake();
            blockMask = LayerMask.GetMask("Walls", "Props", "LowCover");
            var circle = GetComponent<CircleCollider2D>();
            if (circle != null) castRadius = circle.radius * Mathf.Abs(transform.lossyScale.x);
            ShowLane(false);
        }

        // Selama Busy otak memakai arah ini (diam saat telegraph dan pusing). False: tidak sedang menyeruduk.
        public bool TrySteer(out Vector2 steer)
        {
            steer = step == Step.Roll ? dir * (rollMultiplier * SpeedScale) : Vector2.zero;
            return step != Step.None;
        }

        protected override IEnumerator Run()
        {
            for (int k = 0; k < Mathf.Max(1, Chain); k++)
            {
                var player = LivePlayer();
                if (player == null) yield break;
                if (k > 0)
                {
                    step = Step.Telegraph;
                    body.linearVelocity = Vector2.zero;
                    yield return Wait(chainPause);
                    Warn();
                }
                dir = ((Vector2)player.transform.position - body.position).normalized;
                if (dir == Vector2.zero) dir = Vector2.right;
                step = Step.Telegraph;
                LayLane();
                if (shakeVisual != null) { restPos = shakeVisual.localPosition; shaking = true; }
                float length = k == 0 ? telegraph : telegraph * chainTelegraphScale;
                float start = Time.time;
                while (Time.time < start + length)
                {
                    SetFill((Time.time - start) / length);
                    if (shaking) shakeVisual.localPosition = restPos + (Vector3)(Random.insideUnitCircle * shakeAmount);
                    yield return null;
                }
                SetFill(1f);
                StopShake();

                step = Step.Roll;
                blocked = false;
                ShowLane(false);
                float end = Time.time + maxRoll;
                while (!blocked && Time.time < end) yield return null;
                if (blocked) FeedbackPlayer.Play(impactProfile, body.position + dir * castRadius);
            }

            step = Step.Daze;
            body.linearVelocity = Vector2.zero;
            yield return Wait(daze);
        }

        void FixedUpdate()
        {
            // Dicek di depan tubuh: tabrakan fisika menahan tubuh sebelum callback, jadi cast lebih pasti.
            if (step == Step.Roll && Physics2D.CircleCast(body.position, castRadius * 0.9f, dir, 0.15f, blockMask).collider != null)
                blocked = true;
        }

        protected override void Cleanup()
        {
            step = Step.None;
            StopShake();
            ShowLane(false);
        }

        // Lajur dari depan tubuh sampai depan tubuh di titik berhenti (cast yang sama dengan gelinding).
        void LayLane()
        {
            float r = castRadius * 0.9f, reach = RollReach;
            var hit = Physics2D.CircleCast(body.position, r, dir, reach, blockMask);
            bool cut = hit.collider != null;
            laneLength = cut ? hit.distance : reach;
            laneStart = body.position + dir * r;
            laneEnd = body.position + dir * (laneLength + r);
            float half = castRadius;
            var side = new Vector2(-dir.y, dir.x) * half;
            if (laneEdges.Length > 0) Place(laneEdges[0], laneStart + side, laneEnd + side, edgeThickness);
            if (laneEdges.Length > 1) Place(laneEdges[1], laneStart - side, laneEnd - side, edgeThickness);
            if (laneEdges.Length > 2) Place(laneEdges[2], laneEnd - side, laneEnd + side, edgeThickness);
            foreach (var e in laneEdges) if (e != null) e.enabled = true;
            if (impactMark != null)
            {
                impactMark.transform.position = laneEnd;
                impactMark.enabled = cut;
            }
            SetFill(0f);
            if (telegraphLine != null) telegraphLine.enabled = true;
        }

        void SetFill(float progress)
        {
            fill = Mathf.Clamp01(progress);
            if (telegraphLine == null) return;
            var tip = Vector2.Lerp(laneStart, laneEnd, fill);
            Place(telegraphLine, laneStart, tip, castRadius * 2f);
        }

        void ShowLane(bool on)
        {
            if (telegraphLine != null) telegraphLine.enabled = on;
            foreach (var e in laneEdges) if (e != null) e.enabled = on;
            if (impactMark != null) impactMark.enabled = on;
        }

        void StopShake()
        {
            if (shaking) shakeVisual.localPosition = restPos;
            shaking = false;
        }

        // Rentangkan sprite (ukuran apa pun) sebagai ruas from→to dengan tebal tertentu, dalam satuan dunia.
        static void Place(SpriteRenderer sr, Vector2 from, Vector2 to, float thickness)
        {
            if (sr == null) return;
            var t = sr.transform;
            var d = to - from;
            t.position = (from + to) * 0.5f;
            t.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            Vector2 size = sr.sprite != null ? (Vector2)sr.sprite.bounds.size : Vector2.one;
            Vector3 parent = t.parent != null ? t.parent.lossyScale : Vector3.one;
            if (sr.drawMode == SpriteDrawMode.Tiled) // gambar lajur diulang, tidak ikut meregang
            {
                float s = thickness / size.y;
                sr.size = new Vector2(d.magnitude / s, size.y);
                t.localScale = new Vector3(s / parent.x, s / parent.y, 1f);
                return;
            }
            t.localScale = new Vector3(d.magnitude / size.x / parent.x, thickness / size.y / parent.y, 1f);
        }
    }
}

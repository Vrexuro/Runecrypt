using System.Collections;
using UnityEngine;

namespace Runecrypt.Game
{
    // Seruduk Ossuarium (spec M4c §5.3): garis telegraph ke pemain dengan arah dikunci, menggelinding lurus
    // sampai menabrak dinding atau benda padat (atau batas gelinding), lalu pusing. Gerak lewat otak: TrySteer.
    public class ChargeAttack : BossAttack
    {
        [SerializeField] float maxRoll = 1.5f, daze = 1f;
        [Tooltip("Kecepatan gelinding dalam satuan moveSpeed.")]
        [SerializeField] float rollMultiplier = 4f;
        [Tooltip("Garis telegraph (sprite bolt_telegraph 1x1 unit), unlit, sorting order ≥ 9.")]
        [SerializeField] SpriteRenderer telegraphLine;
        [SerializeField] float lineLength = 8f, lineThickness = 0.12f;

        enum Step { None, Telegraph, Roll, Daze }
        Step step;
        Vector2 dir;
        bool blocked;
        int blockMask;
        float castRadius = 0.4f;

        public bool Dazed => step == Step.Daze;
        internal bool TelegraphShown => telegraphLine != null && telegraphLine.enabled;

        protected override void Awake()
        {
            base.Awake();
            blockMask = LayerMask.GetMask("Walls", "Props");
            var circle = GetComponent<CircleCollider2D>();
            if (circle != null) castRadius = circle.radius * Mathf.Abs(transform.lossyScale.x);
            if (telegraphLine != null) telegraphLine.enabled = false;
        }

        // Selama Busy otak memakai arah ini (diam saat telegraph dan pusing). False: tidak sedang menyeruduk.
        public bool TrySteer(out Vector2 steer)
        {
            steer = step == Step.Roll ? dir * rollMultiplier : Vector2.zero;
            return step != Step.None;
        }

        protected override IEnumerator Run()
        {
            var player = LivePlayer();
            if (player == null) yield break;
            dir = ((Vector2)player.transform.position - body.position).normalized;
            if (dir == Vector2.zero) dir = Vector2.right;
            step = Step.Telegraph;
            ShowLine();
            yield return Wait(telegraph);

            step = Step.Roll;
            blocked = false;
            if (telegraphLine != null) telegraphLine.enabled = false;
            float end = Time.time + maxRoll;
            while (!blocked && Time.time < end) yield return null;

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
            if (telegraphLine != null) telegraphLine.enabled = false;
        }

        void ShowLine()
        {
            if (telegraphLine == null) return;
            var hit = Physics2D.Raycast(body.position, dir, lineLength, blockMask);
            float reach = hit.collider != null ? hit.distance : lineLength;
            var t = telegraphLine.transform;
            t.position = body.position + dir * (reach * 0.5f);
            t.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
            Vector3 parent = t.parent != null ? t.parent.lossyScale : Vector3.one;
            t.localScale = new Vector3(reach / parent.x, lineThickness / parent.y, 1f); // sprite garis 1x1 unit
            telegraphLine.enabled = true;
        }
    }
}

using System.Collections;
using UnityEngine;

namespace Runecrypt.Game
{
    // Ayunan Galah (spec M4c §5.4): busur telegraph ke arah pemain (dikunci saat mulai), lalu sapuan
    // yang mengenai pemain di dalam radius dan sudut busur.
    public class ArcSwing : BossAttack
    {
        [SerializeField] float radius = 1.8f, angle = 120f;
        [Tooltip("Sprite busur telegraph, menghadap +X, diputar ke arah ayunan (opsional).")]
        [SerializeField] SpriteRenderer telegraphArc;

        protected override void Awake()
        {
            base.Awake();
            if (telegraphArc != null) telegraphArc.enabled = false;
        }

        protected override IEnumerator Run()
        {
            var player = LivePlayer();
            if (player == null) yield break;
            Vector2 dir = ((Vector2)player.transform.position - body.position).normalized;
            if (telegraphArc != null)
            {
                telegraphArc.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
                telegraphArc.enabled = true;
            }
            yield return Wait(telegraph);
            player = LivePlayer();
            if (player == null) yield break;
            Vector2 to = (Vector2)player.transform.position - body.position;
            if (to.magnitude <= radius && Vector2.Angle(dir, to) <= angle * 0.5f) HitPlayer(player);
        }

        protected override void Cleanup()
        {
            if (telegraphArc != null) telegraphArc.enabled = false;
        }
    }
}

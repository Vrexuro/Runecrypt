using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Jubah Guntur (GDD §6.1): mendekat pelan, teleport ke samping pemain, telegraph garis 0,6 dtk, lalu kilatan.
    // Stun, buta, mati, atau belum muncul penuh: siklus mulai dari awal dan garis disembunyikan.
    // Angka selain telegraph adalah keputusan Claude, disetel saat playtest.
    [RequireComponent(typeof(Enemy))]
    public class BlinkBrain : MonoBehaviour, IEnemyBrain
    {
        [SerializeField] float drift = 1.6f, telegraph = 0.6f, strike = 0.15f, recover = 0.8f;
        [SerializeField] float driftSpeed = 0.5f, blinkDistance = 4f;
        [SerializeField] LightningBolt bolt;
        [SerializeField] FeedbackProfile blinkProfile, telegraphProfile, strikeProfile; // M5c-1

        Enemy enemy;
        Rigidbody2D body;
        BlinkCycle cycle;
        Vector2 lockedDir;
        bool flip;
        float bodyRadius = 0.4f;
        int blockMask;

        internal BlinkPhase Phase => cycle.Phase;

        void Awake()
        {
            enemy = GetComponent<Enemy>();
            body = GetComponent<Rigidbody2D>();
            if (bolt == null) bolt = GetComponentInChildren<LightningBolt>();
            var circle = GetComponent<CircleCollider2D>();
            if (circle != null) bodyRadius = circle.radius * Mathf.Abs(transform.lossyScale.x);
            blockMask = LayerMask.GetMask("Walls", "Props", "LowCover");
            cycle = new BlinkCycle(drift, telegraph, strike, recover);
            cycle.Reset(Time.time);
        }

        void Update()
        {
            float now = Time.time;
            var player = PlayerController.Instance;
            bool playerAlive = player != null && !player.Health.IsDead;
            if (!enemy.enabled || enemy.IsStunnedOrBlind || !playerAlive)
            {
                cycle.Reset(now);
                Hide();
                return;
            }
            if (cycle.Tick(now, out var entered))
            {
                Vector2 target = player.transform.position;
                if (entered == BlinkPhase.Telegraph)
                {
                    Blink(target);
                    FeedbackPlayer.Play(blinkProfile, body.position);
                    FeedbackPlayer.Play(telegraphProfile, body.position);
                    lockedDir = (target - body.position).normalized;
                    if (bolt != null) bolt.ShowTelegraph(body.position, lockedDir);
                }
                else if (entered == BlinkPhase.Strike)
                {
                    FeedbackPlayer.Play(strikeProfile, body.position);
                    if (bolt != null) bolt.Fire(body.position, lockedDir);
                }
            }
            if (cycle.Phase == BlinkPhase.Drift || cycle.Phase == BlinkPhase.Recover) Hide();
        }

        public Vector2 Steer(in EnemyContext c) =>
            c.PlayerAlive && cycle.Phase == BlinkPhase.Drift ? c.ChaseDir * driftSpeed : Vector2.zero;

        // Kandidat pertama yang tidak menabrak dinding atau props dan masih punya garis pandang ke pemain
        // (titik di luar arena tertutup dinding, jadi ikut tertolak). Tidak ada yang bebas: tetap di tempat.
        void Blink(Vector2 player)
        {
            var candidates = BlinkTarget.Candidates(player, body.position, blinkDistance, flip);
            flip = !flip;
            foreach (var c in candidates)
            {
                if (Physics2D.OverlapCircle(c, bodyRadius, blockMask) != null) continue;
                if (Physics2D.Linecast(c, player, blockMask).collider != null) continue;
                body.position = c;
                transform.position = c;
                Physics2D.SyncTransforms();
                return;
            }
        }

        void Hide()
        {
            if (bolt != null) bolt.Hide();
        }
    }
}

using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Sang Guru / THE FALLEN KEEPER (spec M5b §8): guru sang Pyromancer, dirasuki Sang Pemadam dan menyerap sisa dua mini boss.
    // Fase 0 Tulang: ayunan dekat, seruduk dari jauh. Fase 1 Sumbu: memadamkan Anglo dari jauh, cahaya pemain ×0,8.
    // Fase 2 Kelam: Cincin Kelam ↔ Hantaman, jeda ×0,65, peredup guru dicabut. Tidak memanggil musuh, tidak menjatuhkan hati.
    [RequireComponent(typeof(MiniBoss))]
    public class GuruBrain : MonoBehaviour, IEnemyBrain
    {
        [SerializeField] ArcSwing swing;
        [SerializeField] ChargeAttack charge;
        [SerializeField] LightSnuffer snuffer;
        [SerializeField] RadialBurst darkRing;
        [SerializeField] LobStrike slam;
        [SerializeField] float snuffDimmer = 0.8f, phase3CooldownScale = 0.65f;
        [SerializeField] float swingRange = 2.2f, snuffInterval = 8f, minRange = 3f, maxRange = 6f;
        [Tooltip("Kilat putih dan getar singkat saat ganti fase.")]
        [SerializeField] FeedbackProfile phaseProfile;

        MiniBoss boss;
        Enemy enemy;
        bool ended;
        int cursor;
        float nextSnuffAt;

        void Awake()
        {
            boss = GetComponent<MiniBoss>();
            enemy = GetComponent<Enemy>();
            enemy.StunIgnoresControlCooldown = true;
            boss.PhaseEntered += OnPhase;
            boss.Dying += _ => End();
        }

        void OnDestroy() => End();

        bool Busy => Active(swing) || Active(charge) || Active(snuffer) || Active(darkRing) || Active(slam);
        static bool Active(BossAttack a) => a != null && a.Busy;

        // Fase 0–1 mendekat untuk mengayun; fase 2 menjaga jarak 3–6 petak seperti Sang Pemadam.
        public Vector2 Steer(in EnemyContext c)
        {
            if (boss.InIntro || Busy || !c.PlayerAlive) return Vector2.zero;
            float d = c.ToPlayer.magnitude;
            if (boss.Phase < 2) return d > swingRange * 0.8f ? c.ChaseDir : Vector2.zero;
            if (d < minRange) return -c.ToPlayer.normalized;
            return d > maxRange ? c.ChaseDir : Vector2.zero;
        }

        void Update()
        {
            if (ended || !enemy.enabled || boss.InIntro) return;
            var p = PlayerController.Instance;
            if (p == null || p.Health.IsDead || enemy.IsStunnedOrBlind || Busy) return;
            float now = Time.time;
            if (boss.Phase == 1 && snuffer != null && now >= nextSnuffAt)
            {
                nextSnuffAt = now + snuffInterval;
                if (snuffer.HasTarget(out _)) { snuffer.Begin(now); return; }
            }
            BossAttack next;
            if (boss.Phase == 2) next = cursor % 2 == 0 ? darkRing : (BossAttack)slam;
            else
            {
                bool close = Vector2.Distance(transform.position, p.transform.position) <= swingRange;
                next = close ? swing : boss.Phase == 0 ? charge : null; // fase Sumbu: hanya mengayun bila dekat
            }
            if (next == null || !next.Ready(now)) return;
            next.Begin(now);
            cursor++;
        }

        void OnPhase(int phase)
        {
            cursor = 0;
            FeedbackPlayer.Play(phaseProfile, transform.position);
            var p = PlayerController.Instance;
            if (phase == 1)
            {
                nextSnuffAt = Time.time + 1f;
                if (p != null) p.SetDimmer(LightDimmers.Guru, snuffDimmer);
            }
            else if (phase == 2)
            {
                if (p != null) p.RemoveDimmer(LightDimmers.Guru);
                foreach (var a in new BossAttack[] { darkRing, slam })
                    if (a != null) a.Cooldown *= phase3CooldownScale;
            }
        }

        // Mati atau dihancurkan: hanya peredup guru yang dicabut; kutukan tetap.
        void End()
        {
            if (ended) return;
            ended = true;
            var p = PlayerController.Instance;
            if (p != null) p.RemoveDimmer(LightDimmers.Guru);
        }
    }
}

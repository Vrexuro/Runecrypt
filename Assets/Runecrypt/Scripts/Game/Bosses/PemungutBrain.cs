using System.Collections;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Pemungut Sumbu (spec M4c §5.4): melayang menjaga jarak 2–4 tile, Ayunan Galah bila pemain dekat, Memungut
    // Anglo/Bara tiap ±10 dtk, fase 2 menambah Nyala Dingin dan memanggil 2 Pelita Sesat sekali.
    // Lentera pecah → terhuyung 1 dtk. Saat mati lentera tersisa pecah dan nyala curian menjadi asal bara roh.
    [RequireComponent(typeof(MiniBoss), typeof(ArcSwing), typeof(LightSnuffer))]
    public class PemungutBrain : MonoBehaviour, IEnemyBrain
    {
        [SerializeField] float minRange = 2f, maxRange = 4f;
        [SerializeField] float swingRange = 1.8f;
        [SerializeField] float firstSnuff = 5f, snuffInterval = 10f, snuffGiveUp = 4f;
        [Tooltip("Jarak pusat Pemungut ke pusat sasaran untuk mulai memungut. Anglo padat 0,8 + tubuh r 0,8 → pusat tidak bisa lebih dekat dari ±1,2.")]
        [SerializeField] float snuffReach = 2f, standOff = 1.5f;
        [SerializeField] float staggerSeconds = 1f;
        [Tooltip("Jeda Nyala Dingin mulai fase 2 (lemparan sudah dipakai sejak fase 1).")]
        [SerializeField] float phase2LobCooldown = 1.4f;
        [Header("Serangan jarak jauh (spike 3 Des 2026)")]
        [Tooltip("Tiap lentera utuh menembakkan kipas terbidik: memecah lentera melemahkan rentetan.")]
        [SerializeField] RadialBurst lanternVolley;
        [Tooltip("Pusaran nyala dari tubuh; mulai fase 2.")]
        [SerializeField] RadialBurst flameSpiral;
        [SerializeField] Enemy summonPrefab;
        [SerializeField] int summonCount = 2;
        [SerializeField] SpriteFlipbook bodyFlipbook;
        [SerializeField] Sprite[] idleFrames, swingFrames;
        [SerializeField] FeedbackProfile swingProfile, snuffProfile;

        MiniBoss boss;
        Enemy enemy;
        ArcSwing swing;
        LobStrike lob;
        LightSnuffer snuffer;
        BreakablePart[] lanterns;
        float nextSnuffAt, staggerUntil, approachUntil = -1f;
        Vector2 snuffAt;
        bool summoned, showingSwing;
        int cursor;

        internal bool Staggered => Time.time < staggerUntil;
        bool Approaching => Time.time < approachUntil;
        bool Busy => swing.Busy || snuffer.Busy || (lob != null && lob.Busy)
            || (lanternVolley != null && lanternVolley.Busy) || (flameSpiral != null && flameSpiral.Busy);

        void Awake()
        {
            boss = GetComponent<MiniBoss>();
            enemy = GetComponent<Enemy>();
            swing = GetComponent<ArcSwing>();
            lob = GetComponent<LobStrike>();
            snuffer = GetComponent<LightSnuffer>();
            lanterns = GetComponentsInChildren<BreakablePart>(true);
            foreach (var l in lanterns) l.Broke += OnLanternBroke;
            boss.PhaseEntered += OnPhase;
            boss.Dying += OnDying;
            nextSnuffAt = Time.time + firstSnuff;
        }

        void Start()
        {
            if (boss.InIntro) StartCoroutine(LightLanterns(boss.Definition.introSeconds));
        }

        public Vector2 Steer(in EnemyContext c)
        {
            if (boss.InIntro || Staggered || Busy || !c.PlayerAlive) return Vector2.zero;
            // Menuju titik berdiri di depan sasaran, bukan pusatnya: Anglo padat menghalangi garis pandang ke pusatnya sendiri.
            if (Approaching) return EnemyNav.Direction(c.Position, snuffAt + (c.Position - snuffAt).normalized * standOff, 0.5f);
            float d = RangeKeeper.Direction(c.ToPlayer.magnitude, minRange, maxRange);
            // Mendekat memutari penghalang; menjauh lurus berlawanan arah pemain (seperti RangedBrain).
            return d > 0f ? c.ChaseDir : c.ToPlayer.normalized * d;
        }

        void Update()
        {
            ShowSwing(swing.Busy);
            var p = PlayerController.Instance;
            if (!enemy.enabled || boss.InIntro || Staggered || enemy.IsStunnedOrBlind || p == null || p.Health.IsDead) return;
            if (Busy) return;
            float now = Time.time;
            Vector2 at = transform.position;
            if (now >= nextSnuffAt && !Approaching) StartSnuff(now);
            if (Approaching)
            {
                // Sasaran bisa padam/habis di tengah jalan: batalkan dan tunggu jadwal berikutnya.
                if (!snuffer.HasTarget(out var target) || (target - snuffAt).sqrMagnitude > 0.01f) { approachUntil = -1f; return; }
                if (Vector2.Distance(at, target) > snuffReach) return;
                approachUntil = -1f;
                snuffer.Begin(now);
                FeedbackPlayer.Play(snuffProfile, target);
                return;
            }
            float toPlayer = Vector2.Distance(at, p.transform.position);
            if (toPlayer <= swingRange && swing.Ready(now))
            {
                swing.Begin(now);
                FeedbackPlayer.Play(swingProfile, at);
            }
            else Ranged(now);
        }

        // Siklus jarak jauh tetap: rentetan lentera → Nyala Dingin (→ pusaran nyala mulai fase 2).
        void Ranged(float now)
        {
            BossAttack next = (cursor % (boss.Phase >= 1 ? 3 : 2)) switch
            {
                0 => lanternVolley,
                1 => lob,
                _ => flameSpiral,
            };
            if (next == null) { cursor++; return; }
            if (!next.Ready(now)) return;
            next.Begin(now);
            cursor++;
        }

        void StartSnuff(float now)
        {
            nextSnuffAt = now + snuffInterval;
            if (!snuffer.HasTarget(out snuffAt)) return; // tidak ada yang menyala: dilewati
            approachUntil = now + snuffGiveUp;
        }

        void OnPhase(int phase)
        {
            if (lob != null) lob.Cooldown = phase2LobCooldown;
            if (summoned) return;
            summoned = true;
            boss.Summon(summonPrefab, summonCount);
        }

        void OnLanternBroke(BreakablePart _)
        {
            staggerUntil = Time.time + staggerSeconds;
            swing.Cancel();
            snuffer.Cancel();
            if (lob != null) lob.Cancel();
            if (lanternVolley != null) lanternVolley.Cancel();
            if (flameSpiral != null) flameSpiral.Cancel();
            approachUntil = -1f;
        }

        // Lentera tersisa pecah, lalu tiap nyala curian terbang ke obor lewat bara roh ruangan terang.
        void OnDying(MiniBoss b)
        {
            foreach (var l in lanterns)
            {
                l.Break();
                if (l.Flame != null)
                {
                    b.ExtraEmbers.Add(l.Flame.transform.position);
                    Destroy(l.Flame);
                }
                else b.ExtraEmbers.Add(l.transform.position);
            }
        }

        void ShowSwing(bool on)
        {
            if (on == showingSwing || bodyFlipbook == null || swingFrames == null || swingFrames.Length == 0) return;
            showingSwing = on;
            bodyFlipbook.SetFrames(on ? swingFrames : idleFrames);
        }

        // Muncul dari gelap: ketiga lentera menyala satu per satu (spec M4c §5.4 intro).
        IEnumerator LightLanterns(float seconds)
        {
            var glass = new SpriteRenderer[lanterns.Length];
            for (int i = 0; i < lanterns.Length; i++)
            {
                glass[i] = lanterns[i].GetComponent<SpriteRenderer>();
                if (glass[i] != null) glass[i].enabled = false;
            }
            for (int i = 0; i < glass.Length; i++)
            {
                float end = Time.time + seconds / (glass.Length + 1);
                while (Time.time < end) yield return null;
                if (glass[i] != null) glass[i].enabled = true;
            }
        }
    }
}

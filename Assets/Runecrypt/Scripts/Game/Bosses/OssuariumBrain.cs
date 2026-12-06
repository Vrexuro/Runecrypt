using System.Collections;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Ossuarium Hidup (spec M4c §5.3): mengejar pelan dan menyeruduk; fase 2 menambah Hujan Serpih di antara
    // seruduk; fase 3 inti terbuka (cahaya aturan, selalu Tersingkap), lebih cepat, jeda seruduk lebih pendek.
    // Tiap masuk fase: satu lapisan rontok dan Tulang Penjaga bangkit.
    [RequireComponent(typeof(MiniBoss), typeof(ChargeAttack))]
    public class OssuariumBrain : MonoBehaviour, IEnemyBrain
    {
        [SerializeField] Enemy summonPrefab;
        [SerializeField] int summonCount = 2;
        [SerializeField] SpriteFlipbook bodyFlipbook;
        [SerializeField] Sprite[] crackedFrames, coreFrames, dazeFrames;
        [Tooltip("Anak inti dengan Light2D + LightSourceBehaviour; aktif mulai fase 3.")]
        [SerializeField] GameObject coreLight;
        [SerializeField] float phase3Speed = 1.25f, phase3Cooldown = 2f;
        [SerializeField] FeedbackProfile shedProfile;
        [Header("Serangan jarak jauh (spike 3 Des 2026): siklus tetap per fase, mudah dipelajari")]
        [Tooltip("Semburan kipas terbidik; dipakai di semua fase.")]
        [SerializeField] RadialBurst volley;
        [Tooltip("Spiral serpih; mulai fase 2.")]
        [SerializeField] RadialBurst spiral;
        [Tooltip("Lingkaran serpih saat seruduk berhenti (mulai pusing).")]
        [SerializeField] RadialBurst impactBurst;
        [SerializeField] int phase3Chain = 2;
        [Header("Intro: serpih tulang berkumpul")]
        [SerializeField] Sprite shardSprite;
        [SerializeField] int introShards = 14;
        [SerializeField] float introRadius = 3.5f;

        MiniBoss boss;
        Enemy enemy;
        ChargeAttack charge;
        SpriteRenderer body;
        Sprite[] currentFrames;
        float speed = 1f;
        int cursor;
        bool showingDaze, wasDazed;

        bool Firing => (volley != null && volley.Busy) || (spiral != null && spiral.Busy) || (impactBurst != null && impactBurst.Busy);

        void Awake()
        {
            boss = GetComponent<MiniBoss>();
            enemy = GetComponent<Enemy>();
            charge = GetComponent<ChargeAttack>();
            body = GetComponent<SpriteRenderer>();
            if (coreLight != null) coreLight.SetActive(false);
            boss.PhaseEntered += OnPhase;
        }

        void Start()
        {
            if (boss.InIntro && shardSprite != null) StartCoroutine(Gather(boss.Definition.introSeconds));
        }

        public Vector2 Steer(in EnemyContext c)
        {
            if (charge.TrySteer(out var d)) return d; // kecepatan gelinding fase 3 ada di charge.SpeedScale
            if (boss.InIntro || Firing || !c.PlayerAlive) return Vector2.zero;
            return c.ChaseDir * speed;
        }

        void Update()
        {
            ShowDaze(charge.Dazed);
            float now = Time.time;
            // Benturan seruduk memuntahkan serpih ke segala arah.
            if (charge.Dazed && !wasDazed && impactBurst != null && impactBurst.Ready(now)) impactBurst.Begin(now);
            wasDazed = charge.Dazed;
            var p = PlayerController.Instance;
            if (!enemy.enabled || boss.InIntro || enemy.IsStunnedOrBlind || p == null || p.Health.IsDead) return;
            if (charge.Busy || Firing) return;
            // Fase 1: seruduk → semburan. Fase 2+: seruduk → spiral → semburan.
            BossAttack next = (cursor % (boss.Phase >= 1 ? 3 : 2)) switch
            {
                0 => charge,
                1 => boss.Phase >= 1 && spiral != null ? spiral : volley,
                _ => volley,
            };
            if (next == null) { cursor++; return; }
            if (!next.Ready(now)) return;
            next.Begin(now);
            cursor++;
        }

        void OnPhase(int phase)
        {
            SetFrames(phase >= 2 && coreFrames.Length > 0 ? coreFrames : crackedFrames);
            boss.Summon(summonPrefab, summonCount);
            FeedbackPlayer.Play(shedProfile, transform.position);
            if (phase < 2) return;
            if (coreLight != null) coreLight.SetActive(true);
            speed = phase3Speed;
            charge.SpeedScale = phase3Speed;
            charge.Chain = phase3Chain;
            charge.Cooldown = phase3Cooldown;
        }

        void SetFrames(Sprite[] frames)
        {
            if (frames == null || frames.Length == 0) return;
            currentFrames = frames;
            if (!showingDaze && bodyFlipbook != null) bodyFlipbook.SetFrames(frames);
            if (body != null) body.sprite = frames[0];
        }

        void ShowDaze(bool dazed)
        {
            if (dazed == showingDaze || bodyFlipbook == null || dazeFrames == null || dazeFrames.Length == 0) return;
            showingDaze = dazed;
            if (!dazed && currentFrames == null) return; // belum ada lapisan rontok: flipbook kembali ke frame prefab
            bodyFlipbook.SetFrames(dazed ? dazeFrames : currentFrames);
        }

        // Serpih dari lantai berkumpul ke titik muncul, tubuh muncul perlahan (spec M4c §5.3 intro).
        IEnumerator Gather(float seconds)
        {
            Vector2 center = transform.position;
            var shards = new Transform[introShards];
            var from = new Vector2[introShards];
            for (int i = 0; i < introShards; i++)
            {
                var go = new GameObject("IntroShard");
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = shardSprite;
                sr.sortingOrder = body != null ? body.sortingOrder + 1 : 1;
                from[i] = center + Random.insideUnitCircle.normalized * Random.Range(introRadius * 0.5f, introRadius);
                go.transform.SetPositionAndRotation(from[i], Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
                shards[i] = go.transform;
            }
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float k = t / seconds;
                for (int i = 0; i < introShards; i++)
                    shards[i].position = Vector2.Lerp(from[i], center, k * k);
                if (body != null) body.color = new Color(1f, 1f, 1f, Mathf.Clamp01((k - 0.4f) / 0.6f));
                yield return null;
            }
            foreach (var s in shards) Destroy(s.gameObject);
            if (body != null) body.color = Color.white;
        }
    }
}

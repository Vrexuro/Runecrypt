using System;
using System.Collections;
using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Mini boss (spec M4c §5.2, §5.5): fase dari sisa HP, kebal saat intro dan pergantian fase, musuh panggilan
    // (di bawah batas 12 musuh hidup), dan hadiah satu hati penuh. Otak boss mendengarkan PhaseEntered.
    [RequireComponent(typeof(Enemy))]
    public class MiniBoss : MonoBehaviour
    {
        public const int MaxAlive = 12;

        [SerializeField] MiniBossDefinition definition;
        [Tooltip("Prefab hati penuh (+2 HP).")]
        [SerializeField] HeartPickup heartPrefab;

        MiniBossPhases phases;
        float introUntil;
        bool defeated;
        readonly List<Enemy> summoned = new List<Enemy>();

        public MiniBossDefinition Definition => definition;
        public Enemy Enemy { get; private set; }
        public int Phase => phases.Phase;
        public bool InIntro => Time.time < introUntil;
        public event Action<int> PhaseEntered;
        public event Action<MiniBoss> Defeated;
        // Sebelum musuh panggilan runtuh, hati, dan Defeated: otak boss menutup urusannya (lentera pecah, ExtraEmbers).
        public event Action<MiniBoss> Dying;
        // Titik tambahan asal bara roh saat ruangan menjadi terang (diisi otak boss sebelum Defeated).
        public readonly List<Vector2> ExtraEmbers = new List<Vector2>();

        public IReadOnlyList<Enemy> Summoned
        {
            get { summoned.RemoveAll(e => e == null || !e.enabled); return summoned; }
        }

        void Awake()
        {
            Enemy = GetComponent<Enemy>();
            phases = new MiniBossPhases(definition.phaseThresholds);
        }

        void OnEnable()
        {
            Enemy.Damaged += OnDamaged;
            Enemy.AnyDied += OnAnyDied;
        }

        void OnDisable()
        {
            Enemy.Damaged -= OnDamaged;
            Enemy.AnyDied -= OnAnyDied;
        }

        public void BeginIntro(float now)
        {
            introUntil = now + definition.introSeconds;
            Enemy.SetInvulnerable(introUntil);
            FeedbackPlayer.Play(definition.introProfile, transform.position);
        }

        void OnDamaged(Enemy e)
        {
            if (defeated || e.CurrentHp <= 0f) return; // pukulan terakhir tidak memicu efek fase setelah mati
            foreach (int p in phases.Advance(e.HpRatio))
            {
                Enemy.SetInvulnerable(Time.time + definition.phaseInvulnerable);
                PhaseEntered?.Invoke(p);
            }
        }

        // Memanggil sampai `count` musuh melingkari boss; dibatasi supaya musuh hidup ≤ 12. Titik di dalam dinding/penghalang
        // atau terlalu dekat pemain dilewati, jadi bisa lebih sedikit. Mengembalikan jumlah yang muncul.
        public int Summon(Enemy prefab, int count, float radius = 1.5f)
        {
            if (prefab == null) return 0;
            int n = Mathf.Min(count, MaxAlive - Enemy.Active.Count);
            Vector2 at = transform.position;
            var player = PlayerController.Instance;
            float offset = UnityEngine.Random.Range(0f, 360f);
            int made = 0;
            // 8 arah di dua cincin; dicoba berselang supaya panggilan tetap tersebar.
            for (int ring = 0; ring < 2 && made < n; ring++)
                for (int i = 0; i < Directions && made < n; i++)
                {
                    float a = (offset + 360f * ((i * 3) % Directions) / Directions) * Mathf.Deg2Rad;
                    var pos = at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (radius + ring);
                    if (Physics2D.OverlapCircle(pos, ClearRadius, LayerMask.GetMask("Walls", "Props", "LowCover")) != null) continue;
                    if (player != null && Vector2.Distance(pos, player.transform.position) < PlayerGap) continue;
                    var s = Instantiate(prefab, pos, Quaternion.identity, transform.parent);
                    s.gameObject.SetActive(true);
                    s.IsSummon = true;
                    summoned.Add(s);
                    StartCoroutine(FadeIn(s));
                    made++;
                }
            return made;
        }

        const int Directions = 8;
        const float ClearRadius = 0.35f, PlayerGap = 1.5f, FadeSeconds = 0.5f;

        // Seperti musuh gelombang (FloorDirector.SpawnAfterFade): memudar masuk tanpa fisika, jadi belum bisa menyentuh
        // atau dikenai. Enemy tetap aktif supaya batas 12 dan CollapseSummoned tetap menghitungnya.
        IEnumerator FadeIn(Enemy e)
        {
            var body = e.GetComponent<Rigidbody2D>();
            var renderers = e.GetComponentsInChildren<SpriteRenderer>();
            var colors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) colors[i] = renderers[i].color;
            if (body != null) body.simulated = false;
            for (float t = 0f; t < FadeSeconds && e != null; t += Time.deltaTime)
            {
                for (int i = 0; i < renderers.Length; i++)
                    if (renderers[i] != null) renderers[i].color = new Color(colors[i].r, colors[i].g, colors[i].b, colors[i].a * t / FadeSeconds);
                yield return null;
            }
            if (e == null) yield break;
            for (int i = 0; i < renderers.Length; i++) if (renderers[i] != null) renderers[i].color = colors[i];
            if (body != null) body.simulated = true;
        }

        public void CollapseSummoned()
        {
            foreach (var s in new List<Enemy>(Summoned)) s.Collapse();
            summoned.Clear();
        }

        void OnAnyDied(Enemy e)
        {
            if (e != Enemy || defeated) return;
            defeated = true;
            Dying?.Invoke(this);
            CollapseSummoned();
            if (heartPrefab != null)
            {
                Vector2 pos = transform.position;
                Instantiate(heartPrefab, pos, Quaternion.identity, transform.parent).Launch(pos, UnityEngine.Random.insideUnitCircle.normalized * 0.8f);
            }
            Defeated?.Invoke(this);
        }
    }
}

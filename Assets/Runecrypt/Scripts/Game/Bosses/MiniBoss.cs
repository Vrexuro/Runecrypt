using System;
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

        // Memanggil sampai `count` musuh melingkari boss; dibatasi supaya musuh hidup ≤ 12. Mengembalikan jumlah yang muncul.
        public int Summon(Enemy prefab, int count, float radius = 1.5f)
        {
            if (prefab == null) return 0;
            int n = Mathf.Min(count, MaxAlive - Enemy.Active.Count);
            Vector2 at = transform.position;
            float offset = UnityEngine.Random.Range(0f, 360f);
            for (int i = 0; i < n; i++)
            {
                float a = (offset + 360f * i / n) * Mathf.Deg2Rad;
                var pos = at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
                var s = Instantiate(prefab, pos, Quaternion.identity, transform.parent);
                s.gameObject.SetActive(true);
                summoned.Add(s);
            }
            return Mathf.Max(0, n);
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

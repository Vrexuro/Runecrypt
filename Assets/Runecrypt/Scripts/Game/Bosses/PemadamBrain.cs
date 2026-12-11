using System;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Sang Pemadam (spec M5a §4, GDD §6.3). Fase dari MiniBoss: 0 Penjaga, 1 Pemadam, 2 Kelaparan.
    // Fase 0: Cincin Kelam ↔ Hantaman, memanggil Pelita Sesat. Fase 1: cahaya pemain ×0,7, kristal dan tiang muncul,
    // Hantaman beruntun lalu Hantaman Besar. Fase 2: serangan lebih rapat, damage diterima ×0,5 (×1,5 saat stun).
    [RequireComponent(typeof(MiniBoss))]
    public class PemadamBrain : MonoBehaviour, IEnemyBrain
    {
        [SerializeField] RadialBurst darkRing;
        [SerializeField] LobStrike slam;
        [SerializeField] LobStrike bigSlam;
        [SerializeField] Enemy pelitaPrefab;
        [SerializeField] GameObject iceCrystalPrefab, pillarPrefab;
        [Tooltip("Relatif tengah ruang boss: 2 Kristal Es lalu 2 Tiang Petir (fase 2).")]
        [SerializeField] Vector2[] propOffsets = new Vector2[0];
        [SerializeField] float summonEvery = 10f;
        [SerializeField] int summonCount = 2, maxSummons = 4;
        [SerializeField] float minRange = 3f, maxRange = 6f;
        [SerializeField] float chainSlamCooldown = 0.5f, phase3CooldownScale = 0.65f, stunHold = 1.5f;
        [SerializeField] float hungerTakenScale = 0.5f, stunnedTakenScale = 1.5f;

        // Vignette gelap HUD (fase Kelaparan).
        public static event Action<bool> HungerChanged;

        MiniBoss boss;
        Enemy enemy;
        Vector2 arena;
        bool arenaSet, hungry, wasStunned, ended;
        float nextSummon;
        int cursor;

        void Awake()
        {
            boss = GetComponent<MiniBoss>();
            enemy = GetComponent<Enemy>();
            enemy.StunIgnoresControlCooldown = true;
            boss.PhaseEntered += OnPhase;
            boss.Dying += _ => End();
        }

        void Start() => nextSummon = Time.time + summonEvery; // panggilan pertama setelah satu periode

        void OnDestroy() => End();

        // Tengah ruang boss untuk propOffsets; FloorDirector mengisinya saat memunculkan boss.
        public void SetArena(Vector2 center) { arena = center; arenaSet = true; }

        bool Busy => (darkRing != null && darkRing.Busy) || (slam != null && slam.Busy) || (bigSlam != null && bigSlam.Busy);

        // Menjaga jarak 3–6 tile: mundur kalau terlalu dekat, mengejar kalau terlalu jauh, diam saat menyerang.
        public Vector2 Steer(in EnemyContext c)
        {
            if (boss.InIntro || Busy || !c.PlayerAlive) return Vector2.zero;
            float d = c.ToPlayer.magnitude;
            if (d < minRange) return -c.ToPlayer.normalized;
            if (d > maxRange) return c.ChaseDir;
            return Vector2.zero;
        }

        void Update()
        {
            if (ended || !enemy.enabled) return;
            float now = Time.time;
            if (hungry)
            {
                bool stunned = enemy.IsStunned;
                if (stunned && !wasStunned) enemy.Stun(now + stunHold); // Ledakan Cahaya menahannya 1,5 dtk
                wasStunned = stunned;
                enemy.DamageTakenScale = stunned ? stunnedTakenScale : hungerTakenScale;
            }
            if (boss.InIntro) { nextSummon = now + summonEvery; return; }
            var p = PlayerController.Instance;
            if (p == null || p.Health.IsDead || enemy.IsStunnedOrBlind) return;

            if (boss.Phase == 0 && now >= nextSummon)
            {
                nextSummon = now + summonEvery;
                int room = maxSummons - boss.Summoned.Count;
                if (room > 0) boss.Summon(pelitaPrefab, Mathf.Min(summonCount, room));
            }
            if (Busy) return;
            var next = NextAttack();
            if (next == null) { cursor++; return; }
            if (!next.Ready(now)) return;
            next.Begin(now);
            cursor++;
        }

        // Fase 0: Cincin → Hantaman. Fase 1+: Cincin → Hantaman ×3 → Hantaman Besar.
        BossAttack NextAttack()
        {
            if (boss.Phase == 0) return cursor % 2 == 0 ? darkRing : (BossAttack)slam;
            int i = cursor % 5;
            return i == 0 ? darkRing : i == 4 ? bigSlam : (BossAttack)slam;
        }

        void OnPhase(int phase)
        {
            cursor = 0;
            if (phase == 1)
            {
                var p = PlayerController.Instance;
                if (p != null) p.SetDimmer(LightDimmers.Pemadam, 0.7f);
                SpawnProps();
                if (slam != null) slam.Cooldown = chainSlamCooldown;
            }
            else if (phase == 2 && !hungry)
            {
                hungry = true;
                enemy.DamageTakenScale = hungerTakenScale;
                foreach (BossAttack a in new BossAttack[] { darkRing, slam, bigSlam })
                    if (a != null) a.Cooldown *= phase3CooldownScale;
                HungerChanged?.Invoke(true);
            }
        }

        void SpawnProps()
        {
            Vector2 center = arenaSet ? arena : (Vector2)transform.position;
            for (int i = 0; i < propOffsets.Length; i++)
            {
                var prefab = i < 2 ? iceCrystalPrefab : pillarPrefab;
                if (prefab == null) continue;
                var go = Instantiate(prefab, center + propOffsets[i], Quaternion.identity, transform.parent);
                go.SetActive(true);
            }
        }

        // Mati atau dihancurkan: cahaya pemain dan pengali kembali normal, vignette hilang.
        void End()
        {
            if (ended) return;
            ended = true;
            var p = PlayerController.Instance;
            if (p != null) p.RemoveDimmer(LightDimmers.Pemadam);
            if (enemy != null) enemy.DamageTakenScale = 1f;
            if (hungry) HungerChanged?.Invoke(false);
        }
    }
}

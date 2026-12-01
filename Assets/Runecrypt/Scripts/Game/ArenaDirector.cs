using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runecrypt.Game
{
    // Loop arena prototipe: ruangan demi ruangan tanpa akhir, masing-masing 3 gelombang (spec M2.6 §5.2),
    // layar tumbang, dan ulang dengan R.
    public class ArenaDirector : MonoBehaviour
    {
        [Tooltip("Jenis musuh arena; susunan tiap gelombang dipilih dari budget (rencana M3a Task 5).")]
        [SerializeField] List<Enemy> enemyPrefabs = new List<Enemy>();
        [SerializeField] Transform[] spawnPoints;
        [SerializeField] float minSpawnDistance = 4f;
        [SerializeField] float waveDelay = 3f;
        [SerializeField] float spawnFade = 0.5f;
        [SerializeField] int maxPerWave = 8;
        [SerializeField] int wavesPerRoom = 3;
        [SerializeField] int nextWaveAtAlive = 4;
        [SerializeField] int maxAlive = 12;

        // shortcut: pickup relic setiap ruangan hanya untuk mencoba relic di M2, diganti ruang harta di M4.
        [Header("Relic (M2)")]
        [SerializeField] List<RelicDefinition> relicPool = new List<RelicDefinition>();
        [SerializeField] RelicPickup relicPickupPrefab;
        [SerializeField] Vector2 pickupPoint;

        // shortcut: hadiah skill bergantian dengan relic per ruangan (spec Skill Senjata §5.5), diganti peti di M4.
        [Header("Skill senjata (M3s)")]
        [SerializeField] List<SkillDefinition> skillPool = new List<SkillDefinition>();
        [SerializeField] SkillPickup skillPickupPrefab;
        [Tooltip("Jeda sebelum ruangan berikutnya setelah hadiah skill: pickup hilang saat ruangan dimulai.")]
        [SerializeField] float skillRewardDelay = 8f;

        [Header("Seed")]
        [Tooltip("Kosong = seed acak tiap run. Isi kode seperti K7Q2-9XMA untuk mengulang run yang sama (debug).")]
        [SerializeField] string debugSeed = "";

        RelicPickup currentPickup;

        RunecryptControls controls;
        PlayerController player;
        WaveSchedule schedule;
        int alive;   // termasuk musuh yang sedang fade masuk
        readonly Queue<Enemy> pending = new Queue<Enemy>(); // belum keluar karena batas musuh hidup
        // Hanya musuh yang dimunculkan arena yang dihitung; Mimik dari peti (M3b) dan musuh lain tidak.
        readonly HashSet<Enemy> spawned = new HashSet<Enemy>();

        internal int Alive => alive;
        internal int Wave => schedule.Wave;
        internal int Pending => pending.Count;
        internal Enemy[] PendingTypes => pending.ToArray();
        float nextWaveAt, fps;
        bool playerDead;

        void Awake()
        {
            GamePause.IsPaused = false; // state statis dari run sebelumnya (ulang dengan R)
            RemainsRegistry.Clear();
            Time.timeScale = 1f;
            // Satu scene arena = satu run. Seed baru tiap run (termasuk ulang dengan R), kecuali dipaksa.
            if (RunSeed.TryParse(debugSeed, out var forced)) Run.ForceNextSeed(forced);
            Run.BeginNext();
            controls = new RunecryptControls();
            schedule = new WaveSchedule(wavesPerRoom, nextWaveAtAlive, maxAlive, maxPerWave);
        }

        void OnEnable()
        {
            Enemy.AnyDied += OnEnemyDied;
            controls.Enable();
        }

        void OnDisable()
        {
            Enemy.AnyDied -= OnEnemyDied;
            controls.Disable();
        }

        void OnDestroy() => controls.Dispose();

        void Start()
        {
            player = PlayerController.Instance;
            player.Died += OnPlayerDied;
            nextWaveAt = Time.time + 1f;
        }

        void Update()
        {
            fps = Mathf.Lerp(fps, 1f / Mathf.Max(Time.unscaledDeltaTime, 1e-4f), 0.1f);

            if (playerDead)
            {
                if (controls.Gameplay.Restart.WasPressedThisFrame())
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }

            if (Time.time >= nextWaveAt && schedule.ShouldStartNextWave(alive, pending.Count)) StartWave();
            if (pending.Count > 0) SpawnPending();
        }

        void StartWave()
        {
            var costs = enemyPrefabs.Select(e => e.Definition.cost).ToList();
            var picks = SpawnBudget.Compose(schedule.NextWaveSize(), costs, Run.Random.Stream("wave"), maxPerWave);
            if (picks.Count == 0) picks.Add(costs.IndexOf(costs.Min())); // gelombang tidak pernah kosong
            schedule.AdvanceWave(picks.Count);
            if (schedule.IsRoomStart) RoomEvents.RaiseStarted(); // satu ruangan = 3 gelombang (spec M2.6 §5.2)
            foreach (int i in picks) pending.Enqueue(enemyPrefabs[i]);
        }

        // Keluarkan musuh yang menunggu sampai batas musuh hidup penuh.
        void SpawnPending()
        {
            int n = Mathf.Min(pending.Count, schedule.CanSpawnNow(alive));
            if (n <= 0) return;
            Vector2 p = player.transform.position;
            var far = spawnPoints.Where(s => Vector2.Distance(s.position, p) >= minSpawnDistance).ToList();
            if (far.Count == 0) far = spawnPoints.ToList();
            Shuffle(far, Run.Random.Stream("spawn"));
            alive += n;
            for (int i = 0; i < n; i++) StartCoroutine(SpawnAfterFade(pending.Dequeue(), far[i % far.Count].position));
        }

        IEnumerator SpawnAfterFade(Enemy prefab, Vector3 pos)
        {
            var enemy = Instantiate(prefab, pos, Quaternion.identity);
            spawned.Add(enemy);
            var body = enemy.GetComponent<Rigidbody2D>();
            var renderers = enemy.GetComponentsInChildren<SpriteRenderer>();
            enemy.enabled = false;
            body.simulated = false;
            // shortcut: fade alfa sebagai pengganti efek asap gelap 0,5 detik; asap partikel di M2
            for (float t = 0f; t < spawnFade; t += Time.deltaTime)
            {
                foreach (var r in renderers) r.color = new Color(1f, 1f, 1f, t / spawnFade);
                yield return null;
            }
            foreach (var r in renderers) r.color = Color.white;
            enemy.enabled = true;
            body.simulated = true;
        }

        void OnEnemyDied(Enemy e)
        {
            if (!spawned.Remove(e)) return;
            alive = Mathf.Max(0, alive - 1);
            if (schedule.RoomDone(alive, pending.Count))
            {
                nextWaveAt = Time.time + (SpawnReward(schedule.Room) == RewardKind.Skill ? skillRewardDelay : waveDelay);
            }
        }

        internal RelicPickup CurrentRelicPickup => currentPickup;

        // Ruangan ganjil memberi skill, genap relic. Kalau semua skill sedang dibawa atau tergeletak, relic.
        internal RewardKind SpawnReward(int room)
        {
            if (RoomReward.ForRoom(room) == RewardKind.Skill && TrySpawnSkill()) return RewardKind.Skill;
            SpawnRelicPickup();
            return RewardKind.Relic;
        }

        bool TrySpawnSkill()
        {
            if (skillPickupPrefab == null || player == null) return false;
            var taken = new List<SkillDefinition>();
            for (int i = 0; i < SkillLoadout.Slots; i++) if (player.Skills.Get(i) != null) taken.Add(player.Skills.Get(i));
            foreach (var p in SkillPickup.OnFloor) if (p.Skill != null) taken.Add(p.Skill);
            var skill = RelicPicker.PickUnowned(skillPool, taken, Run.Random.Stream("skill"));
            if (skill == null) return false;
            var pickup = Instantiate(skillPickupPrefab, pickupPoint, Quaternion.identity);
            pickup.gameObject.SetActive(true);
            pickup.Init(skill);
            return true;
        }

        void SpawnRelicPickup()
        {
            if (relicPickupPrefab == null || player == null || currentPickup != null) return;
            var relic = RelicPicker.PickUnowned(relicPool, player.Relics, Run.Random.Stream("relic"));
            if (relic == null) return; // semua relic sudah dimiliki
            currentPickup = Instantiate(relicPickupPrefab, pickupPoint, Quaternion.identity);
            currentPickup.Init(relic);
        }

        void OnPlayerDied()
        {
            playerDead = true;
            GamePause.IsPaused = true; // supaya hit-stop yang sedang berjalan tidak mengembalikan timeScale ke 1
            Time.timeScale = 0f;
        }

        static void Shuffle<T>(IList<T> list, System.Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        void OnGUI()
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = 22 };
            style.normal.textColor = Color.white;
            float hp = player != null ? player.Health.Current : 0f;
            float maxHp = player != null ? player.Health.Max : 6f;
            GUI.Label(new Rect(16, 12, 1000, 30), $"HP {hp:0.#}/{maxHp:0.#}   Ruangan {schedule.Room} gelombang {schedule.WaveInRoom}   FPS {fps:0}   Seed {Run.Seed}", style);
            // M3s: slot skill sementara berupa teks (HUD berikon di M5).
            if (player != null)
            {
                string[] keys = { "Q/LT", "E/LB" };
                for (int i = 0; i < SkillLoadout.Slots; i++)
                {
                    var s = player.Skills.Get(i);
                    float left = player.Skills.Remaining(i, Time.time);
                    string state = s == null ? "kosong" : $"{s.displayName} ({(left > 0f ? left.ToString("0.0") + " dtk" : "siap")})";
                    GUI.Label(new Rect(16, 68 + i * 28, 1000, 30), $"{keys[i]}: {state}", style);
                }
                if (player.SkillUnderfoot != null && player.Skills.IsFull)
                    GUI.Label(new Rect(16, 124, 1200, 30), $"Tukar dengan {player.SkillUnderfoot.Skill.displayName}: tekan Q atau E", style);
            }
            if (player != null && player.Relics.Count > 0)
                GUI.Label(new Rect(16, 40, 1200, 30), "Relic: " + string.Join(", ", player.Relics.Select(r => r.displayName)), style);

            if (!playerDead) return;
            var big = new GUIStyle(style) { fontSize = 40, alignment = TextAnchor.MiddleCenter };
            big.normal.textColor = new Color(1f, 0.8f, 0.4f);
            GUI.Label(new Rect(0, Screen.height / 2f - 40, Screen.width, 80), "Tumbang. Tekan R untuk ulang", big);
        }
    }
}

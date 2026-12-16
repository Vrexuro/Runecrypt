using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runecrypt.Game
{
    // Satu lantai makam dari seed (spec M4a §6.1, §6.4–6.6, §6.9): generator, cap ruangan, pindah ruangan dengan
    // layar meredup, pintu terkunci sampai bersih, gelombang dari jadwal lantai, ruang harta, ruang boss sementara.
    public class FloorDirector : MonoBehaviour
    {
        [SerializeField] FloorSpec spec = new FloorSpec();
        [SerializeField] RoomLayoutDefinition[] layouts;
        [SerializeField] RoomPalette palette;
        [SerializeField] List<Enemy> enemyPrefabs = new List<Enemy>();
        [SerializeField] List<RelicDefinition> relicPool = new List<RelicDefinition>();
        [SerializeField] List<SkillDefinition> skillPool = new List<SkillDefinition>();
        [SerializeField] RelicPickup relicPickupPrefab;
        [SerializeField] SkillPickup skillPickupPrefab;
        [Header("Ruangan terang (spec 2026-12-03)")]
        [SerializeField] WallTorch torchPrefab;
        [SerializeField] EmberSpirit emberPrefab;
        [SerializeField] WallScript wallScript;
        [SerializeField] FeedbackProfile roomLitProfile;
        [Tooltip("M5c: jeruji turun dan naik, sekali per ruangan.")]
        [SerializeField] FeedbackProfile gateCloseProfile, gateOpenProfile;
        [Tooltip("Kedalaman lantai; naskah tulisan dinding hanya untuk kedalaman 1 (lapisan dalam: obor tanpa tulisan).")]
        [SerializeField] int depth = 1;
        [SerializeField] float fadeSeconds = 0.3f;
        [SerializeField] float firstWaveDelay = 1f;
        [SerializeField] float waveDelay = 1.5f;
        [SerializeField] float spawnFade = 0.5f;
        [SerializeField] float minSpawnDistance = 5f;
        [SerializeField] int maxPerWave = 8;
        [SerializeField] int nextWaveAtAlive = 4;
        [SerializeField] int maxAlive = 12;
        [Tooltip("Ruang boss sementara (sebelum Sang Pemadam di M5): satu gelombang penutup dengan budget ini.")]
        [SerializeField] int bossWaveBudget = 12;
        [Tooltip("Boss akhir di ruang boss (Sang Pemadam). Kosong = satu gelombang bossWaveBudget seperti dulu.")]
        [SerializeField] MiniBoss finalBoss;
        [Tooltip("Mini boss per slot (spec M4c §5.5): indeks 0 = ruang bersih ke-5, 1 = ke-10. Kosong = gelombang ×1,5.")]
        [SerializeField] List<MiniBoss> miniBosses = new List<MiniBoss>();
        [Tooltip("Peti berisiko setelah mini boss (spec 2026-12-16). Kosong = tanpa peti.")]
        [SerializeField] BossChest miniChestPrefab;
        [Tooltip("Peti aman di ruang harta. Kosong = relic dan skill langsung tergeletak.")]
        [SerializeField] TreasureChest treasureChestPrefab;
        [Tooltip("Kosong = seed acak tiap run. Isi kode seperti K7Q2-9XMA untuk mengulang run yang sama (debug).")]
        [SerializeField] string debugSeed = "";

        static readonly Vector2Int[] TreasureTiles = { new Vector2Int(12, 8), new Vector2Int(17, 8) };
        static readonly Vector2Int TreasureChestTile = new Vector2Int(14, 10); // +0,5 petak = tengah ruangan, di belakang hadiah

        readonly Dictionary<FloorRoom, RoomInstance> instances = new Dictionary<FloorRoom, RoomInstance>();
        readonly Dictionary<FloorRoom, string> layoutNames = new Dictionary<FloorRoom, string>();
        readonly Dictionary<FloorRoom, string> layoutTitles = new Dictionary<FloorRoom, string>();
        readonly HashSet<FloorRoom> visited = new HashSet<FloorRoom>();
        readonly HashSet<FloorRoom> cleared = new HashSet<FloorRoom>();
        readonly Queue<Enemy> pending = new Queue<Enemy>();
        readonly HashSet<Enemy> spawned = new HashSet<Enemy>();
        readonly Dictionary<FloorRoom, RoomIllumination> illuminations = new Dictionary<FloorRoom, RoomIllumination>();
        readonly List<Vector2> fallen = new List<Vector2>(); // tempat musuh gelombang tumbang di ruangan saat ini

        RunecryptControls controls;
        PlayerController player;
        ScreenFade fade;
        CameraFollow cameraFollow;
        WaveSchedule schedule;
        RoomPlan plan;
        int alive;
        float nextWaveAt;
        bool inCombat;
        RunSession session;
        FinaleDirector finale;
        MiniBoss pendingMiniBoss; // prefab slot ruangan ini, muncul setelah firstWaveDelay

        public FloorLayout Layout { get; private set; }
        public FloorRoom Current { get; private set; }
        public RoomInstance CurrentInstance => Current != null ? instances[Current] : null;
        public IEnumerable<RoomInstance> Instances => instances.Values;
        public IReadOnlyCollection<FloorRoom> Visited => visited;
        public FloorProgress Progress { get; private set; }
        public bool Transitioning { get; private set; }
        public bool PlayerDead { get; private set; }
        public bool FloorDone { get; private set; }
        internal bool InCombat => inCombat;
        public int WaveInRoom => inCombat && schedule != null ? schedule.WaveInRoom : 0;
        public int WavesInRoom => plan != null ? plan.Waves : 0;
        internal int Alive => alive;
        internal IEnumerable<string> LayoutNames => Layout.Rooms.Select(r => layoutNames[r]);
        internal string LayoutNameOf(FloorRoom r) => layoutNames[r];
        // Nama ruangan untuk kartu masuk ruangan (spec HUD Inggris §7.1); kosong = tanpa subjudul.
        public string RoomTitleOf(FloorRoom r) => layoutTitles.TryGetValue(r, out var t) ? t : "";
        // Arena atau slot mini boss: kartu ruangan diganti banner nama boss (spec HUD Inggris §7.1).
        public bool IsArena(FloorRoom r) => arenaRooms.Contains(r) || (r == Current && (pendingMiniBoss != null || ActiveMiniBoss != null));
        readonly HashSet<FloorRoom> arenaRooms = new HashSet<FloorRoom>(); // sudah dicetak ulang sebagai arena
        internal IReadOnlyList<Vector2> FallenInRoom => fallen;
        internal RoomIllumination IlluminationOf(FloorRoom r) => illuminations.TryGetValue(r, out var g) ? g : null;

        public event Action<int, int> WaveStarted;   // gelombang ke-n dari total
        public event Action<FloorRoom> RoomEntered;
        public event Action FloorCompleted;
        public event Action<MiniBoss> MiniBossStarted;
        public event Action<FloorRoom> RoomCleared;    // ruangan saat ini baru saja bersih (Peta Lentera)
        public MiniBoss ActiveMiniBoss { get; private set; }

        internal void Configure(FloorSpec spec, RoomLayoutDefinition[] layouts, RoomPalette palette, List<Enemy> enemies,
            List<RelicDefinition> relics, List<SkillDefinition> skills, RelicPickup relicPrefab, SkillPickup skillPrefab,
            float fadeSeconds, float waveDelay)
        {
            this.spec = spec; this.layouts = layouts; this.palette = palette; enemyPrefabs = enemies;
            relicPool = relics; skillPool = skills; relicPickupPrefab = relicPrefab; skillPickupPrefab = skillPrefab;
            this.fadeSeconds = fadeSeconds; this.waveDelay = waveDelay;
        }

        internal void ConfigureIllumination(WallTorch torch, EmberSpirit ember, WallScript script, int depth = 1)
        {
            torchPrefab = torch; emberPrefab = ember; wallScript = script; this.depth = depth;
        }

        internal void ConfigureMiniBosses(List<MiniBoss> list) => miniBosses = list;
        internal void ConfigureMiniChest(BossChest prefab) => miniChestPrefab = prefab;
        internal void ConfigureTreasureChest(TreasureChest prefab) => treasureChestPrefab = prefab;
        internal void ConfigureFinalBoss(MiniBoss boss) => finalBoss = boss;

        void Awake()
        {
            GamePause.IsPaused = false; // state statis dari run sebelumnya (ulang dengan R)
            RemainsRegistry.Clear();
            Time.timeScale = 1f;
            if (RunSeed.TryParse(debugSeed, out var forced)) Run.ForceNextSeed(forced);
            Run.BeginNext();
            session = GetComponent<RunSession>();
            if (session == null) session = gameObject.AddComponent<RunSession>();
            controls = new RunecryptControls();
            fade = GetComponent<ScreenFade>();
            if (fade == null) fade = gameObject.AddComponent<ScreenFade>();
            Progress = new FloorProgress(spec.enemyRooms, maxPerWave: maxPerWave);
            BuildFloor();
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

        void BuildFloor()
        {
            var rng = Run.Random.Stream("floor");
            Layout = FloorGenerator.Generate(rng, spec);
            var enemyDefs = layouts.Where(l => l.kind == RoomKind.Enemy).Select(l => (l, l.tier)).ToList();
            var bag = new LayoutBag<RoomLayoutDefinition>(enemyDefs, rng);
            var ordered = Layout.Rooms.OrderBy(r => r.Distance).ThenBy(r => r.Cell.x).ThenBy(r => r.Cell.y).ToList();
            int enemyIndex = 0;
            foreach (var room in ordered)
            {
                RoomMap map;
                if (room.Kind == RoomKind.Enemy)
                {
                    var def = bag.Next(++enemyIndex, out bool fx, out bool fy);
                    map = def.Map.Mirror(fx, fy);
                    layoutNames[room] = $"{def.displayName}{(fx ? "|x" : "")}{(fy ? "|y" : "")}";
                    layoutTitles[room] = def.title;
                }
                else
                {
                    var def = layouts.First(l => l.kind == room.Kind);
                    map = def.Map;
                    layoutNames[room] = def.displayName;
                    layoutTitles[room] = def.title;
                }
                StampRoom(room, map);
            }
            // M5b: Ruang Terdalam jauh dari grid, tanpa pintu dan tanpa minimap (spec §7).
            finale = GetComponent<FinaleDirector>();
            var deepest = layouts.FirstOrDefault(l => l.kind == RoomKind.Deepest);
            if (finale == null || deepest == null) return;
            var inst = RoomStamper.Stamp(deepest.Map, palette, DeepestOrigin, transform, "Room_Deepest", new DoorSide[0]);
            inst.SetLive(false);
            finale.Init(this, instances[Layout.Boss], inst);
        }

        RoomInstance StampRoom(FloorRoom room, RoomMap map)
        {
            var open = Layout.Exits(room).Select(e => e.side).ToList();
            var origin = new Vector2Int(room.Cell.x * RoomMap.Width, room.Cell.y * RoomMap.Height);
            var inst = RoomStamper.Stamp(map, palette, origin, transform, $"Room_{room.Cell.x}_{room.Cell.y}_{room.Kind}", open);
            foreach (var g in inst.Gates) { g.PlayerExited += OnGateExited; DressGate(room, g); }
            // Sebelum SetLive(false): obor dan lampu ruangan ikut nonaktif bersama ruangannya.
            if (room.Kind == RoomKind.Enemy && torchPrefab != null && emberPrefab != null)
                illuminations[room] = RoomIllumination.Attach(inst, torchPrefab, emberPrefab, TorchSlots.Pick(map), roomLitProfile);
            inst.SetLive(false);
            instances[room] = inst;
            return inst;
        }

        // Ruang slot mini boss dicetak ulang dengan arena berceleh lebar (spec arena 2026-12-06) supaya boss besar tidak tersangkut.
        // M5b §12: pintu ke ruang harta berbingkai emas; pintu ke ruang boss memakai hiasan dari MiniBossDefinition boss akhir.
        void DressGate(FloorRoom room, DoorGate gate)
        {
            var next = Layout.At(room.Cell + FloorLayout.Step(gate.Side));
            if (next == null) return;
            var size = gate.Side == DoorSide.Up || gate.Side == DoorSide.Down ? new Vector3(2f, 1f, 1f) : new Vector3(1f, 3f, 1f);
            if (next.Kind == RoomKind.Treasure && palette.treasureDoorFrame != null)
            {
                var frame = new GameObject("GoldFrame").AddComponent<SpriteRenderer>();
                frame.sprite = palette.treasureDoorFrame;
                frame.sortingOrder = 1;
                frame.transform.SetParent(gate.transform, false);
                frame.transform.localScale = size; // sprite 1 petak direntangkan selebar celah, seperti jeruji
            }
            var door = next.Kind == RoomKind.Boss && finalBoss != null ? finalBoss.Definition.doorPrefab : null;
            if (door != null)
            {
                var d = Instantiate(door, gate.transform, false);
                d.transform.localScale = size;
                d.SetActive(true);
            }
        }

        static readonly Vector2Int DeepestOrigin = new Vector2Int(-10 * RoomMap.Width, -10 * RoomMap.Height);

        void SwapToArenaIfMiniBossSlot(FloorRoom room)
        {
            if (room.Kind != RoomKind.Enemy || cleared.Contains(room) || arenaRooms.Contains(room)) return;
            var arenas = layouts.Where(l => l.kind == RoomKind.Arena).ToArray();
            if (arenas.Length == 0 || !Progress.PlanNext().MiniBossSlot) return;
            var def = arenas[Run.Random.Stream("arena").Next(arenas.Length)];
            Destroy(instances[room].gameObject); // illumination anak ruangan, ikut hancur
            illuminations.Remove(room);
            StampRoom(room, def.Map);
            layoutNames[room] = "arena " + def.displayName;
            layoutTitles[room] = def.title;
            arenaRooms.Add(room);
        }

        void Start()
        {
            player = PlayerController.Instance;
            if (player != null) player.Died += OnPlayerDied;
            cameraFollow = FindFirstObjectByType<CameraFollow>();
            Arrive(Layout.Start, null);
        }

        void OnGateExited(DoorGate gate)
        {
            if (Transitioning || inCombat || PlayerDead || Current == null) return;
            var next = Layout.At(Current.Cell + FloorLayout.Step(gate.Side));
            if (next != null) EnterRoom(next, gate.Side);
        }

        // via = sisi pintu ruangan lama yang dilewati pemain.
        public void EnterRoom(FloorRoom target, DoorSide via)
        {
            if (Transitioning) return;
            StartCoroutine(Transition(target, via));
        }

        IEnumerator Transition(FloorRoom target, DoorSide via)
        {
            Transitioning = true;
            yield return fade.FadeOutIn(fadeSeconds, () => Arrive(target, via));
            Transitioning = false;
            if (inCombat) nextWaveAt = Time.time + firstWaveDelay;
        }

        void Arrive(FloorRoom target, DoorSide? via)
        {
            PickupFx.ClearAll(); // pose, banner, dan ikon terbang tidak terbawa ke ruangan lain
            if (Current != null) instances[Current].SetLive(false);
            SwapToArenaIfMiniBossSlot(target);
            Current = target;
            var inst = instances[target];
            inst.SetLive(true);
            PlacePlayer(inst, via);
            if (cameraFollow != null) cameraFollow.SetRoom(inst.WorldRect, snap: true);
            bool firstVisit = visited.Add(target);
            if (target.Kind == RoomKind.Boss) session.ReachedBoss = true;

            if ((target.Kind == RoomKind.Enemy || target.Kind == RoomKind.Boss) && !cleared.Contains(target))
                BeginCombat(target);
            else
                RefreshGates();
            if (target.Kind == RoomKind.Treasure && firstVisit) PlaceTreasure(inst);
            RoomEntered?.Invoke(target);
        }

        void PlacePlayer(RoomInstance inst, DoorSide? via)
        {
            if (player == null) return;
            Vector2 pos = inst.CellCenter(new Vector2Int(RoomMap.Width / 2, RoomMap.Height / 2));
            if (via.HasValue)
            {
                var entry = FloorLayout.Opposite(via.Value);
                if (inst.Gate(entry) != null)
                    pos = (Vector2)inst.Gate(entry).transform.position + (Vector2)FloorLayout.Step(via.Value) * 2.5f;
            }
            player.transform.position = pos;
            var body = player.GetComponent<Rigidbody2D>();
            if (body != null) { body.position = pos; body.linearVelocity = Vector2.zero; }
        }

        void BeginCombat(FloorRoom room)
        {
            inCombat = true;
            bool final = room.Kind == RoomKind.Boss && finalBoss != null;
            plan = room.Kind == RoomKind.Boss ? new RoomPlan(1, final, _ => final ? 0 : bossWaveBudget) : Progress.PlanNext();
            int slot = Progress.Cleared / 5;
            pendingMiniBoss = final ? finalBoss : plan.MiniBossSlot && slot < miniBosses.Count ? miniBosses[slot] : null;
            schedule = new WaveSchedule(plan.Waves, nextWaveAtAlive, maxAlive, maxPerWave, plan.WaveSize);
            alive = 0;
            pending.Clear();
            fallen.Clear();
            nextWaveAt = float.MaxValue; // mulai setelah layar terang lagi (Transition)
            RefreshGates();
            FeedbackPlayer.Play(gateCloseProfile, CurrentInstance.WorldRect.center);
            RoomEvents.RaiseStarted();
        }

        // Terkunci selama bertarung; pintu ke ruang boss terkunci sampai semua ruang musuh bersih.
        internal void RefreshGates()
        {
            var inst = CurrentInstance;
            if (inst == null) return;
            foreach (var g in inst.Gates)
            {
                var next = Layout.At(Current.Cell + FloorLayout.Step(g.Side));
                g.Locked = inCombat || (next != null && next.Kind == RoomKind.Boss && !Progress.BossUnlocked);
            }
        }

        void Update()
        {
            if (PlayerDead || FloorDone)
            {
                // Debug (Editor/development build saja): R sebelum layar akhir muncul; huruf R milik input nama setelahnya.
                if ((Application.isEditor || Debug.isDebugBuild) && !EndScreen.IsOpen && controls.Gameplay.Restart.WasPressedThisFrame()) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }
            if (!inCombat || Transitioning) return;
            if (pendingMiniBoss != null || ActiveMiniBoss != null)
            {
                if (pendingMiniBoss != null && Time.time >= nextWaveAt) SpawnMiniBoss();
                return; // ruang mini boss tanpa gelombang
            }
            if (Time.time >= nextWaveAt && schedule.ShouldStartNextWave(alive, pending.Count)) StartWave();
            if (pending.Count > 0) SpawnPending();
        }

        void StartWave()
        {
            var costs = enemyPrefabs.Select(e => e.Definition.cost).ToList();
            int budget = schedule.NextWaveSize();
            var picks = SpawnBudget.Compose(budget, costs, Run.Random.Stream("wave"), Mathf.Max(maxPerWave, budget));
            if (picks.Count == 0) picks.Add(costs.IndexOf(costs.Min())); // gelombang tidak pernah kosong
            schedule.AdvanceWave(picks.Count);
            foreach (int i in picks) pending.Enqueue(enemyPrefabs[i]);
            nextWaveAt = Time.time + waveDelay;
            WaveStarted?.Invoke(schedule.WaveInRoom, plan.Waves);
        }

        // Titik spawn ≥ minSpawnDistance dari pemain; utamakan belahan ruangan yang berlawanan dengan pemain.
        void SpawnPending()
        {
            int n = Mathf.Min(pending.Count, schedule.CanSpawnNow(alive));
            if (n <= 0) return;
            var inst = CurrentInstance;
            Vector2 p = player != null ? (Vector2)player.transform.position : inst.WorldRect.center;
            var rng = Run.Random.Stream("spawn");
            var far = inst.Spawns.Where(s => Vector2.Distance(s.position, p) >= minSpawnDistance).ToList();
            if (far.Count == 0) far = inst.Spawns.ToList();
            bool playerLeft = p.x < inst.WorldRect.center.x;
            var opposite = far.Where(s => (s.position.x < inst.WorldRect.center.x) != playerLeft).ToList();
            var near = far.Except(opposite).ToList();
            Shuffle(opposite, rng);
            Shuffle(near, rng);
            var order = opposite.Concat(near).ToList();
            alive += n;
            for (int i = 0; i < n; i++) StartCoroutine(SpawnAfterFade(pending.Dequeue(), order[i % order.Count].position, inst.transform));
        }

        IEnumerator SpawnAfterFade(Enemy prefab, Vector3 pos, Transform parent)
        {
            var enemy = Instantiate(prefab, pos, Quaternion.identity, parent);
            spawned.Add(enemy);
            var body = enemy.GetComponent<Rigidbody2D>();
            var renderers = enemy.GetComponentsInChildren<SpriteRenderer>();
            enemy.enabled = false;
            body.simulated = false;
            // shortcut: fade alfa sebagai pengganti efek asap gelap 0,5 detik (sama dengan ArenaDirector)
            for (float t = 0f; t < spawnFade; t += Time.deltaTime)
            {
                foreach (var r in renderers) r.color = new Color(1f, 1f, 1f, t / spawnFade);
                yield return null;
            }
            foreach (var r in renderers) r.color = Color.white;
            enemy.enabled = true;
            body.simulated = true;
        }

        // Di titik spawn terjauh yang lapang (spec M4c §5.1), lalu intro dengan kebal.
        void SpawnMiniBoss()
        {
            var inst = CurrentInstance;
            Vector2 p = player != null ? (Vector2)player.transform.position : inst.WorldRect.center;
            var cell = MiniBossSpawn.Pick(inst.Map, p - inst.Origin);
            var boss = Instantiate(pendingMiniBoss, inst.CellCenter(cell), Quaternion.identity, inst.transform);
            pendingMiniBoss = null;
            boss.gameObject.SetActive(true);
            if (boss.TryGetComponent<PemadamBrain>(out var pemadam)) pemadam.SetArena(inst.WorldRect.center);
            boss.BeginIntro(Time.time);
            boss.Defeated += OnMiniBossDefeated;
            ActiveMiniBoss = boss;
            MiniBossStarted?.Invoke(boss);
        }

        // Musuh panggilan sudah runtuh (MiniBoss) dan tidak dihitung; bara roh dari tempat boss tumbang dan ExtraEmbers.
        void OnMiniBossDefeated(MiniBoss boss)
        {
            boss.Defeated -= OnMiniBossDefeated;
            if (boss != ActiveMiniBoss || !inCombat) return;
            ActiveMiniBoss = null;
            fallen.Add(boss.transform.position);
            fallen.AddRange(boss.ExtraEmbers);
            Vector2 bossAt = boss.transform.position;
            ClearCurrentRoom();
            if (Current.Kind != RoomKind.Boss && !PlayerDead) SpawnMiniChest(bossAt);
        }

        // Stream sendiri, supaya isi peti boss pada seed yang sama tidak bergeser.
        void SpawnMiniChest(Vector2 bossAt)
        {
            if (miniChestPrefab == null || player == null) return;
            var inst = CurrentInstance;
            var cell = MiniBossSpawn.PickChest(inst.Map, (Vector2)player.transform.position - inst.Origin, bossAt - inst.Origin);
            var chest = Instantiate(miniChestPrefab, inst.CellCenter(cell), Quaternion.identity, inst.transform);
            chest.Init(BossChestRoll.Roll(Run.Random.Stream("minichest")));
        }

        void OnEnemyDied(Enemy e)
        {
            if (!spawned.Remove(e)) return;
            fallen.Add(e.transform.position);
            alive = Mathf.Max(0, alive - 1);
            if (inCombat && schedule.RoomDone(alive, pending.Count)) ClearCurrentRoom();
        }

        void ClearCurrentRoom()
        {
            inCombat = false;
            cleared.Add(Current);
            if (Current.Kind == RoomKind.Enemy) { Progress.MarkCleared(); session.RoomsCleared = Progress.Cleared; }
            RoomCleared?.Invoke(Current); // setelah MarkCleared supaya BossUnlocked sudah benar
            if (Current.Kind == RoomKind.Enemy && illuminations.TryGetValue(Current, out var glow))
                glow.Begin(fallen.ToArray(), depth == 1 && wallScript != null ? wallScript.Line(Progress.Cleared) : null);
            RefreshGates();
            FeedbackPlayer.Play(gateOpenProfile, CurrentInstance.WorldRect.center);
            if (Current.Kind != RoomKind.Boss) return;
            session.PemadamDown = true;
            // M5b: run berlanjut ke Ruang Terdalam; tanpa FinaleDirector (lantai uji lama) lantai langsung selesai.
            if (finale != null) finale.BeginAfterPemadam(CurrentInstance);
            else CompleteFloor();
        }

        internal void CompleteFloor()
        {
            if (FloorDone) return;
            FloorDone = true;
            session.Finish(true);
            FloorCompleted?.Invoke();
        }

        // Hadiah baru diundi dan muncul setelah petinya dibuka.
        void PlaceTreasure(RoomInstance inst)
        {
            if (treasureChestPrefab == null) { SpawnTreasure(inst); return; }
            var chest = Instantiate(treasureChestPrefab, inst.CellCenter(TreasureChestTile) + new Vector2(0.5f, 0f), Quaternion.identity, inst.transform);
            chest.gameObject.SetActive(true);
            chest.Opened += () => SpawnTreasure(inst);
        }

        void SpawnTreasure(RoomInstance inst)
        {
            if (player == null) return;
            RelicPickup relic = null;
            SkillPickup skill = null;
            var r = relicPickupPrefab != null ? RelicPicker.PickUnownedWeighted(relicPool, player.Relics, Run.Random.Stream("relic")) : null;
            if (r != null)
            {
                relic = Instantiate(relicPickupPrefab, inst.CellCenter(TreasureTiles[0]), Quaternion.identity, inst.transform);
                relic.Init(r);
            }
            var taken = new List<SkillDefinition>();
            for (int i = 0; i < SkillLoadout.Slots; i++) if (player.Skills.Get(i) != null) taken.Add(player.Skills.Get(i));
            var s = skillPickupPrefab != null ? RelicPicker.PickUnowned(skillPool, taken, Run.Random.Stream("skill")) : null;
            if (s != null)
            {
                skill = Instantiate(skillPickupPrefab, inst.CellCenter(TreasureTiles[1]), Quaternion.identity, inst.transform);
                skill.gameObject.SetActive(true);
                skill.Init(s);
            }
            var pair = new GameObject("TreasurePair").AddComponent<TreasurePair>();
            pair.transform.SetParent(inst.transform, false);
            pair.Init(relic, skill);
        }

        void OnPlayerDied()
        {
            PlayerDead = true;
            session.Finish(false); // diabaikan bila boss sudah kalah lebih dulu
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
    }
}

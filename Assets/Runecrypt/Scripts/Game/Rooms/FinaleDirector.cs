using System;
using System.Collections;
using System.Linq;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    // Akhir run (spec M5b §1, §5–§7): setelah Sang Pemadam kalah tungku arena menyala, peti boss dan Gerbang Segel muncul.
    // Gerbang → fade ke Ruang Terdalam → cutscene penyatuan → sang guru → cutscene penutup → menang. Satu komponen di objek FloorDirector.
    public class FinaleDirector : MonoBehaviour
    {
        [SerializeField] CutsceneDefinition fusion, ending;
        [SerializeField] MiniBoss guruPrefab;
        [SerializeField] BossChest chestPrefab;
        [SerializeField] SealedGate gatePrefab;
        [SerializeField] Furnace furnacePrefab;
        [SerializeField] float fadeSeconds = 0.4f;
        [Header("Cutscene (M5bCutsceneBuilder)")]
        [Tooltip("Aktor: sang guru sebelum dirasuki, asap Sang Pemadam, sang guru bebas berlutut.")]
        [SerializeField] GameObject guruDarkPrefab, smokePrefab, guruFreePrefab;
        [Tooltip("Efek partikel cutscene, dipanggil dengan nama prefab (BoneAbsorb, WickAbsorb, DarkBurst, EmberHandover).")]
        [SerializeField] GameObject[] fxPrefabs = new GameObject[0];
        [Tooltip("Arwah dua mini boss yang terserap: kiri lalu kanan.")]
        [SerializeField] GameObject[] remnantPrefabs = new GameObject[0];

        // Sel peta 30x17 (keputusan Claude, spec §5–§7: posisi diserahkan ke builder).
        static readonly Vector2Int ArenaFurnaceCell = new Vector2Int(14, 8), ChestCell = new Vector2Int(11, 11);
        static readonly Vector2Int LastFurnaceCell = new Vector2Int(14, 14), GuruCell = new Vector2Int(14, 10), EntryCell = new Vector2Int(14, 2);
        static readonly Vector2Int LeftCell = new Vector2Int(9, 10), RightCell = new Vector2Int(19, 10), NearCell = new Vector2Int(11, 12), SmokeCell = new Vector2Int(2, 15), FrontCell = new Vector2Int(14, 12);

        static readonly Vector2 Middle = new Vector2(0.5f, 0f); // x 14,5 = tengah ruangan 30 petak
        static readonly Vector2 GateOffset = new Vector2(0.5f, -0.5f); // puncaknya tepat di kaki dinding, yang digambar di atas benda
        // Menempel ke dinding atas; bergeser ke kanan kalau pintu masuk arena ada di situ.
        internal static Vector2Int GateCell(bool topDoor) => new Vector2Int(topDoor ? 19 : 14, 14);

        public event Action GuruDefeated;
        internal RoomInstance Deepest { get; private set; }
        internal MiniBoss Guru { get; private set; }
        internal bool Finished { get; private set; }
        // Dibaca MusicDirector: sudah di Ruang Terdalam; sang guru sudah kalah.
        internal bool InDeepest { get; private set; }
        internal bool GuruDown { get; private set; }
        internal Furnace ArenaFurnace { get; private set; }
        internal Furnace LastFurnace { get; private set; }
        internal CutsceneContext Context { get; private set; }

        FloorDirector floor;
        RoomInstance bossRoom;
        CutscenePlayer cutscenes;
        bool entering;

        internal void ConfigureArt(GameObject guruDark, GameObject smoke, GameObject guruFree, GameObject[] fx, GameObject[] remnants)
        {
            guruDarkPrefab = guruDark; smokePrefab = smoke; guruFreePrefab = guruFree; fxPrefabs = fx; remnantPrefabs = remnants;
        }

        internal void Configure(CutsceneDefinition fusion, CutsceneDefinition ending, MiniBoss guru, BossChest chest, SealedGate gate, Furnace furnace)
        {
            this.fusion = fusion; this.ending = ending; guruPrefab = guru; chestPrefab = chest; gatePrefab = gate; furnacePrefab = furnace;
        }

        // Dipanggil FloorDirector setelah semua ruangan di-stamp (ruangan masih nonaktif).
        internal void Init(FloorDirector director, RoomInstance boss, RoomInstance deepest)
        {
            floor = director;
            bossRoom = boss;
            Deepest = deepest;
            ArenaFurnace = Place(furnacePrefab, boss, ArenaFurnaceCell, Middle);
            if (ArenaFurnace != null) ArenaFurnace.gameObject.SetActive(false); // ikut SetLive ruang boss
            LastFurnace = Place(furnacePrefab, deepest, LastFurnaceCell, Middle);
            if (LastFurnace != null) LastFurnace.gameObject.SetActive(false);
        }

        static T Place<T>(T prefab, RoomInstance room, Vector2Int cell, Vector2 offset) where T : Component
        {
            if (prefab == null || room == null) return null;
            Vector2 at = room.CellCenter(cell) + offset;
            var c = Instantiate(prefab, at, Quaternion.identity, room.transform);
            c.gameObject.SetActive(true);
            KeepPlayerOut(c);
            return c;
        }

        // Benda padat yang muncul di atas pemain menjebaknya (fisika tidak selalu mendorong keluar): pindahkan ke depannya.
        static void KeepPlayerOut(Component prop)
        {
            var player = PlayerController.Instance;
            if (player == null || !prop.TryGetComponent<Collider2D>(out var box)) return;
            Physics2D.SyncTransforms();
            Vector2 at = player.transform.position;
            if (Vector2.Distance(box.ClosestPoint(at), at) < 0.4f) MovePlayer(player, new Vector2(at.x, box.bounds.min.y - 0.6f));
        }

        static void MovePlayer(PlayerController player, Vector2 pos)
        {
            player.transform.position = pos;
            if (player.TryGetComponent<Rigidbody2D>(out var body)) { body.position = pos; body.linearVelocity = Vector2.zero; }
        }

        public void BeginAfterPemadam(RoomInstance arena)
        {
            if (ArenaFurnace != null) ArenaFurnace.Light(false);
            var chest = Place(chestPrefab, arena, ChestCell, Vector2.zero);
            if (chest != null) chest.Init(BossChestRoll.Roll(Run.Random.Stream("bosschest")));
            var gate = Place(gatePrefab, arena, GateCell(arena.Gate(DoorSide.Up) != null), GateOffset);
            if (gate != null) gate.Entered += () => { if (!entering) StartCoroutine(EnterDeepest()); };
        }

        public IEnumerator EnterDeepest()
        {
            if (entering || Deepest == null) yield break;
            entering = true;
            var fade = GetComponent<ScreenFade>();
            if (fade != null) yield return fade.FadeOutIn(fadeSeconds, MoveToDeepest);
            else MoveToDeepest();
            if (floor.PlayerDead) yield break;
            yield return Play(fusion);
            if (HudView.Instance != null) HudView.Instance.Hidden = false;
            if (floor.PlayerDead || Guru == null) yield break;
            Hide("guru_dark");
            Hide("pemadam_smoke");
            Guru.gameObject.SetActive(true);
            Guru.BeginIntro(Time.time);
            Guru.Defeated += OnGuruDefeated;
            if (HudView.Instance != null) HudView.Instance.TrackBoss(Guru, announce: false);
        }

        // Titik tengah fade: sisa musuh arena dihapus tanpa AnyDied (bukan kill), pemain dan kamera pindah.
        void MoveToDeepest()
        {
            foreach (var e in FindObjectsByType<Enemy>(FindObjectsSortMode.None).Where(e => bossRoom.WorldRect.Contains(e.transform.position)).ToList())
                Destroy(e.gameObject);
            InDeepest = true;
            bossRoom.SetLive(false);
            Deepest.SetLive(true);
            if (guruPrefab != null)
            {
                Guru = Instantiate(guruPrefab, Deepest.CellCenter(GuruCell) + new Vector2(0.5f, 0f), Quaternion.identity, Deepest.transform);
                Guru.gameObject.SetActive(false); // aktif setelah cutscene penyatuan
            }
            var player = PlayerController.Instance;
            if (player != null) MovePlayer(player, Deepest.CellCenter(EntryCell) + new Vector2(0.5f, 0f));
            var cam = FindFirstObjectByType<CameraFollow>();
            if (cam != null) cam.SetRoom(Deepest.WorldRect, snap: true);
            Context = BuildContext();
            if (HudView.Instance != null) HudView.Instance.Hidden = true; // tanpa kartu ruangan: cutscene yang memperkenalkannya
        }

        IEnumerator Play(CutsceneDefinition def)
        {
            if (def == null) yield break;
            if (cutscenes == null)
            {
                cutscenes = new GameObject("Cutscene").AddComponent<CutscenePlayer>();
                cutscenes.transform.SetParent(transform, false);
            }
            Context ??= BuildContext();
            yield return cutscenes.Run(def, Context);
        }

        // Nama anchor, aktor, lampu, dan event dipakai aset Penyatuan/Penutup (spec §10).
        CutsceneContext BuildContext()
        {
            var ctx = new CutsceneContext { Camera = FindFirstObjectByType<CameraFollow>(), Shake = FindFirstObjectByType<CameraShake>() };
            foreach (var (key, cell) in new[] { ("entry", EntryCell), ("guru", GuruCell), ("left", LeftCell), ("right", RightCell), ("smoke_near", NearCell), ("furnace_front", FrontCell) })
                ctx.Anchors[key] = Anchor(key, Deepest.CellCenter(cell) + new Vector2(0.5f, 0f));
            if (LastFurnace != null)
            {
                ctx.Anchors["furnace"] = LastFurnace.transform;
                var glow = LastFurnace.GetComponentInChildren<Light2D>(true);
                if (glow != null) ctx.Lights["furnace"] = glow;
            }
            var player = PlayerController.Instance;
            if (player != null) { ctx.Anchors["player"] = player.transform; ctx.Actors["player"] = player.gameObject; }
            var global = FindObjectsByType<Light2D>(FindObjectsSortMode.None).FirstOrDefault(l => l.lightType == Light2D.LightType.Global);
            if (global != null) ctx.Lights["global"] = global;
            var dark = Actor(ctx, "guru_dark", guruDarkPrefab, ctx.Anchors["guru"].position, true);
            if (dark != null)
            {
                var eyes = dark.transform.Find("Eyes");
                if (eyes != null) ctx.Actors["guru_eyes"] = eyes.gameObject;
                var light = dark.GetComponentInChildren<Light2D>(true);
                if (light != null) ctx.Lights["guru"] = light;
            }
            ctx.Lights["stage"] = StageLight(ctx.Anchors["guru"]);
            for (int i = 0; i < remnantPrefabs.Length && i < 2; i++)
            {
                string side = i == 0 ? "left" : "right";
                var ghost = Actor(ctx, "remnant_" + side, remnantPrefabs[i], ctx.Anchors[side].position, true);
                var glow = ghost != null ? ghost.GetComponentInChildren<Light2D>(true) : null;
                if (glow != null) ctx.Lights["remnant_" + side] = glow;
            }
            Actor(ctx, "pemadam_smoke", smokePrefab, Deepest.CellCenter(SmokeCell), true);
            var freed = Actor(ctx, "guru_free", guruFreePrefab, ctx.Anchors["guru"].position, false);
            if (freed != null && freed.GetComponentInChildren<Light2D>(true) is { } warm) ctx.Lights["guru_free"] = warm;
            ctx.Anchors["guru_side"] = Anchor("guru_side", ctx.Anchors["guru"].position);
            foreach (var fx in fxPrefabs) if (fx != null) ctx.Prefabs[fx.name] = fx;
            ctx.Invoked += OnCue;
            return ctx;
        }

        // Kolam cahaya di lantai sekitar sang guru, hanya saat cutscene: ruangan ini terlalu gelap untuk melihat aktornya.
        // Bukan sumber cahaya aturan main (tidak masuk LightField).
        static Light2D StageLight(Transform at)
        {
            var l = new GameObject("StageLight").AddComponent<Light2D>();
            l.transform.SetParent(at, false);
            l.lightType = Light2D.LightType.Point;
            l.pointLightInnerRadius = 1.5f;
            l.pointLightOuterRadius = 8f;
            l.intensity = 0f;
            return l;
        }

        // Guru kalah di mana saja: titik cutscene ikut ke sana, dan pemain berdiri di sampingnya, bukan di atasnya.
        internal static Vector2 BesideGuru(Vector2 guru, Vector2 player, Rect room)
        {
            float side = player.x < guru.x ? -1f : 1f;
            if (guru.x + side * 2.6f < room.xMin + 1.5f || guru.x + side * 2.6f > room.xMax - 1.5f) side = -side;
            return new Vector2(guru.x + side * 2.6f, Mathf.Max(guru.y - 1f, room.yMin + 2f));
        }

        Transform Anchor(string key, Vector2 at)
        {
            var t = new GameObject("Anchor_" + key).transform;
            t.SetParent(Deepest.transform, false);
            t.position = at;
            return t;
        }

        GameObject Actor(CutsceneContext ctx, string key, GameObject prefab, Vector2 at, bool active)
        {
            if (prefab == null) return null;
            var go = Instantiate(prefab, at, Quaternion.identity, Deepest.transform);
            go.SetActive(active);
            ctx.Actors[key] = go;
            return go;
        }

        void Hide(string actor)
        {
            if (Context != null && Context.Actors.TryGetValue(actor, out var go) && go != null) go.SetActive(false);
        }

        void OnCue(string key)
        {
            switch (key)
            {
                case "spawn_guru": // siluet menyala seperti sang guru asli; yang asli aktif setelah cutscene
                    if (Context.Actors.TryGetValue("guru_dark", out var dark) && dark != null && Guru != null
                        && dark.TryGetComponent<SpriteRenderer>(out var sr) && Guru.TryGetComponent<SpriteRenderer>(out var real))
                    {
                        if (dark.TryGetComponent<SpriteFlipbook>(out var book)) book.enabled = false;
                        sr.sprite = real.sprite;
                    }
                    break;
                case "free_guru":
                    if (Context.Actors.TryGetValue("guru_free", out var free) && free != null)
                    {
                        free.transform.position = Context.Anchors["guru"].position; // diisi Ending; objek boss bisa sudah terhapus
                        free.SetActive(true);
                    }
                    if (Guru != null) Guru.gameObject.SetActive(false); // efek mati sudah dimunculkan Enemy
                    break;
                case "player_glow":
                    if (PlayerController.Instance != null) PlayerController.Instance.WidenLight(1.6f, 1.5f);
                    break;
                case "light_furnace":
                    if (LastFurnace != null) LastFurnace.Light(false);
                    break;
            }
        }

        void OnGuruDefeated(MiniBoss boss)
        {
            boss.Defeated -= OnGuruDefeated;
            var session = RunSession.Current;
            if (session != null) session.ClockHeld = true; // jam berhenti permanen saat guru kalah
            GuruDown = true;
            GuruDefeated?.Invoke();
            StartCoroutine(Ending());
        }

        IEnumerator Ending()
        {
            if (Context != null && Guru != null && PlayerController.Instance != null)
            {
                Vector2 at = Guru.transform.position;
                Context.Anchors["guru"].position = at;
                Context.Anchors["guru_side"].position = BesideGuru(at, PlayerController.Instance.transform.position, Deepest.WorldRect);
            }
            yield return Play(ending);
            if (floor.PlayerDead) yield break;
            if (LastFurnace != null) LastFurnace.Light(true);
            var session = RunSession.Current;
            if (session != null) session.ClockHeld = true; // CutscenePlayer melepasnya saat selesai
            Finished = true;
            floor.CompleteFloor();
        }
    }
}

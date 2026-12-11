using System;
using System.Collections;
using System.Linq;
using Runecrypt.Core;
using UnityEngine;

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

        // Sel peta 30x17 (keputusan Claude, spec §5–§7: posisi diserahkan ke builder).
        static readonly Vector2Int ArenaFurnaceCell = new Vector2Int(14, 8), ChestCell = new Vector2Int(11, 11), GateCell = new Vector2Int(14, 14);
        static readonly Vector2Int LastFurnaceCell = new Vector2Int(14, 14), GuruCell = new Vector2Int(14, 10), EntryCell = new Vector2Int(14, 2);

        public event Action GuruDefeated;
        internal RoomInstance Deepest { get; private set; }
        internal MiniBoss Guru { get; private set; }
        internal bool Finished { get; private set; }
        internal Furnace ArenaFurnace { get; private set; }
        internal Furnace LastFurnace { get; private set; }
        internal CutsceneContext Context { get; private set; }

        FloorDirector floor;
        RoomInstance bossRoom;
        CutscenePlayer cutscenes;
        bool entering;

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
            ArenaFurnace = Place(furnacePrefab, boss, ArenaFurnaceCell, true);
            if (ArenaFurnace != null) ArenaFurnace.gameObject.SetActive(false); // ikut SetLive ruang boss
            LastFurnace = Place(furnacePrefab, deepest, LastFurnaceCell, true);
            if (LastFurnace != null) LastFurnace.gameObject.SetActive(false);
        }

        static T Place<T>(T prefab, RoomInstance room, Vector2Int cell, bool between) where T : Component
        {
            if (prefab == null || room == null) return null;
            Vector2 at = room.CellCenter(cell) + (between ? new Vector2(0.5f, 0f) : Vector2.zero); // x 14,5 = tengah ruangan 30 petak
            var c = Instantiate(prefab, at, Quaternion.identity, room.transform);
            c.gameObject.SetActive(true);
            return c;
        }

        public void BeginAfterPemadam(RoomInstance arena)
        {
            if (ArenaFurnace != null) ArenaFurnace.Light(false);
            var chest = Place(chestPrefab, arena, ChestCell, false);
            if (chest != null) chest.Init(BossChestRoll.Roll(Run.Random.Stream("bosschest")));
            var gate = Place(gatePrefab, arena, GateCell, true);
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
            if (floor.PlayerDead || Guru == null) yield break;
            Guru.gameObject.SetActive(true);
            Guru.BeginIntro(Time.time);
            Guru.Defeated += OnGuruDefeated;
            if (HudView.Instance != null) HudView.Instance.TrackBoss(Guru);
        }

        // Titik tengah fade: sisa musuh arena dihapus tanpa AnyDied (bukan kill), pemain dan kamera pindah.
        void MoveToDeepest()
        {
            foreach (var e in FindObjectsByType<Enemy>(FindObjectsSortMode.None).Where(e => bossRoom.WorldRect.Contains(e.transform.position)).ToList())
                Destroy(e.gameObject);
            bossRoom.SetLive(false);
            Deepest.SetLive(true);
            if (guruPrefab != null)
            {
                Guru = Instantiate(guruPrefab, Deepest.CellCenter(GuruCell) + new Vector2(0.5f, 0f), Quaternion.identity, Deepest.transform);
                Guru.gameObject.SetActive(false); // aktif setelah cutscene penyatuan
            }
            var player = PlayerController.Instance;
            if (player != null)
            {
                Vector2 pos = Deepest.CellCenter(EntryCell) + new Vector2(0.5f, 0f);
                player.transform.position = pos;
                if (player.TryGetComponent<Rigidbody2D>(out var body)) { body.position = pos; body.linearVelocity = Vector2.zero; }
            }
            var cam = FindFirstObjectByType<CameraFollow>();
            if (cam != null) cam.SetRoom(Deepest.WorldRect, snap: true);
            if (HudView.Instance != null) HudView.Instance.ShowRoomCard(RoomKind.Deepest);
        }

        IEnumerator Play(CutsceneDefinition def)
        {
            if (def == null) yield break;
            if (cutscenes == null)
            {
                cutscenes = new GameObject("Cutscene").AddComponent<CutscenePlayer>();
                cutscenes.transform.SetParent(transform, false);
            }
            Context = BuildContext();
            yield return cutscenes.Run(def, Context);
        }

        CutsceneContext BuildContext()
        {
            var ctx = new CutsceneContext { Camera = FindFirstObjectByType<CameraFollow>(), Shake = FindFirstObjectByType<CameraShake>() };
            if (LastFurnace != null) ctx.Anchors["furnace"] = LastFurnace.transform;
            if (Guru != null) { ctx.Anchors["guru"] = Guru.transform; ctx.Actors["guru"] = Guru.gameObject; }
            if (PlayerController.Instance != null) ctx.Anchors["player"] = PlayerController.Instance.transform;
            ctx.Invoked += key => { if (key == "light_furnace" && LastFurnace != null) LastFurnace.Light(false); };
            return ctx;
        }

        void OnGuruDefeated(MiniBoss boss)
        {
            boss.Defeated -= OnGuruDefeated;
            var session = RunSession.Current;
            if (session != null) session.ClockHeld = true; // jam berhenti permanen saat guru kalah
            GuruDefeated?.Invoke();
            StartCoroutine(Ending());
        }

        IEnumerator Ending()
        {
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

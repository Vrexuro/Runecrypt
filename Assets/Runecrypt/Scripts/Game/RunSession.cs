using System;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    public struct RunResultData
    {
        public bool won;
        public int roomsCleared;
        public bool pemadamDown;
        public string result;
        public float seconds;
        public int kills;
        public int relics;
        public string seed;
        public int score;
    }

    // Hasil run terakhir, dibawa dari scene lantai ke scene judul (spec M5a §3).
    public static class RunResult
    {
        public static RunResultData? Last;
        public static int HighlightRank = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() { Last = null; HighlightRank = -1; }
    }

    // Satu run di scene lantai (spec M5a §7): jam yang berhenti saat jeda, musuh dikalahkan, hasil sekali saja.
    public class RunSession : MonoBehaviour
    {
        public static RunSession Current { get; private set; }

        public float Seconds { get; private set; }
        public int Kills { get; private set; }
        // Diisi FloorDirector (spec M5b §11).
        public int RoomsCleared { get; set; }
        public bool ReachedBoss { get; set; }
        public bool PemadamDown { get; set; }
        // Cutscene menahan jam supaya menonton tidak menurunkan skor (spec M5b §9).
        public bool ClockHeld { get; set; }
        public bool IsOver { get; private set; }
        public RunResultData Result { get; private set; }
        public event Action<RunResultData> Ended;

        void Awake() => Current = this;
        void OnEnable() => Enemy.AnyDied += OnEnemyDied;
        void OnDisable() => Enemy.AnyDied -= OnEnemyDied;
        void OnDestroy() { if (Current == this) Current = null; }

        // Panggilan boss tidak dihitung: menunda boss tidak boleh menaikkan skor.
        void OnEnemyDied(Enemy e) { if (!IsOver && !e.IsSummon) Kills++; }

        // Waktu nyata selama permainan berjalan: hit-stop tidak memotong jam, jeda dan panel beku menghentikannya.
        void Update()
        {
            if (!IsOver && !ClockHeld && !GamePause.IsPaused && Time.timeScale > 0f) Seconds += Time.unscaledDeltaTime;
        }

        // Yang pertama menang: boss kalah lalu pemain tumbang di frame yang sama tetap dihitung menang.
        public void Finish(bool won)
        {
            if (IsOver) return;
            IsOver = true;
            var p = PlayerController.Instance;
            var r = new RunResultData
            {
                won = won, roomsCleared = RoomsCleared, pemadamDown = PemadamDown, seconds = Seconds, kills = Kills,
                relics = p != null ? p.Relics.Count : 0, seed = Run.Seed.ToString(),
            };
            r.result = RunOutcome.Text(won, ReachedBoss, RoomsCleared);
            r.score = RunScore.Compute(r.roomsCleared, r.pemadamDown, r.kills, r.seconds, r.won);
            Result = r;
            RunResult.Last = r;
            Ended?.Invoke(r);
        }
    }
}

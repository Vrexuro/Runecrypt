using System;
using System.IO;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Layar akhir (spec M5a §6, §7): VICTORY/FALLEN ±1 dtk setelah run selesai, statistik, nama 3 huruf ala arcade,
    // lalu simpan ke leaderboard lokal dan kembali ke judul. Semua run disimpan (keputusan user 11 Des 2026).
    public class EndScreen : MonoBehaviour
    {
        const float Delay = 1f;
        const string NameKey = "lastName";

        public static bool IsOpen { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => IsOpen = false;

        internal string LeaderboardPath { get; set; }
        internal Action OnDone { get; set; } = SceneFlow.LoadTitle;
        internal bool Shown => root != null && root.activeSelf;
        internal string TitleText => title != null ? title.text : "";
        internal string StatsText => stats != null ? stats.text : "";
        internal NameEntry Name { get; private set; }
        internal bool InputReady => Shown && Time.unscaledTime >= inputFrom;

        RunSession session;
        RunResultData result;
        float showAt = -1f, inputFrom;
        const float InputGuard = 0.6f; // tombol dash/tembak yang masih ditekan saat panel muncul diabaikan
        bool submitted;
        GameObject root;
        Text title, stats, hint;
        readonly Text[] letters = new Text[NameEntry.Length];

        void Awake()
        {
            LeaderboardPath = Path.Combine(Application.persistentDataPath, "leaderboard.json");
            Build();
        }

        void Start()
        {
            if (session == null && RunSession.Current != null) Bind(RunSession.Current);
        }

        internal void Bind(RunSession s)
        {
            if (session != null) session.Ended -= OnEnded;
            session = s;
            if (session != null) session.Ended += OnEnded;
        }

        void OnDestroy()
        {
            if (session != null) session.Ended -= OnEnded;
            if (Shown) IsOpen = false;
        }

        void OnEnded(RunResultData r)
        {
            result = r;
            showAt = Time.unscaledTime + Delay; // menang: dunia masih bergerak sebentar (bara roh), lalu berhenti
        }

        void Update()
        {
            if (showAt >= 0f && Time.unscaledTime >= showAt) { showAt = -1f; Show(); }
            if (!Shown || submitted) return;
            if (InputReady) ReadInput();
            Paint();
        }

        void Show()
        {
            if (PauseMenu.IsOpen) FindFirstObjectByType<PauseMenu>()?.Close();
            GamePause.IsPaused = true;
            Time.timeScale = 0f;
            IsOpen = true;
            inputFrom = Time.unscaledTime + InputGuard;
            Name = new NameEntry(PlayerPrefs.GetString(NameKey, "AAA"));
            title.text = result.won ? "VICTORY" : "FALLEN";
            title.color = result.won ? MenuKit.Gold : MenuKit.Red;
            int s = Mathf.FloorToInt(result.seconds);
            stats.text = $"RESULT {result.result}\nTIME {s / 60:00}:{s % 60:00}\nFOES {result.kills}\nRELICS {result.relics}\nSEED {result.seed}\nSCORE {result.score}";
            root.SetActive(true);
            Paint();
        }

        void ReadInput()
        {
            string name = Name.Name;
            int cursor = Name.Cursor;
            var kb = Keyboard.current;
            if (kb != null)
            {
                for (Key k = Key.A; k <= Key.Z; k++)
                    if (kb[k].wasPressedThisFrame) Name.Type((char)('A' + (k - Key.A)));
                if (kb.backspaceKey.wasPressedThisFrame) Name.Back();
            }
            int v = MenuInput.Vertical(wasd: false);
            if (v < 0) Name.Up();
            if (v > 0) Name.Down();
            int h = MenuInput.Horizontal(wasd: false);
            if (h < 0) Name.Left();
            if (h > 0) Name.Right();
            if (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame) Name.Back();
            if (name != Name.Name || cursor != Name.Cursor) MenuSfx.Move();
            if (NameConfirm()) { MenuSfx.Leave(); Submit(); }
        }

        // Enter atau A saja: Spasi milik Dash, jadi tidak ikut menyimpan nama.
        static bool NameConfirm()
        {
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            return (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
                || (pad != null && pad.buttonSouth.wasPressedThisFrame);
        }

        internal void Submit()
        {
            if (submitted) return;
            submitted = true;
            var board = Leaderboard.Load(LeaderboardPath);
            int rank = board.Add(new LeaderboardEntry
            {
                name = Name.Name, score = result.score, result = result.result, seconds = result.seconds, kills = result.kills,
                won = result.won, seed = result.seed, date = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            });
            try { board.Save(LeaderboardPath); }
            catch (Exception ex) { Debug.LogWarning("[EndScreen] leaderboard tidak tersimpan: " + ex.Message); } // game tetap jalan
            PlayerPrefs.SetString(NameKey, Name.Name);
            PlayerPrefs.Save();
            RunResult.HighlightRank = rank;
            OnDone?.Invoke();
        }

        void Paint()
        {
            bool blink = (int)(Time.unscaledTime / 0.3f) % 2 == 0;
            string n = Name.Name;
            for (int i = 0; i < letters.Length; i++)
            {
                bool cur = i == Name.Cursor;
                letters[i].text = n[i].ToString();
                letters[i].color = cur ? (blink ? MenuKit.Gold : MenuKit.Bone) : MenuKit.Bone;
            }
            hint.text = InteractionService.GamepadPrompts
                ? "[D-PAD] LETTER  [A] SAVE"
                : "TYPE NAME  [ARROWS] LETTER  [ENTER] SAVE";
        }

        void Build()
        {
            MenuKit.Canvas(gameObject, 40); // di atas segalanya
            root = MenuKit.Box("Dim", transform, Vector2.zero, Vector2.zero, new Color(0.02f, 0.015f, 0.03f, 0.85f), stretch: true).gameObject;
            title = MenuKit.Label(root.transform, new Vector2(0f, 92f), new Vector2(300f, 24f), PixelFonts.Batu, MenuKit.Gold, TextAnchor.MiddleCenter, 2);
            stats = MenuKit.Label(root.transform, new Vector2(0f, 26f), new Vector2(200f, 80f), PixelFonts.Lilin, MenuKit.Bone, TextAnchor.MiddleCenter);
            stats.lineSpacing = 1.4f;
            MenuKit.Label(root.transform, new Vector2(0f, -32f), new Vector2(200f, 10f), PixelFonts.Lilin, MenuKit.Muted, TextAnchor.MiddleCenter).text = "ENTER YOUR NAME";
            for (int i = 0; i < letters.Length; i++)
            {
                var slot = MenuKit.Box("Slot" + i, root.transform, new Vector2((i - 1) * 22f, -54f), new Vector2(18f, 22f), MenuKit.Panel);
                MenuKit.Box("Line", slot, new Vector2(0f, -10f), new Vector2(14f, 1f), MenuKit.Muted);
                letters[i] = MenuKit.Label(slot, new Vector2(0f, 1f), new Vector2(18f, 18f), PixelFonts.Batu, MenuKit.Bone, TextAnchor.MiddleCenter, 2);
            }
            hint = MenuKit.Label(root.transform, new Vector2(0f, -88f), new Vector2(300f, 10f), PixelFonts.Lilin, MenuKit.Muted, TextAnchor.MiddleCenter);
            root.SetActive(false);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Layar judul (spec M5a §5): START, LEADERBOARD, SETTINGS, QUIT. Setelah run selesai,
    // judul langsung membuka leaderboard dengan baris pemain berkedip.
    public class TitleMenu : MonoBehaviour
    {
        static readonly string[] Items = { "START", "LEADERBOARD", "SETTINGS", "QUIT" };

        [SerializeField] StoryDefinition story; // cerita pembuka class ini; kosong = langsung ke lantai

        internal string LeaderboardPath { get; set; }
        internal Action LoadFloor { get; set; } = SceneFlow.LoadFloor;
        internal StoryDefinition Story { get => story; set => story = value; }
        internal int Selected => cursor.Index;
        internal bool LeaderboardShown => boardRoot != null && boardRoot.activeSelf;
        internal bool SettingsShown => settings.Shown;
        internal LeaderboardView Board { get; private set; }

        MenuCursor cursor;
        GameObject menuRoot, boardRoot;
        SettingsPanel settings;
        readonly RectTransform[] rows = new RectTransform[Items.Length];
        readonly Text[] labels = new Text[Items.Length];
        Text logo, hint;
        bool leaving; // START sudah dipilih: jangan baca input lagi sampai scene berganti
        int painted = -1; // pilihan yang terakhir digambar; bunyi hanya saat berganti

        void Awake()
        {
            LeaderboardPath = Path.Combine(Application.persistentDataPath, "leaderboard.json");
            cursor = new MenuCursor(Items.Length, _ => true);
            Build();
        }

        void Start()
        {
            SceneFlow.ResetState();
            if (RunResult.Last == null) return;
            ShowBoard(RunResult.HighlightRank);
            RunResult.Last = null; // hanya sekali setelah run
            RunResult.HighlightRank = -1;
        }

        internal void Move(int dir)
        {
            if (dir < 0) cursor.Prev();
            if (dir > 0) cursor.Next();
            Paint();
        }

        internal void Choose(int i)
        {
            if (leaving) return;
            if (i == 0) MenuSfx.Leave(); else MenuSfx.Confirm();
            switch (i)
            {
                case 0: Begin(); break;
                case 1: ShowBoard(-1); break;
                case 2: settings.Show(); menuRoot.SetActive(false); break;
                case 3: Quit(); break;
            }
        }

        void Begin()
        {
            leaving = true;
            if (story == null) LoadFloor?.Invoke();
            else new GameObject("Story").AddComponent<StoryPlayer>().Play(story, LoadFloor);
        }

        void ShowBoard(int highlight)
        {
            Board.Show(Leaderboard.Load(LeaderboardPath), highlight);
            boardRoot.SetActive(true);
            menuRoot.SetActive(false);
        }

        void HideBoard()
        {
            boardRoot.SetActive(false);
            menuRoot.SetActive(true);
            Paint();
        }

        internal void CloseSettings()
        {
            settings.Hide();
            menuRoot.SetActive(true);
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void Update()
        {
            if (leaving) return;
            logo.color = Color.Lerp(MenuKit.Gold, new Color(1f, 0.6f, 0.3f), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 2.2f));
            hint.text = SettingsShown
                ? InteractionService.GamepadPrompts ? "[D-PAD] ADJUST  [B] BACK" : "[ARROWS] ADJUST  [ESC] BACK"
                : InteractionService.GamepadPrompts ? "[D-PAD] MOVE  [A] SELECT  [B] BACK" : "[ARROWS] MOVE  [ENTER] SELECT  [ESC] BACK";
            if (SettingsShown)
            {
                if (settings.Tick()) { MenuSfx.Back(); CloseSettings(); }
                return;
            }
            if (LeaderboardShown)
            {
                if (MenuInput.Back() || MenuInput.Confirm() || MenuInput.Clicked()) { MenuSfx.Back(); HideBoard(); }
                return;
            }
            Move(MenuInput.Vertical());
            int hover = MenuInput.Hover(rows);
            if (hover >= 0) { cursor.Select(hover); Paint(); }
            if (MenuInput.Confirm() || (hover >= 0 && hover == cursor.Index && MenuInput.Clicked())) Choose(cursor.Index);
        }

        void Paint()
        {
            if (painted >= 0 && painted != cursor.Index) MenuSfx.Move();
            painted = cursor.Index;
            for (int i = 0; i < Items.Length; i++)
            {
                bool on = i == cursor.Index;
                labels[i].text = Items[i]; // Batu tanpa glyph > <: pilihan ditandai warna emas
                labels[i].color = on ? MenuKit.Gold : MenuKit.Bone;
            }
        }

        void Build()
        {
            MenuKit.Canvas(gameObject, 10);
            logo = MenuKit.Label(transform, new Vector2(0f, 74f), new Vector2(400f, 40f), PixelFonts.Batu, MenuKit.Gold, TextAnchor.MiddleCenter, 4);
            logo.text = "RUNECRYPT";
            menuRoot = new GameObject("Menu", typeof(RectTransform));
            menuRoot.transform.SetParent(transform, false);
            for (int i = 0; i < Items.Length; i++)
            {
                rows[i] = MenuKit.Box("Item" + i, menuRoot.transform, new Vector2(0f, -10f - i * 18f), new Vector2(140f, 14f), Color.clear);
                labels[i] = MenuKit.Label(rows[i], Vector2.zero, new Vector2(140f, 12f), PixelFonts.Batu, MenuKit.Bone, TextAnchor.MiddleCenter);
            }
            hint = MenuKit.Label(transform, new Vector2(0f, -122f), new Vector2(400f, 10f), PixelFonts.Lilin, MenuKit.Muted, TextAnchor.MiddleCenter);

            boardRoot = MenuKit.Box("Leaderboard", transform, new Vector2(0f, -30f), new Vector2(252f, 146f), MenuKit.Edge).gameObject;
            var panel = MenuKit.Box("Panel", boardRoot.transform, Vector2.zero, new Vector2(250f, 144f), MenuKit.Panel);
            MenuKit.Label(panel, new Vector2(0f, 63f), new Vector2(240f, 12f), PixelFonts.Batu, MenuKit.Gold, TextAnchor.MiddleCenter).text = "LEADERBOARD";
            Board = boardRoot.AddComponent<LeaderboardView>();
            Board.Build(panel);
            boardRoot.SetActive(false);
            settings = gameObject.AddComponent<SettingsPanel>();
            settings.Build(transform);
            Paint();
        }
    }
}

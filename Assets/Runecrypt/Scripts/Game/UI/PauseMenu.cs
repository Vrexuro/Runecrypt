using Runecrypt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Jeda (spec M5a §6): Esc/Start saat tidak ada panel lain. Waktu berhenti lewat GamePause; RESUME, SETTINGS, QUIT TO TITLE, seed.
    public class PauseMenu : MonoBehaviour
    {
        static readonly string[] Items = { "RESUME", "SETTINGS", "QUIT TO TITLE" };

        public static bool IsOpen { get; private set; }
        internal static int ClosedFrame { get; private set; } = -1;
        public bool FullMapShown { get; set; } // diisi HudView

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetStatics() { IsOpen = false; ClosedFrame = -1; }

        RunecryptControls controls;
        GameObject root, menuBox;
        SettingsPanel settings;
        internal bool SettingsShown => settings.Shown;
        readonly RectTransform[] rows = new RectTransform[Items.Length];
        readonly Text[] labels = new Text[Items.Length];
        Text seed;
        MenuCursor cursor;
        int openedFrame = -1, painted = -1;

        void Awake()
        {
            controls = new RunecryptControls();
            Build();
        }

        void OnEnable() => controls.Enable();
        void OnDisable() => controls.Disable();

        void OnDestroy()
        {
            controls.Dispose();
            if (IsOpen) Close();
        }

        bool CanOpen()
        {
            int f = Time.frameCount;
            var p = PlayerController.Instance;
            var run = RunSession.Current;
            return !IsOpen && !GamePause.IsPaused && !UpgradePanel.IsOpen && !SlotChooser.IsOpen && !FullMapShown
                && f != UpgradePanel.ClosedFrame && f != SlotChooser.ClosedFrame // Esc yang menutup panel lain tidak ikut membuka jeda
                && (run == null || !run.IsOver) && (p == null || !p.Health.IsDead);
        }

        public bool Open()
        {
            if (!CanOpen()) return false;
            IsOpen = true;
            openedFrame = Time.frameCount;
            GamePause.IsPaused = true; // HitStop tidak mengembalikan timeScale selama ini aktif
            Time.timeScale = 0f;
            if (PlayerController.Instance != null) PlayerController.Instance.CancelHeldSkills();
            cursor = new MenuCursor(Items.Length, _ => true);
            painted = -1;
            seed.text = "SEED " + Run.Seed;
            CloseSettings(); // jeda selalu mulai dari menunya sendiri
            root.SetActive(true);
            Paint();
            return true;
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            ClosedFrame = Time.frameCount;
            GamePause.IsPaused = false;
            Time.timeScale = 1f;
            if (root != null) root.SetActive(false);
        }

        internal void CloseSettings()
        {
            settings.Hide();
            menuBox.SetActive(true);
        }

        void Update()
        {
            if (IsOpen && SettingsShown)
            {
                if (settings.Tick() || controls.Gameplay.Pause.WasPressedThisFrame()) { MenuSfx.Back(); CloseSettings(); } // Esc menutup panel, bukan jeda
                return;
            }
            if (controls.Gameplay.Pause.WasPressedThisFrame())
            {
                if (!IsOpen) Open();
                else if (Time.frameCount != openedFrame) { MenuSfx.Back(); Close(); }
                return;
            }
            if (!IsOpen || Time.frameCount == openedFrame) return;
            if (MenuInput.Back()) { MenuSfx.Back(); Close(); return; }
            int v = MenuInput.Vertical();
            if (v < 0) cursor.Prev();
            if (v > 0) cursor.Next();
            int hover = MenuInput.Hover(rows);
            if (hover >= 0) cursor.Select(hover);
            Paint();
            if (MenuInput.Confirm() || (hover >= 0 && MenuInput.Clicked())) Choose(cursor.Index);
        }

        internal void Choose(int i)
        {
            if (i == 2) MenuSfx.Leave(); else MenuSfx.Confirm();
            if (i == 0) Close();
            else if (i == 1) { menuBox.SetActive(false); settings.Show(); }
            else SceneFlow.LoadTitle();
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
            MenuKit.Canvas(gameObject, 30); // di atas HUD (10), upgrade (19), dan panel slot (20)
            root = MenuKit.Box("Dim", transform, Vector2.zero, Vector2.zero, MenuKit.Dim, stretch: true).gameObject;
            var edge = MenuKit.Box("Edge", root.transform, Vector2.zero, new Vector2(142f, 98f), MenuKit.Edge);
            menuBox = edge.gameObject;
            var panel = MenuKit.Box("Panel", edge, Vector2.zero, new Vector2(140f, 96f), MenuKit.Panel);
            MenuKit.Label(panel, new Vector2(0f, 34f), new Vector2(130f, 12f), PixelFonts.Batu, MenuKit.Bone, TextAnchor.MiddleCenter).text = "PAUSED";
            for (int i = 0; i < Items.Length; i++)
            {
                rows[i] = MenuKit.Box("Item" + i, panel, new Vector2(0f, 10f - i * 16f), new Vector2(124f, 13f), Color.clear);
                labels[i] = MenuKit.Label(rows[i], Vector2.zero, new Vector2(124f, 12f), PixelFonts.Lilin, MenuKit.Bone, TextAnchor.MiddleCenter);
            }
            settings = gameObject.AddComponent<SettingsPanel>();
            settings.Build(root.transform);
            // seed kecil di pojok kanan bawah layar
            seed = MenuKit.Label(root.transform, Vector2.zero, new Vector2(120f, 10f), PixelFonts.Lilin, MenuKit.Muted, TextAnchor.LowerRight);
            var srt = seed.rectTransform;
            srt.anchorMin = srt.anchorMax = srt.pivot = new Vector2(1f, 0f);
            srt.anchoredPosition = new Vector2(-4f, 3f);
            root.SetActive(false);
        }
    }
}

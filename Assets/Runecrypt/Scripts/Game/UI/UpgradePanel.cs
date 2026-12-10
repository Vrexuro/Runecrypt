using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Popup "pilih 1 dari 3" upgrade (spec M4b-1 §5.4, §5.6, §5.8). Dibuka dengan tombol Upgrade (C / Y) kapan saja.
    // Dunia TIDAK berhenti: pemain tetap bergerak, serangan dimatikan PlayerController selama IsOpen.
    public class UpgradePanel : MonoBehaviour
    {
        static readonly Color Dim = new Color(0f, 0f, 0f, 0.25f), PanelColor = new Color32(0x1A, 0x14, 0x20, 255),
            Edge = new Color32(0xFF, 0x8A, 0x3D, 255), CardColor = new Color32(0x2A, 0x22, 0x33, 255),
            Bone = new Color32(0xD9, 0xD1, 0xBD, 255), Muted = new Color32(0x9A, 0x90, 0xA8, 255),
            Gold = new Color32(0xFF, 0xCC, 0x66, 255), FireColor = new Color32(0xFF, 0x8A, 0x3D, 255),
            LightColor = new Color32(0xFF, 0xE9, 0xA8, 255), PipOff = new Color32(0x4A, 0x40, 0x55, 255);

        const int Cards = UpgradeDeck.OfferSize;
        const float CardW = 86f, CardH = 58f, CardGap = 90f; // panel 278 px: tidak menimpa slot skill kiri bawah

        public static bool IsOpen { get; private set; }
        internal static int ClosedFrame { get; set; } = -1;
        internal string FooterText => footer.text;
        static UpgradePanel owner;

        // Domain reload dimatikan (Enter Play Mode Options): statis tidak terbawa ke Play berikutnya.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { IsOpen = false; ClosedFrame = -1; owner = null; }

        public FeedbackProfile DeniedProfile { get; set; } // diisi HudView dari aset build
        public bool MapShown { get; set; }
        public IReadOnlyList<UpgradeDefinition> Shown => shown;
        public int Highlight { get; private set; }

        RunecryptControls controls;
        GameObject root;
        Text title, extra, footer, empty;
        readonly RectTransform[] cards = new RectTransform[Cards];
        readonly Image[] frames = new Image[Cards];
        readonly Text[] paths = new Text[Cards], names = new Text[Cards], descs = new Text[Cards];
        readonly Image[,] pips = new Image[Cards, 3];
        readonly List<UpgradeDefinition> shown = new List<UpgradeDefinition>();
        int openedFrame = -1;

        static PlayerController Player => PlayerController.Instance;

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
            if (owner == this) IsOpen = false; // anak (root) bisa hancur lebih dulu saat scene ditutup
        }

        bool Blocked(PlayerController p) => p == null || p.Health.IsDead || GamePause.IsPaused || MapShown;

        public bool TryOpen()
        {
            var p = Player;
            if (IsOpen || Blocked(p) || p.Progress.Points <= 0) return false;
            p.CancelHeldSkills();
            IsOpen = true;
            owner = this;
            openedFrame = Time.frameCount;
            Highlight = 0;
            Refresh();
            root.SetActive(true);
            return true;
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            owner = null;
            ClosedFrame = Time.frameCount;
            root.SetActive(false);
        }

        public bool Choose(int index)
        {
            var p = Player;
            if (!IsOpen || p == null || index < 0 || index >= shown.Count) return false;
            if (!p.TakeUpgrade(shown[index])) return false;
            if (p.Progress.Points > 0 && p.Upgrades.AnyLeft) { Highlight = 0; Refresh(); }
            else Close();
            return true;
        }

        internal void PressUpgradeForTests() => PressUpgrade();

        void PressUpgrade()
        {
            if (IsOpen) { Close(); return; }
            var p = Player;
            if (!TryOpen() && p != null && !Blocked(p)) FeedbackPlayer.Play(DeniedProfile, p.transform.position);
        }

        void Update()
        {
            var g = controls.Gameplay;
            if (g.Upgrade.WasPressedThisFrame()) { PressUpgrade(); return; }
            if (!IsOpen) return;
            if (Blocked(Player)) { Close(); return; }
            if (Time.frameCount == openedFrame) return;

            var kb = Keyboard.current;
            var pad = Gamepad.current;
            var mouse = Mouse.current;
            if ((kb != null && kb.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame)) { Close(); return; }
            if (kb != null)
            {
                if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) { Choose(0); return; }
                if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) { Choose(1); return; }
                if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) { Choose(2); return; }
                if (kb.enterKey.wasPressedThisFrame) { Choose(Highlight); return; }
            }
            if (pad != null)
            {
                if (pad.dpad.left.wasPressedThisFrame) Highlight = Mathf.Max(0, Highlight - 1);
                if (pad.dpad.right.wasPressedThisFrame) Highlight = Mathf.Min(shown.Count - 1, Highlight + 1);
                if (pad.buttonSouth.wasPressedThisFrame) { Choose(Highlight); return; }
            }
            if (mouse != null)
            {
                int hover = CardAt(mouse.position.ReadValue());
                if (hover >= 0) Highlight = hover;
                if (hover >= 0 && mouse.leftButton.wasPressedThisFrame) { Choose(hover); return; }
            }
            PaintHighlight();
        }

        // Kanvas Overlay: kamera null (tanpa EventSystem, lihat ledger Task 4).
        int CardAt(Vector2 screen)
        {
            for (int i = 0; i < shown.Count; i++)
                if (cards[i].gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(cards[i], screen, null)) return i;
            return -1;
        }

        void Refresh()
        {
            var p = Player;
            shown.Clear();
            shown.AddRange(p.Upgrades.Offer(Run.Random.Stream("upgrade")));
            int points = p.Progress.Points;
            title.text = "CHOOSE AN UPGRADE";
            extra.text = points > 1 ? $"(+{points})" : ""; // Batu tidak punya ( + ): angka poin memakai Lilin
            bool pad = InteractionService.GamepadPrompts;
            footer.text = pad ? "[D-PAD] PICK  [A] CHOOSE  [B] CLOSE" : "[1-3] CHOOSE  [C] CLOSE";
            empty.gameObject.SetActive(shown.Count == 0);
            for (int i = 0; i < Cards; i++)
            {
                bool on = i < shown.Count;
                cards[i].gameObject.SetActive(on);
                if (!on) continue;
                var u = shown[i];
                int next = p.Upgrades.TierOf(u) + 1;
                bool fire = u.path == UpgradePath.Fire;
                paths[i].text = fire ? "FIRE" : "LIGHT";
                paths[i].color = fire ? FireColor : LightColor;
                names[i].text = u.displayName + " " + Roman.Of(next);
                descs[i].text = u.description;
                for (int t = 0; t < 3; t++) pips[i, t].color = t < next ? (fire ? FireColor : LightColor) : PipOff;
            }
            PaintHighlight();
        }

        void PaintHighlight()
        {
            for (int i = 0; i < Cards; i++) frames[i].color = i == Highlight ? Gold : Muted;
        }

        // ---------- tampilan ----------
        void Build()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 19; // di atas HUD, di bawah panel slot (20)
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(480f, 270f); // sama dengan HUD
            scaler.matchWidthOrHeight = 0.5f;

            root = Box("Dim", transform, Vector2.zero, Vector2.zero, Dim, stretch: true).gameObject;
            // Tengah bawah, supaya area tengah tempat pemain biasanya berada tetap terlihat (spec §5.8).
            var edge = Box("Edge", root.transform, Vector2.zero, new Vector2(280f, 98f), Edge);
            edge.anchorMin = edge.anchorMax = new Vector2(0.5f, 0f);
            edge.anchoredPosition = new Vector2(0f, 57f);
            var panel = Box("Panel", edge, Vector2.zero, new Vector2(278f, 96f), PanelColor);
            title = Label(panel, new Vector2(0f, 38f), new Vector2(290f, 12f), PixelFonts.Batu, Bone, TextAnchor.MiddleCenter);
            extra = Label(panel, new Vector2(104f, 38f), new Vector2(40f, 12f), PixelFonts.Lilin, Gold, TextAnchor.MiddleLeft);
            for (int i = 0; i < Cards; i++)
            {
                var frame = Box("Card" + i, panel, new Vector2((i - 1) * CardGap, -2f), new Vector2(CardW + 2f, CardH + 2f), Muted);
                cards[i] = frame;
                frames[i] = frame.GetComponent<Image>();
                var card = Box("Body", frame, Vector2.zero, new Vector2(CardW, CardH), CardColor);
                paths[i] = Label(card, new Vector2(0f, 21f), new Vector2(CardW - 6f, 10f), PixelFonts.Lilin, FireColor, TextAnchor.MiddleCenter);
                names[i] = Label(card, new Vector2(0f, 10f), new Vector2(CardW - 4f, 10f), PixelFonts.Lilin, Bone, TextAnchor.MiddleCenter);
                descs[i] = Label(card, new Vector2(0f, -9f), new Vector2(CardW - 8f, 24f), PixelFonts.Lilin, Muted, TextAnchor.UpperCenter);
                descs[i].horizontalOverflow = HorizontalWrapMode.Wrap;
                for (int t = 0; t < 3; t++)
                    pips[i, t] = Box("Pip" + t, card, new Vector2((t - 1) * 6f, -24f), new Vector2(4f, 3f), PipOff).GetComponent<Image>();
            }
            empty = Label(panel, new Vector2(0f, -2f), new Vector2(290f, 12f), PixelFonts.Lilin, Muted, TextAnchor.MiddleCenter);
            empty.text = "NOTHING LEFT TO LEARN";
            footer = Label(panel, new Vector2(0f, -40f), new Vector2(290f, 10f), PixelFonts.Lilin, Muted, TextAnchor.MiddleCenter);
            root.SetActive(false);
        }

        static RectTransform Box(string name, Transform parent, Vector2 pos, Vector2 size, Color color, bool stretch = false)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            if (stretch) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }
            else { rt.anchoredPosition = pos; rt.sizeDelta = size; }
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return rt;
        }

        static Text Label(Transform parent, Vector2 pos, Vector2 size, Font font, Color color, TextAnchor align)
        {
            var rt = new GameObject("Text", typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var t = rt.gameObject.AddComponent<Text>();
            PixelFonts.Use(t, font);
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }
    }
}

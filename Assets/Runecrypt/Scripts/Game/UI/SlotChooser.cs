using Runecrypt.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Panel "Pasang X di slot mana?" (spec Pickup §5.4, §5.8). Waktu berhenti lewat GamePause selama panel terbuka;
    // aksi Skill1/Skill2 memilih slot, Interact atau Esc membatalkan. Dibangun sendiri saat pertama dibuka.
    public class SlotChooser : MonoBehaviour
    {
        static readonly Color Dim = new Color(0.04f, 0.03f, 0.06f, 0.65f), Panel = new Color32(0x1A, 0x14, 0x20, 255),
            Edge = new Color32(0xFF, 0x8A, 0x3D, 255), Bone = new Color32(0xD9, 0xD1, 0xBD, 255),
            Muted = new Color32(0x9A, 0x90, 0xA8, 255), Gold = new Color32(0xFF, 0xCC, 0x66, 255);

        public static SlotChooser Instance { get; private set; }
        public static bool IsOpen { get; private set; }
        internal static int ClosedFrame { get; private set; } = -1;

        RunecryptControls controls;
        Font font;
        GameObject root;
        Text title, footer;
        readonly Text[] keys = new Text[SkillLoadout.Slots], names = new Text[SkillLoadout.Slots], notes = new Text[SkillLoadout.Slots];
        readonly Image[] icons = new Image[SkillLoadout.Slots];

        SkillPickup pickup;
        PlayerController player;
        int openedFrame;
        bool pausedByMe;

        public bool Visible => root != null && root.activeSelf;

        // Dipanggil SkillPickup saat F ditekan.
        public static void Open(SkillPickup p, PlayerController who)
        {
            if (IsOpen || p == null || p.Skill == null || who == null || who.Health.IsDead) return;
            if (Instance == null) new GameObject("SlotChooser").AddComponent<SlotChooser>();
            Instance.Show(p, who);
        }

        void Awake()
        {
            Instance = this;
            controls = new RunecryptControls();
            Build();
        }

        void OnEnable() => controls.Enable();
        void OnDisable() => controls.Disable();

        void OnDestroy()
        {
            controls.Dispose();
            if (Instance != this) return;
            Instance = null;
            IsOpen = false;
        }

        void Show(SkillPickup p, PlayerController who)
        {
            pickup = p;
            player = who;
            who.CancelHeldSkills();
            player.Died += OnPlayerDied;
            openedFrame = Time.frameCount;
            IsOpen = true;
            pausedByMe = !GamePause.IsPaused;
            GamePause.IsPaused = true; // HitStop.Update tidak mengembalikan timeScale selama ini aktif
            Time.timeScale = 0f;
            Refresh();
            root.SetActive(true);
        }

        void Update()
        {
            if (!IsOpen) return;
            if (player == null || player.Health.IsDead || pickup == null) { Close(); return; }
            if (Time.frameCount == openedFrame) return; // tekan F yang membuka panel tidak ikut membatalkan
            var g = controls.Gameplay;
            if (g.Skill1.WasPressedThisFrame()) Choose(0);
            else if (g.Skill2.WasPressedThisFrame()) Choose(1);
            else if (g.Interact.WasPressedThisFrame() || (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)) Cancel();
        }

        // Slot berisi: skill lama jatuh ke lantai (pickup berganti isi). Slot kosong: pickup habis.
        internal void Choose(int slot)
        {
            if (!IsOpen) return;
            var p = pickup;
            var who = player;
            Close();
            var chosen = p.Skill;
            var old = who.SwapSkill(slot, chosen, Time.time);
            PickupFx.Skill(chosen, slot, p.transform.position, p.TakeProfile); // hit-stop setelah waktu jalan lagi
            if (old != null) p.TakeSwap(old);
            else Destroy(p.gameObject);
        }

        internal void Cancel()
        {
            if (IsOpen) Close();
        }

        void Close()
        {
            IsOpen = false;
            ClosedFrame = Time.frameCount;
            root.SetActive(false);
            if (player != null) player.Died -= OnPlayerDied;
            // Pemain mati: jeda milik layar Tumbang, jangan dilepas di sini.
            bool dead = player == null || player.Health.IsDead;
            if (pausedByMe && !dead)
            {
                GamePause.IsPaused = false;
                Time.timeScale = 1f;
            }
            pausedByMe = false;
            pickup = null;
            player = null;
        }

        void OnPlayerDied() => Close();

        void Refresh()
        {
            var s = pickup.Skill;
            title.text = $"Pasang <color=#{ColorUtility.ToHtmlStringRGB(SkillPickup.RarityColor(s.rarity))}>{s.displayName}</color> di slot mana?";
            bool pad = InteractionService.GamepadLast;
            for (int i = 0; i < SkillLoadout.Slots; i++)
            {
                var cur = player.Skills.Get(i);
                keys[i].text = pad ? (i == 0 ? "[LT]" : "[LB]") : (i == 0 ? "[Q]" : "[E]");
                names[i].text = cur != null ? cur.displayName : "(kosong)";
                names[i].color = cur != null ? Bone : Muted;
                notes[i].text = cur != null ? "dijatuhkan ke lantai" : "";
                icons[i].sprite = cur != null ? cur.icon : null;
                icons[i].enabled = cur != null && cur.icon != null;
            }
            footer.text = pad ? "[X] batal" : "[F] atau Esc: batal";
        }

        // ---------- tampilan ----------
        void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20; // di atas HUD
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(480f, 270f); // sama dengan HUD
            scaler.matchWidthOrHeight = 0.5f;

            root = Box("Dim", transform, Vector2.zero, Vector2.zero, Dim, stretch: true).gameObject;
            var edge = Box("Edge", root.transform, Vector2.zero, new Vector2(232f, 104f), Edge);
            var panel = Box("Panel", edge, Vector2.zero, new Vector2(230f, 102f), Panel);
            title = Label(panel, new Vector2(0f, 38f), 10, Bone, TextAnchor.MiddleCenter);
            for (int i = 0; i < SkillLoadout.Slots; i++)
            {
                float x = i == 0 ? -56f : 56f;
                var col = Box("Slot" + i, panel, new Vector2(x, -4f), new Vector2(104f, 58f), new Color32(0x2A, 0x22, 0x33, 255));
                keys[i] = Label(col, new Vector2(0f, 20f), 9, Gold, TextAnchor.MiddleCenter);
                icons[i] = Box("Icon", col, new Vector2(0f, 2f), new Vector2(16f, 16f), Color.white).GetComponent<Image>();
                names[i] = Label(col, new Vector2(0f, -14f), 7, Bone, TextAnchor.MiddleCenter);
                notes[i] = Label(col, new Vector2(0f, -23f), 6, Muted, TextAnchor.MiddleCenter);
            }
            footer = Label(panel, new Vector2(0f, -42f), 6, Muted, TextAnchor.MiddleCenter);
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

        Text Label(Transform parent, Vector2 pos, int size, Color color, TextAnchor align)
        {
            var rt = new GameObject("Text", typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(220f, size + 4f);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }
    }
}

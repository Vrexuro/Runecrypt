using System.Collections;
using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // HUD dasar M4a (spec M4a §6.7, mockup opsi A): hati, "Ruang n/10", banner gelombang, dua slot skill,
    // minimap, dan seed. Dibangun sendiri saat Awake supaya scene cukup berisi satu komponen ini.
    public class HudView : MonoBehaviour
    {
        [SerializeField] Sprite heartFull, heartHalf, heartEmpty, slotFrame, pixel;
        [SerializeField] float bannerSeconds = 1.5f, bannerFade = 0.5f;

        static readonly Color Gold = Hex("#FFCC66"), Purple = Hex("#544280"), Red = Hex("#E0474C"), Bone = Hex("#D9D1BD");
        const int Cell = 10, CellH = 6, Gap = 1; // minimap tetap seukuran sebelum acuan HUD diperbesar

        Font font;
        RectTransform root, hearts, mapRoot;
        Text roomLabel, banner, seed, swapHint;
        CanvasGroup bannerGroup;
        readonly List<Image> heartImages = new List<Image>();
        readonly Image[] slotIcons = new Image[SkillLoadout.Slots], slotCooldown = new Image[SkillLoadout.Slots];
        readonly Text[] slotNames = new Text[SkillLoadout.Slots];
        readonly Dictionary<FloorRoom, (Image cell, Image frame)> mapCells = new Dictionary<FloorRoom, (Image, Image)>();

        FloorDirector director;
        PlayerController player;
        MinimapModel minimap;
        Coroutine bannerRoutine;

        public string BannerText => banner.text;
        public float BannerAlpha => bannerGroup.alpha;

        void Awake()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            // 480x270: hati, slot skill, dan tulisan ruang ±2/3 ukuran semula (user, 2 Des 2026); skala 4x di 1080p.
            scaler.referenceResolution = new Vector2(480f, 270f);
            scaler.matchWidthOrHeight = 0.5f;
            root = (RectTransform)transform;

            hearts = Rect("Hearts", root, new Vector2(0f, 1f), new Vector2(6f, -5f), Vector2.zero);
            roomLabel = Label("Room", root, new Vector2(0f, 1f), new Vector2(6f, -22f), 8, TextAnchor.UpperLeft);
            banner = Label("Banner", root, new Vector2(0.5f, 1f), new Vector2(0f, -50f), 24, TextAnchor.UpperCenter);
            banner.color = Gold;
            bannerGroup = banner.gameObject.AddComponent<CanvasGroup>();
            bannerGroup.alpha = 0f;
            seed = Label("Seed", root, new Vector2(1f, 0f), new Vector2(-4f, 3f), 6, TextAnchor.LowerRight);
            seed.color = Purple;
            swapHint = Label("SwapHint", root, new Vector2(0f, 0f), new Vector2(6f, 44f), 7, TextAnchor.LowerLeft);
            for (int i = 0; i < SkillLoadout.Slots; i++) BuildSlot(i);
            mapRoot = Rect("Minimap", root, new Vector2(1f, 1f), new Vector2(-4f, -4f), Vector2.zero);
        }

        void Start()
        {
            director = FindFirstObjectByType<FloorDirector>();
            player = PlayerController.Instance;
            if (director == null) return;
            director.WaveStarted += ShowBanner;
            director.RoomEntered += OnRoomEntered;
            minimap = new MinimapModel(director.Layout);
            BuildMinimap(director.Layout);
            if (director.Current != null) OnRoomEntered(director.Current);
        }

        void OnDestroy()
        {
            if (director == null) return;
            director.WaveStarted -= ShowBanner;
            director.RoomEntered -= OnRoomEntered;
        }

        void Update()
        {
            if (player == null) player = PlayerController.Instance;
            UpdateHearts();
            if (director != null)
                roomLabel.text = $"Ruang {director.Progress.RoomNumber}/{director.Progress.EnemyRooms}";
            seed.text = Run.Seed.ToString();
            UpdateSlots();
        }

        void UpdateHearts()
        {
            if (player == null) return;
            int n = HeartMath.Count(player.Health.Max);
            while (heartImages.Count < n)
            {
                var img = Image("Heart", hearts, new Vector2(0f, 1f), new Vector2(heartImages.Count * 17f, 0f), new Vector2(16f, 16f), heartFull);
                heartImages.Add(img);
            }
            for (int i = 0; i < heartImages.Count; i++)
            {
                heartImages[i].enabled = i < n;
                var s = HeartMath.State(player.Health.Current, i);
                heartImages[i].sprite = s == HeartState.Full ? heartFull : s == HeartState.Half ? heartHalf : heartEmpty;
            }
        }

        void BuildSlot(int i)
        {
            var pos = new Vector2(6f + i * 30f, 14f);
            Image("Frame" + i, root, Vector2.zero, pos, new Vector2(24f, 24f), slotFrame);
            slotIcons[i] = Image("Icon" + i, root, Vector2.zero, pos + new Vector2(4f, 4f), new Vector2(16f, 16f), null);
            var cd = Image("Cooldown" + i, root, Vector2.zero, pos + new Vector2(2f, 2f), new Vector2(20f, 20f), pixel);
            cd.color = new Color(0.04f, 0.03f, 0.06f, 0.72f);
            cd.type = UnityEngine.UI.Image.Type.Filled;
            cd.fillMethod = UnityEngine.UI.Image.FillMethod.Vertical;
            cd.fillOrigin = 1; // menyusut dari atas
            slotCooldown[i] = cd;
            var key = Label("Key" + i, root, Vector2.zero, pos + new Vector2(-1f, 25f), 7, TextAnchor.LowerLeft);
            key.text = i == 0 ? "Q" : "E";
            slotNames[i] = Label("Name" + i, root, Vector2.zero, pos + new Vector2(0f, -11f), 6, TextAnchor.LowerLeft);
            slotNames[i].color = Bone;
        }

        void UpdateSlots()
        {
            if (player == null) return;
            for (int i = 0; i < SkillLoadout.Slots; i++)
            {
                var s = player.Skills.Get(i);
                slotIcons[i].enabled = s != null && s.icon != null;
                if (s != null) slotIcons[i].sprite = s.icon;
                slotNames[i].text = s != null ? s.displayName : "";
                float left = s != null ? player.Skills.Remaining(i, Time.time) : 0f;
                slotCooldown[i].fillAmount = s != null && s.cooldown > 0f ? Mathf.Clamp01(left / s.cooldown) : 0f;
            }
            swapHint.text = player.SkillUnderfoot != null && player.Skills.IsFull && player.SkillUnderfoot.Skill != null
                ? $"Tukar dengan {player.SkillUnderfoot.Skill.displayName}: Q atau E" : "";
        }

        public void ShowBanner(int wave, int total)
        {
            banner.text = $"GELOMBANG {wave}\n<size=12>dari {total}</size>";
            banner.supportRichText = true;
            if (bannerRoutine != null) StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(BannerRoutine());
        }

        IEnumerator BannerRoutine()
        {
            bannerGroup.alpha = 1f;
            for (float t = 0f; t < bannerSeconds; t += Time.unscaledDeltaTime) yield return null;
            for (float t = 0f; t < bannerFade; t += Time.unscaledDeltaTime) { bannerGroup.alpha = 1f - t / bannerFade; yield return null; }
            bannerGroup.alpha = 0f;
        }

        void BuildMinimap(FloorLayout layout)
        {
            int size = 0;
            foreach (var r in layout.Rooms) size = Mathf.Max(size, Mathf.Max(r.Cell.x, r.Cell.y) + 1);
            foreach (var r in layout.Rooms)
            {
                var pos = new Vector2(-(size - r.Cell.x) * (Cell + Gap), -(size - 1 - r.Cell.y) * (CellH + Gap) - CellH);
                var frame = Image("Frame", mapRoot, new Vector2(1f, 1f), pos - Vector2.one, new Vector2(Cell + 2, CellH + 2), pixel);
                var cell = Image("Room", mapRoot, new Vector2(1f, 1f), pos, new Vector2(Cell, CellH), pixel);
                mapCells[r] = (cell, frame);
            }
        }

        void OnRoomEntered(FloorRoom room)
        {
            if (minimap == null) return;
            minimap.Enter(room);
            foreach (var kv in mapCells)
            {
                var state = minimap.StateOf(kv.Key);
                var (cell, frame) = kv.Value;
                cell.enabled = state != MapCellState.Hidden;
                cell.color = state == MapCellState.Current ? Gold
                    : state == MapCellState.Visited ? Purple
                    : new Color(Purple.r, Purple.g, Purple.b, 0.35f); // shortcut: "terlihat" = ungu samar, bukan garis putus-putus
                bool special = minimap.ShowKind(kv.Key) && (kv.Key.Kind == RoomKind.Treasure || kv.Key.Kind == RoomKind.Boss);
                frame.enabled = special;
                frame.color = kv.Key.Kind == RoomKind.Boss ? Red : Gold;
            }
        }

        // ---------- pembuat elemen UI ----------
        static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        static Image Image(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Sprite sprite)
        {
            var img = Rect(name, parent, anchor, pos, size).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            return img;
        }

        Text Label(string name, Transform parent, Vector2 anchor, Vector2 pos, int size, TextAnchor align)
        {
            var t = Rect(name, parent, anchor, pos, new Vector2(160f, 30f)).gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = align;
            t.color = Color.white;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
    }
}

using System.Collections;
using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // HUD dasar M4a (spec M4a §6.7, mockup opsi A): hati, "Ruang n/10", banner gelombang, dua slot skill,
    // minimap, dan seed. Dibangun sendiri saat Awake supaya scene cukup berisi satu komponen ini.
    public class HudView : MonoBehaviour
    {
        [SerializeField] Sprite heartFull, heartHalf, heartEmpty, slotFrame, pixel;
        [SerializeField] Sprite mapChest, mapSkull, mapCrown, mapSealSmall, mapSealLarge, mapFrame; // Peta Lentera
        [SerializeField] float bannerSeconds = 1.5f, bannerFade = 0.5f;

        static readonly Color Gold = Hex("#FFCC66"), Purple = Hex("#544280"), Red = Hex("#E0474C"), Bone = Hex("#D9D1BD");

        Font font;
        RectTransform root, hearts;
        Text roomLabel, banner, seed, itemBanner, plusOne, bossName;
        GameObject bossBar;
        Image bossFill;
        MiniBoss boss;
        CanvasGroup bannerGroup, itemGroup, plusGroup;
        readonly List<Image> heartImages = new List<Image>();
        readonly Image[] slotIcons = new Image[SkillLoadout.Slots], slotCooldown = new Image[SkillLoadout.Slots];
        readonly Text[] slotNames = new Text[SkillLoadout.Slots];

        FloorDirector director;
        PlayerController player;
        MinimapModel minimap;
        Coroutine bannerRoutine, itemRoutine, plusRoutine;
        readonly Coroutine[] pulses = new Coroutine[16];
        readonly List<GameObject> flying = new List<GameObject>();

        public static HudView Instance { get; private set; }
        internal FloorMapView Minimap { get; private set; }
        internal FloorMapView FullMap { get; private set; }
        internal bool FullMapShown => fullMapRoot != null && fullMapRoot.activeSelf;
        // Pengganti tombol untuk test; tombol asli dibaca dari action Map setiap frame.
        internal void SetMapHeld(bool held) => mapHeldByTest = held;

        RunecryptControls controls;
        GameObject minimapPlate, fullMapRoot;
        Text fullMapInfo;
        bool mapHeldByTest, mapFromGamepad;

        public string BannerText => banner.text;
        public float BannerAlpha => bannerGroup.alpha;
        internal string ItemBannerText => itemBanner.text;
        internal float ItemBannerAlpha => itemGroup.alpha;
        internal float PlusOneAlpha => plusGroup.alpha;
        internal float HeartScale(int i) => i < heartImages.Count ? heartImages[i].rectTransform.localScale.x : 1f;
        internal int FlyingIcons { get { flying.RemoveAll(g => g == null); return flying.Count; } }
        // Tujuan ikon terbang: slot skill, atau deretan hati untuk relic (belum ada daftar relic di HUD).
        internal RectTransform SlotTarget(int slot) => slotIcons[slot].rectTransform;
        internal RectTransform RelicTarget => hearts;
        internal float BossFill => bossFill.fillAmount;
        internal bool BossShown => bossBar.activeSelf;
        internal string RoomText => roomLabel.isActiveAndEnabled ? roomLabel.text : "";

        void Awake()
        {
            Instance = this;
            controls = new RunecryptControls();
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
            itemBanner = Label("ItemBanner", root, new Vector2(0.5f, 1f), new Vector2(0f, -86f), 14, TextAnchor.UpperCenter);
            itemBanner.supportRichText = true;
            itemGroup = itemBanner.gameObject.AddComponent<CanvasGroup>();
            itemGroup.alpha = 0f;
            plusOne = Label("PlusOne", root, new Vector2(0f, 1f), new Vector2(6f, -5f), 9, TextAnchor.UpperLeft);
            plusOne.text = "+1";
            plusOne.color = Hex("#FFE296");
            plusGroup = plusOne.gameObject.AddComponent<CanvasGroup>();
            plusGroup.alpha = 0f;
            seed = Label("Seed", root, new Vector2(1f, 0f), new Vector2(-4f, 3f), 6, TextAnchor.LowerRight);
            seed.color = Purple;
            for (int i = 0; i < SkillLoadout.Slots; i++) BuildSlot(i);
            BuildBossBar();
        }

        // Bar HP mini boss (spec M4c §5.5): tengah atas, di bawah banner nama; dari sprite piksel, tanpa aset baru.
        void BuildBossBar()
        {
            var barRoot = Rect("BossBar", root, new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(162f, 8f));
            barRoot.pivot = new Vector2(0.5f, 1f);
            bossBar = barRoot.gameObject;
            var frame = Image("Frame", barRoot, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(162f, 8f), pixel);
            frame.rectTransform.pivot = new Vector2(0.5f, 1f);
            frame.color = new Color(0.04f, 0.03f, 0.06f, 0.85f);
            bossFill = Image("Fill", barRoot, new Vector2(0.5f, 1f), new Vector2(0f, -1f), new Vector2(160f, 6f), pixel);
            bossFill.rectTransform.pivot = new Vector2(0.5f, 1f);
            bossFill.color = Red;
            bossFill.type = UnityEngine.UI.Image.Type.Filled;
            bossFill.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            bossName = Label("BossName", barRoot, new Vector2(0.5f, 1f), new Vector2(0f, -10f), 7, TextAnchor.UpperCenter);
            bossName.rectTransform.pivot = new Vector2(0.5f, 1f);
            bossName.color = Bone;
            bossBar.SetActive(false);
        }

        public void ShowBoss(string name)
        {
            bossName.text = name;
            banner.text = name.ToUpperInvariant();
            if (bannerRoutine != null) StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(BannerRoutine());
            SetBossRatio(1f);
            bossBar.SetActive(true);
        }

        public void SetBossRatio(float r) => bossFill.fillAmount = Mathf.Clamp01(r);

        public void HideBoss()
        {
            bossBar.SetActive(false);
            boss = null;
        }

        void OnMiniBossStarted(MiniBoss b)
        {
            minimap.MarkMiniBoss(director.Current);
            RefreshMap();
            boss = b;
            b.Defeated += _ => HideBoss();
            ShowBoss(b.Definition.displayName);
        }

        void Start()
        {
            director = FindFirstObjectByType<FloorDirector>();
            player = PlayerController.Instance;
            if (director == null) return;
            director.WaveStarted += ShowBanner;
            director.RoomEntered += OnRoomEntered;
            director.MiniBossStarted += OnMiniBossStarted;
            director.RoomCleared += OnRoomCleared;
            minimap = new MinimapModel(director.Layout);
            BuildMinimap(director.Layout);
            BuildFullMap(director.Layout);
            if (director.Current != null) OnRoomEntered(director.Current);
        }

        void OnEnable() => controls.Enable();
        void OnDisable() => controls.Disable();

        void OnDestroy()
        {
            controls.Dispose();
            if (Instance == this) Instance = null;
            if (director == null) return;
            director.WaveStarted -= ShowBanner;
            director.RoomEntered -= OnRoomEntered;
            director.MiniBossStarted -= OnMiniBossStarted;
            director.RoomCleared -= OnRoomCleared;
        }

        void Update()
        {
            if (player == null) player = PlayerController.Instance;
            UpdateHearts();
            if (director != null)
                roomLabel.text = $"Ruang {director.Progress.RoomNumber}/{director.Progress.EnemyRooms}";
            seed.text = Run.Seed.ToString();
            UpdateSlots();
            if (boss != null) SetBossRatio(boss.Enemy.HpRatio);
            if (Minimap != null && player != null && director.CurrentInstance != null)
                Minimap.SetPlayer(director.Current, player.transform.position, director.CurrentInstance.WorldRect);
            UpdateFullMap();
        }

        void UpdateHearts()
        {
            if (player == null) return;
            int n = HeartMath.Count(player.Health.Max);
            while (heartImages.Count < n)
            {
                var img = Image("Heart", hearts, new Vector2(0f, 1f), new Vector2(heartImages.Count * 17f + 8f, -8f), new Vector2(16f, 16f), heartFull);
                img.rectTransform.pivot = new Vector2(0.5f, 0.5f); // membesar dari tengah saat berdenyut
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
            var pos = new Vector2(6f + i * 46f, 14f); // jarak cukup untuk nama dua kata ("Bintang Runtuh")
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

        // ---------- efek ambil (spec Pickup §5.5), semua dengan waktu tak berskala ----------
        public void ShowItemBanner(string title, string body, Color color, float seconds)
        {
            itemBanner.color = color;
            itemBanner.text = string.IsNullOrEmpty(body) ? title : $"{title}\n<size=8><color=#D9D1BD>{body}</color></size>";
            if (itemRoutine != null) StopCoroutine(itemRoutine);
            itemRoutine = StartCoroutine(Fade(itemGroup, seconds, 0.3f));
        }

        public void PulseHeart(int index)
        {
            UpdateHearts(); // ikon hati dibuat saat Update pertama
            if (index < 0 || index >= heartImages.Count || index >= pulses.Length) return;
            if (pulses[index] != null) StopCoroutine(pulses[index]);
            pulses[index] = StartCoroutine(Pulse(heartImages[index].rectTransform, 1.3f, 0.15f));
            plusOne.rectTransform.anchoredPosition = new Vector2(heartImages.Count * 17f + 4f, -8f);
            if (plusRoutine != null) StopCoroutine(plusRoutine);
            plusRoutine = StartCoroutine(Fade(plusGroup, 0.4f, 0.4f));
        }

        public void FlyIcon(Sprite sprite, Vector2 worldFrom, RectTransform target, float seconds)
        {
            if (sprite == null || target == null) return;
            var img = Image("FlyingIcon", root, Vector2.zero, Vector2.zero, new Vector2(16f, 16f), sprite);
            img.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            flying.Add(img.gameObject);
            var cam = Camera.main;
            Vector3 from = cam != null ? cam.WorldToScreenPoint(worldFrom) : new Vector3(Screen.width / 2f, Screen.height / 2f);
            StartCoroutine(Fly(img.rectTransform, from, target, seconds));
        }

        // Pindah ruangan: efek yang masih berjalan dihentikan (Review Focus 4).
        public void ClearFx()
        {
            if (itemRoutine != null) StopCoroutine(itemRoutine);
            if (plusRoutine != null) StopCoroutine(plusRoutine);
            itemGroup.alpha = plusGroup.alpha = 0f;
            for (int i = 0; i < pulses.Length; i++) if (pulses[i] != null) StopCoroutine(pulses[i]);
            foreach (var h in heartImages) h.rectTransform.localScale = Vector3.one;
            foreach (var g in flying) if (g != null) Destroy(g);
            flying.Clear();
        }

        static IEnumerator Fade(CanvasGroup g, float hold, float fade)
        {
            g.alpha = 1f;
            for (float t = 0f; t < hold; t += Time.unscaledDeltaTime) yield return null;
            for (float t = 0f; t < fade; t += Time.unscaledDeltaTime) { g.alpha = 1f - t / fade; yield return null; }
            g.alpha = 0f;
        }

        static IEnumerator Pulse(RectTransform rt, float peak, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                rt.localScale = Vector3.one * (1f + (peak - 1f) * Mathf.Sin(Mathf.PI * t / seconds));
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        static IEnumerator Fly(RectTransform rt, Vector3 from, RectTransform target, float seconds)
        {
            for (float t = 0f; t < seconds && rt != null && target != null; t += Time.unscaledDeltaTime)
            {
                float k = 1f - (1f - t / seconds) * (1f - t / seconds); // melambat di akhir
                rt.position = Vector3.Lerp(from, target.TransformPoint(target.rect.center), k);
                rt.localScale = Vector3.one * Mathf.Lerp(1.5f, 1f, k);
                yield return null;
            }
            if (rt != null) Destroy(rt.gameObject);
        }

        // Peta Lentera (spec 2026-12-08 §5.4): minimap kanan atas di atas pelat gelap berbingkai.
        void BuildMinimap(FloorLayout layout)
        {
            var plate = Image("MinimapPlate", root, new Vector2(1f, 1f), new Vector2(-4f, -4f), Vector2.zero, pixel);
            plate.color = Hex("#3A2F55");
            var inner = Image("Inner", plate.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, pixel);
            inner.color = Hex("#0E0C16");
            Minimap = FloorMapView.Create(plate.rectTransform, "Minimap", layout, new Vector2Int(12, 7), 3, MapSprites(mapSealSmall));
            Minimap.Rect.anchorMin = Minimap.Rect.anchorMax = Minimap.Rect.pivot = new Vector2(0.5f, 0.5f);
            Minimap.Rect.anchoredPosition = Vector2.zero;
            plate.rectTransform.sizeDelta = Minimap.Rect.sizeDelta + new Vector2(8f, 8f);
            inner.rectTransform.sizeDelta = Minimap.Rect.sizeDelta + new Vector2(6f, 6f);
            minimapPlate = plate.gameObject;
        }

        // Peta penuh (spec 2026-12-08 §5.5): overlay tengah selama Tab/View ditahan; permainan tetap berjalan.
        void BuildFullMap(FloorLayout layout)
        {
            var shade = Image("FullMap", root, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, pixel);
            shade.rectTransform.anchorMin = Vector2.zero;
            shade.rectTransform.anchorMax = Vector2.one;
            shade.color = new Color(0f, 0f, 0f, 0.7f);
            fullMapRoot = shade.gameObject;
            FullMap = FloorMapView.Create(shade.rectTransform, "Map", layout, new Vector2Int(24, 15), 8, MapSprites(mapSealLarge));
            FullMap.Rect.anchorMin = FullMap.Rect.anchorMax = FullMap.Rect.pivot = new Vector2(0.5f, 0.5f);
            FullMap.Rect.anchoredPosition = new Vector2(0f, 8f);
            var plate = Image("Plate", shade.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), FullMap.Rect.sizeDelta + new Vector2(18f, 38f), pixel);
            plate.color = Hex("#3A2F55");
            var inner = Image("Inner", plate.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, plate.rectTransform.sizeDelta - new Vector2(2f, 2f), pixel);
            inner.color = Hex("#0E0C16");
            plate.transform.SetAsFirstSibling(); // pelat di bawah peta
            fullMapInfo = Label("Info", shade.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -FullMap.Rect.sizeDelta.y / 2f - 4f), 8, TextAnchor.UpperCenter);
            fullMapInfo.rectTransform.sizeDelta = new Vector2(240f, 14f);
            fullMapInfo.color = Bone;
            fullMapRoot.SetActive(false);
        }

        void UpdateFullMap()
        {
            if (fullMapRoot == null) return;
            var map = controls.Gameplay.Map;
            if (map.activeControl != null) mapFromGamepad = map.activeControl.device is Gamepad;
            bool open = (mapHeldByTest || map.IsPressed()) && !GamePause.IsPaused && !director.Transitioning;
            if (fullMapRoot.activeSelf != open) fullMapRoot.SetActive(open);
            minimapPlate.SetActive(!open);
            if (!open) return;
            fullMapInfo.text = $"Ruang {director.Progress.RoomNumber}/{director.Progress.EnemyRooms} · lepas {(mapFromGamepad ? "View" : "Tab")} untuk menutup";
            if (player != null && director.CurrentInstance != null)
                FullMap.SetPlayer(director.Current, player.transform.position, director.CurrentInstance.WorldRect);
        }

        MapSprites MapSprites(Sprite seal) => new MapSprites { pixel = pixel, chest = mapChest, skull = mapSkull, crown = mapCrown, seal = seal };

        void RefreshMap()
        {
            Minimap?.Refresh(minimap, director.Progress.BossUnlocked);
            FullMap?.Refresh(minimap, director.Progress.BossUnlocked);
        }

        void OnRoomEntered(FloorRoom room)
        {
            if (minimap == null) return;
            minimap.Enter(room);
            RefreshMap();
        }

        void OnRoomCleared(FloorRoom room)
        {
            minimap.MarkCleared(room);
            RefreshMap();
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

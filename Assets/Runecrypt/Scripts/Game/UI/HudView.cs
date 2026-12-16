using System.Collections;
using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // HUD Relikui Makam (spec HUD Inggris 2026-12-10 §6-§8, menggantikan mockup M4a opsi A): lentera + hati kiri atas,
    // minimap bersudut tulang + "ROOM n/10" kanan atas, slot skill kiri bawah, seed kanan bawah, dan kartu tengah atas
    // (ruangan, gelombang, CLEARED). Grup pojok memudar saat pemain atau musuh di belakangnya.
    // Dibangun sendiri saat Awake supaya scene cukup berisi satu komponen ini.
    public class HudView : MonoBehaviour
    {
        [SerializeField] Sprite heartFull, heartHalf, heartEmpty, slotFrame, pixel;
        [SerializeField] Sprite mapChest, mapSkull, mapCrown, mapSealSmall, mapSealLarge, mapFrame; // Peta Lentera
        [SerializeField] Sprite[] lantern, candle;                                                 // Relikui Makam (spec HUD Inggris §8)
        [SerializeField] Sprite bracket, skullLit, skullDim, flourish;
        [SerializeField] Sprite xpEmpty, xpLit;                // M4b-1: bar XP sumbu (spec M4b-1 §5.7)
        [SerializeField] FeedbackProfile upgradeDenied;         // bunyi "tidak bisa" popup upgrade
        [SerializeField] float bannerSeconds = 1.5f, bannerFade = 0.5f;

        static readonly Color Gold = Hex("#FFCC66"), Red = Hex("#E0474C"), Bone = Hex("#D9D1BD"),
            Amber = Hex("#F2C27A"), Dim = Hex("#3A2F55");

        Canvas canvas;
        RectTransform root, hearts, topLeft, topRight, bottomLeft, center, brackets;
        Text roomLabel, banner, seed, itemBanner, itemBody, plusOne, bossName, centerTitle, centerSub;
        Image lanternImage, flourishImage, candleLeft, candleRight;
        readonly List<Image> skullPips = new List<Image>();
        CanvasGroup centerGroup;
        readonly CenterQueue centerQueue = new CenterQueue();
        int configuredSerial;
        float configuredAt;
        (string title, string subtitle) roomCard;
        int waveNumber, waveTotal, litSkulls;
        readonly HashSet<FloorRoom> carded = new HashSet<FloorRoom>();
        string itemTitleRaw = "";
        SpriteRenderer playerRenderer;
        readonly List<UnityEngine.Rect> occluders = new List<UnityEngine.Rect>();
        GameObject bossBar;
        Image bossFill;
        MiniBoss boss;
        CanvasGroup bannerGroup, itemGroup, plusGroup, hudGroup;
        const float CutsceneFade = 0.25f; // detik: HUD menghilang dan kembali di sekitar cutscene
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
        internal UpgradePanel Upgrade { get; private set; }
        internal PauseMenu Pause { get; private set; }
        internal float XpFill => xpFill.fillAmount;
        internal string LevelText => levelLabel.text;
        internal string SlotKeyText(int i) => slotKeys[i].text;
        readonly Text[] slotKeys = new Text[SkillLoadout.Slots];
        internal bool PointHintShown => pointHint.gameObject.activeSelf;
        internal string PointHintText => pointHint.text;
        internal int Sparks => sparks.Count;
        internal bool XpInGroup(string name) => xpBack.transform.IsChildOf(Group(name));

        Image xpBack, xpFill;
        Text levelLabel, pointHint;
        int shownLevel = 1;
        float xpFlashUntil;
        const float SparkSeconds = 0.4f;
        readonly List<(RectTransform rt, Vector2 from, float born)> sparks = new List<(RectTransform, Vector2, float)>();
        internal bool FullMapShown => fullMapRoot != null && fullMapRoot.activeSelf;
        // Pengganti tombol untuk test; tombol asli dibaca dari action Map setiap frame.
        internal void SetMapHeld(bool held) => mapHeldByTest = held;

        RunecryptControls controls;
        GameObject fullMapRoot;
        Text fullMapInfo;
        bool mapHeldByTest;

        public string BannerText => banner.text;
        public float BannerAlpha => bannerGroup.alpha;
        internal string ItemBannerText => string.IsNullOrEmpty(itemBody.text) ? itemTitleRaw : itemTitleRaw + "\n" + itemBody.text;
        internal CenterKind? CenterShown => centerQueue.Current;
        internal string CenterText => centerQueue.Current != null ? centerTitle.text : null;
        internal string CenterSubtext => centerQueue.Current != null && centerSub.enabled ? centerSub.text : null;
        internal float CenterAlpha => centerGroup.alpha;
        internal int SkullPips => skullPips.FindAll(p => p.enabled).Count;
        internal int LitSkulls => litSkulls;
        internal float ScaleFactor => canvas.scaleFactor;
        internal float GroupAlpha(string group) => Group(group).GetComponent<CanvasGroup>().alpha;
        internal UnityEngine.Rect GroupScreenRect(string group) => ScreenBounds(Group(group));
        internal UnityEngine.Rect RoomLabelScreenRect => TextBounds(roomLabel);
        internal UnityEngine.Rect MinimapScreenRect => Corners(Minimap.Rect);
        internal float ItemBannerAlpha => itemGroup.alpha;
        internal float HudAlpha => hudGroup.alpha;
        // Disembunyikan sebelum cutscene mulai (pindah ke Ruang Terdalam), supaya tidak sempat berkedip.
        internal bool Hidden { get; set; }
        internal float PlusOneAlpha => plusGroup.alpha;
        internal float HeartScale(int i) => i < heartImages.Count ? heartImages[i].rectTransform.localScale.x : 1f;
        internal int FlyingIcons { get { flying.RemoveAll(g => g == null); return flying.Count; } }
        // Tujuan ikon terbang: slot skill, atau deretan hati untuk relic (belum ada daftar relic di HUD).
        internal RectTransform SlotTarget(int slot) => slotIcons[slot].rectTransform;
        internal RectTransform RelicTarget => hearts;
        internal bool CurseShown => curseIcon != null && curseIcon.gameObject.activeSelf;
        Image curseIcon;
        internal float BossFill => bossFill.fillAmount;
        internal bool BossShown => bossBar.activeSelf;
        internal string RoomText => roomLabel.isActiveAndEnabled ? roomLabel.text : "";
        RectTransform Group(string name) => name == "TopLeft" ? topLeft : name == "TopRight" ? topRight : bottomLeft;

        void Awake()
        {
            Instance = this;
            controls = new RunecryptControls();
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            // 480x270: 1 px HUD = 1 px sprite, skala 4x di 1080p (spec HUD Inggris §3).
            scaler.referenceResolution = new Vector2(480f, 270f);
            scaler.matchWidthOrHeight = 0.5f;
            root = (RectTransform)transform;
            hudGroup = gameObject.AddComponent<CanvasGroup>();

            // kiri atas: lentera elemen + hati (spec §6)
            topLeft = FadeGroup("TopLeft", new Vector2(0f, 1f));
            lanternImage = Image("Lantern", topLeft, new Vector2(0f, 1f), new Vector2(4f, -3f), new Vector2(12f, 16f), Frame(lantern, 0));
            hearts = Rect("Hearts", topLeft, new Vector2(0f, 1f), new Vector2(20f, -3f), Vector2.zero);
            plusOne = Label("PlusOne", hearts, new Vector2(0f, 1f), Vector2.zero, PixelFonts.Lilin, TextAnchor.UpperLeft);
            plusOne.text = "+1";
            plusOne.color = Hex("#FFE296");
            plusGroup = plusOne.gameObject.AddComponent<CanvasGroup>();
            plusGroup.alpha = 0f;
            // M5b §5: ikon kutukan aktif di bawah hati.
            curseIcon = Image("Curse", topLeft, new Vector2(0f, 1f), new Vector2(20f, -16f), new Vector2(8f, 8f), pixel);
            curseIcon.color = Hex("#9B6BD6");
            curseIcon.gameObject.SetActive(false);

            // M4b-1 (spec §5.7): bar XP sumbu 48x3 di bawah hati, label LV, dan petunjuk poin.
            xpBack = Image("XpWick", topLeft, new Vector2(0f, 1f), new Vector2(20f, -21f), new Vector2(48f, 3f), xpEmpty);
            xpFill = Image("XpLit", xpBack.transform, new Vector2(0f, 1f), Vector2.zero, new Vector2(48f, 3f), xpLit);
            xpFill.type = UnityEngine.UI.Image.Type.Filled;
            xpFill.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            xpFill.fillOrigin = 0;
            xpFill.fillAmount = 0f;
            levelLabel = Label("Level", topLeft, new Vector2(0f, 1f), new Vector2(71f, -18f), PixelFonts.Lilin, TextAnchor.UpperLeft);
            levelLabel.color = Bone;
            pointHint = Label("Points", topLeft, new Vector2(0f, 1f), new Vector2(102f, -18f), PixelFonts.Lilin, TextAnchor.UpperLeft);
            pointHint.color = Gold;
            pointHint.gameObject.SetActive(false);

            // kanan atas: minimap (dibangun di Start) + "ROOM n/10" rata tengah di bawahnya
            topRight = FadeGroup("TopRight", new Vector2(1f, 1f));
            roomLabel = Label("Room", topRight, new Vector2(1f, 1f), new Vector2(-28f, -44f), PixelFonts.Lilin, TextAnchor.UpperCenter);
            roomLabel.rectTransform.pivot = new Vector2(0.5f, 1f);
            roomLabel.color = Bone;

            // kiri bawah: slot skill
            bottomLeft = FadeGroup("BottomLeft", Vector2.zero);
            for (int i = 0; i < SkillLoadout.Slots; i++) BuildSlot(i);

            seed = Label("Seed", root, new Vector2(1f, 0f), new Vector2(-4f, 3f), PixelFonts.Lilin, TextAnchor.LowerRight);
            seed.color = Dim;

            BuildCenter();
            banner = Label("Banner", root, new Vector2(0.5f, 1f), new Vector2(0f, -50f), PixelFonts.Batu2, TextAnchor.UpperCenter);
            banner.color = Gold;
            bannerGroup = banner.gameObject.AddComponent<CanvasGroup>();
            bannerGroup.alpha = 0f;
            var item = Rect("Item", root, new Vector2(0.5f, 1f), new Vector2(0f, -86f), Vector2.zero);
            itemGroup = item.gameObject.AddComponent<CanvasGroup>();
            itemGroup.alpha = 0f;
            itemBanner = Label("ItemBanner", item, new Vector2(0.5f, 1f), Vector2.zero, PixelFonts.Batu, TextAnchor.UpperCenter);
            itemBody = Label("ItemBody", item, new Vector2(0.5f, 1f), new Vector2(0f, -12f), PixelFonts.Lilin, TextAnchor.UpperCenter);
            itemBody.color = Bone;
            itemBody.horizontalOverflow = HorizontalWrapMode.Wrap;
            itemBody.rectTransform.sizeDelta = new Vector2(220f, 30f);
            BuildBossBar();
        }

        RectTransform FadeGroup(string name, Vector2 anchor)
        {
            var g = Rect(name, root, anchor, Vector2.zero, Vector2.zero);
            g.gameObject.AddComponent<CanvasGroup>();
            return g;
        }

        // Kartu tengah atas (spec §7): judul Batu 2x, garis hias + subjudul, lilin kiri/kanan, tengkorak gelombang.
        void BuildCenter()
        {
            center = Rect("Center", root, new Vector2(0.5f, 1f), new Vector2(0f, -36f), Vector2.zero);
            centerGroup = center.gameObject.AddComponent<CanvasGroup>();
            centerGroup.alpha = 0f;
            centerTitle = Label("Title", center, new Vector2(0.5f, 1f), Vector2.zero, PixelFonts.Batu2, TextAnchor.UpperCenter);
            centerTitle.rectTransform.pivot = new Vector2(0.5f, 1f);
            flourishImage = Image("Flourish", center, new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(40f, 5f), flourish);
            flourishImage.rectTransform.pivot = new Vector2(0.5f, 1f);
            flourishImage.type = UnityEngine.UI.Image.Type.Sliced;
            if (flourish != null) flourishImage.pixelsPerUnitMultiplier = 1f / flourishImage.pixelsPerUnit; // border 1 px HUD (lihat FloorMapView.Sliced)
            centerSub = Label("Subtitle", center, new Vector2(0.5f, 1f), new Vector2(0f, -26f), PixelFonts.Lilin, TextAnchor.UpperCenter);
            centerSub.rectTransform.pivot = new Vector2(0.5f, 1f);
            centerSub.color = Bone;
            candleLeft = Image("CandleL", center, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(5f, 13f), Frame(candle, 0));
            candleRight = Image("CandleR", center, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(5f, 13f), Frame(candle, 0));
            candleLeft.rectTransform.pivot = candleRight.rectTransform.pivot = new Vector2(0f, 1f);
        }

        static Sprite Frame(Sprite[] frames, int i) => frames != null && frames.Length > i ? frames[i] : null;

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
            bossName = Label("BossName", barRoot, new Vector2(0.5f, 1f), new Vector2(0f, -10f), PixelFonts.Batu, TextAnchor.UpperCenter);
            bossName.rectTransform.pivot = new Vector2(0.5f, 1f);
            bossName.color = Bone;
            bossBar.SetActive(false);
        }

        public void ShowBoss(string name, bool announce = true)
        {
            bossName.text = name.ToUpperInvariant();
            if (announce)
            {
                banner.text = name.ToUpperInvariant();
                if (bannerRoutine != null) StopCoroutine(bannerRoutine);
                bannerRoutine = StartCoroutine(BannerRoutine());
            }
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
            TrackBoss(b);
        }

        // Bar HP boss di luar ruang lantai (sang guru di Ruang Terdalam, M5b).
        // announce: kartu nama di tengah; tidak perlu bila cutscene sudah menampilkannya.
        public void TrackBoss(MiniBoss b, bool announce = true)
        {
            boss = b;
            b.Defeated += _ => HideBoss();
            ShowBoss(b.Definition.displayName, announce);
        }


        void Start()
        {
            director = FindFirstObjectByType<FloorDirector>();
            player = PlayerController.Instance;
            // M4b-1: popup upgrade dengan kanvas akar sendiri (urutan 19; anak kanvas HUD akan jadi sub-kanvas).
            Upgrade = new GameObject("UpgradePanel").AddComponent<UpgradePanel>();
            Upgrade.DeniedProfile = upgradeDenied;
            // M5a: menu jeda dan vignette Kelaparan, masing-masing dengan kanvas akar sendiri.
            Pause = new GameObject("PauseMenu").AddComponent<PauseMenu>();
            new GameObject("HungerVignette").AddComponent<HungerVignette>();
            new GameObject("EndScreen").AddComponent<EndScreen>();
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

        void OnEnable()
        {
            controls.Enable();
            Enemy.AnyDied += OnEnemyDied;
            CurseState.Changed += RefreshCurse;
            RefreshCurse();
        }

        void OnDisable()
        {
            controls.Disable();
            Enemy.AnyDied -= OnEnemyDied;
            CurseState.Changed -= RefreshCurse;
        }

        void RefreshCurse()
        {
            if (curseIcon == null) return;
            var c = CurseState.Active;
            curseIcon.gameObject.SetActive(c != null);
            if (c != null && c.icon != null) { curseIcon.sprite = c.icon; curseIcon.color = Color.white; }
        }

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
            // Cutscene memakai seluruh layar: tanpa ini bingkai hitamnya memotong hati, slot skill, dan peta.
            hudGroup.alpha = Mathf.MoveTowards(hudGroup.alpha, Hidden || CutscenePlayer.IsPlaying ? 0f : 1f, Time.unscaledDeltaTime / CutsceneFade);
            if (player == null) player = PlayerController.Instance;
            UpdateHearts();
            if (director != null)
                roomLabel.text = $"ROOM {director.Progress.RoomNumber}/{director.Progress.EnemyRooms}";
            seed.text = Run.Seed.ToString();
            UpdateSlots();
            UpdateCenter();
            UpdateFade();
            if (lantern != null && lantern.Length > 1) lanternImage.sprite = lantern[(int)(Time.unscaledTime / 0.25f) % lantern.Length];
            if (boss != null) SetBossRatio(boss.Enemy.HpRatio);
            if (Minimap != null && player != null && director.CurrentInstance != null)
                Minimap.SetPlayer(director.Current, player.transform.position, director.CurrentInstance.WorldRect);
            UpdateFullMap();
            if (Upgrade != null) Upgrade.MapShown = FullMapShown;
            if (Pause != null) Pause.FullMapShown = FullMapShown;
            bool pad = InteractionService.GamepadPrompts;
            slotKeys[0].text = pad ? "LT" : "Q";
            slotKeys[1].text = pad ? "LB" : "E";
            UpdateXp();
        }

        // M4b-1: bar, label, petunjuk berkedip, kilatan saat naik level, percikan bara (spec §5.1, §5.7, §5.9).
        void UpdateXp()
        {
            float now = Time.unscaledTime;
            for (int i = sparks.Count - 1; i >= 0; i--)
            {
                var (rt, from, born) = sparks[i];
                float k = (now - born) / SparkSeconds;
                if (k >= 1f) { Destroy(rt.gameObject); sparks.RemoveAt(i); continue; }
                rt.anchoredPosition = Vector2.Lerp(from, SparkTarget(), k * k);
            }
            if (player == null) return;
            var prog = player.Progress;
            if (prog.Level > shownLevel) xpFlashUntil = now + 0.2f;
            shownLevel = prog.Level;
            xpFill.fillAmount = prog.Fill;
            xpBack.color = now < xpFlashUntil ? Gold : Color.white;
            levelLabel.text = prog.IsMax ? "LV MAX" : "LV " + prog.Level;
            bool hint = prog.Points > 0;
            if (pointHint.gameObject.activeSelf != hint) pointHint.gameObject.SetActive(hint);
            if (!hint) return;
            pointHint.text = (InteractionService.GamepadPrompts ? "[Y] +" : "[C] +") + prog.Points;
            var c = pointHint.color;
            c.a = 0.75f + 0.25f * Mathf.Cos(2f * Mathf.PI * now); // berkedip pelan ±1 Hz
            pointHint.color = c;
        }

        Vector2 SparkTarget() => (Vector2)root.InverseTransformPoint(levelLabel.rectTransform.position);

        // Percikan kosmetik: XP sudah masuk saat musuh mati (PlayerController), ini hanya menunjukkannya.
        void OnEnemyDied(Enemy e)
        {
            if (e == null || e.Collapsed || e.Definition == null || e.Definition.xp <= 0) return;
            Vector2 from = SparkTarget();
            var cam = Camera.main;
            if (cam != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(root, cam.WorldToScreenPoint(e.transform.position), null, out var local))
                from = local;
            var spark = Image("XpSpark", root, new Vector2(0.5f, 0.5f), from, new Vector2(2f, 2f), pixel);
            spark.color = Gold;
            spark.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            sparks.Add((spark.rectTransform, from, Time.unscaledTime));
        }

        void UpdateHearts()
        {
            if (player == null) return;
            int n = HeartMath.Count(player.Health.Max);
            while (heartImages.Count < n)
            {
                var img = Image("Heart", hearts, new Vector2(0f, 1f), new Vector2(heartImages.Count * 17f + 8f, -8f), new Vector2(16f, 16f), heartFull);
                img.rectTransform.SetSiblingIndex(heartImages.Count); // "+1" tetap di atas hati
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
            var pos = new Vector2(12f + i * 60f, 14f); // nama rata tengah di bawah slot (user 10 Des 2026)
            Image("Frame" + i, bottomLeft, Vector2.zero, pos, new Vector2(24f, 24f), slotFrame);
            slotIcons[i] = Image("Icon" + i, bottomLeft, Vector2.zero, pos + new Vector2(4f, 4f), new Vector2(16f, 16f), null);
            var cd = Image("Cooldown" + i, bottomLeft, Vector2.zero, pos + new Vector2(2f, 2f), new Vector2(20f, 20f), pixel);
            cd.color = new Color(0.04f, 0.03f, 0.06f, 0.72f);
            cd.type = UnityEngine.UI.Image.Type.Filled;
            cd.fillMethod = UnityEngine.UI.Image.FillMethod.Vertical;
            cd.fillOrigin = 1; // menyusut dari atas
            slotCooldown[i] = cd;
            var key = Label("Key" + i, bottomLeft, Vector2.zero, pos + new Vector2(-3f, 18f), PixelFonts.Lilin, TextAnchor.MiddleCenter);
            key.rectTransform.sizeDelta = new Vector2(9f, 9f);
            key.alignByGeometry = true;
            slotKeys[i] = key;
            key.color = Gold;
            slotNames[i] = Label("Name" + i, bottomLeft, Vector2.zero, pos + new Vector2(12f, -10f), PixelFonts.Lilin, TextAnchor.LowerCenter);
            slotNames[i].rectTransform.pivot = new Vector2(0.5f, 0f);
            slotNames[i].rectTransform.sizeDelta = new Vector2(60f, 9f);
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
                slotNames[i].text = s != null ? s.displayName.ToUpperInvariant() : "";
                float left = s != null ? player.Skills.Remaining(i, Time.time) : 0f;
                slotCooldown[i].fillAmount = s != null && s.cooldown > 0f ? Mathf.Clamp01(left / s.cooldown) : 0f;
            }
        }

        public void ShowBanner(int wave, int total)
        {
            waveNumber = wave;
            waveTotal = total;
            centerQueue.Push(CenterKind.Wave);
        }

        void UpdateCenter()
        {
            centerQueue.Tick(Time.unscaledDeltaTime);
            if (centerQueue.Serial != configuredSerial)
            {
                configuredSerial = centerQueue.Serial;
                configuredAt = Time.unscaledTime;
                if (centerQueue.Current != null) ConfigureCenter(centerQueue.Current.Value);
            }
            centerGroup.alpha = centerQueue.Alpha;
            if (centerQueue.Current == null) return;
            float t = Time.unscaledTime - configuredAt;
            int flicker = 1 + (int)(t / 0.2f) % 2;
            bool both = centerQueue.Current == CenterKind.Cleared;
            candleLeft.sprite = Frame(candle, both || t >= 0.1f ? flicker : 0);
            candleRight.sprite = Frame(candle, both || t >= 0.2f ? 3 - flicker : 0); // nyala berurutan kiri ke kanan
        }

        void ConfigureCenter(CenterKind kind)
        {
            bool room = kind == CenterKind.Room, wave = kind == CenterKind.Wave, clear = kind == CenterKind.Cleared;
            PixelFonts.Use(centerTitle, clear ? PixelFonts.Batu : PixelFonts.Batu2);
            centerTitle.text = room ? roomCard.title : wave ? "WAVE " + Roman.Of(waveNumber) : "CLEARED";
            centerTitle.color = wave ? Gold : Amber;
            float w = Mathf.Round(centerTitle.preferredWidth);
            flourishImage.enabled = room;
            flourishImage.rectTransform.sizeDelta = new Vector2(w + 25f, 5f);
            centerSub.enabled = room && !string.IsNullOrEmpty(roomCard.subtitle);
            centerSub.text = roomCard.subtitle ?? "";
            candleLeft.enabled = candleRight.enabled = room || clear;
            float side = room ? Mathf.Floor(w / 2f) + 26f : 28f;
            candleLeft.rectTransform.anchoredPosition = new Vector2(-side - 5f, room ? -1f : 1f);
            candleRight.rectTransform.anchoredPosition = new Vector2(side, room ? -1f : 1f);

            int n = wave ? Mathf.Max(1, waveTotal) : 0;
            while (skullPips.Count < n)
            {
                var pip = Image("Skull", center, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(7f, 7f), skullDim);
                pip.rectTransform.pivot = new Vector2(0f, 1f);
                skullPips.Add(pip);
            }
            litSkulls = wave ? Mathf.Min(waveNumber, n) : 0;
            float left = -Mathf.Floor((n * 10f - 3f) / 2f);
            for (int i = 0; i < skullPips.Count; i++)
            {
                skullPips[i].enabled = i < n;
                skullPips[i].sprite = i < litSkulls ? skullLit : skullDim;
                skullPips[i].rectTransform.anchoredPosition = new Vector2(left + i * 10f, -20f);
            }
        }

        // Grup pojok memudar ke 0,4 dalam 0,15 dtk saat bounds sprite pemain atau musuh masuk kotaknya + 4 px (spec §6, §11.5).
        void UpdateFade()
        {
            occluders.Clear();
            var cam = Camera.main;
            if (cam != null)
            {
                if (player != null && playerRenderer == null) playerRenderer = player.GetComponentInChildren<SpriteRenderer>();
                if (player != null) occluders.Add(WorldToScreen(cam, playerRenderer != null ? playerRenderer.bounds : new Bounds(player.transform.position, Vector3.zero)));
                foreach (var e in Enemy.Active)
                {
                    var sr = e.GetComponentInChildren<SpriteRenderer>();
                    occluders.Add(WorldToScreen(cam, sr != null ? sr.bounds : new Bounds(e.transform.position, Vector3.zero)));
                }
            }
            float step = Time.unscaledDeltaTime * (1f - HudFade.Faded) / 0.15f;
            foreach (var g in new[] { topLeft, topRight, bottomLeft })
            {
                var group = g.GetComponent<CanvasGroup>();
                group.alpha = Mathf.MoveTowards(group.alpha, HudFade.Target(ScreenBounds(g), occluders, 4f * canvas.scaleFactor), step);
            }
        }

        static UnityEngine.Rect WorldToScreen(Camera cam, Bounds b)
        {
            Vector2 a = cam.WorldToScreenPoint(b.min), c = cam.WorldToScreenPoint(b.max);
            return UnityEngine.Rect.MinMaxRect(Mathf.Min(a.x, c.x), Mathf.Min(a.y, c.y), Mathf.Max(a.x, c.x), Mathf.Max(a.y, c.y));
        }

        // Kotak layar sebuah grup: gabungan gambar dan teks (teks diukur dari isi, bukan kotak 160x30-nya).
        static UnityEngine.Rect ScreenBounds(RectTransform group)
        {
            bool any = false;
            var r = new UnityEngine.Rect();
            foreach (var gr in group.GetComponentsInChildren<Graphic>())
            {
                if (!gr.isActiveAndEnabled) continue;
                var b = gr is Text t ? TextBounds(t) : Corners(gr.rectTransform);
                if (b.width <= 0f && b.height <= 0f) continue;
                r = any ? UnityEngine.Rect.MinMaxRect(Mathf.Min(r.xMin, b.xMin), Mathf.Min(r.yMin, b.yMin), Mathf.Max(r.xMax, b.xMax), Mathf.Max(r.yMax, b.yMax)) : b;
                any = true;
            }
            return r;
        }

        static UnityEngine.Rect Corners(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c); // overlay: dunia = piksel layar
            return UnityEngine.Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        static UnityEngine.Rect TextBounds(Text t)
        {
            if (string.IsNullOrEmpty(t.text)) return new UnityEngine.Rect();
            var box = Corners(t.rectTransform);
            float scale = box.width / Mathf.Max(1f, t.rectTransform.rect.width);
            float w = t.preferredWidth * scale, h = t.preferredHeight * scale;
            int a = (int)t.alignment;
            float ax = (a % 3) / 2f, ay = 1f - (a / 3) / 2f; // TextAnchor: Upper/Middle/Lower x Left/Center/Right
            float x = box.xMin + (box.width - w) * ax, y = box.yMin + (box.height - h) * ay;
            return new UnityEngine.Rect(x, y, w, h);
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
            itemTitleRaw = title;
            itemBanner.color = color;
            itemBanner.text = title.ToUpperInvariant(); // Batu hanya punya huruf kapital
            itemBody.text = body ?? "";
            if (itemRoutine != null) StopCoroutine(itemRoutine);
            itemRoutine = StartCoroutine(Fade(itemGroup, seconds, 0.3f));
        }

        public void PulseHeart(int index)
        {
            UpdateHearts(); // ikon hati dibuat saat Update pertama
            if (index < 0 || index >= heartImages.Count || index >= pulses.Length) return;
            if (pulses[index] != null) StopCoroutine(pulses[index]);
            pulses[index] = StartCoroutine(Pulse(heartImages[index].rectTransform, 1.3f, 0.15f));
            plusOne.rectTransform.anchoredPosition = new Vector2(heartImages.Count * 17f, -4f);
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

        // Peta Lentera (spec 2026-12-08 §5.4, 2026-12-09): minimap kanan atas, tanpa pelat supaya musuh di belakangnya tetap terlihat.
        void BuildMinimap(FloorLayout layout)
        {
            Minimap = FloorMapView.Create(topRight, "Minimap", layout, new Vector2Int(12, 7), 3, MapSprites(mapSealSmall));
            Minimap.Rect.anchorMin = Minimap.Rect.anchorMax = Minimap.Rect.pivot = new Vector2(1f, 1f);
            Minimap.Rect.anchoredPosition = new Vector2(-7f, -6f);
            var size = Minimap.Rect.sizeDelta;
            // sudut tulang di kotak minimap + 4 px (spec §6)
            brackets = Rect("Brackets", topRight, new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            float left = -7f - size.x - 4f, right = -3f, top = -2f, bottom = -6f - size.y - 4f;
            foreach (var (x, y, sx, sy) in new[] { (left + 3f, top - 3f, 1f, 1f), (right - 3f, top - 3f, -1f, 1f),
                                                   (left + 3f, bottom + 3f, 1f, -1f), (right - 3f, bottom + 3f, -1f, -1f) })
            {
                var img = Image("Bracket", brackets, new Vector2(1f, 1f), new Vector2(x, y), new Vector2(6f, 6f), bracket);
                img.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                img.rectTransform.localScale = new Vector3(sx, sy, 1f);
            }
            roomLabel.rectTransform.anchoredPosition = new Vector2(-7f - Mathf.Floor(size.x / 2f), bottom - 2f);
        }

        // Peta penuh (spec 2026-12-08 §5.5, 2026-12-09): overlay tengah selama Tab/View ditahan, tanpa menggelapkan layar.
        void BuildFullMap(FloorLayout layout)
        {
            var full = Rect("FullMap", root, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            full.anchorMin = Vector2.zero;
            full.anchorMax = Vector2.one;
            fullMapRoot = full.gameObject;
            FullMap = FloorMapView.Create(full, "Map", layout, new Vector2Int(24, 15), 8, MapSprites(mapSealLarge));
            FullMap.Rect.anchorMin = FullMap.Rect.anchorMax = FullMap.Rect.pivot = new Vector2(0.5f, 0.5f);
            FullMap.Rect.anchoredPosition = new Vector2(0f, 8f);
            fullMapInfo = Label("Info", full, new Vector2(0.5f, 0.5f), new Vector2(0f, -FullMap.Rect.sizeDelta.y / 2f - 4f), PixelFonts.Lilin, TextAnchor.UpperCenter);
            fullMapInfo.rectTransform.sizeDelta = new Vector2(240f, 14f);
            fullMapInfo.color = Bone;
            fullMapRoot.SetActive(false);
        }

        void UpdateFullMap()
        {
            if (fullMapRoot == null) return;
            var map = controls.Gameplay.Map;
            bool open = (mapHeldByTest || map.IsPressed()) && !GamePause.IsPaused && !director.Transitioning;
            if (fullMapRoot.activeSelf != open) fullMapRoot.SetActive(open);
            Minimap.gameObject.SetActive(!open);
            brackets.gameObject.SetActive(!open);
            if (!open) return;
            fullMapInfo.text = $"ROOM {director.Progress.RoomNumber}/{director.Progress.EnemyRooms} · RELEASE {(InteractionService.GamepadPrompts ? "VIEW" : "TAB")} TO CLOSE";
            if (player != null && director.CurrentInstance != null)
                FullMap.SetPlayer(director.Current, player.transform.position, director.CurrentInstance.WorldRect);
        }

        MapSprites MapSprites(Sprite seal) => new MapSprites { pixel = pixel, frame = mapFrame, chest = mapChest, skull = mapSkull, crown = mapCrown, seal = seal };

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
            if (!carded.Add(room)) return; // kartu hanya saat pertama masuk (spec §11.3)
            var card = RoomCardText.For(room.Kind, director.Progress.RoomNumber, director.RoomTitleOf(room), director.IsArena(room));
            if (card == null) return;
            roomCard = card.Value;
            centerQueue.Push(CenterKind.Room);
        }

        void OnRoomCleared(FloorRoom room)
        {
            minimap.MarkCleared(room);
            RefreshMap();
            centerQueue.Push(CenterKind.Cleared);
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

        static Text Label(string name, Transform parent, Vector2 anchor, Vector2 pos, Font font, TextAnchor align)
        {
            var t = Rect(name, parent, anchor, pos, new Vector2(160f, 30f)).gameObject.AddComponent<Text>();
            PixelFonts.Use(t, font);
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

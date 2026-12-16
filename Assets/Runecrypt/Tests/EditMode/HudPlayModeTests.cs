using System.Collections;
using System.Collections.Generic;
using Runecrypt.Core;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M4a Task 7: banner gelombang muncul ±1,5 dtk lalu memudar (spec M4a §6.7, mockup opsi A).
    public class HudPlayModeTests
    {
        [UnityTest]
        public IEnumerator Banner_ShowsThenFades()
        {
            yield return new EnterPlayMode();
            var hud = new GameObject("Hud").AddComponent<HudView>();
            yield return null;
            hud.ShowBanner(2, 3);
            yield return null;
            yield return null;
            string text = hud.CenterText;
            int lit = hud.LitSkulls, pips = hud.SkullPips;
            float end = Time.realtimeSinceStartup + 0.4f;
            while (Time.realtimeSinceStartup < end) yield return null;
            float shown = hud.CenterAlpha;
            end = Time.realtimeSinceStartup + 2.2f;
            while (Time.realtimeSinceStartup < end) yield return null;
            float later = hud.CenterAlpha;
            yield return new ExitPlayMode();
            Assert.AreEqual("WAVE II", text);
            Assert.AreEqual(3, pips, "satu tengkorak per gelombang");
            Assert.AreEqual(2, lit, "gelombang yang sudah dan sedang berjalan menyala");
            Assert.Greater(shown, 0.5f, "terlihat saat gelombang mulai");
            Assert.AreEqual(0f, later, 1e-3f, "memudar setelah 0,25 + 1,4 + 0,35 dtk");
        }

        // ---------- M4c Task 7: bar HP mini boss ----------
        static IEnumerator FightMiniBoss(System.Action<FloorDirector, HudView> onReady)
        {
            var d = FloorDirectorPlayModeTests.Make(configure: f => f.ConfigureMiniBosses(new List<MiniBoss> { FloorDirectorPlayModeTests.MiniTemplate() }));
            var hud = new GameObject("Hud").AddComponent<HudView>();
            yield return null;
            yield return FloorDirectorPlayModeTests.EnterMiniSlot(d, FloorDirectorPlayModeTests.FirstOf(d, RoomKind.Enemy));
            yield return FloorDirectorPlayModeTests.Until(() => d.ActiveMiniBoss != null, 5f);
            yield return null;
            onReady(d, hud);
        }

        static void Hit(Enemy e, float dmg) => e.TakeHit(new HitInfo(dmg, Element.None, false, e.transform.position));

        [UnityTest]
        public IEnumerator MiniBossStarted_ShowsNameBannerAndBar()
        {
            yield return new EnterPlayMode();
            HudView hud = null;
            yield return FightMiniBoss((d, h) => hud = h);
            bool shown = hud.BossShown;
            string text = hud.BannerText;
            float alpha = hud.BannerAlpha, fill = hud.BossFill;
            yield return new ExitPlayMode();
            Assert.IsTrue(shown, "bar muncul");
            StringAssert.Contains("UJI", text, "banner nama huruf kapital");
            Assert.Greater(alpha, 0.5f);
            Assert.AreEqual(1f, fill, 1e-3f);
        }

        [UnityTest]
        public IEnumerator BarFollowsHpRatio()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return FightMiniBoss((fd, h) => { d = fd; hud = h; });
            var boss = d.ActiveMiniBoss;
            yield return FloorDirectorPlayModeTests.Until(() => !boss.InIntro, 3f);
            Hit(boss.Enemy, 5f); // 15/20
            yield return null;
            float fill = hud.BossFill, ratio = boss.Enemy.HpRatio;
            yield return new ExitPlayMode();
            Assert.AreEqual(0.75f, ratio, 1e-3f);
            Assert.AreEqual(ratio, fill, 1e-3f, "bar mengikuti rasio HP");
        }

        [UnityTest]
        public IEnumerator Defeated_HidesBar()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return FightMiniBoss((fd, h) => { d = fd; hud = h; });
            var boss = d.ActiveMiniBoss;
            yield return FloorDirectorPlayModeTests.Until(() => !boss.InIntro, 3f);
            Hit(boss.Enemy, 999f);
            yield return null;
            bool shown = hud.BossShown;
            yield return new ExitPlayMode();
            Assert.IsFalse(shown, "bar hilang saat mini boss mati");
        }

        [UnityTest]
        public IEnumerator RoomCounterStaysVisible()
        {
            yield return new EnterPlayMode();
            HudView hud = null;
            yield return FightMiniBoss((d, h) => hud = h);
            string room = hud.RoomText;
            bool shown = hud.BossShown;
            yield return new ExitPlayMode();
            Assert.IsTrue(shown);
            StringAssert.StartsWith("ROOM ", room, "penghitung ruangan tetap tampil");
        }

        // ---------- Peta Lentera Task 4: minimap (spec 2026-12-08 §5) ----------
        static IEnumerator Floor(System.Action<FloorDirector, HudView> onReady)
        {
            var d = FloorDirectorPlayModeTests.Make();
            var hud = new GameObject("Hud").AddComponent<HudView>();
            yield return FloorDirectorPlayModeTests.Until(() => d.Current != null && !d.Transitioning);
            yield return null;
            onReady(d, hud);
        }

        static void AssertColor(string hex, Color actual, string msg)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            Assert.AreEqual(c.r, actual.r, 0.01f, msg); Assert.AreEqual(c.g, actual.g, 0.01f, msg); Assert.AreEqual(c.b, actual.b, 0.01f, msg);
        }

        [UnityTest]
        public IEnumerator Minimap_StartRoomLitAndDotInside()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            var start = d.Layout.Start;
            Color cell = hud.Minimap.CellColor(start), frame = hud.Minimap.FrameColor(start);
            Vector2 dot = hud.Minimap.DotLocal;
            yield return new ExitPlayMode();
            AssertColor("#B9874A", cell, "ruang awal menyala");
            AssertColor("#FFCC66", frame, "bingkai emas ruang saat ini");
            Assert.That(dot.x, Is.InRange(1f, 9f)); Assert.That(dot.y, Is.InRange(1f, 4f));
        }

        [UnityTest]
        public IEnumerator Minimap_DotFollowsPlayer()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            var rect = d.CurrentInstance.WorldRect;
            var player = PlayerController.Instance.transform;
            player.position = rect.min + new Vector2(0.5f, 0.5f);
            yield return null; yield return null;
            Vector2 low = hud.Minimap.DotLocal;
            player.position = rect.max - new Vector2(0.5f, 0.5f);
            yield return null; yield return null;
            Vector2 high = hud.Minimap.DotLocal;
            yield return new ExitPlayMode();
            Assert.Greater(high.x, low.x, "titik bergeser ke kanan");
            Assert.Greater(high.y, low.y, "titik bergeser ke atas");
        }

        [UnityTest]
        public IEnumerator Minimap_RoomBecomesLitWhenCleared()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            var room = FloorDirectorPlayModeTests.FirstOf(d, RoomKind.Enemy);
            d.EnterRoom(room, DoorSide.Up);
            yield return FloorDirectorPlayModeTests.Until(() => d.Current == room && !d.Transitioning);
            yield return null;
            Color before = hud.Minimap.CellColor(room);
            yield return FloorDirectorPlayModeTests.ClearCurrent(d);
            yield return null;
            Color after = hud.Minimap.CellColor(room);
            yield return new ExitPlayMode();
            AssertColor("#1C1828", before, "dikunjungi, belum bersih");
            AssertColor("#B9874A", after, "bersih = amber");
        }

        [UnityTest]
        public IEnumerator Minimap_BossSealDrawnFromStart()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            var icon = hud.Minimap.ShownIcon(d.Layout.Boss);
            yield return new ExitPlayMode();
            Assert.AreEqual(MapIcon.SealDim, icon);
        }

        [UnityTest]
        public IEnumerator MiniBossRoom_ShowsCrownAfterFight()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return FightMiniBoss((fd, h) => { d = fd; hud = h; });
            var icon = hud.Minimap.ShownIcon(d.Current);
            yield return new ExitPlayMode();
            Assert.AreEqual(MapIcon.MiniBoss, icon);
        }

        // ---------- Peta tanpa latar (spec 2026-12-09) ----------
        [UnityTest]
        public IEnumerator Map_SeenRoomIsHollow()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            FloorRoom seen = null;
            foreach (var (_, o) in d.Layout.Exits(d.Layout.Start)) if (o != d.Layout.Boss) { seen = o; break; }
            float a = hud.Minimap.CellColor(seen).a;
            yield return new ExitPlayMode();
            Assert.AreEqual(0f, a, 1e-4f, "ruang terlihat berlubang");
        }

        [UnityTest]
        public IEnumerator Map_InkOnlyOnDrawnRooms()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            var L = d.Layout; var m = hud.Minimap;
            FloorRoom seen = null, hidden = null; (FloorRoom a, FloorRoom b) hiddenPair = (null, null);
            foreach (var (_, o) in L.Exits(L.Start)) if (o != L.Boss) seen = o;
            foreach (var r in L.Rooms)
            {
                if (r == L.Boss || r.Distance < 2) continue;
                hidden ??= r;
                foreach (var (_, o) in L.Exits(r))
                    if (o != L.Boss) hiddenPair = (r, o); // ujung r tersembunyi, jadi garis tersembunyi
            }
            bool start = m.InkShown(L.Start), hid = m.InkShown(hidden), boss = m.InkShown(L.Boss);
            bool link = m.LinkInkShown(L.Start, seen);
            bool hiddenLink = hiddenPair.a != null && m.LinkInkShown(hiddenPair.a, hiddenPair.b);
            yield return new ExitPlayMode();
            Assert.IsTrue(start, "ruang awal bertepi gelap");
            Assert.IsFalse(hid, "ruang tersembunyi tanpa tepi gelap");
            Assert.IsFalse(boss, "segel redup tanpa tepi gelap");
            Assert.IsTrue(link, "garis ke ruang terlihat bertepi gelap");
            Assert.IsNotNull(hiddenPair.a, "layout punya garis ke ruang tersembunyi");
            Assert.IsFalse(hiddenLink, "garis tersembunyi tanpa tepi gelap");
        }

        // Bug screenshot: border 9-slice sprite 16 PPU diskalakan canvas 100 PPU sehingga bingkai menutup seluruh kotak.
        [UnityTest]
        public IEnumerator Map_FrameBorderIsOnePixel()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null;
            yield return Floor((fd, h) => d = fd);
            var canvas = new GameObject("C", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler)).GetComponent<RectTransform>();
            var tex = new Texture2D(3, 3);
            var frame = Sprite.Create(tex, new Rect(0, 0, 3, 3), Vector2.zero, 16f, 0, SpriteMeshType.FullRect, new Vector4(1, 1, 1, 1));
            var view = FloorMapView.Create(canvas, "T", d.Layout, new Vector2Int(12, 7), 3, new MapSprites { frame = frame });
            var ppuImg = view.transform.Find("Frame").GetComponent<UnityEngine.UI.Image>();
            float ppu = ppuImg.pixelsPerUnit * ppuImg.pixelsPerUnitMultiplier; // yang dipakai saat menggambar
            var inkPpuImg = view.transform.Find("Ink").GetComponent<UnityEngine.UI.Image>();
            float inkPpu = inkPpuImg.pixelsPerUnit * inkPpuImg.pixelsPerUnitMultiplier; // yang dipakai saat menggambar
            yield return new ExitPlayMode();
            Assert.AreEqual(1f, ppu, 1e-3f, "border bingkai 1 unit UI");
            Assert.AreEqual(1f, inkPpu, 1e-3f, "border tepi gelap 1 unit UI");
        }

        // Review: tepi gelap kotak (1 px di luar kotak) menimpa ujung garis; di minimap (jarak 3) garis tinggal 1 px.
        [UnityTest]
        public IEnumerator Map_LinksDrawnAboveRoomInk()
        {
            yield return new EnterPlayMode();
            HudView hud = null;
            yield return Floor((fd, h) => hud = h);
            int lastInk = -1, firstLink = int.MaxValue;
            foreach (Transform c in hud.Minimap.transform)
            {
                if (c.name == "Ink") lastInk = Mathf.Max(lastInk, c.GetSiblingIndex());
                if (c.name == "Link") firstLink = Mathf.Min(firstLink, c.GetSiblingIndex());
            }
            yield return new ExitPlayMode();
            Assert.Less(lastInk, firstLink, "semua garis di atas tepi gelap kotak");
        }

        [UnityTest]
        public IEnumerator FullMap_HasNoBackdrop()
        {
            yield return new EnterPlayMode();
            HudView hud = null;
            yield return Floor((fd, h) => hud = h);
            hud.SetMapHeld(true);
            yield return null;
            bool fullHasImage = hud.FullMap.transform.parent.GetComponent<UnityEngine.UI.Image>() != null;
            bool plate = false;
            foreach (var img in hud.GetComponentsInChildren<UnityEngine.UI.Image>(true)) plate |= img.name == "MinimapPlate";
            yield return new ExitPlayMode();
            Assert.IsFalse(fullHasImage, "peta penuh tanpa penggelap layar");
            Assert.IsFalse(plate, "minimap tanpa pelat");
        }

        // ---------- Peta Lentera Task 5: peta penuh (spec 2026-12-08 §5.5) ----------
        [UnityTest]
        public IEnumerator FullMap_ShowsWhileHeld_GameKeepsRunning()
        {
            yield return new EnterPlayMode();
            HudView hud = null;
            yield return Floor((fd, h) => hud = h);
            hud.SetMapHeld(true);
            yield return null;
            bool shown = hud.FullMapShown, miniOn = hud.Minimap.gameObject.activeInHierarchy;
            float scale = Time.timeScale;
            hud.SetMapHeld(false);
            yield return null;
            bool shownAfter = hud.FullMapShown, miniAfter = hud.Minimap.gameObject.activeInHierarchy;
            yield return new ExitPlayMode();
            Assert.IsTrue(shown, "peta penuh tampil saat ditahan");
            Assert.IsFalse(miniOn, "minimap disembunyikan");
            Assert.AreEqual(1f, scale, 1e-4f, "permainan tidak dijeda");
            Assert.IsFalse(shownAfter);
            Assert.IsTrue(miniAfter);
        }

        // Laporan user 10 Des 2026: peta penuh tidak bisa dibuka dengan gamepad.
        [UnityTest]
        public IEnumerator FullMap_OpensWithGamepadView()
        {
            yield return new EnterPlayMode();
            var pad = InputSystem.AddDevice<Gamepad>();
            bool shown;
            try
            {
                HudView hud = null;
                yield return Floor((fd, h) => hud = h);
                InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(GamepadButton.Select));
                yield return null; yield return null;
                shown = hud.FullMapShown;
            }
            finally { InputSystem.RemoveDevice(pad); }
            yield return new ExitPlayMode();
            Assert.IsTrue(shown, "tombol View menampilkan peta penuh");
        }

        [UnityTest]
        public IEnumerator FullMap_RefreshesWhileOpen()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            hud.SetMapHeld(true);
            var room = FloorDirectorPlayModeTests.FirstOf(d, RoomKind.Enemy);
            d.EnterRoom(room, DoorSide.Up);
            yield return FloorDirectorPlayModeTests.Until(() => d.Current == room && !d.Transitioning);
            yield return FloorDirectorPlayModeTests.ClearCurrent(d);
            yield return null;
            bool shown = hud.FullMapShown;
            Color cell = hud.FullMap.CellColor(room), frame = hud.FullMap.FrameColor(room);
            yield return new ExitPlayMode();
            Assert.IsTrue(shown);
            AssertColor("#B9874A", cell, "peta penuh ikut menyala");
            AssertColor("#FFCC66", frame, "peta penuh ikut pindah ruang saat ini");
        }

        [UnityTest]
        public IEnumerator FullMap_BlockedWhilePausedOrTransitioning()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            hud.SetMapHeld(true);
            GamePause.IsPaused = true;
            yield return null;
            bool whilePaused = hud.FullMapShown;
            GamePause.IsPaused = false;
            d.EnterRoom(FloorDirectorPlayModeTests.FirstOf(d, RoomKind.Enemy), DoorSide.Up);
            yield return FloorDirectorPlayModeTests.Until(() => d.Transitioning, 2f);
            yield return null;
            bool sawMoving = d.Transitioning, whileMoving = hud.FullMapShown;
            yield return new ExitPlayMode();
            GamePause.IsPaused = false;
            Assert.IsFalse(whilePaused, "tidak terbuka saat layar Tumbang");
            Assert.IsTrue(sawMoving, "transisi teramati");
            Assert.IsFalse(whileMoving, "tidak terbuka saat transisi ruangan");
        }

        // ---------- HUD Relikui Makam Task 4 (spec HUD Inggris §6, §7) ----------
        static IEnumerator Wait(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        // Keluhan user: bingkai cutscene memotong slot skill, hati, dan peta. HUD hilang selama cutscene lalu kembali.
        [UnityTest]
        public IEnumerator Cutscene_HidesHud_ThenBringsItBack()
        {
            yield return new EnterPlayMode();
            HudView hud = null;
            yield return Floor((d, h) => hud = h);
            float before = hud.HudAlpha;
            var def = ScriptableObject.CreateInstance<CutsceneDefinition>();
            def.id = "hud";
            def.steps = new List<CutsceneStep> { new RecordStep("A", 0.8f) };
            var p = new GameObject("Cutscene").AddComponent<CutscenePlayer>();
            p.StartCoroutine(p.Run(def, new CutsceneContext()));
            yield return Wait(0.5f);
            float during = hud.HudAlpha;
            yield return Wait(1f);
            float after = hud.HudAlpha;
            hud.ShowBoss("Uji", announce: false); // judulnya sudah ditampilkan cutscene
            yield return Wait(0.1f);
            bool bar = hud.BossShown;
            float banner = hud.BannerAlpha;
            yield return new ExitPlayMode();
            Assert.IsTrue(bar);
            Assert.AreEqual(0f, banner, "nama boss tidak diulang");
            Assert.AreEqual(1f, before);
            Assert.AreEqual(0f, during);
            Assert.AreEqual(1f, after);
        }

        static IEnumerator EnterFirstEnemy(FloorDirector d, HudView hud)
        {
            var room = FloorDirectorPlayModeTests.FirstOf(d, RoomKind.Enemy);
            d.EnterRoom(room, DoorSide.Up);
            yield return FloorDirectorPlayModeTests.Until(() => d.Current == room && !d.Transitioning);
        }

        [UnityTest]
        public IEnumerator RoomCard_ShownOnFirstEntry()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            string start = hud.CenterText;
            yield return EnterFirstEnemy(d, hud);
            yield return FloorDirectorPlayModeTests.Until(() => hud.CenterText == "ROOM I", 2f);
            string enemy = hud.CenterText, sub = hud.CenterSubtext;
            yield return new ExitPlayMode();
            Assert.AreEqual("THE THRESHOLD", start, "kartu ruang awal saat run dimulai");
            Assert.AreEqual("ROOM I", enemy);
            StringAssert.StartsWith("TEST ", sub, "nama ruangan kapital di bawah judul");
        }

        [UnityTest]
        public IEnumerator RoomCard_OnlyOnFirstEntry()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            yield return EnterFirstEnemy(d, hud);
            yield return FloorDirectorPlayModeTests.ClearCurrent(d);
            yield return FloorDirectorPlayModeTests.Until(() => hud.CenterShown == null, 6f);
            d.EnterRoom(d.Layout.Start, DoorSide.Down);
            yield return FloorDirectorPlayModeTests.Until(() => d.Current == d.Layout.Start && !d.Transitioning);
            yield return Wait(0.4f);
            var shown = hud.CenterShown;
            yield return new ExitPlayMode();
            Assert.IsNull(shown, "masuk ulang tidak memunculkan kartu");
        }

        [UnityTest]
        public IEnumerator RoomCard_NotShownInMiniBossArena()
        {
            yield return new EnterPlayMode();
            HudView hud = null;
            yield return FightMiniBoss((d, h) => hud = h);
            bool roomCard = false;
            float end = Time.realtimeSinceStartup + 1f;
            while (Time.realtimeSinceStartup < end)
            {
                roomCard |= hud.CenterText != null && hud.CenterText.StartsWith("ROOM ");
                yield return null;
            }
            string banner = hud.BannerText;
            yield return new ExitPlayMode();
            Assert.IsFalse(roomCard, "arena mini boss tanpa kartu ruangan");
            StringAssert.Contains("UJI", banner, "banner nama boss tetap tampil");
        }

        [UnityTest]
        public IEnumerator Cleared_ShownOnRoomCleared()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            yield return EnterFirstEnemy(d, hud);
            yield return FloorDirectorPlayModeTests.ClearCurrent(d);
            yield return FloorDirectorPlayModeTests.Until(() => hud.CenterShown == CenterKind.Cleared, 2f);
            var shown = hud.CenterShown;
            yield return new ExitPlayMode();
            Assert.AreEqual(CenterKind.Cleared, shown);
        }

        [UnityTest]
        public IEnumerator HudFades_WhenPlayerUnderTopLeft()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            var cam = Camera.main; // HUD memakai Camera.main; buat hanya kalau lingkungan uji belum punya
            if (cam == null) { cam = new GameObject("Main Camera").AddComponent<Camera>(); cam.tag = "MainCamera"; }
            cam.orthographic = true;
            cam.orthographicSize = 8.4375f;
            var player = PlayerController.Instance;
            cam.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10f);
            var free = player.transform.position;
            yield return Wait(0.3f);
            float before = hud.GroupAlpha("TopLeft");
            Vector3 under = cam.ScreenToWorldPoint(hud.GroupScreenRect("TopLeft").center);
            player.transform.position = new Vector3(under.x, under.y, 0f);
            yield return Wait(0.3f);
            float faded = hud.GroupAlpha("TopLeft");
            player.transform.position = free;
            yield return Wait(0.3f);
            float back = hud.GroupAlpha("TopLeft");
            yield return new ExitPlayMode();
            Assert.AreEqual(1f, before, 0.01f, "pemain di tengah: HUD utuh");
            Assert.Less(faded, 0.5f, "pemain di bawah hati: HUD memudar");
            Assert.AreEqual(1f, back, 0.01f, "pemain pergi: HUD kembali");
        }

        // ---------- M4b-1 Task 5: bar XP, label LV, petunjuk poin, percikan ----------
        [UnityTest]
        public IEnumerator XpBar_FillFollowsProgress()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            PlayerController.Instance.Progress.AddXp(4);
            yield return null;
            float fill = hud.XpFill;
            string label = hud.LevelText;
            yield return new ExitPlayMode();
            Assert.AreEqual(0.5f, fill, 1e-3f, "4 dari 8 XP");
            Assert.AreEqual("LV 1", label);
        }

        [UnityTest]
        public IEnumerator LevelLabel_ShowsMax()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            PlayerController.Instance.Progress.AddXp(1000);
            yield return null;
            string label = hud.LevelText;
            float fill = hud.XpFill;
            yield return new ExitPlayMode();
            Assert.AreEqual("LV MAX", label);
            Assert.AreEqual(1f, fill, 1e-3f);
        }

        [UnityTest]
        public IEnumerator PointHint_OnlyWithPoints()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            InteractionService.PromptOverride = false; // keyboard, walau gamepad asli tercolok di laptop ini
            bool before = hud.PointHintShown;
            PlayerController.Instance.Progress.AddXp(19);
            yield return null;
            bool after = hud.PointHintShown;
            string text = hud.PointHintText;
            InteractionService.PromptOverride = null;
            yield return new ExitPlayMode();
            Assert.IsFalse(before, "tanpa poin tidak ada petunjuk");
            Assert.IsTrue(after);
            Assert.AreEqual("[C] +2", text);
        }

        [UnityTest]
        public IEnumerator SlotKeys_FollowConnectedPad()
        {
            yield return new EnterPlayMode();
            HudView hud = null;
            yield return Floor((fd, h) => hud = h);
            InteractionService.PromptOverride = false;
            yield return null;
            string kb = hud.SlotKeyText(0) + hud.SlotKeyText(1);
            InteractionService.PromptOverride = true;
            yield return null;
            string padKeys = hud.SlotKeyText(0) + hud.SlotKeyText(1);
            InteractionService.PromptOverride = null;
            yield return new ExitPlayMode();
            Assert.AreEqual("QE", kb);
            Assert.AreEqual("LTLB", padKeys);
        }

        // Permintaan user 10 Des 2026: gamepad tercolok = petunjuk tombol gamepad, tanpa harus menekan tombolnya dulu.
        [UnityTest]
        public IEnumerator PointHint_ShowsPadButton_WhenPadConnected()
        {
            yield return new EnterPlayMode();
            var pad = InputSystem.AddDevice<Gamepad>();
            string text;
            try
            {
                HudView hud = null;
                InputSystem.QueueStateEvent(pad, new GamepadState()); // gamepad asli mengirim state saat tercolok
                InputSystem.Update();
                yield return Floor((fd, h) => hud = h);
                PlayerController.Instance.Progress.AddXp(19);
                yield return null;
                text = hud.PointHintText;
            }
            finally { InputSystem.RemoveDevice(pad); }
            yield return new ExitPlayMode();
            Assert.AreEqual("[Y] +2", text);
        }

        [UnityTest]
        public IEnumerator KillSpawnsSparkThatExpires()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            var p = (Vector2)PlayerController.Instance.transform.position;
            var e = ProgressionPlayModeTests.MakeEnemy(p + new Vector2(3f, 0f), ProgressionPlayModeTests.Def(5f, 1));
            e.TakeHit(new HitInfo(999f, Element.Fire, false, p));
            yield return null;
            int during = hud.Sparks;
            yield return Wait(0.6f);
            int after = hud.Sparks;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, during, "satu percikan per musuh ber-XP");
            Assert.AreEqual(0, after, "percikan hilang setelah 0,4 dtk");
        }

        [UnityTest]
        public IEnumerator XpUi_FadesWithTopLeft()
        {
            yield return new EnterPlayMode();
            FloorDirector d = null; HudView hud = null;
            yield return Floor((fd, h) => { d = fd; hud = h; });
            bool inTopLeft = hud.XpInGroup("TopLeft");
            yield return new ExitPlayMode();
            Assert.IsTrue(inTopLeft, "bar XP ikut HudFade pojok kiri atas");
        }

        [UnityTest]
        public IEnumerator RoomLabel_CenteredUnderMinimap()
        {
            yield return new EnterPlayMode();
            HudView hud = null;
            yield return Floor((fd, h) => hud = h);
            Rect label = hud.RoomLabelScreenRect, map = hud.MinimapScreenRect;
            float scale = hud.ScaleFactor;
            yield return new ExitPlayMode();
            Assert.AreEqual(map.center.x, label.center.x, scale, "rata tengah di bawah minimap (±1 px HUD)");
            Assert.Less(label.yMax, map.yMin, "di bawah minimap");
        }
    }
}

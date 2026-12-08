using System.Collections;
using System.Collections.Generic;
using Runecrypt.Core;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEngine;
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
            string text = hud.BannerText;
            float shown = hud.BannerAlpha;
            float end = Time.realtimeSinceStartup + 2.6f;
            while (Time.realtimeSinceStartup < end) yield return null;
            float later = hud.BannerAlpha;
            yield return new ExitPlayMode();
            StringAssert.Contains("GELOMBANG 2", text);
            StringAssert.Contains("dari 3", text);
            Assert.Greater(shown, 0.5f, "terlihat saat gelombang mulai");
            Assert.AreEqual(0f, later, 1e-3f, "memudar setelah ±1,5 dtk");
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
            StringAssert.Contains("Ruang", room, "penghitung ruangan tetap tampil");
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
    }
}

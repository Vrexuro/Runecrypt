# HUD Relikui Makam dan Teks Inggris Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Ganti seluruh teks game ke font piksel buatan sendiri (Batu, Lilin) dan bahasa Inggris. Tata ulang HUD ke gaya "Relikui Makam": lentera, sudut tulang, kartu ruangan, banner gelombang bertengkorak, CLEARED, dan HUD yang memudar.

**Architecture:**
- **Font:** Python membuat atlas PNG dan metrik JSON. Editor script membangun aset `Font` kustom di `Resources/Fonts`, dan `PixelFonts` memuatnya saat runtime. Semua `Text` yang sudah ada tinggal berganti font.
- **Logika murni di `Runecrypt.Core`** (diuji EditMode): `Roman`, `RoomCardText`, `CenterQueue`, `HudFade`.
- **Nama Inggris ditulis di builder editor**, sumber kebenaran data. Ruangan mendapat field `title` baru, karena `displayName` dipakai sebagai kunci internal.

**Tech Stack:** Unity 6000.3.26f1, uGUI `Text`, Python 3.12 dan Pillow, Unity Test Framework lewat MCP.

**Spec:** `Docs/specs/2026-12-10-hud-inggris-design.md`. Visual acuan: `reports/img/hud-relikui-makam.png` (script `reports/img/hud_inggris_mockup.py`, glyph font ada di sana). Nama: `reports/Daftar nama Inggris.md`.

## Global Constraints
- Kanvas HUD 480x270 acuan. 1 px HUD = 1 px sprite. Skala font hanya 1x atau 2x bilangan bulat.
- Tepi gelap `#07060B` 1 px dan bayangan 1 px ke bawah dipanggang di atlas. Isi glyph putih di atas, abu-abu terang di bawah. Warna akhir lewat `Text.color`.
- Palet hanya warna di spec §8.
- Font dan ornamen hanya dari script di `ArtSource/scripts/`. Tanpa aset atau font pihak ketiga dan tanpa paket baru.
- Semua teks di layar berbahasa Inggris, kecuali `WallScript_Lantai1.asset` dan komik. Nama persis mengikuti `reports/Daftar nama Inggris.md`.
- Tidak ada tag `<size=…>` di rich text, karena font bitmap tidak bisa diubah ukurannya. Tag `<color>` tetap boleh.
- Commit tanpa atribusi Claude dan tanpa push. Jangan commit `Art/Enemies/*.png.meta`, `M1_Prototype.unity`, dan `ProjectSettings/VersionControlSettings.asset`.
- Cabang: `feature/hud-inggris`, dibuat dari HEAD `feature/peta-lentera` (Task 0, perlu izin user).

## Review Focus
1. **Kartu ruangan saat masuk ulang:** ruangan yang sudah pernah dimasuki tidak boleh memunculkan kartu lagi. Test: `RoomCard_OnlyOnFirstEntry` (Task 4).
2. **Arena mini boss:** tidak ada kartu ruangan, hanya banner nama boss. Test: `RoomCardText_ArenaReturnsNull` (Task 2) dan `RoomCard_NotShownInMiniBossArena` (Task 4).
3. **Teks Indonesia yang tertinggal di kode:** setiap string Indonesia yang masih tampil di layar harus tertangkap. Test: `NoIndonesianScreenStrings` (Task 5).
4. **Kartu item dengan deskripsi panjang:** tidak boleh ada teks terpotong. Test: `PickupCard_LongestDescriptionFitsThreeLines` (Task 5).
5. **Musuh besar di pojok:** HUD harus memudar walaupun pivot musuh di luar kotak. Test: `HudFade_BoundsOverlapWithoutPivotInside` (Task 2).

---

### Task 0: Cabang
- [ ] Minta izin user, lalu `git checkout -b feature/hud-inggris`. Harapannya: branch baru dari `75e289a`.

### Task 1: Font piksel dan spike
**Files:**
- Create: `ArtSource/scripts/make_fonts.py`
- Create: `Assets/Runecrypt/Editor/PixelFontBuilder.cs`
- Create: `Assets/Runecrypt/Scripts/Game/UI/PixelFonts.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/PixelFontTests.cs`

**Interfaces:**
- Produces:
  - `static class PixelFonts { Font Batu; Font Batu2; Font Lilin; }` dimuat malas dari `Resources.Load<Font>("Fonts/Batu" | "Fonts/Batu2" | "Fonts/Lilin")`.
  - Menu "Runecrypt/HUD/Build Fonts".

- [ ] **`make_fonts.py`.**
  - Glyph Batu (5x7) dan Lilin (3x5 kapital; M dan W lebar 5; huruf kecil dan tanda baca dari `LOW`) disalin dari `hud_inggris_mockup.py` dan dilengkapi isi spec §5:
    - Batu: A–Z, 0–9, `/ - · . ! ' :`;
    - Lilin: A–Z, a–z, 0–9, dan `/ - · . , : ! ? ' " % + ( ) [ ]` ditambah spasi.
  - Hasilnya tiga atlas: `batu.png` (1x), `batu2.png` (glyph 2x, tepi 1 px), dan `lilin.png`, masing-masing ditemani `.json`: per karakter `x, y, w, h` di atlas, `advance`, dan `yOffset` dari garis atas sel.
  - Dua warna isi: Batu 4 baris atas putih `#FFFFFF`, bawah `#BFBFBF`; Lilin 3 baris atas putih, bawah `#BFBFBF`.
  - Advance spasi: Batu 4 px, Lilin 3 px. Advance glyph lain = lebar + 1. Tinggi baris Lilin 9 px. Jarak antarhuruf 1 px.
  - Output ke `Assets/Runecrypt/Art/Fonts/`.
- [ ] **`PixelFontBuilder`.**
  - Membaca JSON, lalu membuat `Material` (shader `UI/Default`, tekstur atlas) dan `Font` dengan `characterInfo` (uv dari rect atlas, `minX=0`, `maxX=w`, `minY`/`maxY` dari `yOffset`, `advance`).
  - Disimpan ke `Assets/Runecrypt/Resources/Fonts/{Batu,Batu2,Lilin}.fontsettings`.
  - Importer atlas: Point, tanpa kompresi, tanpa mipmap.
- [ ] **Test gagal** `PixelFontTests`:
  - `Fonts_LoadFromResources`: ketiga font tidak null.
  - `Lilin_RoomLabelWidth`: `Text` dengan `PixelFonts.Lilin`, teks "ROOM 3/10", `preferredWidth == 37` (lebar huruf R,O,O,M=5,spasi=3,3,/,1,0 ditambah jarak 1 px).
  - `Batu2_GlyphTwiceBatu`: `characterInfo('A').advance` di Batu2 sama dengan 2x milik Batu.
- [ ] Jalankan test. Harapannya: FAIL karena `PixelFonts` belum ada.
- [ ] Jalankan `python ArtSource/scripts/make_fonts.py` dan menu Build Fonts, lalu implementasi `PixelFonts`.
- [ ] Jalankan test. Harapannya: PASS.
- [ ] **Spike visual:** di Play Mode `M4_Lantai`, ganti sementara `roomLabel.font` menjadi Lilin dan banner menjadi Batu2, lalu screenshot dan zoom.
  - **Lulus** kalau piksel tajam tanpa resampling dan tepi gelap tetap hitam setelah tint.
  - **Kalau gagal:** catat Ruling, lalu buat `PixelText : MaskableGraphic` dengan API `text`, `color`, `font`, dan `alignment` yang membangun quad per glyph dari JSON yang sama. Task berikutnya memakai `PixelText` sebagai pengganti `Text`.
- [ ] Commit: `art: font piksel Batu dan Lilin`.

### Task 2: Logika murni HUD
**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/Ui/Roman.cs`, `RoomCardText.cs`, `CenterQueue.cs`, `HudFade.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/HudTextLogicTests.cs`

**Interfaces:**
- Produces:
  - `static string Roman.Of(int n)` untuk 1–39.
  - `static (string title, string subtitle)? RoomCardText.For(RoomKind kind, int roomNumber, string layoutTitle, bool arena)`.
  - `enum CenterKind { Room, Wave, Cleared }` dan `class CenterQueue { void Push(CenterKind k); void Tick(float dt); CenterKind? Current; float Alpha; }`, dengan durasi tampil Room 1,6 / Wave 1,4 / Cleared 1,2 detik, fade in 0,25 detik, dan fade out 0,35 detik.
  - `static float HudFade.Target(Rect group, IEnumerable<Rect> occluders, float pad = 4f)` yang mengembalikan 0,4 atau 1.

- [ ] **Test gagal:**
  - `Roman_Values`: 1→"I", 3→"III", 4→"IV", 9→"IX", 10→"X".
  - `RoomCardText_Enemy`: (Enemy, 3, "Gallery of Graves", false) → ("ROOM III", "GALLERY OF GRAVES").
  - `RoomCardText_Special`: Start → ("THE THRESHOLD", null); Treasure → ("TREASURY", null); Boss → ("SEALED SANCTUM", null).
  - `RoomCardText_ArenaReturnsNull`: (Enemy, 5, "Brazier Court", true) → null.
  - `CenterQueue_OneAtATime`: Push Room, lalu Push Wave di t=0,1. Sampai t=0,6 Current tetap Room; Wave baru menjadi Current paling lambat t=0,8.
  - `CenterQueue_ClearedReplacesWave`: Push Wave, Tick 0,3, Push Cleared. Saat Tick berikutnya ≤0,2 detik, Current == Cleared.
  - `CenterQueue_EndsEmpty`: Push Room, Tick 3,0 → Current == null dan Alpha == 0.
  - `HudFade_Free`: tidak ada occluder → 1.
  - `HudFade_PivotInside`: occluder kecil di dalam grup → 0,4.
  - `HudFade_BoundsOverlapWithoutPivotInside`: occluder besar yang pusatnya di luar grup + pad tetapi tepinya bertumpuk → 0,4.
  - `HudFade_PadCounts`: occluder 3 px di luar grup → 0,4; 5 px di luar → 1.
- [ ] Jalankan test. Harapannya: FAIL (kompilasi).
- [ ] Implementasi keempat kelas sesuai signature. Aturan `CenterQueue` mengikuti spec §11.6:
  - item lama yang sudah tampil ≥0,6 detik dipaksa fade out 0,2 detik;
  - Cleared langsung memaksa Wave keluar.
- [ ] Jalankan test. Harapannya: PASS.
- [ ] Commit: `feat: logika kartu ruangan, antrean, dan HUD memudar`.

### Task 3: Sprite ornamen
**Files:**
- Modify: `ArtSource/scripts/make_hud.py`, `Assets/Runecrypt/Editor/PixelArtImporter.cs`, `Assets/Runecrypt/Editor/M4aFloorBuilder.cs`
- Modify: `Assets/Runecrypt/Scripts/Game/UI/HudView.cs` (hanya field)

**Interfaces:**
- Produces: field `HudView`:
  - `Sprite[] lantern` (2 frame);
  - `Sprite bracket`;
  - `Sprite[] candle` (padam, nyala 1, nyala 2);
  - `Sprite skullLit, skullDim, flourish, keyDiamond`.

- [ ] Di `make_hud.py`, tambahkan sprite spec §8 dengan bentuk dari mockup (`LANTERN`, `candle`, `SKULL`, `flourish`, wajik kunci). Tepi gelap dibuat lewat fungsi `sprite()` mockup. `hud_flourish.png` dibuat 9-slice: 7x5, dengan border kiri dan kanan 3 px.
- [ ] Di `PixelArtImporter`, `hud_flourish.png` diberi FullRect dengan border (3,0,3,0).
- [ ] Di `M4aFloorBuilder`, tambahkan pasangan nama sprite ke field HUD, lalu jalankan "Runecrypt/M4a/Build Lantai". Harapannya: console tanpa error dan field terisi di `M4_Lantai.unity`.
- [ ] Commit: `art: ornamen HUD Relikui Makam`.

### Task 4: HudView Relikui Makam
**Files:**
- Modify: `Assets/Runecrypt/Scripts/Game/UI/HudView.cs`, `Assets/Runecrypt/Scripts/Game/Rooms/FloorDirector.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/HudPlayModeTests.cs`

**Interfaces:**
- Consumes: `PixelFonts` (Task 1), `Roman`, `RoomCardText`, `CenterQueue`, `HudFade` (Task 2), sprite (Task 3), `RoomLayoutDefinition.title` (Task 5; sebelum Task 5 terisi, kosong berarti subjudul tidak ditampilkan).
- Produces:
  - `FloorDirector.RoomTitleOf(FloorRoom r) → string`: `title` layout ruangan itu.
  - `FloorDirector.IsArena(FloorRoom r) → bool`.
  - `HudView` internal: `CenterText` (judul kartu yang sedang tampil), `CenterSubtext`, `CenterKind? CenterShown`, `float GroupAlpha(string group)` untuk "TopLeft", "TopRight", "BottomLeft", dan `string RoomText`.

- [ ] **Test gagal** (ubah dan tambah di `HudPlayModeTests`):
  - Test banner lama diubah: setelah `WaveStarted(2,3)`, banner tampil sebagai `CenterText == "WAVE II"`, dan tengkorak yang menyala ada 2 dari 3.
  - `RoomCounterStaysVisible` diubah menjadi `StringAssert.StartsWith("ROOM ", room)`.
  - `RoomCard_ShownOnFirstEntry`: masuk ruang musuh pertama → `CenterText == "ROOM I"` dan `CenterSubtext` tidak kosong.
  - `RoomCard_OnlyOnFirstEntry`: keluar lalu masuk lagi ke ruang yang sama, tunggu 2 detik → `CenterShown == null`.
  - `RoomCard_NotShownInMiniBossArena`: masuk slot mini boss → tidak ada kartu Room. Banner nama boss tetap tampil.
  - `Cleared_ShownOnRoomCleared`: `ClearCurrent` → `CenterShown == Cleared`.
  - `HudFades_WhenPlayerUnderTopLeft`: pindahkan pemain ke posisi dunia yang di layar jatuh di kotak hati, tunggu 0,3 detik → `GroupAlpha("TopLeft") < 0.5`. Kembalikan pemain → mendekati 1.
  - `RoomLabel_CenteredUnderMinimap`: pusat X `roomLabel` sama dengan pusat X minimap (±1 px).
- [ ] Jalankan test. Harapannya: FAIL.
- [ ] **Implementasi** mengikuti spec §6–§7 dan mockup `final_sheet()`:
  - Semua `Label()` memakai `PixelFonts.Lilin`. Kartu tengah memakai Batu2, CLEARED dan nama boss memakai Batu.
  - Grup "TopLeft", "TopRight", dan "BottomLeft" masing-masing punya `CanvasGroup`. Alpha bergerak menuju `HudFade.Target` dengan kecepatan 1/0,15 detik. Occluder berasal dari `SpriteRenderer.bounds` pemain dan setiap `Enemy.Active`, diubah ke kotak HUD lewat `Camera.main.WorldToScreenPoint`, lalu dibagi skala canvas.
  - Kartu tengah dikendalikan `CenterQueue` (di-tick dengan `Time.unscaledDeltaTime`). Lilin menyala berurutan setiap 0,1 detik. Lentera berganti frame setiap 0,25 detik.
  - Minimap dikelilingi 4 `bracket` (siku 6 px) di kotak minimap + 5 px. Lentera 12x16 di (4,3), hati mulai x=20. Seed memakai Lilin berwarna `#3A2F55`.
  - Kunci Q/E di wajik. Nama skill rata tengah di bawah slot. "ROOM n/10" rata tengah di bawah minimap. Info peta penuh: `"ROOM n/10 · RELEASE {TAB|VIEW} TO CLOSE"`.
  - `ShowItemBanner` memakai dua `Text`: judul memakai Batu, deskripsi memakai Lilin dengan warna `#D9D1BD`. Tidak ada `<size>`.
- [ ] Jalankan `HudPlayModeTests` dan `HudLogicTests`. Harapannya: PASS.
- [ ] Commit: `feat: HUD Relikui Makam dengan font piksel`.

### Task 5: Teks bahasa Inggris dan font di dunia
**Files:**
- Modify:
  - builder: `M1ActorBuilder.cs`, `M2ContentBuilder.cs`, `M3aContentBuilder.cs`, `M3bContentBuilder.cs`, `M3sSkillBuilder.cs`, `M4aFloorBuilder.cs`, `M4cMiniBossBuilder.cs`;
  - `RoomLayoutDefinition.cs`;
  - runtime: `PickupCard.cs`, `SkillPickup.cs`, `RelicPickup.cs`, `SlotChooser.cs`, `FloatingLabel.cs` (WorldCanvas), `RoomIllumination.cs`, `FloorDirector.cs` (OnGUI), `ArenaDirector.cs` (OnGUI), dan pemanggil `FloatingLabel` lain yang ditemukan grep.
- Test: `Assets/Runecrypt/Tests/EditMode/ScreenTextTests.cs`, `PickupFxPlayModeTests.cs`.

**Interfaces:**
- Produces: `public string title` di `RoomLayoutDefinition`, berisi nama Inggris title-case, misalnya "Gallery of Graves".

- [ ] **Test gagal** `ScreenTextTests`:
  - `NoIndonesianScreenStrings`: pindai literal string (`"…"`) di semua `.cs` di bawah `Assets/Runecrypt/Scripts/Game`, kecuali komentar, `[Tooltip]`, dan `[Header]`. Tidak boleh ada yang memuat kata-kata ini sebagai kata utuh, tanpa membedakan huruf besar dan kecil: `ruang, gelombang, ambil, pasang, kosong, tumbang, lantai, tekan, lepas, untuk, menutup, langka, umum, epik, dtk, ulang, selesai, baru, dari`.
  - `AllDataNamesEnglish`: setiap `displayName` musuh, mini boss, reaksi, relic, dan skill, serta setiap `title` ruangan, ada di kolom "Usulan Inggris" `reports/Daftar nama Inggris.md`.
  - `PickupCard_LongestDescriptionFitsThreeLines`: untuk setiap relic dan skill, `description` dirender dengan Lilin di lebar isi kartu (lebar `PickupCard` dikurangi padding) dan `preferredHeight ≤ 3 × 9`.
  - `PickupFxPlayModeTests` diubah: harapan "Cakram Bara" → "Ember Disc", dan "Taring" → "Obsidian Fang". Kata efek relic mengikuti deskripsi Inggris baru.
- [ ] Jalankan test. Harapannya: FAIL.
- [ ] **Implementasi:**
  - Nama di builder sesuai daftar. `M4aFloorBuilder` mengisi `def.title` dari kamus nama file → nama Inggris title-case. `displayName` tetap.
  - Deskripsi 17 relic dan skill diterjemahkan dengan istilah dari daftar, paling banyak 3 baris kartu.
  - Teks runtime:
    - `"[F] TAKE"` / `"[X] TAKE"`;
    - `"SKILL · {Common|Rare|Epic} · {cd}s COOLDOWN"`;
    - panel slot `"Equip {name} in which slot?"`, `"(empty)"`, dan footer padanannya;
    - `"FALLEN. PRESS R TO RETRY"` / `"FLOOR CLEARED. PRESS R FOR A NEW RUN"`;
    - debug Arena dalam bahasa Inggris.
  - `WorldCanvas` dan `RoomIllumination` memakai `PixelFonts.Lilin`. Isi tulisan dinding tetap bahasa Indonesia.
  - Semua `<size=…>` dihapus.
- [ ] Jalankan menu "Build All" (atau setiap builder M1–M4c dan "Build Lantai"). Harapannya: console tanpa error, dan aset data berisi nama Inggris.
- [ ] Jalankan seluruh suite EditMode. Harapannya: semua PASS.
- [ ] Commit: `feat: semua teks game berbahasa Inggris`.

### Task 6: Verifikasi visual dan dokumen
- [ ] Play Mode `M4_Lantai`, lalu ambil screenshot berikut dan bandingkan dengan `reports/img/hud-relikui-makam.png`:
  - (a) ruang awal saat kartu THE THRESHOLD tampil;
  - (b) masuk ruang musuh, kartu ROOM I;
  - (c) WAVE II;
  - (d) CLEARED dengan obor menyala;
  - (e) pemain di bawah hati, HUD kiri atas memudar;
  - (f) kartu item skill;
  - (g) tulisan dinding;
  - (h) peta penuh.
- [ ] GDD:
  - poin HUD dan Peta Lentera diganti ke Relikui Makam;
  - tabel nama mendapat kolom nama Inggris;
  - kredit: font Batu dan Lilin buatan sendiri;
  - riwayat versi 1.11.
  - Spec M4a §6.7 diberi catatan "diganti 2026-12-10".
- [ ] Commit: `docs: HUD Relikui Makam dan nama Inggris`.

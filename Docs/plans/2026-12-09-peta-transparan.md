# Peta Lentera tanpa latar Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Minimap dan peta penuh tanpa latar, supaya musuh di belakang peta tetap terlihat. Kotak berlubang dan semua elemen diberi tepi gelap 1 px.

**Architecture:**
- `FloorMapView` memakai sprite bingkai 9-slice untuk bingkai status dan tepi gelap.
- `HudView` menghapus pelat minimap, serta penggelap dan pelat peta penuh. Teks info diberi `Shadow`.

**Tech Stack:** Unity 6000.3.26f1, uGUI, Python 3.12 dan Pillow, Unity Test Framework lewat MCP.

**Spec:** `Docs/specs/2026-12-09-peta-transparan-design.md` (mengubah `2026-12-08-peta-lentera-design.md`)

## Global Constraints
- Tepi gelap `#07060B` 1 px. Isian ruang terlihat alpha 0. Warna status lain tidak berubah.
- Segel redup tanpa tepi gelap.
- Sprite hanya dari `ArtSource/scripts/make_hud.py`.
- Commit tanpa atribusi Claude dan tanpa push. Jangan commit `Art/Enemies/*.png.meta`, `M1_Prototype.unity`, dan `VersionControlSettings.asset`.
- Cabang: `feature/peta-lentera`.

## Review Focus
1. Ruang terlihat di atas ruangan yang menyala: bingkai ungu harus tetap terbaca. Dicek lewat screenshot di Task 3.
2. Ruang tersembunyi tidak boleh menampilkan tepi gelap, supaya tidak ada kotak hitam "hantu". Test: `Map_InkOnlyOnDrawnRooms`.
3. Garis sambungan yang tersembunyi tidak boleh meninggalkan tepi gelap. Test yang sama memeriksa `LinkInkShown`.
4. Menahan peta penuh tidak boleh menggelapkan layar. Test: `FullMap_HasNoBackdrop`.

---

### Task 1: Sprite bingkai 9-slice
**Files:**
- `ArtSource/scripts/make_hud.py`: fungsi `map_frame()` menghasilkan `hud_map_frame.png` 3x3, piksel tepi putih, tengah transparan. Tambahkan ke `assert`.
- `Assets/Runecrypt/Editor/PixelArtImporter.cs`: kalau `assetPath` berakhiran `hud_map_frame.png`, set `ti.spriteBorder = new Vector4(1,1,1,1)` dan `spriteMeshType = FullRect` (Sliced butuh FullRect).
- `M4aFloorBuilder.cs:146`: tambah `("mapFrame","hud_map_frame")`.
- `HudView.cs:14`: tambah field `mapFrame`.

- [x] Jalankan `python ArtSource/scripts/make_hud.py`. Harapannya: `HUD sprites -> ...`.
- [x] `refresh_unity`, lalu jalankan menu "Runecrypt/M4a/Build Lantai". Harapannya: `read_console` tanpa error, `.meta` sprite berisi `spriteBorder: {x: 1, y: 1, z: 1, w: 1}`, dan field `mapFrame` di `M4_Lantai.unity` terisi.
- [x] Commit: `art: sprite bingkai 9-slice untuk peta tanpa latar`.

### Task 2: Peta tanpa latar
**Files:** `FloorMapView.cs`, `HudView.cs`, `Tests/EditMode/HudPlayModeTests.cs`

**Interfaces:**
- `MapSprites` mendapat field `frame`.
- `FloorMapView` mendapat `internal bool InkShown(FloorRoom r)` dan `internal bool LinkInkShown(FloorRoom a, FloorRoom b)`.
- `Cell` mendapat `Image ink`. Bingkai dan tepi gelap memakai `Image.Type.Sliced` dengan sprite `frame`.

- [x] **Test gagal** di `HudPlayModeTests` (pakai helper `Floor`):
  - `Map_SeenRoomIsHollow`: tetangga ruang awal yang `Seen`, `CellColor(n).a == 0`.
  - `Map_InkOnlyOnDrawnRooms`:
    - ruang awal: `InkShown == true`;
    - ruang tersembunyi selain boss (`Distance >= 2`): `InkShown == false`;
    - segel boss redup: `InkShown(boss) == false`;
    - `LinkInkShown(start, n) == true`, dan untuk dua ruang tersembunyi yang bertetangga: `false`.
  - `FullMap_HasNoBackdrop`:
    - setelah `SetMapHeld(true)`, objek `FullMap` tidak punya komponen `Image`;
    - tidak ada `Image` bernama `MinimapPlate` di bawah HUD.
- [x] Jalankan `HudPlayModeTests`. Harapannya: FAIL (kompilasi).
- [x] **Implementasi `FloorMapView`.** Urutan gambar dari bawah ke atas: tepi gelap garis, garis, lalu per ruang (tepi gelap, isian, bingkai, segel, ikon), dan titik pemain paling atas.
  - Isian: inset 1 px dari bingkai, `Seen` alpha 0.
  - Tepi gelap: di posisi `p - 1` dengan ukuran `cell + 2`, aktif kalau kotak digambar.
  - Tepi gelap garis: lebih lebar 1 px di tiap sisi, aktif sama dengan garisnya.
- [x] **Implementasi `HudView`.**
  - Pelat minimap dan isinya dihapus. Minimap ditaruh langsung di root, anchor kanan atas, posisi (−4,−4).
  - `minimapPlate` diganti `Minimap.gameObject`.
  - `FullMap` root menjadi RectTransform selayar tanpa Image. Pelat dihapus.
  - `fullMapInfo` mendapat komponen `Shadow` (warna `#07060B`, `effectDistance (1,-1)`).
- [x] Jalankan `HudPlayModeTests`, lalu seluruh EditMode suite. Harapannya: semua PASS.
- [x] Commit: `feat: minimap dan peta penuh tanpa latar`.
- Temuan saat Task 3: border 9-slice sprite 16 PPU diskalakan canvas 100 PPU, sehingga bingkai menutup seluruh kotak. Perbaikannya `pixelsPerUnitMultiplier = 1 / pixelsPerUnit` di `FloorMapView.Sliced`, dengan test `Map_FrameBorderIsOnePixel`.

### Task 3: Verifikasi visual dan dokumen
- [x] Play Mode `M4_Lantai`:
  - screenshot minimap di ruang awal;
  - pakai "Ke Ruang Musuh Terdekat" dan "Kalahkan Musuh Hidup" sampai ruang bersih dan menyala;
  - "Tahan atau Lepas Peta Penuh", lalu screenshot.
  - Bandingkan dengan mockup varian 2. Bingkai terlihat dan amber harus terbaca di atas lantai yang menyala.
- [x] Spec `2026-12-08-peta-lentera-design.md` §5.4 dan §5.5: catatan "latar dihapus, lihat `2026-12-09-peta-transparan-design.md`". Juga perbaiki §5.1: bingkai emas *menggantikan* bingkai status (minor dari review sebelumnya).
- [x] GDD poin Peta Lentera: "di atas pelat gelap" diganti "tanpa latar, kotak bertepi gelap". Peta penuh: "tanpa menggelapkan layar".
- [x] Commit: `docs: Peta Lentera tanpa latar`, termasuk spec, rencana, dan mockup `reports/img/peta-transparan-perbandingan.png` beserta script-nya.

# Peta Lentera Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Minimap baru yang terbaca di expo, dengan ruang bersih yang menyala, titik merah pemain yang bergerak di dalam kotak, ikon ruang khusus, dan peta penuh yang muncul selama Tab atau View ditahan tanpa menjeda permainan.

**Architecture:**
- Aturan peta (status ruang, ikon, sambungan) dan rumus titik pemain adalah logika murni di `Runecrypt.Core` (`MinimapModel`, `MapMath`).
- Tampilan berupa satu komponen uGUI `FloorMapView` yang dipakai dua kali oleh `HudView`: minimap dengan kotak 12x7, dan peta penuh dengan kotak 24x15.
- `FloorDirector` menambah event publik `RoomCleared`. Input berupa action baru `Map` di `RunecryptControls`.

**Tech Stack:** Unity 6000.3.26f1, URP 2D, uGUI, Input System, Unity Test Framework (EditMode, termasuk test yang masuk Play Mode), Python 3.12 dan Pillow untuk sprite, MCP for Unity.

**Spec:** `Docs/specs/2026-12-08-peta-lentera-design.md`

## Global Constraints
- Resolusi acuan HUD 480x270. Semua ukuran di bawah dalam piksel acuan.
- Warna:
  - pelat `#0E0C16` dengan bingkai `#3A2F55`;
  - ruang terlihat: garis `#8C7AC0`;
  - ruang dikunjungi: isi `#1C1828` dengan bingkai `#E07A3A`;
  - ruang bersih: isi `#B9874A` dengan bingkai `#F2C27A`;
  - ruang saat ini: bingkai `#FFCC66`;
  - titik pemain: `#E0474C` dengan tepi `#D9D1BD`;
  - segel redup: `#6E2A30`.
- Minimap: kotak 12x7, jarak 3, kanan atas, di atas pelat. Peta penuh: kotak 24x15, jarak 8, di tengah, latar hitam alpha 0,7.
- Titik pemain 2x2 dengan tepi 1 px, berkedip ±1 Hz (alpha 1 → 0,6 → 1), selalu tampil.
- Peta penuh **tidak menjeda**. `Time.timeScale` tidak boleh disentuh.
- Tanpa paket baru. Sprite hanya dari `ArtSource/scripts/make_hud.py`.
- Commit tanpa baris `Co-Authored-By` atau atribusi Claude, dan tanpa push. Jangan stash, reset, atau commit `Art/Enemies/*.png.meta`, `M1_Prototype.unity`, dan `ProjectSettings/VersionControlSettings.asset`.
- Cabang kerja: `feature/peta-lentera`, dibuat dari `feature/m4c-mini-boss` (PR Vrexuro/Runecrypt#6 belum di-merge).

## Rulings (keputusan pembuat atas hal yang diserahkan spec)
1. **Ikon lewat enum, bukan tabel jenis ruang.** Ikon dipilih lewat enum `MapIcon` di Core. Sprite tiap ikon adalah field di `HudView` yang diisi oleh `M4aFloorBuilder`. Menambah ikon cukup dengan satu nilai enum dan satu sprite, tanpa mengubah logika gambar.
2. **Overlay cukup latar 70%.** Mata musuh tidak ditampilkan di atas overlay (spec §5.5 mengizinkan). Titik pemain tetap tampil karena berada di peta.
3. **Bingkai putus-putus segel** berupa dua sprite tetap: `hud_map_seal_s` (12x7) dan `hud_map_seal_l` (24x15).
4. **Nama tombol:** "lepas View" kalau `Map.activeControl.device` adalah `Gamepad`, selain itu "lepas Tab".

## Review Focus
1. Ruang awal di awal lantai, sebelum ada `RoomCleared`, harus langsung tampil bersih (amber). Test: `Start_IsClearedOnEnter` (Task 1).
2. Pemain di luar `WorldRect`, misalnya di ambang pintu saat transisi: titik harus tetap di dalam kotak. Test: `InCell_ClampsOutsidePositions` (Task 1).
3. Peta penuh ditahan, lalu pemain pindah ruangan atau ruang menjadi bersih: peta penuh harus ikut berubah, tidak membeku dengan status lama. Test: `FullMap_RefreshesWhileOpen` (Task 5).
4. Peta penuh tidak boleh terbuka saat layar Tumbang (`GamePause.IsPaused`) atau saat `FloorDirector.Transitioning`. Test: `FullMap_BlockedWhilePausedOrTransitioning` (Task 5).
5. Ruang mini boss: sebelum `MiniBossStarted` tidak boleh ada ikon apa pun, sesudahnya mahkota. Ikon tetap ada setelah ruang bersih. Test: `MiniBoss_IconOnlyAfterStart` (Task 1) dan `MiniBossRoom_ShowsCrownAfterFight` (Task 4).

---

### Task 0: Cabang kerja dan dokumen
- [ ] **Step 1:** Jalankan `git checkout -b feature/peta-lentera`. File churn yang belum di-commit ikut terbawa tanpa diubah.
- [ ] **Step 2:** Jalankan `git add "Docs/specs/2026-12-08-peta-lentera-design.md" "Docs/plans/2026-12-08-peta-lentera.md" "reports/Minimap dan peta penuh.md" reports/img/minimap-mockup.png reports/img/minimap-mockup_B_zoom.png reports/img/minimap_mockup.py`, lalu `git commit -m "docs: riset, spec, dan rencana Peta Lentera"`.

### Task 1: Aturan peta dan rumus titik di Core

**Files:**
- Modify: `Assets/Runecrypt/Scripts/Core/Rooms/MinimapModel.cs`
- Create: `Assets/Runecrypt/Scripts/Core/Rooms/MapMath.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/HudLogicTests.cs`. Tiga test minimap lama disesuaikan: `MapCellState.Current` diganti `IsCurrent`.

**Interfaces (Produces):**
```csharp
public enum MapCellState { Hidden, Seen, Visited, Cleared }
public enum MapIcon { None, Treasure, SealDim, Seal, SealOpen, MiniBoss }
public class MinimapModel {
    public MinimapModel(FloorLayout layout);
    public FloorRoom Current { get; }
    public void Enter(FloorRoom room);          // Start & Treasure langsung Cleared
    public void MarkCleared(FloorRoom room);
    public void MarkMiniBoss(FloorRoom room);
    public MapCellState StateOf(FloorRoom r);
    public bool IsCurrent(FloorRoom r);
    public bool IsDrawn(FloorRoom r);           // != Hidden, atau Kind == Boss
    public MapIcon IconOf(FloorRoom r, bool bossUnlocked);
    public bool ShowLink(FloorRoom a, FloorRoom b);  // keduanya IsDrawn dan salah satu Visited/Cleared; boss redup yang Hidden tidak disambung
    public bool LinkLit(FloorRoom a, FloorRoom b);   // keduanya Cleared
}
public static class MapMath {
    // titik relatif di dalam kotak (dari pojok kiri bawah kotak, sudah dikurangi bingkai 1 px), dibulatkan ke piksel utuh
    public static Vector2Int InCell(Vector2 world, Rect room, Vector2Int cell, Vector2Int dot);
}
```
`IconOf`:
- Treasure: `Treasure` kalau `IsDrawn`, selain itu `None`.
- Boss: `SealOpen` kalau `bossUnlocked`, `Seal` kalau ruangnya tidak Hidden, selain itu `SealDim`.
- Ruang yang sudah di-`MarkMiniBoss`: `MiniBoss`.
- Lainnya: `None`.

- [ ] **Step 1: Tulis test yang gagal** di `HudLogicTests` (pakai `FloorGenerator.Generate(new System.Random(seed), new FloorSpec())` seperti test yang ada):
  - `Start_IsClearedOnEnter`: setelah `Enter(f.Start)`, `StateOf(f.Start) == Cleared` dan `IsCurrent(f.Start)`.
  - `EnemyRoom_VisitedThenCleared`: tetangga musuh setelah `Enter` = `Visited`. Setelah `MarkCleared` = `Cleared`.
  - `Treasure_ClearedOnEnter_IconWhenSeen`: `IconOf` = `None` selama Hidden, `Treasure` saat Seen, dan `StateOf` = `Cleared` setelah `Enter`.
  - `BossSeal_DimFromStart_OpenWhenUnlocked`: sejak awal `IsDrawn(boss)`, `IconOf(boss,false) == SealDim`, dan `IconOf(boss,true) == SealOpen`.
  - `MiniBoss_IconOnlyAfterStart`: `IconOf` = `None`, lalu setelah `MarkMiniBoss` = `MiniBoss`, dan tetap `MiniBoss` setelah `MarkCleared`.
  - `Links_ShownWhenOneVisited_LitWhenBothCleared`.
  - `InCell_MapsCornersAndCenter`:
    - room `Rect(0,0,30,17)`, cell `(12,7)`, dot `(2,2)`;
    - pojok kiri bawah → `(1,1)`, pojok kanan atas → `(12-1-2, 7-1-2)` = `(9,4)`;
    - untuk cell `(24,15)`, pojok kanan atas → `(21,12)`.
  - `InCell_ClampsOutsidePositions`: `world = (-5, 40)` → `(1, 4)` untuk cell 12x7.
- [ ] **Step 2:** Jalankan `run_tests(mode="EditMode", group_names=["HudLogicTests"])` lalu `get_test_job(wait_timeout=280)`. Harapannya: FAIL karena kompilasi (`Cleared`, `MapMath` belum ada).
- [ ] **Step 3:** Implementasikan interface di atas. `InCell`: `t = clamp01((world - room.min) / room.size)`, hasil = `1 + round(t * (cell - 2 - dot))` per sumbu.
- [ ] **Step 4:** Jalankan ulang. Harapannya: semua `HudLogicTests` PASS.
- [ ] **Step 5:** Commit: `feat: aturan Peta Lentera dan rumus titik pemain di Core`.

### Task 2: Event ruang bersih di FloorDirector

**Files:** Modify `Assets/Runecrypt/Scripts/Game/Rooms/FloorDirector.cs` (baris 86–88 untuk event, dan metode privat `RoomCleared()` di baris 384). Test: `Assets/Runecrypt/Tests/EditMode/FloorDirectorPlayModeTests.cs`.

**Interfaces (Produces):** `public event Action<FloorRoom> RoomCleared;`. Metode privat yang sekarang bernama `RoomCleared()` diganti namanya menjadi `ClearCurrentRoom()`, dan pemanggilnya di baris 373 dan 381 ikut diganti. Event dipanggil setelah `cleared.Add(Current)`, sebelum `RefreshGates()`.

- [ ] **Step 1:** Test `RoomCleared_FiresOnceWithRoom`. Pakai `Make()`, lalu panggil `EnterAndClear(d, FirstOf(d, RoomKind.Enemy))` (helper `static` di file ini, baris ±265). Assert event terpanggil 1 kali dengan `room == d.Current`.
- [ ] **Step 1b:** Ubah `ClearCurrent`, `EnterAndClear`, dan `Kill` menjadi `internal static` supaya `HudPlayModeTests` (Task 4–5) bisa memakainya.
- [ ] **Step 2:** Jalankan `group_names=["FloorDirectorPlayModeTests"]`. Harapannya: FAIL (event belum ada).
- [ ] **Step 3:** Tambahkan event dan ganti nama metode.
- [ ] **Step 4:** Jalankan ulang. Harapannya: semua PASS.
- [ ] **Step 5:** Commit: `feat: FloorDirector mengumumkan ruang bersih`.

### Task 3: Sprite peta

**Files:**
- Modify: `ArtSource/scripts/make_hud.py`
- Modify: `Assets/Runecrypt/Editor/M4aFloorBuilder.cs:146` (daftar field dan file)
- Modify: `Assets/Runecrypt/Scripts/Game/UI/HudView.cs:13` (field sprite)

**Interfaces (Produces):** field `HudView`: `mapChest, mapSkull, mapCrown, mapSealSmall, mapSealLarge`. File-nya:
- `hud_map_chest.png` (5x5, emas `#FFCC66`);
- `hud_map_skull.png` (5x5, putih; diwarnai lewat `Image.color` supaya satu sprite cukup untuk redup, penuh, dan terbuka);
- `hud_map_crown.png` (5x5, tulang `#D9D1BD`);
- `hud_map_seal_s.png` (12x7) dan `hud_map_seal_l.png` (24x15): bingkai 1 px putus-putus selang-seling, putih, diwarnai `#6E2A30` di engine.

- [ ] **Step 1:** Tambahkan fungsi gambar di `make_hud.py` dan perluas `assert` di akhir script dengan kelima file baru.
- [ ] **Step 2:** Jalankan `python ArtSource/scripts/make_hud.py`. Harapannya: tercetak `HUD sprites -> ...` tanpa AssertionError.
- [ ] **Step 3:** Tambahkan pasangan `("mapChest","hud_map_chest")` dan seterusnya di `M4aFloorBuilder`. `refresh_unity`, lalu jalankan menu "Runecrypt/M4a/Build Lantai" lewat `execute_menu_item`. Pastikan `read_console` tanpa error, dan field `HudView` di `M4_Lantai` terisi (cek lewat `find_gameobjects` dan resource komponen).
- [ ] **Step 4:** Commit: script, PNG beserta `.meta`, builder, dan `HudView.cs`. Pesan: `art: ikon dan bingkai segel Peta Lentera`.

### Task 4: FloorMapView dan minimap baru

**Files:**
- Create: `Assets/Runecrypt/Scripts/Game/UI/FloorMapView.cs`
- Modify: `HudView.cs`. `BuildMinimap`, `OnRoomEntered`, `mapCells`, dan konstanta `Cell/CellH/Gap` dihapus dan diganti pemakaian `FloorMapView`. Subscribe `director.RoomCleared` dan `MiniBossStarted` (`minimap.MarkMiniBoss(director.Current)`).
- Test: `Assets/Runecrypt/Tests/EditMode/HudPlayModeTests.cs`

**Interfaces:**
- Consumes: `MinimapModel`, `MapIcon`, `MapMath.InCell` (Task 1), `FloorDirector.RoomCleared` (Task 2), sprite dari Task 3.
- Produces:
```csharp
public class FloorMapView : MonoBehaviour {
    public static FloorMapView Create(RectTransform parent, string name, FloorLayout layout, Vector2Int cell, int gap, MapSprites sprites);
    public void Refresh(MinimapModel model, bool bossUnlocked);           // warna kotak, sambungan, ikon
    public void SetPlayer(FloorRoom room, Vector2 world, Rect roomRect);  // titik merah; kedip di Update (unscaled time)
    internal Color CellColor(FloorRoom r); internal Color FrameColor(FloorRoom r);
    internal MapIcon ShownIcon(FloorRoom r); internal Vector2 DotLocal { get; }
}
public struct MapSprites { public Sprite pixel, chest, skull, crown, seal; }
```
`HudView` memanggil `Refresh` saat `RoomEntered`, `RoomCleared`, dan `MiniBossStarted`, lalu `SetPlayer` setiap `Update` dengan `PlayerController.Instance.transform.position` dan `director.CurrentInstance.WorldRect`. Pelat minimap dan `internal FloorMapView Minimap` dibuat di `HudView`.

- [ ] **Step 1: Test yang gagal** di `HudPlayModeTests`. Pakai `FloorDirectorPlayModeTests.Make` dan `HudView` seperti `FightMiniBoss`:
  - `Minimap_StartRoomLitAndDotInside`: `CellColor(start) == #B9874A`, `FrameColor(start) == #FFCC66`, dan `DotLocal` berada di dalam kotak 12x7.
  - `Minimap_DotFollowsPlayer`: geser pemain ke `WorldRect` kiri bawah, lalu ke kanan atas. `DotLocal.x` dan `DotLocal.y` harus naik.
  - `Minimap_RoomBecomesLitWhenCleared`: masuk ruang musuh, `CellColor` = `#1C1828`. Setelah `ClearCurrent(d)`, `CellColor` = `#B9874A`.
  - `Minimap_BossSealDrawnFromStart`: `ShownIcon(d.Layout.Boss) == SealDim`.
  - `MiniBossRoom_ShowsCrownAfterFight`: pakai `FightMiniBoss`, `ShownIcon(d.Current) == MiniBoss`.
- [ ] **Step 2:** Jalankan `group_names=["HudPlayModeTests"]`. Harapannya: FAIL (kompilasi).
- [ ] **Step 3:** Implementasikan `FloorMapView` dan ubah `HudView`. Urutan gambar per ruang dari bawah ke atas: isi, bingkai status, bingkai segel atau ikon, bingkai "saat ini". Titik pemain digambar paling atas. Ikon `SealOpen` berupa tengkorak `#E0474C` penuh yang berkedip ±1 Hz seperti titik pemain. `SealDim` berupa tengkorak `#E0474C` alpha 0,55 dengan bingkai `seal`. `Seal` berupa tengkorak penuh tanpa kedip.
- [ ] **Step 4:** Jalankan ulang `HudPlayModeTests` dan `HudLogicTests`. Harapannya: semua PASS, termasuk test bar boss yang lama.
- [ ] **Step 5:** Verifikasi visual. Masuk Play Mode di `M4_Lantai`, ambil screenshot ke `Captures/`, dan bandingkan dengan `reports/img/minimap-mockup_B_zoom.png`: pelat, ruang awal amber, titik merah bertepi, dan tengkorak redup.
- [ ] **Step 6:** Commit: `feat: minimap Peta Lentera dengan titik pemain`.

### Task 5: Action Map dan peta penuh

**Files:**
- Modify: `Assets/Runecrypt/Input/RunecryptControls.inputactions`. Tambah action `Map` (Button) di map `Gameplay` dengan binding `<Keyboard>/tab` (grup KeyboardMouse) dan `<Gamepad>/select` (grup Gamepad).
- Modify: `HudView.cs`
- Test: `HudPlayModeTests.cs`

**Interfaces:**
- Consumes: `FloorMapView.Create` dan `Refresh` (Task 4).
- Produces:
  - `internal bool FullMapShown { get; }`;
  - `internal void SetMapHeld(bool held)`: dipakai test sebagai pengganti tombol;
  - `HudView` membuat `RunecryptControls` sendiri seperti `PlayerController` (Enable di `OnEnable`, Dispose di `OnDestroy`).
  - Di `Update`: `SetMapHeld(controls.Gameplay.Map.IsPressed())`. Peta terbuka hanya kalau held, `!GamePause.IsPaused`, dan `!director.Transitioning`.
  - Selama terbuka, minimap disembunyikan. Baris info: `$"Ruang {n}/{m} · lepas {Tab|View} untuk menutup"`.

- [ ] **Step 1:** Edit `.inputactions` (JSON). `refresh_unity`, lalu pastikan `RunecryptControls.cs` hasil generate memuat `m_Gameplay_Map` dan `read_console` tanpa error.
- [ ] **Step 2: Test yang gagal:**
  - `FullMap_ShowsWhileHeld_GameKeepsRunning`: `SetMapHeld(true)` membuat `FullMapShown` bernilai true, minimap nonaktif, dan `Time.timeScale == 1`. `SetMapHeld(false)` mengembalikan keduanya.
  - `FullMap_RefreshesWhileOpen`: dengan peta penuh terbuka, bersihkan ruang. `CellColor` di peta penuh ikut menjadi `#B9874A`.
  - `FullMap_BlockedWhilePausedOrTransitioning`: dengan `GamePause.IsPaused = true` dan `SetMapHeld(true)`, `FullMapShown` false. Kembalikan `IsPaused = false` di akhir test.
- [ ] **Step 3:** Jalankan `HudPlayModeTests`. Harapannya: FAIL.
- [ ] **Step 4:** Implementasikan overlay: latar hitam alpha 0,7 selayar, `FloorMapView` kedua (24x15, jarak 8) di tengah di atas pelat sendiri, dan baris info di bawahnya. `Refresh` dipanggil pada event yang sama dengan minimap. `SetPlayer` dipanggil setiap frame hanya selama terbuka.
- [ ] **Step 5:** Jalankan `HudPlayModeTests` dan seluruh EditMode suite. Harapannya: semua PASS.
- [ ] **Step 6:** Verifikasi manual di Play Mode: tahan Tab, lalu screenshot. Musuh tetap bergerak di belakang overlay. Kalau gamepad tersedia, cek juga View.
- [ ] **Step 7:** Commit: `feat: peta penuh Peta Lentera dengan tombol tahan Tab/View`.

### Task 6: Dokumen dan verifikasi akhir
- [ ] **Step 1:** GDD: ganti baris minimap di "HUD dasar (M4a ...)" (±baris 420) dengan ringkasan Peta Lentera beserta tombol Tab/View, tambah baris riwayat versi, dan tambah "peta penuh" di urutan pemotongan sebelum "minimap".
- [ ] **Step 2:** Spec M4a §6.7 dan §6.9: tambah catatan "diganti oleh `2026-12-08-peta-lentera-design.md`".
- [ ] **Step 3:** Pakai `superpowers:verification-before-completion`. Jalankan seluruh EditMode suite, lalu cek `read_console` tanpa error. Ambil dua screenshot (awal lantai, dan peta penuh setelah ±3 ruang bersih) untuk ditunjukkan ke user.
- [ ] **Step 4:** Commit: `docs: GDD dan spec M4a mengikuti Peta Lentera`.

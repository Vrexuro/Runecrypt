# Arena Mini Boss Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Ruang slot mini boss dicetak ulang dengan layout arena yang celah antar objeknya minimal 3 petak, dan ruang boss mengikuti aturan yang sama.

**Architecture:**
- Aturan celah adalah fungsi murni di Core (`RoomClearance.MinGap`) dan dicek oleh test untuk setiap peta `arena_*` dan `khusus_boss`.
- Arena adalah peta teks biasa dengan jenis baru `RoomKind.Arena`. Kantong layout ruang musuh tidak mengambilnya.
- `FloorDirector.Arrive` menukar instance ruangan dengan arena tepat sebelum `BeginCombat`, hanya kalau `Progress.PlanNext().MiniBossSlot` bernilai benar.

**Tech Stack:** Unity 6000.3.26f1, URP 2D, Unity Test Framework (EditMode, termasuk test yang masuk Play Mode), MCP for Unity.

**Spec:** `Docs/specs/2026-12-06-arena-mini-boss-design.md`

## Global Constraints
- Celah minimal **3 petak** antar gugus objek, termasuk dari objek ke cincin tembok. Rumusnya: jarak Chebyshev antar sel dua gugus dikurangi 1.
- Penghalang adalah semua sel selain `Floor`, `Spawn`, dan `FrostPuddle`. `Wall` dan `Door` termasuk penghalang, sehingga cincin tembok beserta pintunya menjadi satu gugus.
- Layout ruang musuh biasa tidak diubah.
- Menambah arena cukup dengan file `Data/Rooms/Maps/arena_<nama>.txt` lalu menjalankan "Runecrypt/M4a/Build Lantai", tanpa kode baru.
- Setiap arena wajib punya minimal 1 Anglo (`A`) dan minimal 4 titik spawn (`S`).
- Commit tanpa baris `Co-Authored-By` atau atribusi Claude, dan tanpa push.
- Hanya file tugas ini yang di-commit. Spike mini boss yang belum di-commit (Enemy.cs, *Brain.cs, RadialBurst.cs, builder M4c, SFX baru) **tidak** ikut. Jangan stash, reset, atau ganti branch.

## Review Focus
1. Ruang slot mini boss yang dimasuki, ditinggal (tidak mungkin saat combat, tapi lewat menu debug bisa), lalu dimasuki lagi: arena tidak boleh dicetak ulang dua kali. Test: `MiniBossSlotRoom_SwapsOnlyOnce` (Task 3).
2. Pintu ruang hasil tukar harus tetap menyambung ke ruang tetangga: sisi pintu sama, dan event `PlayerExited` terpasang. Test: `ArenaSwap_KeepsOpenSidesAndGates` (Task 3).
3. Lantai tanpa arena (konfigurasi test lama, scene lama) harus tetap memakai layout biasa tanpa error. Test: `NoArenaLayouts_KeepsOriginalLayout` (Task 3).
4. Ruang yang bukan slot mini boss tidak boleh ditukar. Test: `NormalRoom_KeepsItsLayout` (Task 3).
5. Peta arena harus lolos semua validasi peta yang ada (cermin, pintu) dan tidak dikenai aturan guci ruang musuh. Ditangani oleh `AllMaps_ValidInAllMirrors` yang sudah ada, ditambah pengecualian `arena_` (Task 1).

---

### Task 1: Aturan celah, peta arena, dan ruang boss baru

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/Rooms/RoomClearance.cs`
- Create: `Assets/Runecrypt/Data/Rooms/Maps/arena_pelataran_anglo.txt`, `arena_lingkar_petir.txt`, `arena_makam_tengah.txt` (isi sama persis dengan spec, kecuali Ruling 1)
- Modify: `Assets/Runecrypt/Data/Rooms/Maps/khusus_boss.txt` (ganti dengan "Ruang boss, versi baru" dari spec)
- Modify: `Assets/Runecrypt/Tests/EditMode/RoomContentTests.cs:43` (`EnemyMaps_Have1To2Urns...` juga melewati nama berawalan `arena_`)
- Test: `Assets/Runecrypt/Tests/EditMode/RoomClearanceTests.cs`

**Ruling 1:** `RoomContentTests` membatasi ruang musuh maksimal 1 tiang petir, sedangkan peta Lingkar Petir di spec punya 4. Untuk menjaga keseimbangan tanpa melanggar aturan celah, arena dibatasi **2 tiang petir** (sisakan `T` di baris 4 kolom 5 dan baris 12 kolom 24, dua lainnya jadi `.`). Spec ikut diperbarui.

**Interfaces:**
- Produces: `public static class RoomClearance { public static int MinGap(RoomMap map); public const int Required = 3; }` di namespace `Runecrypt.Core`. Kalau hanya ada satu gugus, kembalikan `int.MaxValue`.

- [ ] **Step 1: Tulis test yang gagal** di `RoomClearanceTests.cs`:
  - `MinGap_PillarTwoCellsFromWall_Is2`: peta 30x17 berisi cincin tembok, pintu di keempat sisi, dan satu `P` di (x=3, y=8).
    - Kolom 1–2 bebas, jadi celahnya 2: `Assert.AreEqual(2, RoomClearance.MinGap(map))`.
  - `MinGap_EmptyRoomWithDoors_IsMax`: cincin tembok dan pintu tanpa objek: `Assert.AreEqual(int.MaxValue, ...)`.
    - Ini membuktikan pintu tidak memecah cincin.
  - `MinGap_SpawnAndPuddleAreNotObstacles`: peta kosong dengan `S` dan `~` tepat di samping tembok: tetap `int.MaxValue`.
  - `ArenaAndBossMaps_HaveRequiredGap`: untuk setiap `arena_*.txt` ditambah `khusus_boss.txt` di `Assets/Runecrypt/Data/Rooms/Maps/`:
    - `Assert.GreaterOrEqual(RoomClearance.MinGap(map), RoomClearance.Required, file)`.
    - Juga `Assert.GreaterOrEqual(Directory.GetFiles(dir, "arena_*.txt").Length, 3)`.
  - `ArenaMaps_HaveBrazierAndFourSpawns`: setiap arena punya minimal 1 sel `Brazier` dan `map.Spawns.Count >= 4`.

- [ ] **Step 2: Jalankan dan pastikan gagal.**
  - Jalankan `run_tests(mode="EditMode", group_names=["RoomClearanceTests"])`, lalu `get_test_job(wait_timeout=280)`.
  - Expected: error kompilasi, `RoomClearance` belum ada.

- [ ] **Step 3: Implementasikan `RoomClearance.MinGap(RoomMap map)`.**
  - Isi gugus 8 arah dengan flood fill di atas sel penghalang.
  - Hitung minimum `max(|dx|,|dy|) - 1` antar sel dari gugus berbeda.
  - Brute force cukup, karena peta hanya 510 sel.
  - Buat ketiga file arena (dengan Ruling 1) dan ganti isi `khusus_boss.txt`.
  - Ubah pengecualian di `RoomContentTests`.

- [ ] **Step 4: Jalankan dan pastikan lolos.**
  - `run_tests(mode="EditMode", group_names=["RoomClearanceTests","RoomContentTests","RoomMapTests"])`.
  - Expected: semua PASS, termasuk `AllMaps_ValidInAllMirrors` untuk peta arena.

- [ ] **Step 5: Commit**
```bash
git add Assets/Runecrypt/Scripts/Core/Rooms/RoomClearance.cs* Assets/Runecrypt/Tests/EditMode/RoomClearanceTests.cs* Assets/Runecrypt/Tests/EditMode/RoomContentTests.cs Assets/Runecrypt/Data/Rooms/Maps/arena_* Assets/Runecrypt/Data/Rooms/Maps/khusus_boss.txt Docs/specs/2026-12-06-arena-mini-boss-design.md
git commit -m "feat: aturan celah 3 petak, tiga arena mini boss, ruang boss dilebarkan"
```

### Task 2: Jenis layout Arena

**Files:**
- Modify: `Assets/Runecrypt/Scripts/Core/Rooms/FloorLayout.cs:7`: `public enum RoomKind { Start, Enemy, Treasure, Boss, Arena }`. Tambahkan di akhir supaya nilai serialisasi lama tidak bergeser.
- Modify: `Assets/Runecrypt/Editor/M4aFloorBuilder.cs:78`: nama berawalan `arena_` mendapat `RoomKind.Arena`.
- Test: tambahkan `BuildLayouts_ArenaMapsGetArenaKind` di `Assets/Runecrypt/Tests/EditMode/RoomContentTests.cs`.

**Interfaces:**
- Produces: `RoomKind.Arena`. `M4aFloorBuilder.BuildLayouts()` mengembalikan definisi arena dengan `kind == RoomKind.Arena` dan `displayName` tanpa awalan, misalnya "pelataran anglo".

- [ ] **Step 1: Tulis test yang gagal** `BuildLayouts_ArenaMapsGetArenaKind`:
  - `var defs = M4aFloorBuilder.BuildLayouts();`
  - `Assert.AreEqual(3, defs.Count(d => d.kind == RoomKind.Arena));`
  - `Assert.IsTrue(defs.Where(d => d.kind == RoomKind.Enemy).All(d => !d.map.name.StartsWith("arena_")));`
  - Kalau assembly test belum mereferensikan Editor, letakkan test ini di assembly test editor yang sudah memakai builder lain. Cek dengan grep `M4aFloorBuilder` di `Tests`.
- [ ] **Step 2: Jalankan dan pastikan gagal.** Expected: kompilasi gagal karena `RoomKind.Arena` belum ada.
- [ ] **Step 3: Implementasikan** enum dan percabangan nama di builder.
- [ ] **Step 4: Jalankan dan pastikan lolos.** Grup `RoomContentTests` dan `FloorDirectorPlayModeTests` PASS, karena kantong layout musuh tetap hanya mengambil `RoomKind.Enemy`.
- [ ] **Step 5: Commit** dengan pesan `feat: jenis layout Arena`. File yang di-add: FloorLayout.cs, M4aFloorBuilder.cs, RoomContentTests.cs, dan aset `Data/Rooms/Layouts/arena_*.asset*` yang dibuat builder.

### Task 3: FloorDirector menukar ruang slot mini boss dengan arena

**Files:**
- Modify: `Assets/Runecrypt/Scripts/Game/Rooms/FloorDirector.cs`
  - `BuildFloor`: ambil stamping per ruangan ke helper.
  - `Arrive` (sekitar baris 197): tambahkan penukaran sebelum `inst.SetLive(true)`.
- Test: `Assets/Runecrypt/Tests/EditMode/FloorDirectorPlayModeTests.cs`

**Interfaces:**
- Consumes: `RoomKind.Arena` (Task 2), `RoomStamper.Stamp(map, palette, origin, parent, name, openSides)`, `RoomIllumination.Attach(inst, torchPrefab, emberPrefab, TorchSlots.Pick(map), roomLitProfile)`.
- Produces:
  - `RoomInstance StampRoom(FloorRoom room, RoomMap map, string displayName)`, private. Dipakai `BuildFloor` dan penukaran arena. Isinya: stamp, pasang `PlayerExited`, pasang illumination untuk ruang `Enemy`, `SetLive(false)`, lalu isi `instances[room]` dan `layoutNames[room]`.
  - `internal string LayoutNameOf(FloorRoom r)` untuk test.
  - `readonly HashSet<FloorRoom> arenaRooms`: ruang yang sudah ditukar dan tidak boleh ditukar lagi.

**Aturan tukar.** Di `Arrive`, sebelum `SetLive(true)`, ruang ditukar kalau semua syarat ini terpenuhi:
- `target.Kind == RoomKind.Enemy`;
- `!cleared.Contains(target)`;
- `!arenaRooms.Contains(target)`;
- ada layout `RoomKind.Arena`;
- `Progress.PlanNext().MiniBossSlot`.

Langkah tukar:
1. `Destroy(instances[target].gameObject)`. Illumination ikut hancur karena anaknya; hapus juga entri di `illuminations`.
2. Pilih arena dengan `Run.Random.Stream("arena").Next(arenas.Length)`, tanpa dicermin.
3. Panggil `StampRoom` dengan nama `"arena " + displayName`.
4. `arenaRooms.Add(target)`.

`Destroy` baru berlaku di akhir frame, jadi beri nama instance baru yang sama dan pastikan kode tidak mencari ruangan berdasarkan nama.

- [ ] **Step 1: Tulis test yang gagal.** Pakai helper `MakeDirector` yang sudah ada, ditambah `Def("arena_pelataran_anglo", RoomKind.Arena)`, kecuali di test 4.
  - `MiniBossSlotRoom_UsesArenaLayout`:
    - Panggil `Progress.MarkCleared()` 4 kali, lalu masuk ke ruang musuh terdekat (pola yang sama dengan test masuk ruang yang sudah ada).
    - `StringAssert.StartsWith("arena ", d.LayoutNameOf(d.Current))`.
  - `NormalRoom_KeepsItsLayout`: tanpa `MarkCleared`, masuk ruang musuh, lalu `StringAssert.DoesNotStartWith("arena ", ...)`.
  - `ArenaSwap_KeepsOpenSidesAndGates`:
    - Setelah tukar, `d.CurrentInstance.Gates.Count` sama dengan `d.Layout.Exits(d.Current).Count()`.
    - Setiap sisi exit punya `d.CurrentInstance.Gate(side) != null`.
  - `NoArenaLayouts_KeepsOriginalLayout`: tanpa definisi arena, `MarkCleared` 4 kali, masuk ruang musuh. Tidak ada error, dan nama layout tidak berawalan "arena ".
  - `MiniBossSlotRoom_SwapsOnlyOnce`:
    - Setelah tukar, simpan `var first = d.CurrentInstance`.
    - Panggil `Arrive` lagi untuk ruang yang sama lewat jalur yang dipakai test lain, misalnya `EnterRoom` dari ruang tetangga setelah memaksa keluar combat. Kalau itu terlalu rumit, panggil helper internal `RefreshArenaFor(room)` yang mengembalikan `false` kalau ruang sudah ada di `arenaRooms`.
    - `Assert.AreSame(first, d.CurrentInstance)`.
- [ ] **Step 2: Jalankan dan pastikan gagal.** Grup `FloorDirectorPlayModeTests`. Expected: kompilasi gagal karena `LayoutNameOf` belum ada.
- [ ] **Step 3: Implementasikan** `StampRoom`, aturan tukar, dan `LayoutNameOf`. `BuildFloor` memakai `StampRoom` tanpa mengubah perilakunya.
- [ ] **Step 4: Jalankan dan pastikan lolos.**
  - Grup `FloorDirectorPlayModeTests`, `MiniBossSpawnTests`, `RoomLightPlayModeTests`: semua PASS.
  - Test determinisme `LayoutNames` yang lama tetap PASS, karena penukaran baru terjadi saat pemain tiba.
- [ ] **Step 5: Commit** dengan pesan `feat: ruang slot mini boss dicetak ulang sebagai arena`. File yang di-add: FloorDirector.cs dan FloorDirectorPlayModeTests.cs.

### Task 4: Pasang di scene, cek di Play Mode, dokumentasi

**Files:**
- Modify (hasil menu): `Assets/Runecrypt/Scenes/M4_Lantai.unity` lewat "Runecrypt/M4a/Build Lantai", supaya daftar `layouts` di FloorDirector memuat arena.
- Modify: `Docs/GDD.md`:
  - bagian level dan ruangan: arena mini boss dan aturan celah 3 petak;
  - bagian boss: ruang boss mengikuti aturan yang sama.
- Modify: `Docs/specs/2026-12-06-arena-mini-boss-design.md`: status menjadi "disetujui 6 Des 2026".

- [ ] **Step 1: Bangun scene.**
  - Pastikan tidak ada scene yang belum disimpan, lalu jalankan `execute_menu_item("Runecrypt/M4a/Build Lantai")` dan `read_console(types=["error"])`.
  - Expected: 0 error, `git diff --stat` menunjukkan M4_Lantai.unity berubah.
  - Kalau builder ini menimpa wiring M4c (mini boss) di scene, jalankan juga "Runecrypt/M4c/Build Mini Boss" sesudahnya.
- [ ] **Step 2: Cek di Play Mode.**
  - Masuk Play Mode, lalu jalankan "Runecrypt/Debug/Ruangan/Ke Ruang Mini Boss 5". Ulangi sekali setelah jeda kalau tidak berpengaruh.
  - Ambil screenshot `manage_camera(screenshot, camera="Main Camera", output_folder="Temp/Shots")`.
  - Expected:
    - layout yang tampil salah satu dari tiga arena;
    - pintu menyambung;
    - obor menyala setelah ruang bersih;
    - Ossuarium bergerak dan menyeruduk tanpa tersangkut.
  - Ulangi untuk "Ke Ruang Mini Boss 10" (Pemungut, Anglo bisa dipadamkan). Hapus `Temp/Shots` sesudahnya.
- [ ] **Step 3: Jalankan suite penuh.**
  - `run_tests(mode="EditMode")`, lalu catat jumlah lolos dan gagal.
  - Expected: satu-satunya kegagalan adalah `OssuariumPlayModeTests.Prefab_ValuesMatchSpec`, milik spike mini boss yang belum diputuskan dan bukan bagian rencana ini. Laporkan dengan nama.
- [ ] **Step 4: Commit** dengan pesan `docs: arena mini boss di GDD; scene lantai memuat arena`. File yang di-add: M4_Lantai.unity, GDD.md, dan spec.
  - GDD.md juga berisi perubahan kredit SFX (§14) yang belum di-commit dan milik spike. Stage hanya hunk arena, misalnya dengan menyimpan patch hunk arena lalu `git apply --cached`, karena `git add -p` interaktif tidak tersedia.

# M4a Lantai dan HUD dasar: Rencana Implementasi

> **Untuk agen pelaksana:** WAJIB memakai sub-skill superpowers:executing-plans (Native, seperti M2–M3b) untuk mengerjakan rencana ini task demi task. Setiap langkah memakai checkbox (`- [ ]`).

**Tujuan:** Satu lantai makam dari seed (ruang awal, 10 ruang musuh, ruang harta, ruang boss) yang dijelajahi ruang demi ruang, dengan HUD dasar dan minimap.

**Arsitektur:**
- **Konten = data.** Ruangan adalah peta teks 30×17 (`TextAsset`) yang dibaca `RoomMap` di Core dan dicap ke Tilemap oleh `RoomStamper` saat run dimulai. Ruangan baru = file baru, tanpa kode baru.
- **Logika murni di `Runecrypt.Core`** dengan EditMode test: pembaca peta dan aturannya, generator lantai, jadwal kesulitan, model minimap.
- **Scene baru `M4_Lantai.unity`** dibangun builder `M4aFloorBuilder`. `M1_Prototype.unity` dan `ArenaDirector` dibiarkan untuk test lama; pickup relic/skill per ruangan hanya hilang dari scene baru.

**Teknologi:** Unity 6000.3.26f1, URP 17.3 2D (Tilemap, Light2D, ShadowCaster2D), uGUI (`com.unity.ugui` 2.0.0, sudah terpasang), Unity Test Framework, codeart2d untuk sprite HUD.

**Spec:** `Docs/specs/2026-12-01-m4a-lantai-dan-hud-design.md` (disetujui user 1 Des 2026). Pendukung: `reports/Desain ruangan dan lantai roguelite.md` (12 aturan tata letak, 10 arketipe, peta contoh Kapel Empat Pilar).

## Batasan Global
- **Tanpa paket baru, tanpa asset pack.** Sprite HUD lewat codeart2d (`ArtSource/codeart/`, `export_codeart.py`).
- **Angka dari spec dipakai persis:** ruangan 30×17; pintu atas/bawah x 14–15, kiri/kanan y 7–9 (baris teks 0 = atas, y dunia = 16 − baris); 10 ruang musuh; ruang harta kedua 10%; boss di ujung buntu terjauh, jarak ≥ 3; ruang musuh ke-1–3 = 2 gelombang, ke-4+ = 3; budget naik ±15% per ruangan; slot mini boss (ruang bersih ke-5 dan ke-10) budget ×1,5; batas 12 musuh hidup dan 8 per gelombang; peredupan ±0,3 dtk; banner ±1,5 dtk.
- **Semua acak dari seed:** stream `floor` (susunan, layout, cermin), `wave`, `spawn`, `relic`, `skill`. Tidak ada `UnityEngine.Random` baru.
- **Nilai yang bisa disetel adalah data** (field `[SerializeField]` atau `FloorSpec`), bukan konstanta.
- **Test `EnterPlayMode`:** di tingkat teratas method, objek di x ≥ 100, tunggu dengan `WaitUntilOrTimeout`. Jalankan dengan **charger tercolok** (mode baterai membuat test waktu gagal).
- **Komentar bahasa Indonesia, nama kode bahasa Inggris. Pesan commit satu kalimat, tanpa atribusi Claude.**
- **Gerbang selesai:** semua EditMode test lulus, console bersih, Build All dan Build Lantai dijalankan, 10 peta dikoreksi user, user sudah mencoba satu lantai penuh.

## Review Focus
1. **Pemain keluar saat musuh masih muncul.** Pintu terkunci pada frame yang sama pemain tiba di ruang yang belum bersih, sebelum gelombang pertama, dan tidak terbuka sampai `RoomDone` (Task 6: `Door_LocksOnArrivalBeforeFirstWave`).
2. **Kembali ke ruangan bersih.** Tidak ada gelombang baru, tidak ada `RoomEvents.Started`, guci yang pecah tetap pecah (Task 6: `ClearedRoom_ReentryIsQuiet`).
3. **Mati atau hit-stop saat layar meredup.** Peredupan memakai waktu tak berskala; mati di tengah peredupan tetap menampilkan layar tumbang dan R tetap berfungsi (Task 6: `Death_DuringFade_ShowsDeathScreen`).
4. **Seed yang menyulitkan generator.** Setiap seed menghasilkan lantai sah (atau cadangan) dan seed sama = lantai sama, termasuk layout dan cermin (Task 2 dan 3).
5. **Ruang harta.** Mengambil satu tumpuan melenyapkan yang lain; keluar-masuk tanpa mengambil membiarkan keduanya (Task 6: `Treasure_TakingOneRemovesOther`).

---

### Task 0: Persiapan
- [ ] Pastikan `feature/m3s2-efek-skill` sudah di-push user. Buat branch `feature/m4a-lantai` dari situ (CLAUDE.md: branch di checkout yang sama).
- [ ] Jalankan seluruh EditMode test dengan charger. Expected: **347/347 lulus**.

### Task 1: Peta ruangan (`RoomMap`) dan aturannya

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/Rooms/RoomMap.cs`, `RoomRules.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/RoomMapTests.cs`

**Interfaces (Produces):**
- `enum RoomCell { Wall, Floor, Door, Pillar, Tombstone, Sarcophagus, Brazier, Urn, FrostPuddle, IceCrystal, LightningPillar, Spawn }`
  Legenda: `#` Wall, `.` Floor, `D` Door, `P` Pillar, `n` Tombstone, `X` Sarcophagus (sel kiri dari benda 2×1; sel kanan ditulis `x`), `A` Brazier, `u` Urn, `~` FrostPuddle, `K` IceCrystal, `T` LightningPillar, `S` Spawn. `Spawn`, `Brazier`, `Urn`, `FrostPuddle` berdiri di atas lantai.
- `enum DoorSide { Up, Down, Left, Right }`
- `class RoomMap`: `const int Width = 30, Height = 17`; `static RoomMap Parse(string text)` (melempar `FormatException` dengan nomor baris kalau ukuran atau karakter salah); `RoomCell this[int x, int y]` (y dunia: 0 = bawah); `RoomMap Mirror(bool flipX, bool flipY)`; `IReadOnlyList<Vector2Int> Spawns`; `IReadOnlyList<Vector2Int> DoorCells(DoorSide side)`; `bool IsWalkable(int x, int y)` (true untuk Floor, Door, Spawn, FrostPuddle; Brazier, Urn, dan benda lain dianggap padat).
- `static class RoomRules`: `List<string> Validate(RoomMap map, bool requireSpawns)` mengembalikan daftar pelanggaran (kosong = sah).

- [ ] **Step 1: Test gagal** di `RoomMapTests`:
  - `Parse_RejectsWrongSize` (29 kolom → `FormatException`).
  - `Parse_RowZeroIsTop` (karakter di baris 0 kolom 3 = `map[3, 16]`).
  - `Mirror_KeepsDoorsInPlace`: untuk peta contoh Kapel (salin dari laporan), `DoorCells(Up)` = {(14,16),(15,16)} sebelum dan sesudah `Mirror(true,true)`.
  - `Validate_KapelIsValid_InAllMirrors` (4 kombinasi → daftar kosong).
  - `Validate_FlagsUnreachableSpawn` (spawn dikelilingi `P` → pesan memuat "spawn").
  - `Validate_FlagsBlockedDoorZone` (pilar di jarak 2 dari pintu → pesan memuat "pintu").
  - `Validate_FlagsSpawnNearDoor` (spawn di jarak 5 dari pintu kiri → pesan).
- [ ] **Step 2:** Jalankan `RoomMapTests`. Expected: gagal karena tipe belum ada.
- [ ] **Step 3: Implementasi.** Aturan `Validate` (spec §6.3, laporan aturan 1–5, 8, 11):
  - Ukuran 30×17, tembok utuh di tepi kecuali slot pintu; slot pintu tepat di x 14–15 (atas/bawah) dan y 7–9 (kiri/kanan) dan semuanya `D`.
  - Flood fill dari setiap pintu menjangkau semua sel berjalan, termasuk semua `S`.
  - Zona pintu: tidak ada sel padat, benda elemen, atau `S` dalam jarak Euclid < 3,5 dari tengah tiap pintu.
  - `S`: kalau `requireSpawns`, 6–10 titik, masing-masing ≥ 6 tile dari tengah setiap pintu.
  - Penghalang padat (`P`, `X/x`, `n`, `#` bagian dalam yang bukan pengisi sudut) 8–15% dari 420 sel area main kalau `requireSpawns`. Tembok dalam yang menempel ke tembok tepi dihitung sebagai bentuk ruangan, bukan penghalang.
  - `T` paling banyak 1, kecuali nama file diawali `sulit_lingkar` (dicek di Task 4, bukan di sini).
- [ ] **Step 4:** Jalankan `RoomMapTests`. Expected: lulus.
- [ ] **Step 5: Commit** `feat: peta ruangan dari teks dan aturan tata letak`.

### Task 2: Generator lantai

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/Rooms/FloorGenerator.cs`, `FloorLayout.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/FloorGeneratorTests.cs`

**Interfaces (Produces):**
- `enum RoomKind { Start, Enemy, Treasure, Boss }`
- `[Serializable] class FloorSpec { int gridSize = 7; int enemyRooms = 10; float secondTreasureChance = 0.1f; int minBossDistance = 3; int maxAttempts = 200; }`
- `class FloorRoom { Vector2Int Cell; RoomKind Kind; int Distance; }`
- `class FloorLayout { IReadOnlyList<FloorRoom> Rooms; FloorRoom Start; FloorRoom Boss; bool AreNeighbors(FloorRoom a, FloorRoom b); IEnumerable<(DoorSide side, FloorRoom other)> Exits(FloorRoom r); bool IsFallback; }`
- `static FloorLayout FloorGenerator.Generate(System.Random rng, FloorSpec spec)`

- [ ] **Step 1: Test gagal:**
  - `Generate_1000Seeds_AllValid`: untuk seed 0–999 (`new System.Random(seed)`): jumlah ruang = 1 + 10 + harta (1 atau 2) + 1; semua terhubung dari Start (BFS); Boss punya tepat 1 tetangga dan `Distance` Boss = maksimum dan ≥ 3; setiap Treasure punya tepat 1 tetangga; tidak ada sel di luar grid.
  - `Generate_SameSeed_SameLayout` (bandingkan sel dan jenis).
  - `Generate_SecondTreasure_Near10Percent`: dari 1000 seed, jumlah lantai dengan 2 ruang harta di antara 50 dan 150.
  - `Generate_FallbackWhenSpecImpossible`: `enemyRooms = 60` di grid 7 → `IsFallback` true dan lantai cadangan tetap lolos pemeriksaan test pertama (dengan `enemyRooms` cadangan = 10).
- [ ] **Step 2:** Jalankan. Expected: gagal (tipe belum ada).
- [ ] **Step 3: Implementasi** (laporan bagian Generator, ala Isaac):
  1. Start di tengah grid. Antrean BFS dari Start; untuk tiap sel yang diambil, coba 4 tetangga dalam urutan acak: lewati kalau di luar grid, sudah terisi, punya > 1 tetangga terisi, total sudah cukup, atau `rng.NextDouble() < 0.5`.
  2. Target sel = 1 + `enemyRooms` + 1 (harta) + (harta kedua? undi sekali di awal percobaan) + 1 (boss).
  3. Validasi: jumlah tepat, ujung buntu (selain Start) ≥ jumlah ruang khusus. Boss = ujung buntu dengan `Distance` terbesar (seri: urutan ditemukan pertama), harus ≥ `minBossDistance`. Harta = ujung buntu lain secara acak. Sisanya Enemy.
  4. Gagal → percobaan berikutnya dengan rng yang sama (undian berlanjut). Setelah `maxAttempts`, kembalikan lantai cadangan konstan buatan tangan (13 ruang, 1 harta) dengan `IsFallback = true`.
- [ ] **Step 4:** Jalankan. Expected: lulus. Catat di commit berapa seed dari 1000 yang memakai cadangan (harus 0; kalau > 0, perbesar peluang tumbuh dan ledger).
- [ ] **Step 5: Commit** `feat: generator lantai ala Isaac dari seed`.

### Task 3: Jadwal lantai (kesulitan, slot mini boss, pemilihan layout)

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/Rooms/FloorProgress.cs`, `LayoutBag.cs`
- Modify: `Assets/Runecrypt/Scripts/Core/WaveSchedule.cs` (konstruktor ukuran gelombang per ruangan)
- Test: `Assets/Runecrypt/Tests/EditMode/FloorProgressTests.cs`

**Interfaces (Produces):**
- `class RoomPlan { int Waves; bool MiniBossSlot; int WaveSize(int waveInRoom); }`
- `class FloorProgress`: `FloorProgress(int enemyRooms = 10, float growth = 0.15f, float miniBossMultiplier = 1.5f, int maxPerWave = 8)`; `int Cleared`; `RoomPlan PlanNext()` (rencana ruang musuh yang akan dibersihkan berikutnya); `void MarkCleared()`; `bool BossUnlocked => Cleared >= enemyRooms`; `int RoomNumber => Cleared + 1` (untuk HUD "Ruang n/10", maksimum 10).
- Ukuran gelombang: `min(maxPerWave, round((2 + waveInRoom) * (1 + growth)^Cleared * (MiniBossSlot ? miniBossMultiplier : 1)))`. Ruang ke-1 → 3, 4.
- `enum RoomTier { Easy, Medium, Hard }`; `class LayoutBag<T>`: `LayoutBag(IList<(T item, RoomTier tier)> items, System.Random rng)`; `T Next(int roomNumber, out bool flipX, out bool flipY)` — tanpa pengulangan sampai semua terpakai lalu diisi ulang; untuk `roomNumber` > 5 bobot Hard ×2, ≤ 3 bobot Hard ×0,5 (keputusan Claude, disetel saat playtest).
- `WaveSchedule(int wavesPerRoom, ..., Func<int,int> waveSizeInRoom)`: kalau diberi, `NextWaveSize` memakai fungsi itu (argumen = gelombang ke-n dalam ruangan, mulai 1). Konstruktor lama tetap bekerja (test lama tidak berubah).

- [ ] **Step 1: Test gagal:**
  - `Plan_WavesByRoom`: ruang 1–3 → `Waves` 2, ruang 4–10 → 3.
  - `Plan_MiniBossSlots_At5And10`: `MiniBossSlot` true hanya saat `Cleared` = 4 dan 9.
  - `Plan_FirstRoomSizes` → `WaveSize(1)` = 3, `WaveSize(2)` = 4.
  - `Plan_SizeCappedAt8` (ruang 10, gelombang 3).
  - `Boss_UnlocksAfter10`.
  - `Bag_NoRepeatUntilExhausted` (10 item, 10 panggilan → 10 berbeda) dan `Bag_SameSeedSameSequence` (termasuk flip).
  - `WaveSchedule_CustomSize_UsedPerRoom`.
- [ ] **Step 2:** Jalankan. Expected: gagal.
- [ ] **Step 3: Implementasi** sesuai Interfaces.
- [ ] **Step 4:** Jalankan `FloorProgressTests` dan test WaveSchedule lama. Expected: lulus.
- [ ] **Step 5: Commit** `feat: jadwal lantai dengan slot mini boss dan kantong layout`.

### Task 4: Tiga peta pertama dan definisi layout

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/Rooms/RoomLayoutDefinition.cs` (ScriptableObject: `TextAsset map; RoomTier tier; RoomKind kind; string displayName`)
- Create: `Assets/Runecrypt/Data/Rooms/Maps/mudah_kapel_empat_pilar.txt`, `mudah_galeri_nisan.txt`, `sedang_ruang_terbelah.txt`, `khusus_awal.txt`, `khusus_harta.txt`, `khusus_boss.txt`
- Test: `Assets/Runecrypt/Tests/EditMode/RoomContentTests.cs`

- [ ] **Step 1: Test gagal** `AllMaps_ValidInAllMirrors`: setiap `.txt` di `Data/Rooms/Maps` lolos `RoomRules.Validate` di 4 cermin; `requireSpawns` true kecuali `khusus_awal` dan `khusus_harta`. `Tiang` > 1 hanya diizinkan untuk file `sulit_lingkar_tiang.txt`. Setiap ruang musuh punya 1–2 `u` (spec §6.9).
- [ ] **Step 2:** Jalankan. Expected: gagal (folder kosong).
- [ ] **Step 3:** Tulis peta. Kapel Empat Pilar = peta laporan ditambah 2 `u`. Galeri Nisan dan Ruang Terbelah mengikuti tabel arketipe di laporan. Ruang awal: kosong dengan 1 Anglo di tengah. Ruang harta: tanpa `S`, dua Anglo (`A`) mengapit bagian tengah; kedua tumpuan dipasang kode di tile (12,8) dan (17,8), jadi sel itu harus `.`. Ruang boss: arena terbuka dengan 4 pilar sudut dan 8 `S`.
- [ ] **Step 4:** Jalankan. Expected: lulus.
- [ ] **Step 5: Commit** `feat: tiga peta ruang musuh pertama dan ruang khusus`.

### Task 5: Pengecap ruangan dan menu pratinjau

**Files:**
- Create: `Assets/Runecrypt/Scripts/Game/Rooms/RoomPalette.cs` (ScriptableObject: tile lantai berbobot, tile tembok, tile pilar, prefab per `RoomCell`: Tombstone, Sarcophagus, Brazier, AshUrn, FrostPuddle, IceCrystal, LightningPillar; prefab `DoorGate`)
- Create: `Assets/Runecrypt/Scripts/Game/Rooms/RoomStamper.cs`, `RoomInstance.cs`, `DoorGate.cs`
- Create: `Assets/Runecrypt/Editor/RoomPreviewMenu.cs` (menu `Runecrypt/Ruangan/Pratinjau`: cap `TextAsset` yang sedang dipilih ke objek `RoomPreview` di scene aktif, ganti yang lama)
- Test: `Assets/Runecrypt/Tests/EditMode/RoomStamperPlayModeTests.cs`

**Interfaces (Produces):**
- `static RoomInstance RoomStamper.Stamp(RoomMap map, RoomPalette palette, Vector2Int originTile, Transform parent, string name)`: membuat `Grid` dengan Tilemap `Floor` (order −10) dan `Walls` (padat: `TilemapCollider2D` + `CompositeCollider2D` + ShadowCaster2D seperti `M1Builder.MakeSolidTilemap`); pilar: tile di `Walls` plus satu objek `PillarBody` per gugus 4-terhubung (`BoxCollider2D` per sel, `ShadowCaster2D`) mengikuti pola `M1Builder` baris 114–121; prop di tengah sel; spawn sebagai Transform anak `Spawns`; satu `DoorGate` per sisi yang dikirim lewat `openSides`.
- Overload: `Stamp(..., IReadOnlyCollection<DoorSide> openSides)`; sisi lain diisi tile tembok.
- `class RoomInstance : MonoBehaviour { Rect WorldRect; IReadOnlyList<Transform> Spawns; DoorGate Gate(DoorSide side); void SetLive(bool live); }` — `SetLive(false)` menonaktifkan anak (cahaya, collider, prop) tetapi tidak menghancurkan.
- `class DoorGate : MonoBehaviour { DoorSide Side; bool Locked { get; set; } event Action<DoorGate> PlayerExited; }` — terkunci: collider padat dan sprite jeruji sementara (tile tembok gelap) aktif; terbuka: trigger di sisi luar pintu memicu `PlayerExited`.

- [ ] **Step 1: Test gagal** (`EnterPlayMode`, cap Kapel di tile (200, 0)):
  - `Stamp_PillarBlocksAndCastsShadow` (`Physics2D.OverlapPoint` di pusat pilar mengenai collider; ada `ShadowCaster2D`).
  - `Stamp_ClosedSidesAreWalls` (hanya `Up` terbuka → titik tengah pintu kiri padat).
  - `Stamp_SpawnCountMatchesMap`.
  - `Gate_LockedBlocksPlayer` (pemain didorong ke pintu terkunci tidak lewat).
- [ ] **Step 2:** Jalankan. Expected: gagal.
- [ ] **Step 3:** Implementasi. Tile dan sprite diambil dari aset kit M2.5 lewat `RoomPalette`, yang diisi builder di Task 8; test membuat palette sementara dengan tile buatan.
- [ ] **Step 4:** Jalankan. Expected: lulus. Pakai menu pratinjau pada `mudah_kapel_empat_pilar.txt` dan ambil screenshot Scene view untuk dilihat user.
- [ ] **Step 5: Commit** `feat: pengecap ruangan dari peta teks dan menu pratinjau`.

### Task 6: Pengatur lantai (`FloorDirector`)

**Files:**
- Create: `Assets/Runecrypt/Scripts/Game/Rooms/FloorDirector.cs`, `ScreenFade.cs`, `TreasurePair.cs`
- Modify: `Assets/Runecrypt/Scripts/Game/CameraFollow.cs` (tambah `public void SetRoom(Rect room, bool snap)`)
- Test: `Assets/Runecrypt/Tests/EditMode/FloorDirectorPlayModeTests.cs`

**Interfaces:**
- Consumes: Task 1–5.
- Produces: `FloorDirector` (field: `FloorSpec spec`, `RoomLayoutDefinition[] layouts`, `RoomPalette palette`, daftar `Enemy` seperti `ArenaDirector`, pool relic/skill, prefab `RelicPickup` dan `SkillPickup`, `debugSeed`); properti untuk HUD dan test: `FloorLayout Layout`, `FloorRoom Current`, `IReadOnlyCollection<FloorRoom> Visited`, `FloorProgress Progress`, `int WaveInRoom`, `int WavesInRoom`; event `Action<int,int> WaveStarted` (gelombang ke-n dari total), `Action<FloorRoom> RoomEntered`, `Action FloorCompleted`.
- `ScreenFade`: `IEnumerator FadeOutIn(float seconds, Action atMidpoint)` dengan `Time.unscaledDeltaTime`; overlay hitam penuh layar di Canvas HUD.
- `TreasurePair`: memegang dua pickup; saat salah satu hilang (diambil), hancurkan yang lain.

Perilaku (spec §6.1, §6.4–6.6, §6.9):
- `Awake`: seed seperti `ArenaDirector` (termasuk `debugSeed`), `Generate(Run.Random.Stream("floor"), spec)`, pilih layout lewat `LayoutBag` (stream `floor`) untuk setiap ruang Enemy menurut urutan BFS, cap semua ruangan di origin `cell × (30,17)`, lalu `SetLive(false)` semua kecuali Start.
- Masuk ruangan (dari `DoorGate.PlayerExited`): `ScreenFade.FadeOutIn(0.3f, …)`; di titik tengah: nonaktifkan ruangan lama, aktifkan yang baru, pindahkan pemain 2 tile ke dalam pintu seberang, `CameraFollow.SetRoom(rect, snap: true)`. Ruang Enemy belum bersih: semua gate dikunci pada titik tengah itu, `RoomEvents.RaiseStarted()`, gelombang pertama 1 dtk setelah peredupan selesai. Ruang bersih: tidak terjadi apa-apa lagi.
- Gelombang: `WaveSchedule(plan.Waves, nextWaveAtAlive 4, maxAlive 12, maxPerWave 8, plan.WaveSize)`; susunan jenis dari `SpawnBudget.Compose` (stream `wave`); titik spawn dari `RoomInstance.Spawns` yang ≥ 5 tile dari pemain, diacak dengan stream `spawn`, utamakan separuh ruangan yang berlawanan dengan pemain; munculnya memakai fade seperti `ArenaDirector.SpawnAfterFade`. `WaveStarted` dipicu tiap gelombang.
- Ruang bersih (`RoomDone`): buka semua gate, kecuali gate menuju ruang Boss selama `!Progress.BossUnlocked`; `Progress.MarkCleared()`.
- Ruang Treasure: saat pertama masuk, buat `RelicPickup` (relic belum dimiliki, stream `relic`) di tile (12,8) dan `SkillPickup` (stream `skill`) di (17,8) di bawah satu `TreasurePair`.
- Ruang Boss (M4a): satu gelombang penutup dengan ukuran `WaveSize` ruang ke-10 ×1,5, lalu `FloorCompleted` → layar "Lantai selesai. Tekan R untuk run baru".
- Mati: sama dengan `ArenaDirector` (timeScale 0, R memuat ulang scene).

- [ ] **Step 1: Test gagal** (scene kosong, lantai kecil lewat `FloorSpec { enemyRooms = 2 }` dan `debugSeed` tetap):
  - `Door_LocksOnArrivalBeforeFirstWave`, `RoomDone_UnlocksDoors`, `ClearedRoom_ReentryIsQuiet` (tidak ada `WaveStarted`, tidak ada `RoomEvents.Started`).
  - `BossDoor_LockedUntilAllEnemyRoomsCleared`.
  - `Treasure_TakingOneRemovesOther` dan `Treasure_LeaveAndReturn_BothStay`.
  - `Death_DuringFade_ShowsDeathScreen` (bunuh pemain di tengah peredupan; flag tumbang aktif dan overlay pudar selesai).
  - `OnlyCurrentRoomLive` (lampu ruangan lain nonaktif).
  - `SameSeed_SameFloorAndLayouts`.
- [ ] **Step 2:** Jalankan. Expected: gagal.
- [ ] **Step 3:** Implementasi.
- [ ] **Step 4:** Jalankan `FloorDirectorPlayModeTests`, lalu seluruh suite. Expected: lulus.
- [ ] **Step 5: Commit** `feat: pengatur lantai dengan pintu terkunci, ruang harta, dan ruang boss sementara`.

### Task 7: HUD dasar dan minimap

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/Rooms/MinimapModel.cs`
- Create: `Assets/Runecrypt/Scripts/Game/UI/HudView.cs`, `HeartsView.cs`, `SkillSlotView.cs`, `MinimapView.cs`, `WaveBanner.cs`
- Create: `ArtSource/codeart/hud_*.json` (hati penuh/setengah/kosong 16×16, bingkai slot skill 24×24) lalu ekspor lewat `export_codeart.py` ke `Assets/Runecrypt/Art/UI/`
- Test: `Assets/Runecrypt/Tests/EditMode/MinimapModelTests.cs`, `HudPlayModeTests.cs`

**Interfaces:**
- `enum MapCellState { Hidden, Seen, Visited, Current }`; `MinimapModel(FloorLayout layout)`: `void Enter(FloorRoom r)`; `MapCellState StateOf(FloorRoom r)` (tetangga ruangan yang dikunjungi = `Seen`); `bool ShowKind(FloorRoom r)` (ikon harta/boss hanya saat `Seen` atau lebih).
- HUD (spec §6.7, mockup opsi A): Canvas Screen Space Overlay, skala menurut 320×180 referensi (`CanvasScaler` Scale With Screen Size).
  - Hati kiri atas: `ceil(Health.Max / 2)` hati, 2 HP per hati, setengah hati untuk HP ganjil.
  - "Ruang n/10" di bawah hati dari `Progress.RoomNumber`.
  - Banner "GELOMBANG n" + "dari m" di tengah atas, muncul pada `WaveStarted`, terlihat 1,5 dtk lalu memudar (waktu tak berskala).
  - Slot Q dan E kiri bawah: ikon `SkillDefinition.icon`, huruf tombol, nama di bawah, `Image` gelap dengan `fillAmount = Remaining / cooldown`; slot kosong tampil bingkai saja; petunjuk tukar "Tukar dengan X: Q atau E" saat `SkillUnderfoot` dan slot penuh.
  - Minimap kanan atas: satu `Image` per ruangan, warna dari palet GDD (kuning `#FFCC66` saat ini, ungu `#544280` dikunjungi, garis putus-putus = `Seen`, bingkai emas harta, bingkai merah boss).
  - Seed kecil kanan bawah. FPS hanya di `Debug.isDebugBuild`.
- [ ] **Step 1: Test gagal:** `Minimap_NeighborsOfVisitedAreSeen`, `Minimap_HiddenRoomsHideKind`, `Hud_HeartsMatchHealth` (HP 5 dari 6 → 2 penuh + 1 setengah), `Hud_BannerShowsOnWaveStart`, `Hud_SkillCooldownFill`.
- [ ] **Step 2:** Jalankan. Expected: gagal.
- [ ] **Step 3:** Implementasi dan sprite (skill codeart2d).
- [ ] **Step 4:** Jalankan. Expected: lulus.
- [ ] **Step 5: Commit** `feat: HUD dasar dan minimap`.

### Task 8: Builder scene `M4_Lantai`

**Files:**
- Create: `Assets/Runecrypt/Editor/M4aFloorBuilder.cs` (menu `Runecrypt/M4a/Build Lantai`)
- Test: `Assets/Runecrypt/Tests/EditMode/M4aSceneTests.cs`

Isi builder: buat `RoomPalette.asset` dari tile dan prefab kit makam yang sudah ada (tile lantai berbobot `M25CryptBuilder.FloorWeights`, Tombstone, Sarcophagus, Brazier, AshUrn, FrostPuddle, IceCrystal, LightningPillar); buat `RoomLayoutDefinition` untuk setiap file di `Data/Rooms/Maps` (tier dan jenis dari awalan nama file); buat scene `Assets/Runecrypt/Scenes/M4_Lantai.unity` berisi Player, rig kamera, Global Light 2D, layanan yang dibangun `M1JuiceBuilder.BuildSceneServices()` dan `M3bContentBuilder.BuildRoomFlash()`, `FloorDirector` (musuh: Tulang Penjaga, Pelita Sesat, Biarawan Beku, Jubah Guntur; pool relic dan skill sama dengan arena), dan Canvas HUD; tambahkan scene ke Build Settings di urutan 0 (arena M1 tetap ada di urutan 1). Builder ini dipanggil juga dari akhir `Build All`.
- [ ] **Step 1: Test gagal** `Scene_HasWiredFloorDirector` (layout ≥ 3, palette, musuh 4 jenis, pool relic dan skill terisi), `Scene_IsFirstInBuild`, `Palette_HasPrefabForEveryPropCell`.
- [ ] **Step 2–4:** Jalankan gagal, implementasi, jalankan Build Lantai, lalu test. Expected: lulus, console bersih.
- [ ] **Step 5:** Main satu lantai sampai "Lantai selesai" di Play mode (charger tercolok), screenshot minimap dan HUD untuk user.
- [ ] **Step 6: Commit** `feat: scene M4_Lantai dari builder`.

### Task 9: Tujuh peta sisanya dan koreksi user
- [ ] Tulis `mudah_ladang_kristal`, `sedang_kolam_beku`, `sedang_sudut_runtuh`, `sedang_pulau_terang`, `sulit_salib_makam`, `sulit_sarkofagus_terjaga`, `sulit_lingkar_tiang` sesuai tabel arketipe laporan; jalankan `RoomContentTests` sampai lulus.
- [ ] Pratinjau tiap peta lewat menu dan kirim screenshot ke user. **Berhenti dan tunggu koreksi user** (spec §6.3). Terapkan koreksi di file teks, jalankan ulang test.
- [ ] **Commit** `feat: sepuluh peta ruang musuh setelah koreksi user`.

### Task 10: Dokumen
- [ ] GDD (`superpowers:brainstorming` tidak perlu, perubahan sudah disetujui lewat spec): §9.1 aturan penghalang dibalik, 10 ruang musuh, minimap, peta teks; §8.2 HUD opsi A; §4.3 hadiah hanya di ruang harta; §6.2 kesulitan dari ruang bersih; §6 mini boss ke-5 Ossuarium Hidup dan ke-10 Pemungut Sumbu (rincian di M4c); baris versi baru.
- [ ] Roadmap: pecah baris M4 menjadi M4a (selesai), M4c Mini boss, M4b Progres; minimap pindah dari M5 ke M4a.
- [ ] CLAUDE.md (skill `context-engineering`): durasi run 20 menit per lantai, bukan 6–8 menit.
- [ ] **Commit** `docs: GDD dan roadmap untuk M4a`.

### Task 11: Verifikasi akhir
- [ ] `Runecrypt/M1/Build All`, lalu seluruh EditMode test dengan charger. Expected: semua lulus, console bersih. Hanya scene dan aset M4a yang berubah.
- [ ] Review seluruh branch (executing-plans, tinjauan akhir), perbaiki temuan Critical/Important dengan test merah-hijau.
- [ ] Minta user memainkan satu lantai penuh dan mencatat hasilnya di GDD §13.

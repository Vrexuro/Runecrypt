# Ruangan Terang Setelah Bersih: Rencana Implementasi

> **Untuk agen pelaksana:** WAJIB memakai sub-skill superpowers:executing-plans (Native) atau superpowers:subagent-driven-development. Setiap langkah memakai checkbox (`- [ ]`).

**Tujuan:** Setelah ruang musuh bersih, bara roh penjaga terbang dari tempat musuh tumbang ke 4 obor padam di tembok atas, obor menyala bergiliran, lampu ruangan menghangat, lalu satu baris tulisan sang guru muncul; semuanya tetap saat pemain kembali.

**Arsitektur:** Pendekatan A spec §4. Logika murni (posisi obor, baris naskah) di Core dengan EditMode test. Satu komponen `RoomIllumination` dipasang FloorDirector sebagai anak ruang musuh: memegang obor, lampu ruangan, cahaya aturan, dan tulisan, sehingga `RoomInstance.SetLive` otomatis mematikan dan menyalakannya kembali. Naskah berupa aset data.

**Teknologi:** Unity 6000.3.26f1, URP 2D Light2D, uGUI (helper `WorldCanvas`), Python + Pillow untuk sprite, Python + numpy untuk SFX.

**Spec:** `Docs/specs/2026-12-03-ruangan-terang-design.md` (disetujui user 3 Des 2026). Riset: `reports/Ruangan terang setelah bersih.md`.

## Batasan Global
- Tanpa paket baru. Sprite lewat `ArtSource/scripts/make_crypt_kit.py`, SFX lewat `ArtSource/scripts/make_sfx_pickup.py` (diperluas), palet GDD §7.1, #E0474C tidak dipakai.
- Angka spec §5.4: jeda 0,6 dtk; bara naik 0,3 dtk; bara berangkat bergiliran tiap 0,25 dtk, terbang 0,6 dtk; lampu ruangan naik 1,2 dtk; tulisan muncul 1 dtk. Obor x = 4, 9, 20, 25 di baris tembok atas (y = 16). Lampu ruangan intensitas 0,35, tanpa bayangan.
- Hanya ruang **musuh** (termasuk mini boss). Ruang awal, harta, dan boss tanpa obor. Kedalaman > 1: obor dan lampu tanpa tulisan.
- Waktu berskala untuk urutan (hit-stop dan panel slot ikut menahannya). Pintu dan pemain tidak dikunci. Tanpa guncangan layar.
- Test `EnterPlayMode` di tingkat teratas, objek di x ≥ 100 (kecuali test FloorDirector yang memakai helper `Make`), charger tercolok.
- Komentar Indonesia, nama kode Inggris, commit satu kalimat tanpa atribusi Claude.

## Review Focus
1. **Ruangan bersih yang tidak aktif tidak boleh membuat ruangan lain terang.** `LightField.IsLit` mengembalikan true untuk titik mana pun bila ada sumber berradius tak terhingga yang menyala; cahaya aturan ruangan harus mati saat ruangannya nonaktif (Task 3: `RuleLight_OffWhenRoomInactive`).
2. **Keluar ruangan di tengah urutan lalu kembali:** ruangan sudah terang penuh, tulisan sama (Task 4: `LeaveMidSequence_ReturnFullyLit`).
3. **Ruang mini boss ke-5 dan ke-10** mendapat baris 5 dan 10, karena baris dipilih dari hitungan ruangan bersih, bukan dari urutan gelombang (Task 4: `ClearedRoom_ShowsLineForClearCount`).
4. **Peta dengan tembok atas menjorok** (`sulit_salib_makam`, `sedang_sudut_runtuh` tanpa cermin vertikal): obor tidak melayang di atas tembok padat dan tidak menimpa pintu (Task 1: `Slots_ShiftAwayFromOverhang`).
5. **Musuh tumbang di luar gelombang** (misalnya Mimik) tidak menjadi titik asal bara dan tidak menggeser hitungan (Task 4: `Embers_OnlyFromWaveEnemies`).

---

### Task 1: Posisi obor dan baris naskah (Core)
**Files:** Create `Assets/Runecrypt/Scripts/Core/Rooms/TorchSlots.cs`, `Assets/Runecrypt/Scripts/Core/WallScript.cs`; Test `Assets/Runecrypt/Tests/EditMode/RoomLightLogicTests.cs`.
**Produces:**
- `static IReadOnlyList<Vector2Int> TorchSlots.Pick(RoomMap map)` — maksimal 4 sel di baris y = 16. Sel layak: `map[x,16] == Wall`, `map[x,15]` bukan `Wall`/`Pillar`, dan x tidak di 13–16 (celah pintu atas dan sel di sampingnya). Untuk tiap x pilihan {4, 9, 20, 25} ambil sel layak terdekat dalam jarak ≤ 3 (seri: kiri dulu) yang belum terpakai; bila tidak ada, lewati.
- `[CreateAssetMenu] class WallScript : ScriptableObject { [TextArea] public string[] lines; public string Line(int clearedCount) }` — `clearedCount` 1-based; di luar rentang atau `lines` kosong → `null`.
- [ ] Test: `Slots_DefaultRoomGetsFourAtPreferredX` (peta Kapel dari `RoomMapTests.Kapel` → x 4, 9, 20, 25), `Slots_SkipDoorGap` (tak ada x 13–16), `Slots_ShiftAwayFromOverhang` (peta buatan dengan `map[4,15] == Wall` → sel x 4 diganti tetangga layak terdekat, tetap 4 obor), `Slots_OnlyAboveFloor` (setiap hasil punya sel di bawahnya bukan Wall/Pillar), `Script_LineForClearCount` (1 → lines[0], 10 → lines[9]), `Script_OutOfRangeIsNull` (0, 11, dan lines kosong → null).
- [ ] RED (tipe belum ada) → implementasi → GREEN → commit `feat: posisi obor dinding dan naskah tulisan sebagai data`.

### Task 2: Sprite obor menyala, prefab obor, dan bara roh
**Files:** Modify `ArtSource/scripts/make_crypt_kit.py` (tambah `wall_torch_lit_0..2`: obor hangus yang sama dengan lidah api 3 frame jingga→kuning→putih hangat; perbarui assert jumlah sprite 28 → 31); Create `Assets/Runecrypt/Scripts/Game/Rooms/WallTorch.cs`, `Assets/Runecrypt/Scripts/Game/Rooms/EmberSpirit.cs`; Modify `Assets/Runecrypt/Editor/M25CryptBuilder.cs` (prefab `WallTorch` dan `EmberSpirit`); Test `Assets/Runecrypt/Tests/EditMode/RoomLightPlayModeTests.cs` (berkas baru, dipakai lagi di Task 3).
**Produces:**
- `class WallTorch : MonoBehaviour { public bool Lit { get; } public void Ignite(); public void SetLitInstant(); }` — padam: sprite `wall_torch_dead`, Light2D kecil mati. `Ignite()`: sprite menyala + `SpriteFlipbook` 3 frame (8 fps), Light2D hangat radius 2 intensitas 0,8 menyala, kilatan singkat, memutar profil `TorchIgnite`. `SetLitInstant()`: sama tanpa kilatan dan bunyi.
- `class EmberSpirit : MonoBehaviour { public void Fly(Vector2 from, Vector2 to, float rise, float flight, System.Action onArrive) }` — naik 0,5 tile selama `rise`, lalu kurva Bezier kuadrat ke `to` selama `flight`, memanggil `onArrive` lalu hancur. Sprite memakai `ember_pickup_0` (unlit) + jejak partikel kecil.
- [ ] Test: `Torch_StartsDark` (prefab: `Lit == false`, Light2D nonaktif), `Torch_IgniteLightsUp` (setelah `Ignite()`: `Lit`, Light2D aktif, sprite bukan `wall_torch_dead`), `Ember_ArrivesAfterRiseAndFlight` (`Fly(a, b, 0.3, 0.6, cb)`: belum tiba di 0,5 dtk, tiba ±0,9 dtk, posisi akhir ≈ b, objek hancur).
- [ ] RED → script sprite dijalankan → implementasi + builder → Build All → GREEN → commit `feat: obor dinding menyala dan bara roh penjaga`.

### Task 3: RoomIllumination (urutan, lampu ruangan, cahaya aturan, tulisan)
**Files:** Create `Assets/Runecrypt/Scripts/Game/Rooms/RoomIllumination.cs`; Test `RoomLightPlayModeTests.cs`.
**Consumes:** `WallTorch`, `EmberSpirit` (Task 2), `WorldCanvas.AddText` yang sudah ada.
**Produces:**
- `static RoomIllumination RoomIllumination.Attach(RoomInstance room, WallTorch torchPrefab, EmberSpirit emberPrefab, IReadOnlyList<Vector2Int> slots)` — membuat anak langsung `Illumination` di root ruangan (supaya `SetLive` mematikannya) berisi obor di `room.CellCenter(slot)`, Light2D Point di tengah ruangan (outer 18, inner 12, intensitas 0, warna #FFCC66 redup, bayangan mati), dan label tulisan (world canvas, tengah atas di sel y = 15, #FFCC66 dengan `Outline` #1A1420, alpha 0).
- `public void Begin(IReadOnlyList<Vector2> fallenAt, string line)` — urutan spec §5.4. Bara ke obor ke-i berangkat dari `fallenAt[(n-1-i) % n]` (yang terakhir tumbang lebih dulu), atau tengah ruangan bila kosong. Setelah obor terakhir menyala: lampu 0→0,35 dalam 1,2 dtk; cahaya aturan menyala saat lampu penuh; lalu tulisan alpha 0→1 dalam 1 dtk (dilewati bila `line` null). Memutar profil `RoomLit` saat lampu penuh.
- `public void Complete()` — semua langsung ke keadaan akhir. Dipanggil sendiri di `OnDisable` bila urutan sedang berjalan.
- `public bool Done { get; }`, `public string Line { get; }`, `public float LightIntensity { get; }`, `public int LitTorches { get; }`.
- Cahaya aturan: `ILightSource` dengan `Radius = float.PositiveInfinity`, `IsOn = Done && isActiveAndEnabled`, didaftarkan ke `LightFieldHost.Field` di `OnEnable`, dilepas di `OnDisable`.
- [ ] Test (ruang buatan `RoomStamper.Stamp` dengan peta Kapel di x ≥ 100, seperti `RoomStamperPlayModeTests`): `Sequence_TorchesThenLightThenWriting` (0,5 dtk: 0 obor; obor menyala bergiliran; lampu mulai naik hanya setelah 4 obor; tulisan alpha > 0 hanya setelah lampu penuh), `RuleLight_OnlyAfterLightFull` (`LightFieldHost.Field.IsLit(pojok ruangan)` false sebelum lampu penuh, true sesudahnya), `RuleLight_OffWhenRoomInactive` (setelah `Done`, `room.SetLive(false)` → `IsLit` titik di ruangan lain false), `Complete_OnDisableMidSequence` (`SetLive(false)` di 1 dtk lalu `SetLive(true)` → `Done`, 4 obor, intensitas 0,35, tulisan alpha 1), `Embers_StartAtFallenPositions` (titik asal bara pertama = posisi tumbang terakhir), `NullLine_NoWriting` (`Begin(…, null)` → `Done` tanpa teks).
- [ ] RED → implementasi → GREEN → commit `feat: urutan obor, lampu ruangan, dan tulisan dinding`.

### Task 4: Sambungan ke FloorDirector, naskah lantai 1, dan builder
**Files:** Modify `Assets/Runecrypt/Scripts/Game/Rooms/FloorDirector.cs`, `Assets/Runecrypt/Editor/M4aFloorBuilder.cs` (wiring prefab + naskah); Create aset `Assets/Runecrypt/Data/Rooms/WallScript_Lantai1.asset` lewat builder dengan 10 baris persis dari spec §5.6; Test `Assets/Runecrypt/Tests/EditMode/FloorDirectorPlayModeTests.cs` (tambah test) dan `M4aBuilderTests.cs` (wiring).
**Consumes:** `TorchSlots.Pick`, `WallScript.Line` (Task 1); `RoomIllumination.Attach/Begin/Done/Line` (Task 3).
**Produces (FloorDirector):** field `[SerializeField] WallTorch torchPrefab; EmberSpirit emberPrefab; WallScript wallScript; int depth = 1;`. Di `BuildFloor`, ruang `RoomKind.Enemy` dengan `torchPrefab != null` mendapat `RoomIllumination.Attach(inst, torchPrefab, emberPrefab, TorchSlots.Pick(map))`. `OnEnemyDied` mencatat posisi musuh dari himpunan `spawned` ruangan saat ini (daftar dikosongkan di `BeginCombat`). `RoomCleared` untuk ruang Enemy memanggil `Begin(fallen, depth == 1 && wallScript != null ? wallScript.Line(Progress.Cleared) : null)` setelah `Progress.MarkCleared()`. `Configure` tidak diubah; test mengisi field baru lewat `SerializedObject`.
- [ ] Test: `EnemyRooms_HaveFourTorches_OthersNone` (setiap ruang Enemy punya `RoomIllumination` dengan 4 obor; Start/Treasure/Boss tidak punya), `ClearedRoom_ShowsLineForClearCount` (bersihkan 2 ruang berurutan → `Line` ruang pertama = baris 1, kedua = baris 2), `LeaveMidSequence_ReturnFullyLit` (pindah ruangan 0,5 dtk setelah bersih, kembali → `Done`, `Line` tetap baris 1), `Embers_OnlyFromWaveEnemies` (musuh luar gelombang dibunuh di ruangan → tidak tercatat), `Depth2_LightsWithoutWriting` (set `depth = 2` → `Done` dan `Line == null`), `Builder_WiresTorchAndScript` (M4a scene: `torchPrefab`, `emberPrefab`, `wallScript` terisi dan naskah 10 baris).
- [ ] RED → implementasi → Build All → GREEN (grup FloorDirector + M4a) → commit `feat: ruang musuh menyala dengan obor penjaga dan tulisan sang guru`.

### Task 5: Bunyi, GDD, dan verifikasi
**Files:** Modify `ArtSource/scripts/make_sfx_pickup.py` (tambah `sfx_spirit_rise` desir lembut ±0,5 dtk, `sfx_torch_ignite` wuss api pendek ±0,4 dtk, `sfx_room_lit` nada hangat rendah ±1 dtk; perbarui docstring), `Assets/Runecrypt/Editor/M25CryptBuilder.cs` (profil `SpiritRise`, `TorchIgnite`, `RoomLit` lewat `TakeProfile`, tanpa hit-stop), `Docs/GDD.md` (§2.2 tulisan dinding guru sejak lantai 1, §5.5 ruang bersih dihitung terang, §7.1 obor dan lampu ruangan, §7.2 tiga SFX, §9 lapisan dalam tanpa tulisan, baris versi 1.7); Test tambah di `SkillAssetTests` atau berkas aset yang ada: `RoomLightProfiles_HaveClips`.
- [ ] Test `RoomLightProfiles_HaveClips` (tiga profil ada, masing-masing satu klip dengan nama sfx yang sesuai) → RED → script SFX + builder → Build All → GREEN → commit `feat: bunyi bara, obor, dan ruangan terang`.
- [ ] GDD → commit `docs: GDD untuk ruangan terang dan tulisan dinding`.
- [ ] Build All, seluruh suite EditMode dengan charger, screenshot ruang musuh sebelum dan sesudah bersih (Play mode M4_Lantai), review akhir branch (opus), perbaikan Important dengan test merah-hijau, laporan ke user.

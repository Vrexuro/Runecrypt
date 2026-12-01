# M3b Sisi Petir: Rencana Implementasi

> **Untuk agen pelaksana:** WAJIB memakai sub-skill superpowers:executing-plans (Native, seperti M2–M3a) untuk mengerjakan rencana ini task demi task. Setiap langkah memakai checkbox (`- [ ]`).

> **Status:** disetujui user 1 Des 2026, dijalankan Native di `feature/m3b-sisi-petir`. Pertanyaan 1 dan 2 memakai rekomendasi Claude; pertanyaan 3 dijawab user: kilat memudar perlahan, tapi tidak terlalu lama.

**Tujuan:** Reaksi kedua (Ledakan Cahaya), Tiang Petir, musuh Jubah Guntur dan Mimik, serta relic Gema Guntur. Semuanya bisa dicoba di arena 30x17.

**Kenapa ini sekarang:**
- **MVP mewajibkan 2 reaksi dan 5 musuh** (GDD §11, tidak pernah dipotong). Setelah M3a baru ada 1 reaksi (Uap) dan 3 musuh.
- **Aturan cahaya belum punya momen puncak.** GDD §5.5 menjanjikan Ledakan Cahaya sebagai "jendela untuk memberi damage besar": seluruh ruangan terang, semua musuh Tersingkap (+25%) dan kehilangan bonus kecepatan gelap.
- **Keragaman build.** Gema Guntur dan Tiang Petir memberi alasan bermain di sekitar petir, berbeda dari build Uap (Mahkota Asap, Kristal Es).
- **Fondasi M4 dan M5.** Tiang Petir dipakai di ruang tutorial (GDD §9) dan fase 2 boss. Mimik dipakai peti boss (GDD §6.4).

**Arsitektur:**
- **Tidak ada pola baru.** Jubah Guntur dan Mimik adalah `EnemyDefinition` ditambah otak (`IEnemyBrain`) seperti M3a. Ledakan Cahaya adalah `ReactionDefinition` ditambah prefab `IReactionEffect` seperti Uap. Tiang Petir adalah `ReactiveProp` seperti Genangan Beku.
- **"Seluruh ruangan terang" dihitung di `LightField`, bukan dari Light2D.** Sumber cahaya dengan radius tak terhingga dianggap menerangi semua titik tanpa cek dinding. Satu layanan `RoomFlash` memegang sumber itu sekaligus menaikkan Global Light 2D, jadi yang terlihat dan yang dihitung selalu sama (GDD §5.5).
- **Logika murni di `Runecrypt.Core`**, diuji EditMode: siklus teleport dan kilatan, siklus lompatan, dan pemilihan titik teleport.

**Teknologi:** Unity 6000.3.26f1, URP 17.3 2D, Unity Test Framework (EditMode ditambah test `EnterPlayMode` dengan pola `ProjectilePlayModeTests`), codeart2d untuk sprite.

**Spec:**
- `Docs/GDD.md`: §5.1 (Ledakan Cahaya, Tiang Petir, aturan reaksi), §5.2 relic 12, §5.4 Stun, §5.5 (sumber cahaya), §6.1 (Jubah Guntur, Mimik, gaya mati), §6.4 (peti boss), §7.1 (keterbacaan).
- Roadmap: baris M3b di `Docs/plans/2026-11-17-roadmap.md`.
- Pola: `Docs/plans/2026-11-18-m3a-musuh-es.md`.

## Batasan Global
- **Tanpa paket baru dan tanpa asset pack.** Sprite lewat codeart2d (`ArtSource/codeart/`, diekspor `ArtSource/scripts/export_codeart.py`). PNG hasil render tidak diedit dengan tangan.
- **Enum `Stat` hanya boleh ditambah di ujung** (sesudah `SteamDuration`).
- **Angka GDD dipakai persis:**
  - Ledakan Cahaya: radius 3 tile, damage 10, stun 0,5 detik, seluruh ruangan terang 1,5 detik;
  - Tiang Petir: mengisi muatan 5 detik, ujungnya berkilat dan menjadi sumber cahaya kecil saat penuh;
  - Jubah Guntur: HP 16, elemen Petir, telegraph kilatan 0,6 detik;
  - Mimik: HP 36, lompat 3 kali lalu diam 1,2 detik, gaya mati berdarah;
  - Gema Guntur: radius Ledakan Cahaya +1 tile, terang +1 detik;
  - muatan elemen musuh kosong 4 detik setelah memicu reaksi (sudah ada di `Enemy`).
- **Angka yang tidak ada di GDD** ditetapkan di task masing-masing, ditandai *(keputusan Claude, disetel saat playtest)*. Semuanya berupa field data, bukan konstanta di kode.
- **Reaksi tidak melukai pemain** (GDD §5.1). Ledakan Cahaya hanya melukai dan men-stun musuh.
- **Kilatan Jubah Guntur hanya melukai pemain**, berhenti di dinding dan props, dan tidak melukai musuh lain.
- **Keterbacaan (spec M2.6 §5.4):** mata musuh di sorting order 10; telegraph kilatan dan tanda pendaratan Mimik memakai material unlit, sorting order 9; efek pemain tetap ≤ 5.
- **Seed run:** pemilihan relic dari Mimik memakai `Run.Random.Stream("chest")`. Teleport Jubah tidak memakai acak sama sekali (titik dipilih deterministik), jadi tidak ada `UnityEngine.Random` baru.
- **Test `EnterPlayMode`:** di tingkat teratas method, objek dibuat di x ≥ 100, menunggu dengan `WaitUntilOrTimeout`. Test tidak menulis ulang scene yang di-commit.
- **Komentar bahasa Indonesia, nama kode bahasa Inggris. Pesan commit satu kalimat singkat, tanpa atribusi Claude.**
- **Gerbang selesai:** semua EditMode test lulus, console bersih, `Runecrypt/M1/Build All` dijalankan (hanya scene dan prefab M3b yang boleh berubah), dan user sudah mencoba di Play mode.

## Review Focus
1. **Banyak pemicu sekaligus.** Kobaran yang mengenai 2 Tiang Petir dan 2 Jubah Guntur memberi 4 ledakan, tetapi hanya satu kilat ruangan. Durasinya diambil yang paling lama, kecerahan Global Light tidak menumpuk, dan setelah kilat selesai Global Light kembali tepat ke nilai awalnya (Task 1, Task 2).
2. **Terang yang terlihat sama dengan terang yang dihitung.** Begitu kilat ruangan selesai, musuh di gelap kembali dihitung gelap pada frame yang sama dengan Global Light kembali redup (Task 1).
3. **Musuh yang bukan dari gelombang.** Mimik mati tidak boleh mengurangi hitungan musuh hidup di `ArenaDirector`; sekarang `OnEnemyDied` mengurangi `alive` untuk setiap `Enemy` (Task 5).
4. **Jubah Guntur terganggu di tengah serangan.** Kalau mati, stun, atau buta saat telegraph, kilatan batal dan garis telegraph hilang. Kalau semua titik teleport terhalang, Jubah tetap di tempat, tidak masuk ke dinding, pilar, atau props, dan tidak muncul di atas pemain (Task 4).
5. **Tidak ada reaksi berantai.** Ledakan Cahaya memberi hit berelemen `None`, jadi Jubah Guntur yang terkena ledakan tidak ikut meledak. Jubah hanya bereaksi pada api (Task 2).

---

### Task 0: Persiapan
- [ ] `git fetch`, pindah ke `main`, tarik, lalu buat branch `feature/m3b-sisi-petir`.
- [ ] Jalankan seluruh EditMode test. Expected: **230/230 lulus** (diverifikasi 1 Des 2026).

### Task 1: Kilat ruangan (`LightField` radius tak terhingga dan `RoomFlash`)

**File:**
- Ubah: `Assets/Runecrypt/Scripts/Core/LightField.cs` (`IsLit`)
- Buat: `Assets/Runecrypt/Scripts/Game/RoomFlash.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/LightTests.cs`, `Assets/Runecrypt/Tests/EditMode/RoomFlashPlayModeTests.cs`

**Antarmuka:**
```csharp
// Core: sumber dengan Radius = float.PositiveInfinity menerangi semua titik tanpa cek dinding.
// Game, satu per scene (seperti LightFieldHost):
public class RoomFlash : MonoBehaviour
{
    [SerializeField] Light2D globalLight;
    [SerializeField] float flashIntensity = 0.9f; // keputusan Claude, disetel saat playtest
    [SerializeField] float fadeSeconds = 0.4f;    // keputusan user (memudar, tidak lama); angka keputusan Claude
    public static void Trigger(float seconds);    // memperpanjang ke max(sisa, seconds), tidak menumpuk
    public static bool IsActive { get; }
}
```
- Saat aktif, sumber tak terhingga terdaftar di `LightFieldHost.Field` dan `globalLight.intensity = flashIntensity`. Selama `fadeSeconds` terakhir dari durasi, intensitas turun mulus ke nilai awal (dicatat di `Awake`), dan aturan masih menghitung terang. Durasi total tetap 1,5 detik (GDD). Saat berakhir, sumber dilepas dan intensitas tepat sama dengan nilai awal pada frame yang sama. Jadi tidak pernah "terlihat terang tapi dihitung gelap".

- [ ] Test EditMode `InfiniteRadiusSource_LightsPointBehindWall`: `isBlocked` selalu `true`, titik di (100, 100) tetap terang.
- [ ] Test PlayMode `RoomFlash_LitDuringFlash_DarkAfter`: titik di gelap terang selama 1,5 detik, lalu `IsLit` false dan intensitas Global Light kembali tepat ke awal.
- [ ] Test PlayMode `RoomFlash_FadesDuringLastSeconds`: di tengah pudar intensitas berada di antara awal dan `flashIntensity`, titik masih terang.
- [ ] Test PlayMode `RoomFlash_OverlappingTriggers_TakeLongest_NoStacking`: `Trigger(1.5)` lalu `Trigger(0.5)` 0,2 detik kemudian; berakhir di 1,5 detik, intensitas tidak pernah melebihi `flashIntensity`.
- [ ] Jalankan sampai gagal, implementasi, jalankan sampai lulus. Jalankan seluruh suite.
- [ ] Commit `feat: kilat ruangan menerangi seluruh arena`.

### Task 2: Reaksi Ledakan Cahaya dan stat Gema Guntur

**File:**
- Ubah: `Core/Stats.cs`, tambah di ujung enum `LightBurstRadius, LightBurstDuration`.
- Ubah: `Core/ReactionDefinition.cs`, tambah `public float stunDuration;` dan `public float roomFlashDuration;`.
- Buat: `Game/LightBurst.cs` (`IReactionEffect`)
- Test: `Tests/EditMode/LightBurstPlayModeTests.cs`

**Perilaku `LightBurst.Init(def)`:**
- Radius = `stats.Get(LightBurstRadius, def.radius)`, durasi kilat = `stats.Get(LightBurstDuration, def.roomFlashDuration)`, seperti `SteamCloud` membaca stat pemain.
- Sekali saja: semua `Enemy` di layer Enemies dalam radius menerima `HitInfo(def.damagePerTick, Element.None, false, pos)` dan `Stun(now + def.stunDuration)`. Pemain tidak terluka.
- Memanggil `RoomFlash.Trigger(durasi)`, memutar `def.spawnProfile`, lalu menghancurkan diri setelah visual ring selesai (≤ 0,4 detik).
- Aset `Data/Reactions/LedakanCahaya.asset`: Fire + Lightning, radius 3, damagePerTick 10, stunDuration 0,5, roomFlashDuration 1,5.

- [ ] `LightBurst_DamagesAndStunsEnemiesInRadius_NotOutside`: musuh di 2,9 tile kena 10 dan stun; musuh di 3,2 tile tidak.
- [ ] `LightBurst_DoesNotHurtPlayer`.
- [ ] `LightBurst_HitOnLightningEnemy_DoesNotChainReact`: Jubah Guntur dalam radius tidak memunculkan `LightBurst` kedua.
- [ ] `LightBurst_GemaGuntur_RadiusPlusOne_FlashPlusOne`: dengan relic, musuh di 3,8 tile kena, kilat berlangsung 2,5 detik.
- [ ] Jalankan sampai gagal, implementasi, jalankan sampai lulus. Seluruh suite.
- [ ] Commit `feat: reaksi Ledakan Cahaya`.

### Task 3: Tiang Petir

**File:**
- Ubah: `Game/ReactiveProp.cs`, tambah `[SerializeField] bool permanent;` dan `[SerializeField] LightSourceBehaviour chargedLight;`.
- Test: `Tests/EditMode/EnemyReactionPlayModeTests.cs` (tambah)

**Perilaku:**
- `permanent`: setelah bereaksi, sprite dan collider tetap aktif (tiang tidak hilang seperti Genangan Beku). Selama mengisi, sprite memakai frame "kosong"; saat siap, frame "berkilat".
- `chargedLight` (radius 1,25 tile, *keputusan Claude*) aktif hanya saat muatan siap, jadi Tiang Petir bermuatan dihitung sebagai sumber cahaya (GDD §5.5).
- `respawnSeconds = 5`. Elemen Lightning, `reactionBook` berisi Ledakan Cahaya.
- **Melukai musuh di dekatnya** (GDD §5.1): dipenuhi oleh ledakan itu sendiri (10 damage dalam 3 tile), tanpa damage tambahan. Lihat pertanyaan terbuka 1.

- [ ] `LightningPillar_FireHit_SpawnsBurst_ThenRecharges5s`: tembakan kedua pada detik 1 tidak meledak, tembakan pada detik 5,1 meledak.
- [ ] `LightningPillar_StaysSolidAfterReaction`: collider tetap aktif, bola api tetap berhenti di tiang.
- [ ] `LightningPillar_ChargedLight_OnlyWhenReady`: `IsOn` false selama mengisi, true setelah 5 detik.
- [ ] Implementasi, seluruh suite.
- [ ] Commit `feat: Tiang Petir memicu Ledakan Cahaya`.

### Task 4: Jubah Guntur (teleport dan kilatan bertelegraph)

**File:**
- Buat: `Core/BlinkCycle.cs`, `Core/BlinkTarget.cs`
- Buat: `Game/Brains/BlinkBrain.cs`, `Game/LightningBolt.cs`
- Test: `Tests/EditMode/BrainLogicTests.cs` (tambah), `Tests/EditMode/JubahGunturPlayModeTests.cs`

**Antarmuka:**
```csharp
public enum BlinkPhase { Drift, Telegraph, Strike, Recover }
public class BlinkCycle
{
    public BlinkCycle(float drift, float telegraph, float strike, float recover);
    public BlinkPhase Phase { get; }
    // true tepat sekali saat masuk Telegraph (saat itulah teleport dan arah dikunci) dan saat masuk Strike.
    public bool Tick(float now, out BlinkPhase entered);
    public void Reset(float now);
}
public static class BlinkTarget
{
    // Kandidat titik teleport berurutan: kiri dan kanan tegak lurus arah ke pemain, lalu belakang pemain,
    // semuanya berjarak `distance` dari pemain. Tanpa acak; sisi pertama berganti setiap panggilan lewat `flip`.
    public static Vector2[] Candidates(Vector2 player, Vector2 self, float distance, bool flip);
}
```
- `BlinkBrain`: saat Drift mendekat pelan lewat `ChaseDir × 0,5`. Saat masuk Telegraph: teleport ke kandidat pertama yang bebas (`Physics2D.OverlapCircle` pada Walls dan Props dengan radius badan, dan `Linecast` ke pemain tidak terhalang Walls); kalau tidak ada, tetap di tempat. Lalu arah dikunci ke pemain dan `LightningBolt` menampilkan garis telegraph. Saat masuk Strike: `LightningBolt.Fire` melakukan `CircleCast` sepanjang arah yang terkunci, berhenti di Walls dan Props, dan hanya `PlayerController` yang terluka.
- Stun, buta, atau mati: `Reset`, garis telegraph disembunyikan.
- Angka *(keputusan Claude, disetel saat playtest)*: drift 1,6 detik, telegraph **0,6** (GDD), strike 0,15, recover 0,8; jarak teleport 4 tile; kilatan panjang 8 tile, lebar 0,5, damage 1; `moveSpeed` 1,5; `cost` 2. `EnemyDefinition` `JubahGuntur.asset`: HP 16, elemen Lightning, `reactionBook` berisi Ledakan Cahaya.

- [ ] EditMode `BlinkCycle_PhasesInOrder_TelegraphLastsExactly0_6`.
- [ ] EditMode `BlinkTarget_Candidates_AreAtDistance_AndAlternateSides`.
- [ ] PlayMode `JubahGuntur_BoltHitsPlayerOnlyAfterTelegraph`: pemain tidak terluka sebelum 0,6 detik telegraph, terluka 1 sesudahnya.
- [ ] PlayMode `JubahGuntur_StunnedDuringTelegraph_NoBolt_LineHidden`.
- [ ] PlayMode `JubahGuntur_BoltStopsAtWall_AndIgnoresEnemies`.
- [ ] PlayMode `JubahGuntur_AllCandidatesBlocked_StaysInPlace`.
- [ ] PlayMode `JubahGuntur_FireHit_SpawnsLightBurst`.
- [ ] Implementasi, seluruh suite.
- [ ] Commit `feat: musuh Jubah Guntur`.

### Task 5: Gelombang dengan Jubah Guntur dan hitungan musuh gelombang

**File:**
- Ubah: `Game/ArenaDirector.cs`
- Test: `Tests/EditMode/M3aArenaTests.cs` (tambah, atau `M3bArenaTests.cs`)

**Perilaku:**
- Jubah Guntur masuk `enemyPrefabs` (biaya 2, dipilih `SpawnBudget` seperti yang lain). Mimik tidak masuk.
- `ArenaDirector` mencatat musuh yang ia munculkan di `HashSet<Enemy>`; `OnEnemyDied` hanya mengurangi `alive` kalau musuh itu ada di set tersebut.

- [ ] `NonWaveEnemyDeath_DoesNotAdvanceWave`: musuh yang dibuat di luar `ArenaDirector` mati, `alive` tidak berubah.
- [ ] `WaveBudget_CanPickJubahGuntur`: dengan seed tetap, susunan gelombang memuat Jubah Guntur.
- [ ] Implementasi, seluruh suite (termasuk `SeedPlayModeTests`: seed yang sama tetap memberi urutan spawn yang sama).
- [ ] Commit `fix: hanya musuh gelombang yang dihitung arena`.

### Task 6: Mimik (lompat bertanda, mati berdarah, hadiah relic)

**File:**
- Buat: `Core/HopCycle.cs`, `Game/Brains/HopBrain.cs`, `Game/MimicSleeper.cs`, `Game/ChestReward.cs`
- Test: `Tests/EditMode/BrainLogicTests.cs` (tambah), `Tests/EditMode/MimicPlayModeTests.cs`

**Antarmuka:**
```csharp
public enum HopPhase { Mark, Jump, Rest }
public class HopCycle
{
    // hops = 3, rest = 1,2 (GDD). Target lompatan dikunci saat masuk Mark, dibatasi maxDistance.
    public HopCycle(float mark, float jump, float rest, int hops, float maxDistance);
    public HopPhase Phase { get; }
    public Vector2 LockedTarget { get; }
    public Vector2 Tick(float now, Vector2 self, Vector2 player, float moveSpeed); // gerak dalam satuan moveSpeed
    public void Reset(float now);
}
```
- `HopBrain`: tanda pendaratan (sprite unlit, sorting order 9) tampil di `LockedTarget` selama Mark dan Jump. Stun atau buta: `Reset`, tanda disembunyikan.
- `MimicSleeper` *(sementara, sampai peti boss M5)*: peti tidur di arena dengan animasi "bernapas" dan kilat merah. Bangun kalau pemain dalam 1,5 tile atau terkena api; lalu digantikan prefab Mimik di posisinya. Satu kali per run.
- `ChestReward` pada `dropOnDeath` Mimik: saat muncul, memilih relic dengan `RelicPicker.PickUnowned(pool, player.Relics, Run.Random.Stream("chest"))` dan menjadi `RelicPickup`. Kalau semua relic sudah dimiliki, pemulihan HP penuh (GDD §6.4).
- Angka *(keputusan Claude, disetel saat playtest)*: mark 0,4 detik, jump 0,35 detik, jarak lompat maks 3 tile, contact damage 1. `MimikDefinition`: HP 36, elemen None, `deathEffect` dan `remains` darah.

- [ ] EditMode `HopCycle_ThreeHopsThenRest1_2`.
- [ ] EditMode `HopCycle_TargetClampedToMaxDistance`.
- [ ] PlayMode `Mimic_Sleeper_WakesWhenPlayerNear_OrFireHit`.
- [ ] PlayMode `Mimic_Death_DropsUnownedRelic_FromChestStream`: dua run dengan seed sama menjatuhkan relic yang sama.
- [ ] PlayMode `Mimic_StunnedDuringMark_NoJump_MarkerHidden`.
- [ ] Implementasi, seluruh suite.
- [ ] Commit `feat: musuh Mimik`.

### Task 7: Relic Gema Guntur
- [ ] `Editor/M2ContentBuilder.cs`: relic 12 `GemaGuntur`, "Ledakan Cahaya: radius +1 tile, terang +1 detik.", `LightBurstRadius Add 1`, `LightBurstDuration Add 1`. Masuk `relicPool` arena.
- [ ] Test `StatTests`: `GemaGuntur_AddsOneTileAndOneSecond` (radius 3 → 4, durasi 1,5 → 2,5).
- [ ] Commit `feat: relic Gema Guntur`.

### Task 8: Sprite lewat codeart2d
Palet: putih-ungu petir sesuai GDD §7 dengan gaya palet makam yang ada.
- [ ] PixelSpec di `ArtSource/codeart/`: `jubah_guntur` (berkedip, 3 frame), `jubah_eyes`, `jubah_death` (jubah lemas, percik listrik), `lightning_pillar` (kosong dan berkilat), `light_burst` (cincin 4 frame), `bolt_telegraph`, `bolt`, `mimik_sleep` (bernapas 3 frame), `mimik` (terbuka), `mimik_eyes`, `mimik_death` (darah), `blood_remains`, `hop_marker`.
- [ ] Ekspor lewat `export_codeart.py`, cek lembar review codeart2d. Terbaca di layar terang: mata dan telegraph menyala.
- [ ] Commit `art: sprite Jubah Guntur, Tiang Petir, dan Mimik`.

### Task 9: Builder M3b dan wiring arena
- [ ] Buat `Editor/M3bContentBuilder.cs` mengikuti pola `M3aContentBuilder`: aset Ledakan Cahaya, `JubahGuntur.asset`, `Mimik.asset`, prefab `JubahGuntur`, `Mimik`, `MimicSleeper`, `LightningPillar`, `LightBurst`, `LightningBolt`.
- [ ] Panggil dari `Build All`. Arena: 2 Tiang Petir, 1 peti tidur Mimik, satu `RoomFlash` dengan referensi Global Light 2D dari `M1Builder`.
- [ ] Test `M3bArenaTests`: scene memuat 2 `LightningPillar`, 1 `MimicSleeper`, 1 `RoomFlash` dengan `globalLight` terisi, dan `enemyPrefabs` memuat Jubah Guntur.
- [ ] Build All dua kali: kali kedua tidak ada prefab yang berubah.
- [ ] Seluruh suite, console bersih. Commit builder, lalu commit scene terpisah `chore: bangun ulang scene`.

### Task 10: Dokumen dan serah ke user
- [ ] GDD: catat keputusan Claude di §5.1 dan §6.1, Mimik sementara di §6.4, riwayat versi di §14.
- [ ] Roadmap: tandai M3b ✅ dengan status "menunggu uji user".
- [ ] Screenshot Ledakan Cahaya dan telegraph Jubah lewat MCP. User mencoba di Play mode, temuan dicatat di GDD §13.

## Pertanyaan terbuka (rekomendasi Claude dipakai sampai dijawab)
1. **"Tiang Petir juga melukai musuh di dekatnya" (GDD §5.1).** (a) *Rekomendasi:* cukup dari Ledakan Cahaya itu sendiri (10 damage dalam 3 tile). (b) Tambahan seperti pecahan Kristal Es, misalnya 4 damage dalam 1,5 tile. (c) Tiang bermuatan menyetrum musuh yang mendekat walau tidak ditembak.
2. **Cara mencoba Mimik sebelum peti boss (M5).** (a) *Rekomendasi:* peti tidur sementara di arena, bangun saat didekati atau ditembak. (b) Mimik ikut gelombang dengan peluang kecil. (c) Hanya lewat test dan field debug.
3. **Kilat ruangan secara visual.** *Dijawab user 1 Des:* memudar perlahan tapi tidak lama. Pudar 0,4 detik di ujung durasi 1,5 detik, aturan terang berakhir bersama pudar.

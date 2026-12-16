# Peti Mini Boss dan Ruang Harta: Rencana Implementasi

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Peti berisiko muncul setelah mini boss ke-5 dan ke-10, dan hadiah ruang harta keluar dari peti yang aman.

**Architecture:** `FloorDirector` memunculkan prefab `BossChest` yang sudah ada saat mini boss kalah, diundi dengan `BossChestRoll`. Ruang harta memakai kelas baru `TreasureChest` yang hanya memberi tahu "sudah dibuka"; `FloorDirector` lalu menjalankan `SpawnTreasure` yang sudah ada. Semua yang keluar dari peti menjadi anak ruangan, jadi ikut tidur lewat `RoomInstance.SetLive`.

**Tech Stack:** Unity 6000.3, C#, EditMode tests lewat UnityMCP.

**Spec:** `Docs/specs/2026-12-16-peti-mini-boss-design.md`

## Global Constraints
- Isi peti mini boss: 70% relic, 15% Mimik, 15% kutukan (`BossChestRoll.Roll` apa adanya), stream seed `minichest`. Stream `bosschest` tidak disentuh.
- Teks layar bahasa Inggris: "TREASURE CHEST", "Choose one of two.", verb "OPEN". Catat di `reports/Daftar nama Inggris.md`.
- Pintu tidak dikunci saat Mimik bangun. Hati penuh mini boss tetap jatuh.
- Tanpa gambar baru, paket baru, atau `execute_code`.
- Commit hanya file sendiri, tanpa atribusi Claude, tanpa push. Jangan commit `Art/Enemies/*.png.meta`, `M1_Prototype.unity`, `VersionControlSettings.asset`.
- Cara tes: `refresh_unity` (compile=request), `read_console` (error = 0), `run_tests` dengan `group_names`, `get_test_job`.

## Review Focus
1. Peti muncul di atas hati penuh yang baru jatuh: hati harus tetap terjangkau (Task 2, letak menjauhi pemain dan mini boss).
2. Pemain kembali ke ruangan setelah peti berubah menjadi Mimik: `SetLive(true)` mengaktifkan semua anak, jadi peti lama tidak boleh hidup lagi (Task 1).
3. Pemain pergi saat Mimik hidup lalu kembali: Mimik masih ada dan tetap bergerak (Task 1).
4. Pemain keluar dari ruang harta sebelum membuka peti: peti masih tertutup saat kembali, hadiah tidak ganda (Task 3).
5. Pemain mati bersamaan dengan mini boss: tidak ada peti (Task 2).

---

### Task 1: Isi peti menjadi milik ruangannya

**Files:**
- Modify: `Assets/Runecrypt/Scripts/Game/BossChest.cs`, `ChestReward.cs`, `Enemy.cs` (baris `dropOnDeath`)
- Test: `Assets/Runecrypt/Tests/EditMode/BossChestPlayModeTests.cs`

**Interfaces:**
- Produces: semua benda yang keluar dari `BossChest` (hadiah, Mimik, relic dari Mimik) punya `transform.parent` yang sama dengan peti. Tanpa induk, perilaku lama tetap.

- [ ] **Step 1: Tulis tes gagal.** Peti dibuat sebagai anak `new GameObject("Room")`.
  - `Reward_BecomesChildOfRoom`: setelah `Interact` dan dua frame, `RelicPickup` punya `transform.parent == room`.
  - `Mimic_StaysInRoom_AndChestNeverReturns`: setelah `Interact`, Mimik adalah anak `room`. Nonaktifkan lalu aktifkan semua anak `room`. Assert: tidak ada `BossChest` tersisa (`FindObjectsInactive.Include`), tepat satu Mimik aktif, dan posisinya berubah dalam 4 detik dengan pemain berjarak 3 petak.
  - `MimicDrop_BecomesChildOfRoom`: Mimik dibunuh, relic yang jatuh punya induk `room`.
- [ ] **Step 2: Jalankan grup `BossChestPlayModeTests`.** Expected: tiga tes baru gagal karena induknya null, tes lama lulus.
- [ ] **Step 3: Implementasi.** Keempat `Instantiate` (dua di `BossChest`, satu di `ChestReward`, satu `dropOnDeath` di `Enemy`) memakai `transform.parent`. Pada hasil Mimik, pertahankan `SetActive(false)` (collider hilang seketika) lalu `Destroy(gameObject)`.
- [ ] **Step 4: Jalankan grup `BossChestPlayModeTests`, `FinalePlayModeTests`, `EnemyReactionPlayModeTests`.** Expected: semua lulus.
- [ ] **Step 5: Commit** `fix: isi peti ikut tidur bersama ruangannya`.

### Task 2: Peti setelah mini boss

**Files:**
- Modify: `Assets/Runecrypt/Scripts/Core/Rooms/MiniBossSpawn.cs`, `Scripts/Game/Rooms/FloorDirector.cs`, `Editor/M4aFloorBuilder.cs`
- Test: `MiniBossSpawnTests.cs`, `FloorDirectorPlayModeTests.cs`

**Interfaces:**
- Produces: `static Vector2Int MiniBossSpawn.PickChest(RoomMap map, Vector2 playerCell, Vector2 bossCell)`
- Produces: `FloorDirector` field `[SerializeField] BossChest miniChestPrefab` dan `internal void ConfigureMiniChest(BossChest prefab)`. Prefab null berarti tanpa peti.

- [ ] **Step 1: Tulis tes gagal.**
  - `PickChest_AllArenas_ClearAndAwayFromBoth` (`MiniBossSpawnTests`): untuk ketiga peta `arena_*`, dengan pemain dan boss di setiap pasangan titik spawn, `IsClear(map, cell, 1)` benar dan jarak ke pemain serta boss minimal 3 petak.
  - `MiniBossDefeated_SpawnsOneChest` (`FloorDirectorPlayModeTests`): nol peti sebelum mini boss kalah, satu sesudahnya, anak `CurrentInstance`, jumlahnya tetap satu setelah keluar dan masuk lagi.
  - `WaveRoom_SpawnsNoChest`: ruang gelombang biasa bersih tanpa peti.
  - `MiniChest_SameSeed_SameOutcomes_BossChestUnchanged`: dengan seed yang sama, dua undian `minichest` sama, dan undian pertama `bosschest` sama dengan atau tanpa undian `minichest` sebelumnya.
  - `PlayerDead_NoMiniChest`: pemain dan mini boss mati di frame yang sama, tidak ada peti.
- [ ] **Step 2: Jalankan `MiniBossSpawnTests` dan `FloorDirectorPlayModeTests`.** Expected: gagal kompilasi karena `PickChest`/`ConfigureMiniChest` belum ada. Tambah kerangka kosong, ulangi; tes letak dan `SpawnsOneChest` gagal.
- [ ] **Step 3: Implementasi.** `PickChest` memilih titik spawn lapang (clearance 1) dengan `min(jarak ke pemain, jarak ke boss)` terbesar. `OnMiniBossDefeated` memunculkan peti setelah `ClearCurrentRoom()`, hanya bila pemain hidup dan ruangan bukan `RoomKind.Boss`. Posisi kalah boss dicatat sebelum `ClearCurrentRoom()`. `M4aFloorBuilder` mengisi `miniChestPrefab` dari `Prefabs/BossChest.prefab`.
- [ ] **Step 4: Jalankan lagi kedua grup.** Expected: semua lulus.
- [ ] **Step 5: Commit** `feat: peti setelah mini boss ke-5 dan ke-10`.

### Task 3: Peti ruang harta

**Files:**
- Create: `Assets/Runecrypt/Scripts/Game/Rooms/TreasureChest.cs`
- Modify: `FloorDirector.cs`, `Editor/M5bContentBuilder.cs`, `Editor/M5cAudioBuilder.cs`, `Editor/M4aFloorBuilder.cs`
- Test: `FloorDirectorPlayModeTests.cs`, `M5bContentTests.cs`

**Interfaces:**
- Produces: `public class TreasureChest : Interactable` dengan `public event Action Opened`, field `openSprite` dan `openProfile`, `ExtraReach` 0.5, kartu "TREASURE CHEST" / "Choose one of two." / verb "OPEN" / `ExtraLift` 0.25.
- Produces: `Prefabs/TreasureChest.prefab`; `FloorDirector.ConfigureTreasureChest(TreasureChest prefab)`. Prefab null berarti hadiah langsung tergeletak seperti sekarang, jadi tes lama tidak berubah.

- [ ] **Step 1: Tulis tes gagal.**
  - `TreasureChest_HidesRewardsUntilOpened`: saat masuk ada satu `TreasureChest`, nol `RelicPickup`, nol `SkillPickup`. Setelah `Interact`: satu relic dan satu skill, `CanInteract` peti salah. Menghapus relic melenyapkan skill.
  - `TreasureChest_LeaveUnopened_StillClosed`: keluar dan masuk lagi tanpa membuka; tetap satu peti, `CanInteract` benar, nol hadiah. Setelah dibuka, tepat satu relic dan satu skill.
  - `TreasureChest_IsSolid_AndGrounded` (`M5bContentTests`): prefab punya collider di layer `Props`, badan di bawah urutan gambar pemain, anak `Shadow`, dan `openProfile` terisi.
- [ ] **Step 2: Jalankan kedua grup.** Expected: gagal karena kelas belum ada.
- [ ] **Step 3: Implementasi.** Peti di sel (14, 10) digeser +0,5 petak ke kanan (tengah ruangan, dua petak di belakang hadiah). `Opened` menjalankan `SpawnTreasure(inst)`. Di `M5bContentBuilder`, badan, bayangan, dan collider peti dibuat satu helper yang dipakai kedua peti. Cahaya `TreasureChest`: warna sama, intensitas 1, radius 3, supaya terlihat lebih ramah dari peti berisiko. Suara buka memakai `ChestOpen` yang ada.
- [ ] **Step 4: Jalankan builder** berurutan: `M5b/Build Properti Akhir Run`, `M5c/Build Audio`, `M4a/Build Lantai`, `M5a/Build Title Scene`. Expected: konsol tanpa error, lalu kedua grup lulus.
- [ ] **Step 5: Commit** `feat: hadiah ruang harta keluar dari peti`.

### Task 4: Bukti di game dan dokumen

**Files:**
- Modify: `Docs/GDD.md` (bagian 6.4, tabel hadiah, riwayat versi), `reports/Daftar nama Inggris.md`
- Create: `reports/gambar/Peti mini boss.png`

- [ ] **Step 1: Cek di game.** Menu debug `Ke Ruang Mini Boss 5`, `Kalahkan Musuh Hidup`, buka peti; ulangi untuk mini boss 10 dan ruang harta. Expected: peti di petak kosong, kartu muncul, hadiah di depan peti, konsol tanpa error.
- [ ] **Step 2: Jalankan tes penuh.** Expected: 0 gagal.
- [ ] **Step 3: Perbarui GDD:** "satu peti per run" menjadi sampai tiga peti berisiko, kutukan tidak menumpuk, ruang harta memakai peti.
- [ ] **Step 4: Commit** `docs: peti mini boss dan ruang harta`, lalu kirim gambar ke user.

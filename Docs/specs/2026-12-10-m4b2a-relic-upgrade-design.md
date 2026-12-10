# Desain: M4b-2a Upgrade, Relic, Kelangkaan, dan Nisan

Tanggal: 10 Des 2026. Bagian pertama milestone M4b-2 (roadmap). Bagian kedua, **M4b-2b** (3 jenis pintu, data pintu di boss, rumus kesulitan per lantai), ditunda dan dikerjakan dekat atau bersama M5, karena Sang Pemadam dan "turun lebih dalam" baru ada di M5 (keputusan user 10 Des 2026).

## 1. Tujuan
- Melengkapi pool upgrade level-up dengan 4 upgrade yang ditunda dari M4b-1.
- Melengkapi 15 relic MVP (GDD §5.2) dengan Sayap Jelaga, Rantai Nyala, dan Tengkorak Pijar.
- Relic punya kelangkaan, supaya relic yang mengubah permainan terasa istimewa.
- Nisan menjadi penghalang setengah tinggi: menahan tubuh, ditembus tembakan.

**Bukan tujuan:** pintu, rumus kesulitan per lantai, ikon relic di HUD (M5), relic terkutuk, relic di atas 15.
**Gagal kalau:** menambah relic berperilaku mengharuskan mengubah `PlayerController`, atau suite test lama merah.

## 2. Batasan
- Unity 6000.3, URP 2D. Konten berupa data atau prefab yang dibangun builder Editor (`Assets/Runecrypt/Editor/`).
- Stat hanya boleh ditambah di ujung enum `Stat` (aset menyimpan angka enum).
- Sprite baru (petak api, tengkorak) dibuat lewat script Python di `ArtSource/scripts/`, 16x16.
- Semua angka di bawah keputusan Claude, disetel saat playtest M6.

## 3. Pendekatan
| | Cara | Untung | Rugi |
|---|---|---|---|
| **A (dipilih user)** | `RelicDefinition.behaviour`: prefab yang dipasang sebagai anak pemain saat relic diambil | Relic berperilaku baru = prefab baru, kode pemain tetap | Tambah 1 kolom dan 1 event `Dashed` |
| B | Penanda `if (punya relic X)` di `PlayerController` | Paling cepat | Melanggar prinsip arsitektur |
| C | Sistem pemicu+aksi umum lewat data | Paling fleksibel | Terlalu besar untuk 3 relic |

## 4. Upgrade (builder `M4bProgressBuilder`)
| Upgrade | Nama layar | Jalur | Efek | Tingkat |
|---|---|---|---|---|
| Uap Mendidih | Boiling Steam | Api | Damage Uap +50% (stat baru `SteamDamage`, Percent) | 3 |
| Kilat Mentari | Solar Flash | Cahaya | Damage Ledakan Cahaya +50% (stat baru `LightBurstDamage`, Percent) | 3 |
| Langkah Ringan | Light Step | Api | Kecepatan gerak +10% (`MoveSpeed`) | 1 |
| Nyala Hidup | Living Flame | Cahaya | Pulihkan 2 HP saat diambil (`heal = 2`) | 1 |

- `SteamCloud` dan `LightBurst` mengalikan `damagePerTick` dengan `stats.Get(SteamDamage / LightBurstDamage, …)`, sama seperti radius sekarang.
- `TakeUpgrade` menjalankan `heal`/`healFull` dengan aturan yang sama seperti `AddRelic` (dipindah ke satu fungsi bersama).
- `maxTier` per aset (builder memberi 3 atau 1). Upgrade bertingkat 1 keluar dari tawaran setelah diambil (`UpgradeDeck` sudah menangani batas tingkat).

## 5. Relic perilaku (cara A)
- `RelicDefinition` mendapat `public GameObject behaviour`. `AddRelic` meng-instantiate prefab itu sebagai anak pemain (posisi lokal nol). Relic tanpa `behaviour` tidak berubah.
- `PlayerController` mendapat `public event Action<Vector2, Vector2> Dashed` (posisi awal, posisi akhir dash) yang dipanggil saat dash dimulai/selesai; komponen relic membaca event ini.
- Komponen perilaku ada di `Scripts/Game/Relics/`. Logika yang bisa dites tanpa scene di `Scripts/Core/`.

| Relic | Stat | Perilaku (komponen) |
|---|---|---|
| **Sayap Jelaga** (Soot Wings) | `DashCooldown` −30% | `DashTrail`: saat `Dashed`, menaruh 3 petak api berjarak rata di sepanjang jalur dash. Tiap petak hidup 2 detik, memberi 2 damage api per 0,5 detik ke musuh di dalamnya (radius 0,5 tile) dan memberi Terbakar standar. Petak bercahaya kecil (radius 0,75). Tidak melukai pemain. |
| **Rantai Nyala** (Flame Chain) | — | `BurnChain`: mendengarkan `Enemy.AnyDied`. Kalau musuh yang mati sedang Terbakar, Terbakar (durasi dan damage per tick sisa milik musuh itu, paling sedikit nilai dasar) ditularkan ke 1 musuh **terang** terdekat dalam 4 tile (memakai `TargetSelector.Nearest` + `LightFieldHost.Field.IsLit`, seperti homing). Garis api singkat 0,15 detik dari mayat ke sasaran. Tular hanya sekali per kematian; sasaran yang lalu mati ikut menularkan lagi (rantai alami). Musuh yang runtuh (`Collapsed`) tidak menularkan. |
| **Tengkorak Pijar** (Ember Skull) | — | `OrbitSkull`: satu tengkorak mengorbit pada jarak 1,5 tile, 1 putaran per 2 detik. Sentuhan memberi 3 damage api (tanpa Terbakar) dengan jeda 0,5 detik per musuh. Cahaya radius 1 tile, ikut dihitung sebagai sumber cahaya (musuh yang disentuhnya terang). Tidak menahan tembakan musuh. Dua relic Tengkorak tidak mungkin, karena relic tidak bisa dimiliki dua kali. |

## 6. Kelangkaan
- `public enum RelicRarity { Common, Rare }` dan kolom `rarity` di `RelicDefinition` (default Common).
- `RelicPicker.PickUnownedWeighted(pool, owned, rng, rareWeight)`: Common bobot 3, Rare bobot 1. Pool tanpa calon → null (sama seperti sekarang).
- Dipakai di tiga tempat yang sekarang mengundi relic: `ArenaDirector`, `FloorDirector` (hadiah ruangan dan ruang harta), `ChestReward`. Stream acak tetap sama (`relic`, `chest`).
- **Langka:** Bara Kembar, Cermin Retak, Mata Ngengat, Jantung Tungku, Rantai Nyala, Tengkorak Pijar. Sisanya Biasa.
- Tampilan: kartu pickup relic Langka diberi bingkai/teks warna emas ("RARE"). Ikon di HUD menyusul M5.

## 7. Nisan setengah tinggi
- Layer baru `LowCover`. Prefab `Tombstone` dipindah ke layer itu.
- Pemain dan musuh tetap bertabrakan dengan `LowCover` (matriks tabrakan fisika). `FlowField`/`EnemyNav` tetap menganggap nisan penghalang (dibaca dari peta teks, tidak berubah).
- `Fireball` memakai mask `Walls` (tidak berubah, nisan bukan Walls lagi). `EnemyShot` memakai `Walls, Props` (tidak berubah). **Tembakan pemain dan musuh sama-sama menembus nisan** (keputusan user 10 Des 2026).
- Mask yang dipakai untuk **gerak dan ruang kosong** mendapat `LowCover`, supaya tubuh tetap memutari nisan: `EnemyNav` (garis pandang ke pemain), `BlinkBrain` (titik teleport), `ChargeAttack` (serudukan berhenti), `MiniBoss` (cek ruang spawn), `HeartPickup` dan `AshUrn` (posisi jatuhan).
- Mask **proyektil dan bidikan** tidak diubah, jadi menembus nisan: `Fireball`, `EnemyShot`, `LightningBolt`, `CinderDisc`, `FallingStar`.
- Cahaya: `LightFieldHost.wallMask` (aturan terang/gelap) tidak memuat `LowCover`, jadi **cahaya juga melewati nisan** (keputusan Claude, konsisten dengan "setengah tinggi"). Bayangan visual ShadowCaster2D nisan tetap ada.

## 8. Diserahkan ke pembuat
- Bentuk persis sprite petak api dan tengkorak (16x16, palet Runecrypt).
- SFX: pakai ulang SFX api yang sudah ada; SFX baru tidak wajib.
- Nama layar bahasa Inggris mengikuti GDD §8.1a; deskripsi singkat di aset.

## 9. Selesai berarti
- 4 aset upgrade dan 3 aset relic baru dibangun builder; total 15 relic dengan kelangkaan.
- Test EditMode untuk: stat baru, heal upgrade, undian berbobot, logika orbit/tular/jejak (bagian Core), dan play mode untuk tiap relic perilaku serta tembakan menembus nisan.
- Suite penuh hijau; GDD §5.2, §5.3, §9.1 dan roadmap diperbarui.

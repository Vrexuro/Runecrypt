# M4b-1 Progres pemain: XP, level, dan upgrade api/cahaya (design)

Tanggal: 10 Des 2026. Status: disetujui user 10 Des 2026.
Riset referensi (12 game 2D: Nuclear Throne, Archero, Vampire Survivors, Brotato, 20 Minutes Till Dawn, HoloCure, Halls of Torment, Death Must Die, Risk of Rain 2, Children of Morta, The Binding of Isaac, Enter the Gungeon) dibahas di percakapan 10 Des 2026. Pola terdekat: Nuclear Throne (XP dari musuh, kurva naik, level maksimal 10, ±8 pilihan per run) dan Archero (pilih 1 dari 3).

## 1. Maksud
Pemain menjadi lebih kuat **karena mengalahkan musuh**. Setiap musuh yang mati memberi XP. Saat bar XP penuh, level naik dan pemain mendapat **poin upgrade** yang disimpan. Pemain memakai poin itu **kapan saja** lewat popup, dan memilih 1 dari 3 upgrade yang **memperdalam elemen api atau memperluas cahaya**.

Rasa yang dicari:
- Setiap pertarungan terasa memberi kemajuan.
- Membuka popup di tengah pertarungan adalah **keputusan berisiko yang disengaja**: dunia tetap berjalan.
- Upgrade cahaya memperkuat aturan main (musuh terang menerima damage lebih besar dan bisa dikejar homing), bukan sekadar angka.

## 2. Ruang lingkup
Roadmap M4b berisi banyak hal: XP, upgrade, relic berkelangkaan, 3 relic pindahan dari M2, 3 jenis pintu, rumus kesulitan, dan penghalang setengah tinggi. **Dokumen ini hanya mencakup inti progres (M4b-1).** Bagian lainnya didesain terpisah sebagai M4b-2.

- **Tujuan:**
  - XP dari musuh yang mati;
  - level 1–10 dengan kurva naik;
  - poin upgrade yang bisa disimpan;
  - popup pilih 1 dari 3 yang dibuka dengan tombol sendiri;
  - 6 upgrade (3 api, 3 cahaya), masing-masing bertingkat I–III;
  - bar XP, label LV, dan petunjuk tombol di HUD;
  - umpan balik level-up (kilatan, suara, teks).
- **Bukan tujuan (sekarang):**
  - upgrade bertahan hidup (HP, kecepatan gerak). Keputusan user: api dan cahaya dulu;
  - reroll pilihan;
  - orb XP yang harus dipungut;
  - XP lewat bara roh obor (cara B, bisa ditambahkan nanti);
  - upgrade untuk class lain;
  - progres yang terbawa antar-run;
  - pintu, kelangkaan relic, kesulitan, penghalang (M4b-2).
- **Anti-tujuan (gagal walau secara teknis jalan):**
  - level-up menghentikan permainan atau membuka popup sendiri;
  - popup menghentikan dunia, sehingga jadi tombol jeda darurat;
  - upgrade terasa seperti salinan relic;
  - pengunjung expo tidak sadar punya poin yang belum dipakai.

## 3. Batasan
- Teks layar **bahasa Inggris**, memakai font piksel yang ada (Batu, Batu2, Lilin) lewat `PixelFonts.Use`. Test `ScreenTextTests` (NoIndonesianScreenStrings, AllDataNamesEnglish, FontsCoverEveryShownCharacter) harus tetap hijau. Nama baru dicatat di `reports/Daftar nama Inggris.md` dan GDD §8.1a.
- **Konten berupa data.** Menambah upgrade = menambah aset, tanpa mengubah kode pemain (prinsip arsitektur CLAUDE.md).
- Semua input lewat Input System (`RunecryptControls.inputactions`), untuk keyboard + mouse dan gamepad.
- Art dan suara dibuat lewat script di `ArtSource/scripts/`, tanpa aset pihak ketiga.
- Logika (XP, kurva, undian pilihan, penerapan tingkat) di `Runecrypt.Core` dengan EditMode test (TDD).
- Nilai enum `Stat` baru **hanya boleh ditambah di ujung**, karena aset menyimpan angka enum.

## 4. Pendekatan yang dipertimbangkan
**Cara XP sampai ke pemain** (dipilih user: **A**):

| | Cara | Untung | Rugi |
|---|---|---|---|
| **A (dipilih)** | XP masuk saat musuh mati. Percikan bara kecil terbang ke label LV di HUD. | Paling sederhana. Tidak menyentuh sistem bara roh/obor yang sudah teruji. | Kurang terikat ke cerita cahaya. |
| B | Bara roh mampir ke lentera pemain sebelum ke obor. | Paling tematik. | Mengubah waktu `RoomIllumination`, obor menyala lebih lambat, dan XP telat kalau pemain jauh. |
| C | Kepingan bara dijatuhkan dan harus dipungut. | Menambah risiko. | Scope terbesar, sprite dan pickup baru, menambah benda di lantai yang gelap. |

Alasan A: untuk satu orang yang mengejar expo, A memberi rasa "mengalahkan musuh = naik level" dengan risiko terkecil. B bisa ditambahkan nanti.

**Data upgrade:** satu cara masuk akal, yaitu aset `UpgradeDefinition` baru yang memakai `StatMod` dan `PlayerStats` yang sudah dipakai relic. Memakai ulang `RelicDefinition` ditolak, karena upgrade akan masuk daftar dan pool relic, dan tingkat I–III jadi tambal sulam.

## 5. Desain

### 5.1 XP
- `EnemyDefinition` mendapat field `xp` (int).
- **Nilai awal** *(keputusan Claude, disetel saat playtest)*. Untuk musuh biasa, nilainya sama dengan biaya gelombangnya:

  | Musuh | XP |
  |---|---|
  | Bone Sentry | 1 |
  | Lost Lantern | 1 |
  | Frostbound Monk | 2 |
  | Thunder Shroud | 2 |
  | Mimic | 3 |
  | Mini boss (Living Ossuary, Wick Gatherer) | 10 |

- **Kapan dihitung:** XP masuk tepat saat musuh mati karena damage. Musuh yang lenyap karena reset ruangan atau saat test tidak dihitung.
- **Tampilan:** satu percikan bara kecil terbang dari mayat ke label LV di HUD, sekitar 0,4 detik. Ini hanya kosmetik: angka XP sudah bertambah saat musuh mati, dan bar ikut terisi.

### 5.2 Level dan kurva
- Level mulai dari 1, maksimal **10**.
- **XP untuk naik dari level L ke L+1 = 5 + 3·L**: 8, 11, 14, …, 32. Totalnya 180 XP untuk mencapai level 10.
- **Perkiraan pacing** dari jadwal gelombang `FloorProgress` (biaya gelombang ±184 dalam 10 ruang musuh, ditambah XP mini boss): kira-kira **satu level per ruang musuh**, dan level 10 tercapai sekitar ruang ke-9 atau ke-10. Konstanta 5 dan 3 disimpan di satu tempat supaya mudah disetel saat playtest.
- **Di level 10:** XP berhenti bertambah. Bar tampil penuh, dan teks LV menjadi "LV MAX".
- **Reset:** XP, level, poin, dan upgrade dimulai ulang setiap run baru (restart atau mati). Disimpan bersama status run yang lain di `Run`.
- **Kelebihan XP** terbawa ke level berikutnya. Satu kematian besar bisa menaikkan lebih dari satu level dan memberi beberapa poin.

### 5.3 Poin upgrade
- Setiap kenaikan level memberi **1 poin**. Dari level 1 ke 10 ada **9 poin per run**.
- Poin disimpan tanpa batas, dan pemain boleh tidak memakainya.

### 5.4 Pilihan 1 dari 3
- Pool berisi upgrade yang **belum mencapai tingkat III**.
- **Kapan diundi:** saat popup dibuka dan poin teratas belum punya pilihan, diundi 3 upgrade berbeda dari pool memakai stream acak run (`Run.Random.Stream("upgrade")`, supaya seed bisa diulang).
- **Pilihan dikunci** untuk poin itu sampai salah satunya diambil. Menutup lalu membuka popup lagi menampilkan 3 pilihan yang sama, jadi tidak ada reroll gratis.
- **Pool kurang dari 3:** tampilkan seadanya. Pool kosong: tidak terjadi dengan 9 poin dan 18 tingkat, tetapi kalau pool kosong, popup menampilkan "Nothing left to learn" dan poin tetap tersimpan.
- **Mengambil upgrade:** tingkatnya naik satu, `StatMod` tingkat itu ditambahkan ke `PlayerStats`, dan poin berkurang satu. Kalau masih ada poin, popup tetap terbuka dan langsung mengundi pilihan untuk poin berikutnya. Kalau tidak ada, popup tertutup.

### 5.5 Pool upgrade (6 upgrade × 3 tingkat)
Nama Indonesia mengikuti GDD §5.3 bila sudah ada. Nama Inggris dan angka per tingkat adalah *keputusan Claude*, dan bisa diubah user. Nilai per tingkat bertumpuk.

| Jalur | Nama (ID → layar) | Efek per tingkat | Stat |
|---|---|---|---|
| Api | Api Membara → **Searing Fire** | Damage bola api +10% | `Damage` Percent 0.10 |
| Api | Bara Tak Padam → **Undying Ember** | Damage terbakar +25% | `BurnDamage` Percent 0.25 |
| Api | Napas Tungku → **Furnace Breath** | Cooldown Kobaran −10% | `BlazeCooldown` Percent −0.10 |
| Cahaya | Cahaya Melebar → **Wider Glow** | Radius cahaya pemain +10% | `LightRadius` Percent 0.10 |
| Cahaya | Sorot Tersingkap → **Exposing Light** | Bonus damage ke musuh terang +5 poin persen (25% → 30% → 35% → 40%) | **baru** `ExposedDamage` Add 0.05 |
| Cahaya | Lidah Terang → **Bright Shot** | Cahaya bola api +20% | `ProjectileLight` Percent 0.20 |

- **Stat baru `ExposedDamage`** ditambahkan di ujung enum `Stat`. Nilai dasarnya adalah `exposedDamageBonus` (0,25) yang sekarang dibaca dari `LightRules`. Bagian kode yang menerapkan bonus musuh terang membacanya lewat `PlayerStats`.
- **Pool GDD lama** (Uap Mendidih, Kilat Mentari, Langkah Ringan, Nyala Hidup) dikeluarkan dari pool M4b-1. GDD §5.3 diperbarui; empat upgrade itu dicatat sebagai "kalau sempat".
- **Perbedaan dengan relic:** relic langka dan efeknya besar atau mengubah perilaku. Upgrade kecil, bertingkat, dan selalu tersedia.

### 5.6 Tombol dan input
- **Tab dan Select sudah dipakai untuk peta.** Action baru **`Upgrade`**: keyboard **C**, gamepad **tombol Y/North** *(keputusan Claude)*.
- **Tombol Upgrade** membuka popup kalau ada poin, dan menutupnya kalau popup sedang terbuka. Tanpa poin: tidak terjadi apa-apa selain bunyi "tidak bisa" yang pelan.
- **Saat popup terbuka:**
  - **Move tetap jalan.** Pemain bisa bergerak dan menghindar.
  - **Fire, Blaze, Skill1, Skill2, Dash, dan Interact dimatikan.**
  - **Keyboard + mouse:** klik kartu, atau tombol **1 / 2 / 3**.
  - **Gamepad:** D-pad kiri/kanan untuk berpindah kartu, **A** untuk memilih, **B** atau **Y** untuk menutup.
  - **Esc** menutup popup.
  - Klik yang memilih kartu tidak boleh ikut menembak, baik di frame yang sama maupun saat tombol dilepas.
- **Popup tidak bisa dibuka** saat pemain mati, saat jeda (`GamePause`), atau saat peta terbuka. Membuka peta menutup popup. Hanya satu overlay yang aktif dalam satu waktu.
- **Dunia tidak berhenti.** Tidak ada perubahan `Time.timeScale`.

### 5.7 HUD
Mengisi slot yang sudah dipesan di spec HUD Relikui Makam (§ tata letak): di bawah baris hati, dimulai sejajar hati di x=20.
- **Bar XP sumbu 48x3:** sumbu lilin yang menyala sepanjang isinya. Gaya visualnya mengikuti ornamen HUD yang sudah ada, dan sprite-nya dibuat lewat script.
- **Label "LV n"** dengan font Lilin di sebelah kanan bar, atau "LV MAX".
- **Petunjuk poin** di sebelah label hanya kalau poin > 0, misalnya `[C] +2`. Teksnya mengikuti perangkat terakhir yang dipakai: `[C]` untuk keyboard, `[Y]` untuk gamepad. Petunjuk berkedip pelan (alpha 1 ↔ 0,5, sekitar 1 Hz) supaya pengunjung expo sadar.
- Elemen ini ikut **`HudFade`** di pojok kiri atas, sama seperti hati: memudar saat menutupi pemain.

### 5.8 Popup
- Panel di tengah bawah layar, tidak menutupi area tengah tempat pemain biasanya berada. Dunia di belakangnya diredupkan ringan (overlay hitam alpha ±0,25), sehingga mata merah musuh tetap terlihat.
- **Judul:** "CHOOSE AN UPGRADE", dan kalau poin > 1 ditambah "(+n)".
- **3 kartu.** Setiap kartu berisi:
  - jalur (FIRE / LIGHT) dengan warna jalurnya (jingga atau kuning pucat);
  - nama dan tingkat berikutnya dengan angka Romawi (`Roman` sudah ada), misalnya "Wider Glow II";
  - deskripsi singkat;
  - tiga pip tingkat (terisi sesuai tingkat setelah dipilih).
- Kartu yang sedang disorot (mouse hover atau D-pad) diberi bingkai terang.
- **Petunjuk bawah:** "[1-3] choose  [C] close" untuk keyboard, atau padanannya untuk gamepad.
- Ukuran dan ornamen mengikuti gaya `PickupCard` dan HUD Relikui Makam. Popup harus terbaca di layar expo yang terang.

### 5.9 Umpan balik level-up
Saat level naik:
- kilatan singkat di bar XP;
- teks dunia **"LEVEL UP"** (Lilin) di atas pemain lewat `FloatingLabel`;
- suara lonceng (GDD: "suara lonceng").

Tidak ada jeda dan tidak ada popup otomatis. Saat memilih upgrade, ada suara dan kilatan kecil di pemain. Suara dibuat lewat script Python sesuai aturan audio di CLAUDE.md.

### 5.10 Dokumen yang ikut diperbarui
- **GDD §4.2, §4.3, §5.3, flowchart §6, dan §8.1a:**
  - orb XP diganti dengan "XP masuk saat musuh mati, percikan ke HUD";
  - panel muncul hanya saat tombol Upgrade ditekan;
  - pool baru;
  - nama Inggris.
- **Roadmap:** baris M4b dipecah menjadi M4b-1 (dokumen ini) dan M4b-2 (pintu, kelangkaan relic, kesulitan, penghalang, relic pindahan).

## 6. Diputuskan user (10 Des 2026)
- XP dari mengalahkan musuh.
- Level-up disimpan sebagai poin dan dipakai kapan saja lewat tombol, dengan petunjuk tombol di sebelah label level.
- Dunia tetap berjalan saat popup terbuka.
- Upgrade hanya untuk api dan cahaya. Bertahan hidup belum masuk.
- XP diantar dengan cara A (langsung saat mati, percikan ke HUD).

## 7. Keputusan Claude dari builder check (bisa diubah user)
1. **Kematian yang memberi XP:** hanya musuh yang mati lewat `Die()` karena damage. Minion yang ikut runtuh lewat `Enemy.Collapse()` saat mini boss jatuh **tidak memberi XP**, karena mini boss sudah memberi 10. Musuh yang dihapus tanpa melewati `Die()` tidak dihitung. Boss lantai belum ada (M5); ruang boss sementara memakai gelombang musuh biasa, jadi XP-nya ikut aturan musuh biasa.
2. **Mini boss:** mini boss memakai `EnemyDefinition` (lihat `M4cMiniBossBuilder.EnemyDef`), jadi XP 10 disimpan di field `xp` aset itu.
3. **`ExposedDamage`:** bonus musuh terang berlaku untuk **semua** damage yang diterima musuh terang, sama seperti sekarang (bola api, terbakar, Kobaran, skill, reaksi). `LightRules.ApplyDamage` menerima bonus sebagai parameter. Nilai dasarnya tetap `exposedDamageBonus` di aset `LightRules`, ditambah `ExposedDamage` dari `PlayerStats` pemain.
4. **Batas bawah cooldown Kobaran:** hasil akhir tidak boleh di bawah 50% dari nilai dasar, walau relic dan upgrade bertumpuk.
5. **Searing Fire hanya untuk bola api** (stat `Damage`, sesuai pemakaian sekarang). Kobaran dan skill memakai stat sendiri.
6. **Undying Ember** hanya berlaku untuk efek terbakar yang dipasang setelah upgrade dipilih. Nilai per tick sudah dibekukan di `ShotStats`, dan ini diterima.
7. **Blokir input:** satu flag "popup upgrade terbuka" yang dibaca `PlayerController`. Flag ini juga memblokir `AutoFire`. Klik kartu lewat uGUI EventSystem, bukan action Fire.
8. **Prioritas overlay:** tanpa manager baru. Popup memeriksa pemain mati, `GamePause`, dan peta sebelum dibuka, lalu peta yang dibuka menutup popup.
9. **Tombol C dan Y/North** sudah dicek kosong di `RunecryptControls.inputactions`.

## 8. Diserahkan ke builder
- Struktur kelas Core (misalnya `PlayerProgress` untuk XP, level, dan poin, serta `UpgradeDeck` untuk undian dan tingkat) dan penempatan di `Run`.
- Cara mendeteksi "mati karena damage" di `Enemy`.
- Detail sprite bar sumbu dan kartu popup, selama mengikuti gaya HUD yang ada.
- Builder editor untuk 6 aset upgrade (pola `LoadOrCreate` + set nama dan deskripsi tanpa syarat, seperti M2ContentBuilder).
- Bunyi "tidak bisa" dan bunyi pilih.

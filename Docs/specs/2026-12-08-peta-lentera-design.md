# Peta Lentera: minimap baru dan peta penuh (design)

Tanggal: 8 Des 2026. Status: menunggu persetujuan user.
Dasar: riset `reports/Minimap dan peta penuh.md` (12 game 2D, 3 arah, user memilih arah B) dan mockup `reports/img/minimap-mockup.png`.
Mengganti keputusan spec M4a §6.7 (gaya minimap) dan §6.9 ("minimap selalu tampil, tanpa tombol buka-tutup").

## 1. Maksud

Minimap sekarang hampir tidak terbaca. Ruang yang dikunjungi kontrasnya 2,4:1 dan ruang yang terlihat 1,2:1, tanpa latar, sehingga di ruang expo yang terang pengunjung tidak tahu harus ke mana. Peta Lentera memperbaikinya dengan bahasa cahaya Runecrypt sendiri: **ruang yang sudah bersih menyala di peta**, sama seperti ruangannya menyala di dunia. Ditambah dua hal:
- titik merah yang selalu menunjukkan posisi karakter, bergerak di dalam kotak ruangan;
- peta penuh yang dibuka dengan menahan satu tombol.

## 2. Tujuan, bukan tujuan, anti-tujuan

**Tujuan**
- Pemain baru di booth tahu posisinya, jalur yang sudah dibuka, dan arah ke boss, hanya dengan sekali lirik.
- Peta terbaca di layar laptop maupun monitor di ruangan terang.
- Kemajuan lantai terlihat sebagai peta yang makin terang.

**Bukan tujuan**
- Teleport atau fast travel lewat peta.
- Penanda buatan pemain, zoom, atau menggeser peta.
- Pengaturan ukuran atau opasitas minimap di menu.
- Peta lapisan lebih dalam atau lantai kedua (prefab yang sama nanti ikut memakai komponen ini).

**Anti-tujuan** (gagal walau "jalan")
- Titik pemain tertukar dengan musuh. Merah adalah warna mata musuh dan segel boss.
- Peta penuh dipakai untuk "membekukan" pertarungan.
- Lokasi mini boss bocor sebelum arenanya dimasuki.
- Menambah jenis ruang atau ikon baru butuh mengubah logika peta (prinsip arsitektur CLAUDE.md).
- Tampilan terbaca sebagai tiruan minimap Isaac atau Soul Knight. Ikon, bingkai, dan warna digambar sendiri dengan gaya makam.

## 3. Batasan
- Unity 6.3 URP 2D, uGUI (HUD sudah uGUI di `HudView`), Input System. Tanpa paket baru.
- Resolusi acuan HUD 480x270 (`CanvasScaler`), piksel utuh.
- Sprite dan ikon dibuat dari script (`ArtSource/scripts/make_hud.py`), bukan digambar tangan.
- Logika yang bisa dites ditaruh di `Runecrypt.Core` dengan EditMode test (TDD). Tampilan dites lewat PlayMode test seperti `HudPlayModeTests`.
- Lantai 7x7, 13–14 ruangan berbentuk pohon. Tetangga grid = sambungan pintu (`FloorLayout.Exits`).
- Ruang mini boss tidak ada di layout. `FloorDirector.SwapToArenaIfMiniBossSlot` memilihnya saat pemain masuk ruang setelah 4 atau 9 ruang bersih.

## 4. Pendekatan yang dipertimbangkan

| Pendekatan | Untung | Rugi |
|---|---|---|
| **1. Image uGUI per ruangan dalam satu komponen peta yang dipakai dua kali** (dipilih user) | Melanjutkan pola `HudView.BuildMinimap`, mudah dites di PlayMode, ikon baru cukup berupa sprite | Banyak GameObject kecil (±14 ruang x 4 elemen x 2 tampilan, masih ringan); bingkai putus-putus harus berupa sprite tetap per ukuran |
| 2. Gambar peta ke satu `Texture2D` piksel | Hasil persis seperti mockup, garis dan ikon bebas ukuran | Sprite ikon harus Read/Write, gambar piksel manual sulit dites, berbeda dari pola HUD lain |
| Kamera kedua dengan tilemap peta | (dibuang) | Terlalu berat untuk kebutuhan ini |
| UI Toolkit | (dibuang) | Seluruh HUD memakai uGUI |

User memilih pendekatan 1 (8 Des 2026).

## 5. Desain yang diputuskan

### 5.1 Status ruangan dan tampilannya
| Status | Syarat | Tampilan |
|---|---|---|
| Tersembunyi | belum dikunjungi dan tidak bertetangga dengan ruang yang dikunjungi | tidak digambar (kecuali segel boss, lihat 5.3) |
| Terlihat | bertetangga dengan ruang yang sudah dikunjungi | garis 1 px ungu terang `#8C7AC0` (5,4:1), tanpa isi |
| Dikunjungi, belum bersih | sudah dimasuki tapi musuhnya belum habis | isi gelap `#1C1828`, bingkai bara `#E07A3A` |
| Bersih | ruang musuh yang sudah dibersihkan; ruang awal dan ruang harta dianggap bersih begitu dikunjungi *(usulan Claude: keduanya tidak punya musuh dan sudah terang)* | isi amber `#B9874A`, bingkai amber terang `#F2C27A` (6,4:1) |
| Saat ini | ruang tempat karakter berada | bingkai emas `#FFCC66` *menggantikan* bingkai statusnya (isian tetap warna status) |

**Sambungan pintu:** garis 2 px di antara dua ruang yang sama-sama tidak tersembunyi, kalau minimal satu sudah dikunjungi. Warnanya amber kalau kedua ruang bersih, ungu terang kalau tidak.

### 5.2 Titik pemain (keputusan user)
- Titik **merah**, selalu tampil di minimap dan peta penuh, **bergerak di dalam kotak ruangan** mengikuti posisi karakter, dan diperbarui setiap frame.
- *Usulan Claude, belum dibantah user:*
  - Titik 2x2 px acuan dengan tepi putih tulang `#D9D1BD` 1 px. Tepi putih ini yang membedakannya dari mata musuh.
  - Titik berkedip pelan, sekitar 1 Hz, dengan alpha 1 → 0,6 → 1.
  - Api 3x3 di mockup B dihapus; titik ini menggantikannya.
- Rumus: posisi relatif = (posisi karakter − `WorldRect.min`) / `WorldRect.size` dari `RoomInstance` saat ini, di-clamp 0..1, lalu dipetakan ke bagian dalam kotak (di dalam bingkai). Saat pindah ruangan, titik melompat ke kotak ruang baru.

### 5.3 Ikon ruang khusus
Ukuran 5x5 px acuan, dibuat di `make_hud.py`.
- **Ruang harta:** peti emas. Tampil begitu ruangnya terlihat.
- **Segel boss (keputusan user):**
  - Tampil redup sejak awal lantai: bingkai putus-putus merah tua `#6E2A30` dengan tengkorak merah alpha ±55%.
  - Begitu ruangnya terlihat atau dikunjungi, tengkorak tampil penuh.
  - Saat segel terbuka (10 ruang bersih), *usulan Claude:* tengkorak berwarna terang penuh dan berkedip pelan sebagai tanda "boleh ke sini".
- **Mini boss (keputusan user):** tetap kejutan. Tidak ada tanda sebelum masuk. Setelah arena dimasuki, kotaknya mendapat ikon **mahkota tulang** (bukan tengkorak, supaya tidak tertukar dengan segel boss).
- **Ruang awal:** tanpa ikon *(usulan Claude: supaya peta tetap bersih)*.
- Ikon yang digambar ditentukan oleh data jenis ruangan, misalnya tabel jenis → sprite di inspector. Jenis ruang baru cukup ditambah satu baris.

### 5.4 Minimap
- Kanan atas, di atas **pelat gelap** `#0E0C16` dengan bingkai 1 px `#3A2F55`.
  - **Diganti 9 Des 2026:** pelat dihapus. Peta tanpa latar, kotak berlubang dan bertepi gelap 1 px. Lihat `2026-12-09-peta-transparan-design.md`.
- Kotak **12x7 px acuan**, jarak 3 px untuk garis sambungan. Peta 7x7 jadi sekitar 105 px acuan, sekitar 22% lebar layar *(usulan Claude, supaya titik pemain punya ruang untuk bergerak)*.
- Selalu tampil. Disembunyikan selama peta penuh terbuka.

### 5.5 Peta penuh (keputusan user: game tetap berjalan)
- Dibuka dengan **menahan** Tab (keyboard) atau View/Back (`<Gamepad>/select`). Lepas tombol untuk menutup. Satu action baru `Map` di `RunecryptControls` (Gameplay map).
- **Tidak menjeda.** Musuh tetap bergerak, karakter tetap bisa digerakkan dan menyerang.
- **Diganti 9 Des 2026:** latar 70% dan pelat dihapus. Peta penuh tidak menggelapkan layar, dan teks info diberi bayangan gelap. Lihat `2026-12-09-peta-transparan-design.md`.
- Overlay di tengah layar: latar digelapkan 70%, pelat sendiri, kotak 24x15 px acuan dengan jarak 8 px, dan satu baris info "Ruang n/10 · lepas Tab untuk menutup" (teks tombol mengikuti perangkat terakhir yang dipakai).
- *Usulan Claude:* titik pemain dan mata merah musuh di ruangan saat ini tetap terlihat di atas overlay, supaya bahaya tidak tertutup. Kalau terlalu rumit, cukup latar 70%. Detail ini diserahkan ke pembuat.
- Tanpa legenda, karena warnanya mengikuti aturan cahaya di dunia.
- Peta penuh tidak bisa dibuka saat layar Tumbang (`GamePause.IsPaused`) atau saat transisi ruangan.

### 5.6 Data dan peristiwa
- `MinimapModel` diperluas dengan status **Bersih** (misalnya `MarkCleared(room)`) dan aturan segel boss. Ini tetap logika murni di `Runecrypt.Core`.
- `FloorDirector` membuka peristiwa publik "ruang bersih" (sekarang `cleared` privat dan tanpa event) dan menyediakan `CurrentInstance.WorldRect` untuk titik pemain.
- Peristiwa "arena mini boss dimasuki" memakai `MiniBossStarted` yang sudah ada. Kotak arenanya adalah `FloorDirector.Current` saat peristiwa itu terjadi, sehingga layout tidak perlu diubah.
- Ruang mini boss dan ruang boss dianggap **bersih** setelah musuhnya habis, sama seperti ruang musuh biasa.

## 6. Tes yang wajib
- **EditMode `MinimapModel`:** urutan status (tersembunyi → terlihat → dikunjungi → bersih), ruang awal dan ruang harta bersih begitu dikunjungi, segel boss terlihat redup sejak awal, ikon mini boss hanya setelah arena dimasuki.
- **EditMode pemetaan titik:** pojok kiri bawah dan kanan atas ruangan jatuh di pojok kotak yang sesuai, posisi di luar ruangan di-clamp, dan rumus berlaku untuk dua ukuran kotak (minimap dan peta penuh).
- **PlayMode:** menahan action `Map` menampilkan peta penuh dan menyembunyikan minimap, lalu melepasnya mengembalikan keadaan. `Time.timeScale` tidak berubah. Titik pemain bergerak saat karakter digeser.
- **Visual:** screenshot Play Mode untuk minimap dan peta penuh di awal lantai dan setelah beberapa ruang bersih.

## 7. Diserahkan ke pembuat
- Nama dan letak komponen peta (misalnya `FloorMapView`) dan cara `HudView` memakainya dua kali.
- Cara menggambar bingkai putus-putus segel boss (sprite per ukuran atau potongan Image).
- Cara membuat titik pemain dan mata musuh terlihat di atas overlay (5.5), atau memutuskan cukup latar 70%.
- Cara menampilkan nama tombol per perangkat pada baris info.
- Penyesuaian `HudPlayModeTests` yang memakai minimap lama.

## 8. Dokumen yang ikut berubah
- GDD §HUD dasar (baris minimap) dan riwayat versi GDD.
- Spec M4a §6.7 dan §6.9 diberi catatan "diganti oleh spec ini".
- Daftar pemotongan GDD tetap menyebut minimap. Peta penuh dipotong lebih dulu daripada minimap kalau jadwal tertinggal *(usulan Claude)*.

## 9. Risiko di luar scope
- Restart memakai `<Gamepad>/start` dengan sekali tekan, bersebelahan dengan View. Di stasiun monitor expo, salah tekan bisa me-restart run pengunjung. Perlu dibahas dan dikerjakan terpisah.

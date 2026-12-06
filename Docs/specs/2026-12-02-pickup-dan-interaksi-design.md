# Pickup hati, kartu info, pilihan slot, efek ambil, dan ikon skill: desain

Disusun 2 Des 2026 lewat brainstorming dengan user. Riset: `reports/Pickup dan popup item 2D.md` (15 game 2D) dan `research_notes/Ikon skill game 2D/skill_icons.md` (12+ game). Konsep ikon terpilih: `ArtSource/concepts/skill_icons/`.

## 1. Maksud

Playtest user (M4a): menghancurkan semua guci di 2 ruangan tanpa mendapat HP sama sekali. Penyebab dari kode dan hitungan (laporan riset): bara kecil muncul tepat di titik guci yang gelap dan tertutup partikel pecahan sewarna, hilang setelah 10 detik tanpa kedip, terbuang tanpa efek saat HP penuh, dan 4 guci gagal semua tetap terjadi ±18% dengan peluang rata 35%.

User juga ingin pickup terasa disengaja dan berharga: hati yang terlihat jelas, skill dan relic yang tidak terambil tanpa sengaja, pilihan slot skill, efek saat diambil, pickup skill yang lebih kecil, serta ikon skill yang bentuknya mudah dikenali dan menggambarkan skill-nya.

## 2. Tujuan, bukan tujuan, anti-tujuan

**Tujuan**
- Pickup hati kecil berbentuk hati yang terlempar keluar dari guci, diambil saat didekati.
- Skill dan relic memunculkan kartu info saat didekati; diambil dengan tombol.
- Mengambil skill selalu memilih slot Q atau E.
- Efek ambil bertingkat untuk hati, skill, relic.
- Pickup skill di lantai lebih kecil.
- Lima ikon skill baru sesuai konsep terpilih.

**Bukan tujuan**: relic terkutuk, peti boss, toko, koin; pickup jenis baru selain tiga ini (layanan interaksi menyiapkan jalannya).

**Anti-tujuan**: skill tertukar tanpa sengaja saat menekan Q/E untuk menyerang; pickup yang hilang tanpa terlihat; efek yang memperlambat pertarungan (tidak ada guncangan layar untuk pickup); ikon yang hanya bisa dibedakan dari warna.

## 3. Batasan
- Unity 6.3 URP 2D, Input System, uGUI. Tanpa paket baru.
- Semua acak dari seed run (stream `loot` untuk guci).
- Logika di `Runecrypt.Core` dengan EditMode test (TDD).
- Sprite lewat script (Python + Pillow di `ArtSource/scripts/`), palet GDD §7.1. Merah mata musuh (#E0474C) tidak dipakai sebagai titik di pickup atau ikon.
- Efek lewat `FeedbackProfile` yang sudah ada.
- Mudah ditambah: pickup baru mendaftar ke layanan interaksi tanpa mengubah kode pemain.

## 4. Pendekatan (dipilih user: A)

| | Cara | Untung | Rugi |
|---|---|---|---|
| **A** | Memperluas komponen yang ada: hati menggantikan Bara Pemulih, `SkillPickup`/`RelicPickup` mendaftar ke layanan interaksi baru (kartu + tombol F), pemilih slot di HUD, efek lewat `FeedbackProfile` | Perubahan paling kecil, test lama tetap relevan | Pickup jenis baru tetap menyambungkan diri ke layanan |
| B | Satu komponen pickup generik + `PickupDefinition` | Paling rapi untuk konten | Merombak pickup dan test-nya, lebih lama sebelum M4c |

## 5. Yang sudah diputuskan

### 5.1 Peluang hati dari guci (user: cara Nuclear Throne)
- Peluang = 20% + 50% × (HP hilang ÷ HP maksimal). *(angka awal Claude, disetel saat playtest)*
- Jaminan: setelah 3 guci berturut-turut gagal selama pemain terluka, guci berikutnya pasti menjatuhkan hati. Hitungan gagal diulang saat hati jatuh.
- Undian tetap dari stream `loot`.

### 5.2 Pickup hati
- Bentuk hati 8×8 px (setengah tile): inti putih hangat (#FFE296) dengan tepi jingga (#FF8A3D), garis gelap; berdenyut pelan dan berkilau. Bukan merah.
- Muncul: terlempar 0,8–1,2 tile menjauhi pusat guci (tidak menembus dinding atau penghalang), busur 0,35 dtk, memantul sekali, bisa diambil 0,25 dtk setelah mendarat.
- Ambil: magnet dalam radius 1,5 tile (tidak menembus dinding); +1 HP.
- **HP penuh (user): hati tetap di lantai sampai dibutuhkan**, tanpa batas waktu dan tanpa magnet. Saat disentuh dengan HP penuh: dorongan kecil, bunyi pelan, teks kecil "HP penuh". Ruangan bersih tidak berubah, jadi hati tetap ada saat pemain kembali.
- Menggantikan Bara Pemulih (`HealingEmber`) di prefab Guci Abu.

### 5.3 Kartu info dan tombol ambil (mockup disetujui user)
- Kartu muncul di atas item saat pemain masuk radius 1,25 tile, hilang di 1,6 tile; game tetap berjalan. Bila beberapa item dekat, kartu untuk yang terdekat.
- Isi: nama berwarna kelangkaan, jenis + kelangkaan (+ cooldown untuk skill), 1–2 baris efek, "[F] Ambil" (gamepad: tombol West; glyph mengikuti perangkat terakhir).
- Aksi baru `Interact`: F / West. Q/E tidak lagi menukar skill di dekat pickup.
- Relic: F langsung mengambil.

### 5.4 Pilihan slot skill (user: selalu pilih slot)
- Setelah F pada skill: layar meredup, waktu berhenti, panel "Pasang X di slot mana?" dengan dua kolom [Q] dan [E] (gamepad LT/LB) berisi skill yang terpasang atau "(kosong)" dan keterangan "dijatuhkan ke lantai" bila terisi.
- Q/E memasang; F atau Esc membatalkan. Selama panel terbuka Q/E tidak mengeluarkan skill.
- Skill lama jatuh ke lantai di dekat pemain dan bisa diambil lagi (perilaku `TakeSwap` yang ada).

### 5.5 Efek ambil bertingkat (disetujui user)
| | Hati | Skill | Relic |
|---|---|---|---|
| Jeda | tidak ada | hit-stop 60 ms | pose mengangkat 0,7 dtk (lewati setelah 0,3 dtk) |
| Objek | pop 1,4× ±100 ms lalu percikan hangat | ikon terbang ke slot terpilih ±350 ms | ikon terbang ke HUD ±400 ms |
| HUD / teks | ikon hati HUD membesar 1,3× ±150 ms, teks "+1" | banner nama 1,2 dtk | banner nama + efek 2 dtk |
| Cahaya | — | — | cahaya pemain melebar sesaat (visual saja, radius aturan cahaya tidak berubah) |
| Bunyi | denting kecil | bunyi pasang skill | jingle naik |
Tanpa guncangan layar. Parameter per jenis di `FeedbackProfile`.

### 5.6 Ukuran pickup skill
- Sprite pickup skill di lantai ±60% dari ukuran sekarang; kilau tetap supaya terbaca di gelap.

### 5.7 Ikon skill (konsep terpilih user)
- Cakram Bara **B**: cakram miring melesat dengan jejak putar.
- Sabit Bara **A**: bulan sabit api menghadap kanan dengan serpih tulang/es.
- Busur Arang **B**: busur ditarik (tali V) dengan panah mendatar menyala.
- Bintang Runtuh **A**: meteor jatuh diagonal ke target putus-putus.
- Naga Timur **H**: siluet naga tribal padat, kepala ke kanan dengan rahang bertaring terbuka, tanduk, surai berduri, tubuh melengkung C (mengikuti gambar referensi user, digambar ulang 16×16; gambar referensi tidak dijiplak karena lisensinya tidak diketahui).
- 16×16, digambar ulang rapi sebagai satu set (outline 1 px, cahaya dari kiri atas, gradasi api sama); kelangkaan ditunjukkan bingkai slot/kartu, bukan ikonnya.

### 5.8 Jawaban dan keputusan Claude dari tinjauan pembuat (diperiksa user)
- **HP:** `Health` pemain bernilai pecahan dengan maksimal 6; 1 hati HUD = 2 HP. Pickup hati memulihkan **1 HP (setengah hati)**, sama dengan Bara Pemulih.
- **Pose, banner, dan pelebaran cahaya relic** belum ada sebagai sistem; dibangun versi sederhana di pekerjaan ini (bagian dari efek yang disetujui).
- **Jalur tukar skill lama** (`SkillUnderfoot` + Q/E saat slot penuh) dihapus. Skill selalu lewat panel, termasuk saat ada slot kosong. Selama panel terbuka, aksi Skill1/Skill2 yang ada dipakai sebagai pemilih slot dan tidak mengeluarkan skill.
- **Urutan waktu:** panel menghentikan waktu lewat `GamePause` yang ada; hit-stop 60 ms terjadi setelah pilihan. Animasi panel, ikon terbang, dan banner memakai waktu tak berskala.
- **Persistensi hati:** ruangan di M4a tetap ada di dunia dan hanya dinonaktifkan, jadi hati tetap tersimpan tanpa kode tambahan.
- **Banyak item dekat:** kartu dan tombol F untuk item interaktif terdekat. Hati bukan item interaktif (diambil otomatis). Pengambilan relic dengan sentuhan dihapus; test lama yang bergantung padanya diperbarui.
- **Ikon:** gambar konsep terpilih ada di `ArtSource/concepts/skill_icons/` (cakram_B, sabit_A, busur_B, bintang_A, naga_H) dan menjadi acuan.

## 6. Diserahkan ke pembuat
- Struktur layanan interaksi (komponen `Interactable` + satu layanan prompt) dan cara kartu mengikuti item (world-space Canvas atau overlay yang mengikuti posisi layar).
- Kurva lontaran hati dan cara menghindari dinding.
- Cara waktu berhenti saat memilih slot (`GamePause` yang ada) dan aman terhadap hit-stop.
- Teks efek tiap skill dan relic untuk kartu (dari data definisi yang ada; tambah field deskripsi bila perlu).
- SFX baru dibuat lewat script SFX yang ada atau bahan CC0 yang sudah diunduh.

## 7. Tes yang wajib
- Peluang hati: rumus di HP penuh/setengah/hampir habis; jaminan setelah 3 gagal saat terluka; tidak ada jaminan saat HP penuh; deterministik dari seed.
- Hati: tidak terambil dan tidak ditarik saat HP penuh; terambil dan +1 HP saat terluka; tidak hilang seiring waktu.
- Interaksi: kartu muncul di dalam radius dan hilang di luar; F mengambil relic; Q/E dekat pickup tidak menukar skill.
- Pilihan slot: F membuka panel dan menghentikan waktu; Q/E memasang ke slot itu dan menjatuhkan skill lama; batal mengembalikan keadaan; selama panel terbuka skill tidak keluar.
- Aset: kelima ikon baru terpasang di `SkillDefinition.icon`; pickup skill lebih kecil.

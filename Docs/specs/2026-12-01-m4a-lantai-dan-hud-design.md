# M4a Lantai dan HUD dasar: desain

Disusun 1 Des 2026 lewat brainstorming dengan user. Riset pendukung: `reports/Desain ruangan dan lantai roguelite.md` (aturan tata letak, 10 arketipe, generator ala Isaac). Roadmap: `Docs/plans/2026-11-17-roadmap.md` (M4 dipecah, lihat §2).

## 1. Maksud

Pengunjung expo bisa **menjelajah satu lantai makam dari ruang ke ruang** sampai ruang boss, dalam sekitar 20 menit. Ini yang paling ingin ditunjukkan user di presentasi prototipe (sesi 23). Saat ini game masih satu arena: "ruangan" di `ArenaDirector` hanyalah urutan gelombang di tempat yang sama, dan HUD-nya teks debug `OnGUI`.

M4a juga menjawab keluhan playtest M3b (GDD §13): arena terlalu datar, RNG belum terasa, terlalu mudah (pickup relic tiap ruangan).

## 2. Pembagian M4 (keputusan user)

1. **M4a Lantai dan HUD** (dokumen ini).
2. **M4c Mini boss:** Ossuarium Hidup (mini boss ke-5) lalu Pemungut Sumbu (mini boss ke-10). Desain terpisah.
3. **M4b Progres pemain:** XP, level-up pilih 1 dari 3, relic berkelangkaan, bar XP. Desain terpisah.

## 3. Tujuan, bukan tujuan, anti-tujuan

**Tujuan**
- Satu lantai dari seed: ruang awal, **10 ruang musuh**, 1 ruang harta (10% ada ruang harta kedua), 1 ruang boss. Total 13–14 ruangan.
- Ruangan dari **10 arketipe peta teks** buatan Claude yang dikoreksi user, dengan penghalang juga di tengah arena.
- Pintu terkunci sampai ruangan bersih; pindah ruangan dengan layar meredup.
- HUD dasar (hati, dua slot skill, banner gelombang, "Ruang n/10") dan minimap sederhana.

**Bukan tujuan M4a**
- Mini boss sungguhan (M4c), XP dan level-up dan kelangkaan relic (M4b), Sang Pemadam dan peti boss dan Gerbang Segel dan lapisan lebih dalam (M5).
- 3 jenis pintu bergaya (M5), ikon relic dan cooldown Kobaran/dash di HUD (M5), ruang tutorial (M5).

**Anti-tujuan** (gagal walau "jalan")
- Ruangan terasa sama atau kosong di tengah (keluhan "arena datar" berulang).
- Pemain tersesat atau tidak tahu harus ke mana (untuk itulah minimap ditarik ke M4a).
- Seed yang sama menghasilkan lantai berbeda.
- Menambah ruangan baru butuh kode baru (prinsip arsitektur CLAUDE.md).

## 4. Batasan

- Unity 6.3 URP 2D, Tilemap, Light2D dan ShadowCaster2D. Tanpa paket baru.
- Ruangan 30x17 tile (area main 28x15), layar ±20x11 tile (320x180, 16 PPU), kamera mengikuti pemain dengan batas per ruangan (`CameraBounds`).
- Semua acak dari seed run, stream per sistem (GDD §9.1). Stream baru: `floor` (susunan dan layout), `spawn` dan `wave` yang sudah ada.
- Logika inti (generator, pembaca peta, jadwal kesulitan) di `Runecrypt.Core` dengan EditMode test (TDD).
- Kit makam M2.5 (Anglo, Guci Abu, nisan, sarkofagus, dekorasi) dan benda elemen M3a/M3b (Genangan Beku, Kristal Es, Tiang Petir) dipakai ulang.
- Durasi: GDD §9.4 (20 menit per lantai) yang berlaku; CLAUDE.md yang masih menulis 6–8 menit perlu disamakan.

## 5. Pendekatan

| | Cara | Untung | Rugi |
|---|---|---|---|
| A | Builder editor mengubah peta teks jadi ±40 prefab (termasuk cermin) | Sama dengan pola Build All sekarang | 40 prefab; editan langsung di prefab tertimpa |
| **B (dipilih user)** | **Peta teks = data, dicap ke Tilemap saat run dimulai; menu pratinjau di editor** | Konten murni data, ruangan baru = file baru, cermin gratis, pembaca bisa diuji | Koreksi lewat teks, bukan Tile Palette |
| C | Prefab dibuat sekali lalu prefab jadi sumber | Bebas menggambar di Tile Palette | Peta teks tak berlaku lagi, cermin dan konsistensi manual |

Alasan B: sesuai prinsip "konten adalah data", tiap ruangan teruji otomatis (keterjangkauan pintu di 4 cermin), dan user tetap bisa menilai ruangan di Unity lewat menu pratinjau.

## 6. Yang sudah diputuskan

### 6.1 Alur satu run
1. Ruang awal (tanpa musuh).
2. Ruang musuh ke-1 s/d ke-4, urutan bebas sesuai cabang. Ruang harta bisa dimasuki kapan saja.
3. **Ruang musuh ke-5 yang dibersihkan: slot mini boss pertama.** Dihitung dari jumlah ruang musuh yang sudah dibersihkan, bukan posisi di peta (keputusan user).
4. Ruang musuh ke-6 s/d ke-9.
5. **Ruang musuh ke-10: slot mini boss kedua.**
6. **Ruang boss** di ujung buntu terjauh; pintunya baru terbuka setelah 10 ruang musuh bersih.

Selama M4c belum ada, slot mini boss diisi gelombang yang lebih berat. Ruang boss di M4a berisi gelombang penutup lalu layar "Lantai selesai" (Sang Pemadam di M5).

### 6.2 Generator lantai
Pertumbuhan ala Isaac di grid kecil dengan validasi dan percobaan ulang (laporan riset, bagian Generator):
- Grid 7x7, ruang awal di tengah. Tumbuh melebar dari ruang awal; tetangga dilewati kalau sudah terisi, kalau sudah punya lebih dari 1 tetangga terisi (menghasilkan pohon tanpa loop dan banyak ujung buntu), atau dengan peluang 50%.
- Target: 1 awal + 10 musuh + 1 harta (+1 harta kedua 10%) + 1 boss.
- Ruang boss = ujung buntu terjauh dari ruang awal (jarak langkah ≥ 3). Ruang harta = ujung buntu lain.
- Gagal validasi (jumlah salah, ujung buntu kurang) → ulangi dengan undian berikutnya dari stream `floor`; setelah batas percobaan, pakai susunan cadangan yang sah.
- Layout ruang musuh diambil lewat **shuffle bag tanpa pengulangan per lantai**, dengan cermin horizontal/vertikal acak (10 layout × 4 = 40 varian). Arketipe "sulit" lebih sering di paruh kedua lantai.

### 6.3 Peta teks ruangan
- Satu file per arketipe, 30 kolom × 17 baris. Legenda (dari laporan): `#` tembok, `D` slot pintu, `.` lantai, `P` pilar (penghalang padat + ShadowCaster2D), `n` nisan (penutup setengah: menahan gerak, tembus tembakan), `A` Anglo, `~` Genangan Beku, `K` Kristal Es, `T` Tiang Petir, `S` titik spawn. Simbol tambahan untuk sarkofagus, guci, dan reruntuhan ditetapkan pembuat dan dicatat di legenda.
- Pintu selalu di tengah keempat dinding (atas/bawah x 14–15, kiri/kanan y 7–9), jadi tetap di tempatnya saat dicerminkan. Slot pintu yang tidak terhubung ditutup tembok.
- **Aturan tata letak** = 12 aturan di laporan riset, termasuk yang dibalik dari GDD §9.1 (keputusan user): penghalang padat juga ditaruh di tengah arena, minimal satu gugus di sepertiga tengah. Angka-angkanya awal, disetel saat playtest.
- **10 arketipe** = tabel di laporan (3 mudah, 4 sedang, 3 sulit): Kapel Empat Pilar, Ladang Kristal, Galeri Nisan, Ruang Terbelah, Kolam Beku, Sudut Runtuh, Pulau Terang, Salib Makam, Sarkofagus Terjaga, Lingkar Tiang. Claude menulis petanya, user mengoreksi lewat teks dan menu pratinjau.
- Ruang awal, ruang harta, dan ruang boss juga peta teks (tanpa titik spawn kecuali ruang boss).

### 6.4 Pindah ruangan dan pintu
- Ruangan diletakkan bersambung di dunia sesuai posisi grid.
- Melewati pintu: layar meredup ±0,3 dtk, kamera pindah dan batas kamera berganti ke ruangan baru. Di ruang musuh yang belum bersih, pintu langsung terkunci dan gelombang pertama muncul setelah jeda singkat (dengan efek asap spawn yang sudah ada).
- Ruangan yang sudah bersih tetap terbuka dan tidak memunculkan musuh lagi; pemain bebas kembali.
- `RoomEvents.Started` dipicu saat masuk ruangan musuh yang belum bersih (Anglo dan guci di ruangan itu kembali ke keadaan awal).

### 6.5 Kesulitan dan gelombang
- Dihitung dari **jumlah ruang musuh yang sudah dibersihkan** (sama dengan hitungan mini boss).
- Ruang musuh ke-1–3: 2 gelombang. Ke-4 ke atas: 3 gelombang.
- Budget per gelombang naik sekitar 15% per ruangan. Batas 12 musuh hidup dan 8 per gelombang tetap.
- Slot ke-5 dan ke-10 (sebelum M4c): gelombang lebih berat.
- Titik spawn dipilih dari stream `spawn`, ≥ 5 tile dari pemain, utamakan sisi seberang pemain.

### 6.6 Ruang harta
- Dua tumpuan: satu relic, satu skill senjata. Ambil satu, yang lain lenyap.
- Relic diambil acak dari relic yang belum dimiliki (stream `relic`), skill dari pool skill (stream `skill`). Kelangkaan menyusul di M4b.
- **Pickup relic dan skill per ruangan dari M2/M3s dihapus**; ruang musuh tidak lagi memberi hadiah.

### 6.7 HUD dasar dan minimap (mockup opsi A disetujui user)
> **Diganti 2026-12-10** oleh HUD Relikui Makam (`Docs/specs/2026-12-10-hud-inggris-design.md`). Bagian ini disimpan sebagai riwayat.
- **Hati** kiri atas (menggantikan teks HP).
- **"Ruang n/10"** kecil di bawah hati, selalu tampil.
- **Banner gelombang** "GELOMBANG 2 dari 3" di tengah atas ±1,5 dtk saat gelombang mulai, lalu memudar.
- **Dua slot skill** kiri bawah: ikon skill, tombol Q/E, nama di bawah, bayangan gelap yang menyusut selama cooldown. Saat berdiri di atas pickup, petunjuk tukar tetap ada.
- **Minimap** *(diganti oleh `2026-12-08-peta-lentera-design.md`)* kanan atas: kotak per ruangan. Kuning = saat ini, ungu = sudah dikunjungi, garis putus-putus = ruangan bertetangga yang terlihat tapi belum dimasuki, bingkai emas = ruang harta, bingkai merah = ruang boss (setelah terlihat).
- Seed kecil di kanan bawah. FPS hanya di build debug.
- Teks debug `OnGUI` di `ArenaDirector` dihapus atau dipindah ke mode debug.

### 6.8 Tes yang wajib
- Generator: untuk 1000 seed, jumlah ruangan tepat, ruang boss di ujung buntu terjauh dengan jarak ≥ 3, ruang harta di ujung buntu, semua ruangan terhubung, seed sama = lantai sama.
- Peta teks: ukuran 30×17, pintu di tempatnya, semua pintu dan titik spawn terjangkau (flood fill) di keempat versi cermin, aturan zona pintu dan jarak spawn.
- Jadwal: slot mini boss jatuh di ruang bersih ke-5 dan ke-10, jumlah gelombang per ruangan, pintu boss terkunci sampai 10 ruangan bersih.

### 6.9 Keputusan Claude dari tinjauan pembuat (diperiksa user saat membaca)
- **Durasi:** lantai penuh 20 menit adalah build expo (user, 1 Des 2026). Jumlah ruang musuh (10) dan ukuran grid tetap berupa nilai data, bukan konstanta di kode, supaya bisa disetel.
- **Ruangan yang sudah bersih** tetap seperti saat ditinggalkan (Anglo tetap menyala atau padam, guci yang pecah tetap pecah, pickup yang belum diambil tetap ada). Karena ruangan bersambung di dunia, ini tidak butuh penyimpanan khusus.
- **Performa:** hanya ruangan saat ini yang aktif (cahaya, ShadowCaster2D, collider, musuh). Ruangan lain dinonaktifkan dan diaktifkan lagi saat dimasuki, di balik layar yang meredup.
- **Status run** (HP, cooldown, relic, skill) terbawa antar-ruangan tanpa perubahan. Tidak ada pemulihan HP otomatis. Sumber pemulihan tetap Bara Pemulih dari Guci Abu (M2.5); setiap peta ruang musuh punya 1–2 guci. Ini sengaja ketat, menjawab keluhan "terlalu mudah".
- **Generator gagal:** setelah batas percobaan, pakai satu susunan lantai cadangan buatan tangan yang memenuhi semua aturan (diuji). Aturan "boss di ujung buntu terjauh, jarak ≥ 3" tetap wajib.
- **Peta arketipe:** pembangunan dimulai dengan 2–3 peta; kesepuluh peta ditulis dan dikoreksi user sebelum M4a dinyatakan selesai.
- **Slot mini boss sebelum M4c:** budget gelombang ×1,5.
- **Ruang harta:** kedua tumpuan tetap ada sampai salah satu diambil, walau pemain keluar-masuk.
- **Minimap:** selalu tampil, tanpa tombol buka-tutup. *(Diganti oleh `2026-12-08-peta-lentera-design.md`: minimap tetap selalu tampil, ditambah peta penuh selama Tab/View ditahan.)*

## 7. Diserahkan ke pembuat

- Format file peta (TextAsset `.txt` atau ScriptableObject berisi teks) dan letak foldernya.
- Cara mengecap: satu Tilemap lantai besar atau Tilemap per ruangan; cara memasang collider dan ShadowCaster2D untuk pilar (pola `M1Builder` saat ini: collider dan bayangan per pilar).
- Bentuk pintu terkunci (tile atau prefab jeruji sementara) sebelum pintu bergaya di M5.
- Teknologi UI HUD (uGUI Canvas atau UI Toolkit) dan aset ikon skill (ikon skill M3s sudah ada).
- Batas percobaan ulang generator dan bentuk susunan cadangan.
- Peredupan layar (overlay UI atau Light2D global).

## 8. Perubahan dokumen yang menyertai

- GDD §9.1: aturan penghalang (dibalik), 10 ruang musuh, minimap; §8.2 HUD; §4.3 hadiah ruangan; §6.2 kesulitan berdasar ruang bersih; mini boss di §6.
- Roadmap: M4 dipecah jadi M4a, M4c, M4b; minimap ditarik ke M4a.
- CLAUDE.md: durasi run disamakan dengan GDD (20 menit).

# HUD "Relikui Makam" dan teks bahasa Inggris (design)

Tanggal: 10 Des 2026. Status: menunggu persetujuan user.
Mockup: `reports/img/hud-inggris-perbandingan.png`, dibuat dari script `reports/img/hud_inggris_mockup.py`. Daftar nama: `reports/Daftar nama Inggris.md` (disetujui user 10 Des 2026).

## 1. Maksud
Teks HUD sekarang memakai font bawaan Unity (`LegacyRuntime.ttf`, halus mirip Arial) dan bahasa Indonesia. Di tengah sprite piksel 16x16 teks itu terasa asing, dan banner "GELOMBANG 1 / dari 3" terlalu besar. User ingin:
- **semua teks game berbahasa Inggris**, kecuali tulisan dinding sang guru dan komik pembuka;
- huruf dan gaya penulisan yang cocok dengan art game;
- HUD yang menarik, dengan art tambahan sesuai gaya game;
- tata letak yang tidak menghalangi permainan dan ukurannya pas, tidak terlalu besar dan tidak terlalu kecil.

Ini dikerjakan **sebelum M4b**.

## 2. Tujuan, bukan tujuan, anti-tujuan
- **Tujuan:**
  - dua font piksel buatan sendiri;
  - seluruh teks HUD dan teks di dunia diganti font baru dan bahasa Inggris;
  - kartu masuk ruangan, banner gelombang, dan kartu CLEARED dengan ornamen;
  - lentera elemen di samping hati dan sudut tulang di minimap;
  - elemen sudut memudar saat menutupi pemain.
- **Bukan tujuan (dikerjakan nanti):**
  - bar XP sumbu menyala (M4b; tempatnya dipesan di bawah hati);
  - baris ikon relic (M5; tempatnya dipesan di bawah bar XP);
  - layar judul, jeda, dan akhir yang baru (M5);
  - tabel terjemahan multi-bahasa.
- **Anti-tujuan:**
  - teks yang lebih sulit dibaca daripada sekarang di ruangan terang maupun gelap;
  - HUD yang menutupi musuh lebih lama dari perlu;
  - aset atau font pihak ketiga;
  - nama yang meniru game lain.

## 3. Batasan
- Kanvas HUD tetap `ScreenSpaceOverlay` dengan `CanvasScaler` acuan **480x270**, sehingga 1 px HUD = 1 px sprite dunia (16 PPU). Semua ukuran di dokumen ini memakai px acuan.
- Font dan ornamen digambar lewat script Python dan Pillow di `ArtSource/scripts/`. PNG hasil generate tidak diedit tangan.
- Tidak menambah paket Unity. Implementasi memakai uGUI `Text` dan `Font` kustom yang sudah ada di Unity.
- Bahasa: semua teks yang tampil di layar memakai bahasa Inggris. **Pengecualian:** tulisan dinding sang guru (`WallScript_Lantai1.asset`) dan komik pembuka tetap berbahasa Indonesia, tetapi memakai font baru. GDD tetap berbahasa Indonesia dan mencantumkan nama Inggris di samping nama asli.

## 4. Pendekatan (dipilih user: B)
| | Isi | Alasan |
|---|---|---|
| A. Rapi | Tata letak lama, hanya ganti font dan bahasa | Tercepat, tetapi datar dan tanpa art tambahan |
| **B. Relikui Makam** ✔ | Font baru ditambah ornamen bergaya game: lentera, sudut tulang, kartu ruangan berlilin, tengkorak penanda gelombang, CLEARED | Menarik, tetap terbaca, dan menyiapkan tempat untuk XP dan relic |
| C. Lentera Diegetik | Nyawa berupa lilin, skill di tengah bawah, tanpa angka | Imersif, tetapi sulit dibaca pengunjung expo baru dan dekat area tempur |

Koreksi user pada mockup B: **nama skill rata tengah di bawah slot**, dan **"ROOM 3/10" rata tengah di bawah minimap**.

**Implementasi font (keputusan Claude):** atlas PNG dan data glyph dibuat Python, lalu editor script Unity membangun aset `Font` kustom (`characterInfo`) yang dipakai `Text` biasa. Alternatif TextMeshPro ditolak karena seluruh kode HUD memakai `Text` (HudView, PickupCard, SlotChooser, FloatingLabel), dan TMP butuh atlas SDF atau bitmap serta mengubah setiap pemanggil.

## 5. Font
Dua font. Tepi gelap dan isi dua warna dipanggang langsung di atlas supaya tajam di setiap ukuran layar. Warna akhir diberi tint lewat `Text.color`:
- isi bagian atas putih, bagian bawah abu-abu terang;
- tepi `#07060B` 1 px di sekeliling huruf, ditambah bayangan 1 px ke bawah.

| Font | Ukuran glyph | Isi | Dipakai untuk |
|---|---|---|---|
| **Batu** | 5x7, kapital berpahat | A–Z, 0–9, `/ - · . ! ' :` | judul: kartu ruangan dan gelombang (digambar 2x = 14 px), CLEARED, nama boss (1x) |
| **Lilin** | 3x5 kapital; M dan W lebar 5; huruf kecil 3 px x-height dengan ekor 2 px | A–Z, a–z, 0–9, tanda baca umum termasuk `% + ( ) , ? "` | semua teks kecil: Room n/10, nama skill, kunci, seed, kartu item, panel slot, info peta, tulisan dinding |

- **Ukuran tampil:** Batu 2x tingginya 14 px (±5% tinggi layar, sekitar 56 px di 1080p). Lilin tinggi kapital 5 px (sekitar 20 px di 1080p).
- **Huruf kecil (keputusan Claude):** deskripsi kartu item terlalu melelahkan dibaca kalau semuanya kapital 3x5. Lilin punya huruf kecil untuk deskripsi dan tulisan dinding, sedangkan label HUD tetap kapital seperti di mockup.
- **Skala piksel:** 1x atau 2x bilangan bulat. Tidak ada ukuran pecahan.

## 6. Tata letak (480x270, margin 3–6 px)
| Posisi | Isi |
|---|---|
| Kiri atas | lentera elemen 12x16 di (4,3), lalu hati 16x16 mulai x=20. Di bawahnya dipesan: bar XP sumbu 48x3 dan label "LV n" (M4b), lalu baris relic 8x8 (M5). |
| Kanan atas | minimap di (-4,-4) dikelilingi **sudut tulang** (4 siku 6 px, warna tulang, bertepi gelap). "ROOM n/10" (Lilin) **rata tengah di bawah minimap**. |
| Tengah atas (sementara) | kartu ruangan, banner gelombang, CLEARED, bar HP mini boss (urutan tumpuk di §7) |
| Kiri bawah | dua slot skill 24x24 dengan **kunci Q/E di wajik kecil** di pojok kiri atas slot dan **nama skill rata tengah di bawah slot** |
| Kanan bawah | seed redup `#3A2F55` (Lilin) |

- **Memudar saat menghalangi (keputusan Claude, dari studi "HUD Safe Zone"):** grup kiri atas, kanan atas, dan kiri bawah turun ke alpha 0,4 dalam 0,15 detik saat posisi layar **pemain atau musuh hidup** berada di dalam kotak grup itu ditambah 4 px. Grup kembali ke alpha 1 saat sudah bebas. Kartu sementara di tengah atas tidak ikut memudar karena hanya tampil singkat.

## 7. Elemen sementara di tengah atas
Semua muncul dengan fade 0,25 detik, tampil, lalu fade 0,35 detik. Hanya satu yang tampil dalam satu waktu: yang baru menunggu yang lama selesai, kecuali bar HP boss.
1. **Kartu masuk ruangan** muncul saat pertama kali memasuki ruangan, termasuk ruang awal saat run dimulai. Tampil 1,6 detik.
   - Judul (Batu 2x, amber `#F2C27A` di atas dan `#B9874A` di bawah):
     - ruang musuh: "ROOM" + angka Romawi nomor ruang musuh (I–X);
     - ruang awal: "THE THRESHOLD";
     - ruang harta: "TREASURY";
     - ruang boss: "SEALED SANCTUM";
     - arena mini boss: memakai banner nama mini boss yang sudah ada, tanpa kartu ruangan.
   - Di bawah judul: garis hias emas dengan wajik di kedua ujung, lalu nama ruangan dalam Lilin kapital berwarna tulang (dari `RoomLayoutDefinition.displayName` versi Inggris, misalnya "GALLERY OF GRAVES"). Ruang awal, harta, dan boss tanpa subjudul.
   - Lilin kecil di kiri dan kanan judul. Nyalanya muncul berurutan dari kiri ke kanan (0,1 detik) dan berkedip lembut.
2. **Banner gelombang** muncul saat `WaveStarted`. Isinya "WAVE" + angka Romawi (Batu 2x, emas), lalu satu tengkorak penanda 5x5 per gelombang di ruangan itu: tengkorak gelombang yang sudah dan sedang berjalan menyala (tulang dengan mata merah), sisanya redup `#3A2F55`. Tampil 1,4 detik. Ruangan dengan satu gelombang tetap menampilkan "WAVE I" dan satu tengkorak.
3. **CLEARED** muncul saat `RoomCleared`. Teks "CLEARED" (Batu 1x, amber) diapit dua lilin yang menyala bersamaan dengan obor ruangan. Tampil 1,2 detik.
4. **Bar HP mini boss** tetap seperti M4c. Nama boss memakai Batu 1x.

## 8. Ornamen (semua dari `ArtSource/scripts/make_hud.py`)
| Sprite | Ukuran | Catatan |
|---|---|---|
| `hud_lantern_fire` | 12x16 | lentera tulang dengan api jingga/kuning; 2 frame nyala; untuk class lain nanti dibuat varian es dan petir |
| `hud_bracket` | 6x6 | satu siku tulang; dipakai 4x dengan rotasi atau flip |
| `hud_candle` | 5x13 | lilin tulang; frame padam, nyala 1, nyala 2 |
| `hud_skull_pip` | 7x7 | menyala dan redup, bertepi gelap |
| `hud_flourish` | 9-slice 1 px | garis emas bertepi gelap, dengan wajik 5x5 di kedua ujung |
| ~~`hud_key_diamond`~~ | 9x9 | dasar kunci Q/E (dihapus 10 Des 2026 atas permintaan user: Q/E kini tanpa latar, sama dengan LT/LB) |

Palet hanya dari GDD §7.1 dan Peta Lentera: tulang `#D9D1BD`/`#8F8678`, emas `#FFCC66`, amber `#F2C27A`/`#B9874A`, jingga `#FF8A3D`, merah `#E0474C`, ungu `#544280`/`#3A2F55`/`#8C7AC0`, tepi `#07060B`.

## 9. Teks bahasa Inggris
- **Data:** `displayName` dan `description` di aset musuh, mini boss, reaksi, relic, skill, dan ruangan diganti sesuai `reports/Daftar nama Inggris.md`. Deskripsi (17 buah) diterjemahkan Claude dengan istilah dari daftar itu.
- **Kode:** semua teks yang tampil di layar diterjemahkan, termasuk:
  - HUD, kartu item (`PickupCard`), panel pilih slot (`SlotChooser`), label melayang (`FloatingLabel`), dan info peta penuh ("ROOM n/10 · RELEASE TAB TO CLOSE" / "VIEW");
  - layar Tumbang (`FloorDirector.OnGUI`) dan debug `ArenaDirector.OnGUI`. Untuk keduanya cukup terjemahan teks; IMGUI tidak dipindah ke font baru, karena layar akhir yang baru dibuat di M5.
- **Tetap Indonesia:** isi `WallScript_Lantai1.asset` dan komik.
- **GDD:** tabel nama di GDD diberi kolom nama Inggris, dan riwayat versi ditambah.

## 10. Yang diserahkan ke pembuat
- Bentuk persis glyph huruf kecil Lilin dan glyph Batu yang belum ada di mockup, dengan ketentuan tetap terbaca di 1x.
- Bentuk akhir lentera, mengikuti ukuran dan palet di §8.
- Cara mendeteksi "musuh di dalam kotak grup": pakai registri musuh yang sudah ada, kalau ada.
- Penataan teks kartu item dan panel slot setelah font berganti, dengan syarat tidak ada teks terpotong.

## 11. Jawaban atas pertanyaan reviewer (keputusan Claude)
1. **Risiko Font kustom.** Rencana kerja dimulai dengan *spike* satu teks: aset `Font` kustom dari atlas Python dipasang di `Text`, lalu discreenshot di 1x dan 2x. Lulus kalau piksel tajam, tidak ada resampling, dan tepi tetap gelap setelah tint. Kalau gagal, fallback-nya komponen `PixelText` sendiri, yang menyusun `Image` per glyph dari atlas yang sama dan punya API `text`/`color`/`fontSize` yang mirip dengan `Text`. Pemanggil hanya mengganti tipe, dan logika tata letak di §6 tetap berlaku.
2. **Teks di dunia.** `WorldCanvas` (FloatingLabel, kartu item, tulisan dinding) adalah canvas world-space dengan skala `UnitsPerPixel`, sehingga 1 unit canvas = 1 px sprite. Kamera memakai `PixelPerfectCamera` (M1Builder). Jadi aturan 1x dan 2x bilangan bulat berlaku sama di HUD dan di dunia.
3. **Nomor ruang.** Kartu masuk ruangan memakai angka yang sama dengan "ROOM n/10", yaitu `FloorProgress.RoomNumber` (= ruang bersih + 1, maksimal 10), dalam angka Romawi. Arena mini boss tidak memunculkan kartu karena digantikan banner nama boss. Kartu hanya muncul saat **pertama kali** masuk ke sebuah ruangan, dan masuk ulang tidak memunculkannya lagi.
4. **Tinggi baris Lilin.** Satu baris 9 px: 5 px kapital, 2 px ekor, dan 2 px jarak. Jarak antarhuruf 1 px dan spasi 3 px. Deskripsi item paling banyak 3 baris di lebar kartu yang sekarang. Terjemahan yang lebih panjang dipendekkan, bukan dipotong otomatis.
5. **Memudar.** Yang dipakai adalah kotak `bounds` dari `SpriteRenderer` utama di layar (bukan pivot) untuk pemain dan setiap `Enemy.Active` (registri yang sudah ada). Mini boss ikut terhitung karena termasuk `Enemy`.
6. **Antrean tengah atas.**
   - Urutannya ikut kejadian.
   - Kalau kartu baru datang saat kartu lain sedang tampil, kartu lama dipercepat ke fade-out (0,2 detik) setelah sudah tampil minimal 0,6 detik. Jeda terlama sebelum kartu baru muncul 0,8 detik.
   - CLEARED selalu menggantikan banner gelombang yang masih tampil.
   - Kartu masuk ruangan tidak menunda gelombang pertama di gameplay, hanya banner-nya yang menunggu.

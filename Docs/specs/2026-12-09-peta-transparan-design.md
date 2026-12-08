# Peta Lentera tanpa latar (design singkat)

Tanggal: 9 Des 2026. Status: menunggu persetujuan user.
Mengubah spec `2026-12-08-peta-lentera-design.md` §5.1, §5.4, dan §5.5. Mockup: `reports/img/peta-transparan-perbandingan.png`, varian 2. Script mockup: `reports/img/peta_transparan_mockup.py`.

**Maksud.** Minimap dan peta penuh tidak boleh menutupi permainan. Musuh di gelap hanya terlihat dari mata merahnya, jadi mata itu harus tetap terlihat walaupun berada di belakang peta (permintaan user).

**Tujuan.** Kedua peta tanpa latar. Musuh di belakang peta tetap terlihat. Kotak, garis, dan ikon tetap terbaca di atas lantai gelap maupun ruangan yang sudah menyala.
**Bukan tujuan.** Pengaturan opasitas di menu, dan memperkecil area peta ke ruang yang diketahui.
**Anti-tujuan.** Kotak tenggelam di atas lantai yang terang. Mata musuh teredam oleh peta.

**Referensi.** Automap Diablo II (overlay garis transparan di atas permainan, pertarungan tetap berjalan), mode overlay Terraria, dan opasitas peta di Isaac. Rinciannya ada di riset percakapan 9 Des 2026.

**Pendekatan.**
| Cara | Untung | Rugi |
|---|---|---|
| **1. Sprite bingkai 9-slice** (dipilih user) | Jumlah objek hampir sama, piksel tetap tajam | Satu sprite baru dari script |
| 2. Empat Image tipis per bingkai | Tanpa sprite baru | Objek bertambah ±4x, kode posisi ribet |
| Efek `Outline` uGUI | (dibuang) | Tidak bisa membuat bingkai berlubang |

**Keputusan.**
- **Latar dihapus.**
  - Minimap: pelat `#0E0C16` dan bingkai pelat `#3A2F55` dihapus.
  - Peta penuh: penggelap layar 70% dan pelatnya dihapus.
  - Minimap tetap di kanan atas, peta penuh tetap di tengah.
- **Bingkai kotak berlubang.**
  - Sprite baru `hud_map_frame.png` 3x3 berupa bingkai putih 1 px dengan tengah kosong. Border 9-slice 1 px, dan Image memakai mode *Sliced*.
  - Bingkai diwarnai lewat `Image.color` dengan warna status yang sama seperti sekarang.
- **Isi kotak.**
  - Bersih: amber `#B9874A`.
  - Dikunjungi: `#1C1828`.
  - Terlihat: **kosong** (tanpa isian).
- **Tepi gelap `#07060B` 1 px.**
  - Berada di luar setiap kotak yang digambar, memakai sprite bingkai yang sama, 2 px lebih besar, di belakang bingkai.
  - Setiap garis sambungan mendapat persegi gelap 1 px lebih lebar di tiap sisi, di belakang garis.
  - Segel boss yang redup (bingkai putus-putus) tidak diberi tepi gelap, supaya tetap tampak samar.
- **Teks info peta penuh** diberi `Shadow` uGUI gelap (offset 1,−1 px acuan) supaya tetap terbaca tanpa pelat.
- Titik pemain, ikon, warna status, dan tombol Tab/View tidak berubah.

**Tes.**
- PlayMode:
  - minimap tidak lagi punya objek pelat;
  - peta penuh tidak lagi punya penggelap layar;
  - `CellColor` ruang terlihat transparan (alpha 0);
  - setiap kotak yang digambar punya tepi gelap aktif, dan setiap kotak tersembunyi tidak punya.
- Test lama tetap lulus.
- Visual: screenshot Play Mode di atas ruangan yang menyala dan di atas lantai gelap, dibandingkan dengan mockup varian 2.

**Diserahkan ke pembuat.** Urutan sibling elemen di `FloorMapView` (tepi gelap di bawah garis dan kotak), dan cara mengatur border 9-slice: di `PixelArtImporter` khusus file ini, atau di `.meta` lewat builder.

**Risiko.** Di ruangan menyala yang lantainya terang, isian amber ruang bersih bisa terlihat menyatu. Tepi gelap 1 px yang menjaganya, dan ini harus dicek di screenshot.

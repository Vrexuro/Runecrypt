# Desain: Peti di ruang mini boss dan ruang harta

Ditulis 16 Des 2026 dari percakapan dengan user. Tanda *(usulan)* berarti berasal dari Claude dan belum dibantah user. Ukuran: perubahan kecil.

## 1. Maksud
User ingin peti muncul juga di ruang mini boss, bukan hanya setelah boss. Sekarang hanya ada satu peti per run, dan mini boss hanya menjatuhkan hati penuh.

**Bukan tujuan:** peti di ruang musuh biasa, gambar peti baru, cutscene peti (M5c-2), dan perubahan HP boss (diputuskan setelah playtest).

**Anti-tujuan:** peti menghalangi jalan, atau Mimik mengejar pemain sampai ke ruangan lain.

## 2. Pendekatan
Keputusan isi:

| Isi peti mini boss | Akibat |
|---|---|
| 85% relic, 15% Mimik | Tanpa kutukan panjang |
| **70% relic, 15% Mimik, 15% kutukan (dipilih user 16 Des 2026)** | Sama dengan peti boss, lebih berisiko |

Cara membuat: memakai ulang prefab `BossChest` dan undian `BossChestRoll`, dipanggil `FloorDirector` saat mini boss kalah. Membuat jenis peti kedua ditolak karena isi, gambar, dan aturannya sama persis.

## 3. Peti mini boss
- Muncul satu kali setelah mini boss ke-5 dan ke-10 kalah. Hati penuh tetap jatuh. Peti boleh diabaikan.
- Gambar, kartu SEALED CHEST, tombol, dan getaran tanda Mimik sama seperti peti boss.
- Letak *(usulan)*: petak lapang terdekat dari pemain, minimal 3 petak dari pemain dan tempat mini boss tumbang, serta 4 petak dari pintu. (Semula titik terjauh; diubah saat uji di game karena petinya muncul di luar layar.)
- Undian memakai stream seed sendiri, `minichest`, supaya isi peti boss pada seed yang sama tidak bergeser *(usulan)*.
- Pintu tetap terbuka saat Mimik bangun, jadi pemain boleh kabur *(usulan)*. Mimik, relic, dan peti menjadi milik ruangannya: diam saat pemain pergi dan masih ada saat ia kembali.
- Kutukan tidak menumpuk: cahaya pemain tetap x0,8 walau terkena dua kali. Ini perilaku yang sudah ada.

## 4. Ruang harta *(usulan, belum ditegaskan user)*
- Satu peti di tengah menggantikan relic dan skill yang tergeletak. Setelah dibuka, relic dan skill muncul berdampingan di depannya. Pemain tetap hanya mengambil satu.
- Tidak ada undian Mimik atau kutukan. Kartunya "TREASURE CHEST", "Choose one of two.", supaya bisa dibedakan dari peti berisiko.

## 5. Dampak
- Dengan tiga peti berisiko per run, peluang bertemu minimal satu kutukan atau minimal satu Mimik masing-masing sekitar 39% bila semuanya dibuka (sekarang 15%).
- Relic per run bertambah sampai 2. Kekuatan pemain saat melawan boss dicek di playtest.

## 6. Pengujian
- Peti muncul setelah mini boss ke-5 dan ke-10, tidak setelah gelombang biasa, dan tidak muncul lagi saat ruangan dikunjungi ulang.
- Di ketiga peta arena, peti berada di petak lapang dan tidak menimpa pemain.
- Mimik dan relic dari peti adalah anak ruangan, jadi ikut nonaktif saat pemain pergi.
- Seed yang sama memberi isi yang sama, dan undian peti boss tidak berubah.
- Ruang harta: sebelum peti dibuka tidak ada hadiah; sesudahnya ada dua, dan mengambil satu melenyapkan yang lain.
- Dicek dengan tangkapan layar di game.

## 7. Diserahkan ke pembuat
Nama metode, susunan kode, dan pembaruan GDD bagian 6.4 serta daftar nama Inggris.

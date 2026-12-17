# Desain M5c-2: Cerita pembuka dan cutscene peti

Ditulis 17 Des 2026 dari percakapan dengan user. Tanda *(usulan)* berarti keputusan Claude yang belum ditegaskan user. Dokumen ini menggantikan §7 dan §8 di `2026-11-18-peti-pintu-cerita-design.md`.

## 1. Maksud
Pengunjung expo langsung masuk ke ruangan pertama tanpa tahu siapa dirinya dan mengapa makam itu gelap. Cerita pembuka menjawabnya sebelum permainan mulai. Cutscene peti memberi ketegangan sesaat sebelum isi peti terlihat.

**Tujuan**
- Cerita dimulai saat pemakan cahaya turun ke dunia (permintaan user).
- Seluruh cerita memakai pixel art seukuran pixel gim, dengan gerakan luwes (user, 17 Des 2026: versi halus ditolak karena tidak konsisten dengan gim).
- Pengunjung yang tidak ingin menonton bisa langsung bermain.

**Bukan tujuan:** suara narator, terjemahan, cerita untuk class lain, memutar cerita otomatis di layar judul (attract mode), dan mengubah cutscene Penyatuan atau Penutup.

**Anti-tujuan:** antrean booth tertahan oleh cerita, layar hitam atau macet bila cerita gagal diputar, dan gambar yang terasa berasal dari gim lain.

## 2. Yang sudah disetujui user
- Gaya "siluet dan cahaya", semua pixel, kanvas 320x180.
- Gambar diam dan uji gerak adegan 1–2 (14,5 detik). Patokannya disimpan di `ArtSource/codeart/m5c2_cerita/` (`uji_gerak.py`, `contoh_adegan2.png`).
- Sosok memakai bentuk Sang Pemadam; guru dan murid memakai sprite gim.

## 3. Pendekatan

| Cara memutar cerita | Untung | Rugi |
|---|---|---|
| **A. Video jadi, diputar VideoPlayer bawaan Unity** *(usulan, disarankan)* | Hasil sama persis dengan contoh yang disetujui. Kode Unity sedikit. Tanpa paket baru | Mengubah gambar berarti render ulang. File sekitar 15 MB |
| B. Lapisan sprite digerakkan CutscenePlayer | Bisa diubah di editor | Lipatan jubah, jari, dan cahaya bertingkat harus dibuat ulang; gerakannya kembali kaku |
| C. Semua frame sebagai sprite | Pixel selalu tajam | Sekitar 1.450 gambar, memori lebih dari 300 MB bila dimuat sekaligus |

Cutscene peti **tidak** memakai video. Ia terjadi di dalam ruangan, dengan lampu dan seed yang berbeda setiap kali, jadi memakai `CutscenePlayer` yang sudah ada. Unity Timeline di spec lama dibatalkan.

## 4. Enam adegan
Total sekitar 48 detik. Spec lama menyebut 20 detik untuk lima gambar diam; durasinya naik karena adegannya sekarang bergerak *(usulan)*. Narator adalah sang murid.

| # | Detik | Yang terlihat | Teks |
|---|---|---|---|
| 1. Turun | 0–5,5 | Malam di desa. Api menyala di puncak bukit Runecrypt. Bintang padam, sosok turun dari langit | *Malam itu, sesuatu turun dari langit.* |
| 2. Desa padam | 5,5–14,5 | Ia menyedot api di puncak bukit, jendela desa padam satu per satu, lalu menoleh ke lentera sang guru | *Ia lapar, dan ia memakan cahaya.* |
| 3. Api tertua | 14,5–22 | Tubuhnya luruh menjadi asap dan masuk ke pintu makam. Di lorong, obor padam berurutan dan para penjaga api tumbang. Jauh di bawah, satu tungku masih menyala | *Di dasar Runecrypt ada api yang lebih tua. Ia turun mencarinya.* |
| 4. Guru pergi | 22–31 | Sang guru memberi murid isyarat tinggal, lalu menuruni tangga. Cahaya lenteranya mengecil sampai hilang | *Guruku turun menghadapinya. Ia tidak kembali.* |
| 5. Lentera pulang | 31–39 | Murid menunggu dalam gelap. Lentera sang guru melayang naik sendirian, berisi satu bara yang condong ke arah makam | *Hanya lenteranya yang pulang, membawa satu bara.* |
| 6. Murid masuk | 39–48 | Murid mengambil bara itu; cahaya hangat pertama menerangi wajah tudungnya. Ia masuk, lalu muncul judul **RUNECRYPT** | *Kalau bara ini padam, tidak ada lagi cahaya.* |

- Adegan 3 menjelaskan mengapa sosok sebesar langit muncul sebagai boss berukuran biasa.
- Musuh Tulang di gim adalah penjaga yang tumbang di adegan 3. Bentuknya mengikuti sprite Tulang.
- Setiap teks tampil penuh paling sedikit 0,3 detik per kata. Detik di tabel boleh bergeser sampai 1 detik saat dianimasikan.
- Pergantian adegan lewat gelap sebentar, bukan larut, supaya pixel tidak bertumpuk.

## 5. Gambar dan suara
- Digambar script Python dan Pillow di `ArtSource/scripts/`, satu file bersama dan satu file per adegan. Tanpa model gambar dan tanpa aset luar.
- Kanvas 320x180, 30 frame per detik, dibesarkan tepat 6 kali tanpa dihaluskan ke 1920x1080 H.264, supaya warna pixel tidak luntur oleh kompresi.
- Warna dari palet gim. Pola titik ikut bergerak bersama bendanya supaya tidak berkedip.
- Suara memakai aset yang sudah ada di gim: ambien makam, lapisan musik, dan SFX. Dicampur menjadi satu jalur di dalam video.
- Teks **tidak** digambar di dalam video. Unity menampilkannya dengan font gim, jadi naskah bisa diperbaiki tanpa render ulang.

## 6. Pemutaran di gim
- START di layar judul memutar cerita, lalu memuat lantai 1. Berlaku untuk setiap START, karena satu START dianggap satu pengunjung baru.
- Diputar di atas scene `Judul`, jadi tidak perlu scene baru. Musik judul memudar saat cerita mulai.
- **Sekali tekan** (Enter, Space, F, klik, Esc, A, B, X, atau Start) melewati seluruh cerita. Setengah detik pertama diabaikan, dan tombol yang dipakai memilih START harus dilepas dulu. Petunjuk "PRESS TO SKIP" tampil di sudut bawah.
- Cutscene Penyatuan dan Penutup tetap memakai tahan 1 detik, karena keduanya terjadi sekali di ujung run.
- Suara mengikuti pengaturan MUSIC *(usulan)*.
- Rasio layar selain 16:9 memakai pita hitam, gambar tidak ditarik.
- **Kalau video gagal** atau belum siap dalam 3 detik, gim langsung memuat lantai 1 dan mencatat peringatan di konsol.
- **Data:** satu aset `StoryDefinition` berisi klip video dan daftar teks (mulai, selesai, isi). Class baru berarti satu aset baru, tanpa kode baru.

## 7. Cutscene peti
Berlaku untuk peti boss dan peti mini boss, setiap kali dibuka. Paling lama 2,5 detik.

| Bagian | Durasi | Yang terjadi |
|---|---|---|
| Pembuka, sama untuk semua isi | ±1 dtk | Kamera mendekat, peti bergetar makin cepat, cahaya pucat merembes dari celah tutup |
| Hadiah | ±1 dtk | Kilat emas, tutup terbuka, relic naik dari dalam lalu mendarat di depan peti |
| Mimik | ±1,2 dtk | Cahaya padam, dua mata merah menyala, gigi muncul, layar bergetar, raungan |
| Kutukan | ±1,2 dtk | Asap hitam menyembur dan cahaya pemain tersedot ke peti sebelum kutukan berlaku |

- Pembuka tidak boleh membocorkan isi. Getaran pelan tanda Mimik sebelum peti dibuka tetap ada.
- Pemain diam dan kebal, jam run berhenti, HUD disembunyikan. Semua itu sudah dilakukan `CutscenePlayer`.
- **Sekali tekan** langsung ke keadaan akhir. Untuk itu `CutsceneDefinition` mendapat pilihan "lewati dengan sekali tekan"; nilai bawaannya mati, jadi cutscene lain tidak berubah.
- Isi peti baru diberikan di akhir cutscene dan tetap diberikan tepat satu kali saat dilewati. Mimik baru menyerang setelah cutscene selesai.
- Undian isi, bobot, seed, dan aturan peti tidak berubah.
- Gambar baru: peti bercelah terang, kepala Mimik menganga, dan asap kutukan, dibuat dengan script.

## 8. Penyesuaian cerita di tempat lain
- **GDD §2.2:** "Sesuatu terbangun di dasarnya" menjadi Sang Pemadam turun dari langit, memakan api desa, lalu masuk Runecrypt mencari api tertua.
- **GDD §3.3, §6.4, dan §11:** komik 5 panel menjadi cerita pembuka enam adegan; cutscene peti tidak lagi memakai Timeline.
- **Tulisan dinding:** kesepuluh baris sudah diperiksa dan cocok, jadi tidak diubah. Baris 4 (*"Sesuatu di bawah sana menelan cahaya"*) sesuai adegan 3, dan baris 6 (*"Lenteraku mulai redup. Kukirim pulang…"*) menjelaskan adegan 5.
- **Roadmap:** status M5c-2 diperbarui.

## 9. Pemeriksaan
**Tes otomatis (EditMode)**
- START memulai cerita dan lantai dimuat tepat satu kali, baik cerita selesai, dilewati, maupun gagal.
- Tekanan di setengah detik pertama dan tombol yang belum dilepas tidak melewati cerita.
- Aset cerita punya klip, dan setiap teks berada di dalam durasi klip, tidak bertumpuk, serta cukup lama untuk dibaca.
- Ketiga hasil peti diberikan tepat satu kali, baik ditonton maupun dilewati. Panjang setiap cutscene peti tidak lebih dari 2,5 detik.
- Penyatuan dan Penutup tetap memakai tahan 1 detik.

**Dilihat langsung**
- Seluruh cerita di build exe: gambar, suara, teks, lewati, dan perpindahan ke lantai 1.
- Ketiga hasil peti di Play mode.
- User menilai gerakan tiap adegan baru sebelum dipasang.

## 10. Urutan kerja dan pengurangan
1. Pemutar cerita dengan adegan 1–2 yang sudah jadi, supaya jalurnya terbukti lebih dulu.
2. Adegan 3 sampai 6, masing-masing diperlihatkan ke user.
3. Cutscene peti.
4. GDD dan roadmap, lalu uji exe.

Kalau waktu kurang: hapus adegan 3, lalu cutscene peti. Waktu playtest (M6) tidak dikurangi.

## 11. Diserahkan ke pembuat
Susunan gambar dan gerak rinci di adegan 3–6, letak kamera peti, nama kelas, dan cara peti menemukan pemutar cutscene. Kalau pemutar tidak ada (misalnya di tes lama), peti terbuka langsung seperti sekarang.

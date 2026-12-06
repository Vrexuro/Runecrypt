# Ruangan terang setelah bersih (obor penjaga dan tulisan dinding): desain

Disusun 3 Des 2026 lewat brainstorming dengan user. Riset: `reports/Ruangan terang setelah bersih.md` (10 game 2D + 1 pembanding 2.5D).

## 1. Maksud

User ingin ruangan musuh menjadi terang setelah semua gelombangnya selesai, **tidak seketika**, dan **dengan alasan cerita**. Momen ini memberi rasa lega dan hadiah setelah bertarung, menjadi tanda yang terbaca dari jauh bahwa ruangan itu aman, dan menyampaikan cerita sang guru sedikit demi sedikit selama satu run.

Lore sudah menyediakan alasannya (GDD §2.2): Sang Pemadam memakan cahaya, obor padam satu per satu, dan para penjaga api bangkit sebagai pelayan kegelapan. Di akhir lantai 1 tungku makam menyala lagi. Fitur ini mengulang akhir lantai itu dalam skala kecil, ruang demi ruang.

## 2. Tujuan, bukan tujuan, anti-tujuan

**Tujuan**
- Setelah ruang musuh bersih, roh para penjaga yang dikalahkan (bara kecil) pulang ke obor-obor padam di dinding, obor menyala satu per satu, lalu seluruh ruangan menghangat.
- Setelah obor terakhir menyala, satu baris **tulisan dinding** dari sang guru muncul perlahan. Satu baris di **setiap** ruang musuh yang dibersihkan (keputusan user), urutannya tetap.
- Ruangan yang sudah terang tetap terang dan tulisannya tetap terbaca saat pemain kembali.

**Bukan tujuan**: tungku makam dan Gerbang Segel (M5), ruang boss, ruang awal, ruang harta, lantai kedua, terjemahan.

**Anti-tujuan**
- Memperlambat pemain: tidak ada jeda waktu, kunci input, kotak dialog, atau tombol "lanjut". Pintu tetap terbuka saat itu juga seperti sekarang.
- Ruangan yang tiba-tiba terang tanpa sebab yang terlihat.
- Ada area yang tampak terang tetapi dihitung gelap oleh aturan cahaya (GDD §5.5).
- Merah mata musuh (#E0474C) dipakai di obor, bara, atau tulisan.

## 3. Batasan
- Unity 6.3 URP 2D, Light2D, uGUI. Tanpa paket baru.
- Sprite lewat script Python + Pillow di `ArtSource/scripts/`, palet GDD §7.1. SFX lewat script Python (sintesis, seperti `make_sfx_pickup.py`).
- Logika di `Runecrypt.Core` dengan EditMode test (TDD) bila ada keputusan murni (misalnya pemilihan baris dan urutan obor).
- Konten sebagai data: naskah tulisan di aset data, bukan di kode. Menambah atau mengganti baris tidak mengubah kode.
- Animasi berjalan dengan waktu berskala (hit-stop ikut menahannya); hanya tampilan UI yang memakai waktu tak berskala bila perlu.

## 4. Pendekatan (dipilih user: A)

| | Cara | Untung | Rugi |
|---|---|---|---|
| **A** | **Lampu milik ruangan**: setiap ruang musuh punya satu lampu redup selebar ruangan (anak dari ruangan), mati sejak awal, menyala perlahan setelah obor terakhir | Penyimpanan saat kembali didapat gratis karena ruangan nonaktif ikut mematikan lampunya; `RoomFlash` tidak tersentuh | Satu lampu tambahan per ruangan (hanya satu yang aktif) |
| B | Satu Global Light scene dinaikkan atau diturunkan sesuai ruangan saat ini | Objek paling sedikit | `RoomFlash` harus diubah karena ia mengembalikan Global Light ke nilai awal yang tetap; pindah ruangan perlu mengatur ulang cahaya |
| C | Obor saja, tanpa cahaya ruangan | Paling sederhana | Ruangan tidak benar-benar terang, hanya tepi atasnya |

## 5. Yang sudah diputuskan

### 5.1 Kapan terjadi
- Dipicu saat ruang **musuh** bersih (`FloorDirector.RoomCleared`, termasuk ruang mini boss ke-5 dan ke-10). Ruang awal, ruang harta, dan ruang boss tidak ikut.
- Pintu terbuka saat itu juga seperti sekarang. Urutan cahaya berjalan sambil pemain bebas bergerak. *(keputusan Claude: hadiah, bukan jeda)*

### 5.2 Obor dinding
- Pengecap ruangan (`RoomStamper`) memasang **obor padam** di tembok atas setiap ruang musuh dengan jarak tetap, tidak di depan atau tepat di samping celah pintu atas (sel x 14–15). Usulan: 4 obor di x = 4, 9, 20, 25 pada baris tembok atas. *(angka keputusan Claude)*
- Sprite padam `wall_torch_dead` sudah ada (dari kit makam M2.5). Versi menyala dibuat baru: obor dengan lidah api 3 frame berkedip memakai warna api kit makam (jingga #FF8A3D → kuning #FFCC66 → kilau putih hangat #FFF0C8, sama dengan Anglo).
- Obor menyala memberi Light2D kecil yang hangat. Lampu ini hanya untuk tampilan; aturan cahaya ruangan diatur di §5.5.

### 5.3 Bara roh penjaga
- FloorDirector mencatat **posisi tempat musuh tumbang** di ruangan saat ini (bukan objek sisa mayat, karena sisa mayat dibatasi 30 dan yang lama dihapus).
- Saat ruangan bersih, satu bara naik dari setiap posisi tumbang terakhir, satu per obor. Bila jumlah musuh yang tumbang kurang dari jumlah obor, posisi dipakai ulang; bila tidak ada sama sekali, bara naik dari tengah ruangan.
- Bara: titik cahaya kecil hangat (sprite 4–6 px + partikel jejak), terbang melengkung ke obornya.

### 5.4 Urutan dan waktu *(angka keputusan Claude, disetel saat playtest)*
| Waktu sejak ruangan bersih | Yang terjadi |
|---|---|
| 0,6 dtk | Jeda supaya efek mati musuh terakhir selesai |
| 0,6–0,9 dtk | Bara naik pelan dari posisi tumbang |
| mulai 0,9 dtk | Bara terbang ke obor masing-masing, berangkat bergiliran tiap 0,25 dtk, lama terbang ±0,6 dtk |
| saat bara tiba | Obor menyala: kilatan kecil, bunyi "wuss" api, lidah api mulai berkedip |
| setelah obor terakhir | Lampu ruangan naik dari 0 ke penuh dalam 1,2 dtk; denting lembut tanda selesai |
| setelah lampu penuh | Tulisan dinding muncul perlahan dalam 1 dtk dan tetap tampil |
Total ±3,5 dtk. Tanpa guncangan layar.

### 5.5 Lampu ruangan dan aturan cahaya
- Satu Light2D per ruang musuh, anak dari ruangan, menutupi seluruh area 30×17, warna hangat redup, tanpa bayangan, intensitas usulan 0,35 di atas Global Light. *(angka keputusan Claude, disetel di laptop booth)*
- Setelah ruangan bersih, **seluruh ruangan dihitung terang** oleh aturan cahaya selama ruangan itu aktif, supaya tidak ada area yang tampak terang tetapi dihitung gelap. Saat ini aturan itu jarang berpengaruh karena musuh tidak muncul lagi di ruangan bersih, tetapi menjaga janji GDD §5.5 untuk konten kelak (misalnya Mimik atau lapisan lebih dalam).
- Cahaya aturan ikut menyala bersamaan dengan lampu ruangan (bukan sebelum), sehingga tampilan dan aturan selalu sama. Lampu kecil obor boleh tampak 1–2 dtk lebih dulu tanpa cahaya aturan, karena saat itu tidak ada musuh hidup *(keputusan Claude)*.
- Kutukan Redup dan radius cahaya pemain yang menyempit tidak memengaruhi lampu ruangan; keduanya hanya mengatur cahaya pemain *(keputusan Claude)*.

### 5.6 Tulisan dinding
- Suaranya milik **sang guru**: ia lewat lebih dulu dan menggores pesan dengan baranya. Tulisan bara hanya terbaca dalam cahaya, itulah sebabnya tulisan baru tampak setelah obor menyala.
- Urutan tetap mengikuti **jumlah ruang musuh yang sudah dibersihkan**: ruang bersih ke-n memperlihatkan baris ke-n. Ruangan menyimpan baris yang ia dapat, jadi saat dikunjungi lagi tulisannya sama.
- Tampil di dekat tembok atas bagian tengah, warna kuning hangat #FFCC66 dengan garis gelap supaya terbaca di ruang expo yang terang. Bisa dibaca sambil berjalan; tidak menghalangi tembakan atau musuh.
- Naskah disimpan sebagai data per lantai (10 baris). Lantai berikutnya kelak memakai daftar sendiri.
- **Lapisan lebih dalam** (setelah boss, GDD §9.4; keputusan user 3 Des 2026): obor, bara, dan lampu ruangan tetap berjalan sebagai hadiah, tetapi **tanpa tulisan**, karena naskah lantai 1 hanya cocok untuk turun pertama. Kedalaman tanpa daftar naskah berarti tanpa tulisan; FloorDirector perlu tahu kedalaman saat ini (default 1 sampai lapisan dalam dibuat).
- Ini memenuhi rencana "3 tulisan dinding MVP" di spec cerita (2026-11-18 §9), dan memindahkan petunjuk nasib guru mulai dari lantai 1.

**Naskah lantai 1 (disetujui user 3 Des 2026):**
1. *"Muridku, kalau kau membaca ini, baramu masih hidup."*
2. *"Para penjaga tidak mati. Mereka hanya lupa siapa diri mereka."*
3. *"Bebaskan mereka, dan api mereka akan pulang ke obor."*
4. *"Sesuatu di bawah sana menelan cahaya. Ia selalu lapar."*
5. *"Penjaga terkuat pun jatuh di sini. Jangan lengah."* (ruang mini boss ke-5)
6. *"Lenteraku mulai redup. Kukirim pulang selagi masih menyala."*
7. *"Ia meniru suara orang yang kau sayangi. Jangan menjawab."*
8. *"Aku mendengar napasnya di balik dinding ini."*
9. *"Kalau aku tidak kembali, jangan cari aku. Cari tungkunya."*
10. *"Tungku menunggu di ruang terdalam. Nyalakan, apa pun yang terjadi."* (ruang mini boss ke-10; tidak menunjuk pintu tertentu karena ruang bersih ke-10 belum tentu bersebelahan dengan ruang boss)

Baris 6 menyambung komik pembuka panel 4 (lentera guru yang pulang).

### 5.7 Bunyi
Tiga SFX sintesis baru: bara naik/terbang (desir lembut), obor menyala (wuss api pendek), dan denting selesai (nada hangat rendah). Dibuat lewat script Python di `ArtSource/scripts/`.

### 5.8 Kejadian tepi
- **Pemain keluar ruangan sebelum urutan selesai:** saat ruangan dinonaktifkan, urutan langsung dianggap selesai (semua obor menyala, lampu penuh, tulisan tampil), jadi saat kembali ruangan sudah terang.
- **Pemain mati selama urutan:** urutan boleh berlanjut di belakang layar Tumbang; restart memuat ulang scene.
- **Hit-stop atau panel pilih slot (waktu berhenti):** urutan ikut berhenti karena memakai waktu berskala.
- **Ledakan Cahaya di ruangan bersih** (Tiang Petir masih bisa dipicu): `RoomFlash` tetap bekerja seperti biasa di atas lampu ruangan.

## 6. Diserahkan ke pembuat
- Cara menyimpan status per ruangan (komponen di `RoomInstance` atau di FloorDirector).
- Bentuk lampu ruangan (Point Light besar tanpa bayangan atau Freeform seluas ruangan) dan cara mendaftarkan "ruangan terang" ke LightField.
- Bentuk tulisan (canvas world-space seperti kartu pickup, atau TextMesh), ukuran huruf, dan posisi persisnya, asalkan terbaca di 1080p dan tidak menutupi obor.
- Kurva terbang bara dan partikel jejaknya.
- Apakah posisi obor tetap di kode pengecap atau ditandai di peta teks. Obor hanya dipasang di sel tembok atas yang berbatasan dengan lantai di bawahnya; di peta yang tembok atasnya menjorok (misalnya `sulit_salib_makam`, `sedang_sudut_runtuh` tanpa cermin vertikal) obor boleh digeser ke sel terdekat yang memenuhi syarat.
- Pembaruan GDD: §2.2 cerita, §5.5 aturan cahaya, §7.1 visual, §7.2 audio, §9 level, baris versi.

## 7. Tes yang wajib
- Pemilihan baris tulisan: ruang bersih ke-n mendapat baris ke-n; lebih dari jumlah baris tidak error (perilaku pastinya diputuskan pembuat, misalnya berhenti di baris terakhir atau kosong).
- Ruang musuh hasil cap memiliki 4 obor padam di tembok atas, tidak menimpa celah pintu. Pengecualian (review akhir 3 Des 2026): dua peta yang tembok atasnya menjorok mendapat lebih sedikit (`sedang_sudut_runtuh` 3, `sulit_salib_makam` 2), karena obor tidak boleh berada di atas tembok padat; test `Slots_RealMapsAndMirrors` memeriksa semua peta dan cermin (minimal 2).
- Setelah ruangan bersih: obor menyala bergiliran, lalu lampu ruangan penuh, lalu tulisan tampil; sebelum bersih semuanya mati.
- Bara berangkat dari posisi tempat musuh tumbang.
- Setelah lampu penuh, titik mana pun di ruangan dihitung terang; sebelum itu tidak.
- Keluar ruangan di tengah urutan lalu kembali: ruangan sudah terang penuh dengan tulisan yang sama.
- Ruang awal, ruang harta, dan ruang boss tidak memasang obor dan tidak menyala.

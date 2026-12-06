# M4c Mini boss: desain

Disusun 3 Des 2026 lewat brainstorming dengan user. Riset wujud: `reports/Referensi wujud mini boss.md` (13 game 2D). Konsep visual: `ArtSource/prototype/m4c_konsep_halus.png` (script `ArtSource/scripts/codeart_m4c_refine.py`). Roadmap: `Docs/plans/2026-11-17-roadmap.md` (M4c, target ±10 Des, untuk sesi 23 prototipe).

## 1. Maksud

Saat ini ruang musuh bersih ke-5 dan ke-10 hanya berisi gelombang ×1,5 (`RoomPlan.MiniBossSlot`, spec M4a §6.9). M4c menggantinya dengan dua mini boss sungguhan supaya satu lantai punya **dua puncak sebelum Sang Pemadam**:

- **Ossuarium Hidup** (ruang bersih ke-5): para penjaga api yang jatuh menyatu menjadi gumpalan tulang. Puncak paruh pertama, dan tulisan dinding ke-5 ("Penjaga terkuat pun jatuh di sini") muncul tepat setelahnya.
- **Pemungut Sumbu** (ruang bersih ke-10): pelayan Sang Pemadam yang memunguti nyala api makam. Ujian terakhir sebelum boss, sekaligus pengantar tema "pemakan cahaya".

Mini boss juga menjadi tempat membangun bagian yang nanti dipakai Sang Pemadam (M5): pelacak fase, bar HP boss, telegraph area, panggil musuh, dan kebal sementara.

## 2. Tujuan, bukan tujuan, anti-tujuan

**Tujuan**
- Dua mini boss yang muncul di slot ke-5 dan ke-10, ke arah mana pun pemain pergi (hitungan ruang bersih, M4a §6.1).
- Rasa **puncak yang seru dan hampir pasti bisa dilewati** (keputusan user) untuk Ossuarium; Pemungut sedikit lebih berat.
- Aturan cahaya (GDD §5.5) menjadi bagian strategi, terutama di Pemungut Sumbu.
- Bar HP boss dan banner nama di HUD.

**Bukan tujuan M4c**
- Sang Pemadam, peti boss, Gerbang Segel (M5). Versi lapisan lebih dalam (HP +15% per kedalaman, GDD §9.3) mengikuti M5.
- Mini boss acak dari pool; saat ini slot ke-5 selalu Ossuarium dan ke-10 selalu Pemungut.
- Mengecilkan radius cahaya pemain (disimpan untuk fase 2 Sang Pemadam).

**Anti-tujuan** (gagal walau "jalan")
- Mini boss terasa curang: serangan tanpa telegraph, atau tidak terlihat di gelap.
- Mini boss macet atau tidak adil di salah satu dari 10 peta arketipe berpilar.
- Menambah mini boss baru butuh menulis ulang `FloorDirector` atau kode pemain (prinsip arsitektur CLAUDE.md).
- Pengunjung expo tumbang di Ossuarium dalam percobaan pertama sebagai hal biasa.

## 3. Batasan

- Unity 6.3 URP 2D, tanpa paket baru. Logika inti di `Runecrypt.Core` dengan EditMode test (TDD).
- Mini boss tetap memakai `Enemy` (`EnemyDefinition`): aturan cahaya, Terbakar, reaksi, angka damage, dan efek kena ikut otomatis.
- Pixel art lewat script Python di `ArtSource/scripts/` dengan codeart2d, lolos `--strict-qc`. SFX disintesis Python lebih dulu.
- Telegraph dan mata digambar di atas efek pemain (sorting order ≥ 9, aturan keterbacaan M2.6). Tidak ada merah terang selain mata musuh dan telegraph yang memang sudah memakai gaya tanda Mimik/kilatan Jubah Guntur.
- Ruang mini boss adalah peta arketipe acak dari kantong layout M4a (berpilar di tengah). Tidak ada peta khusus.

## 4. Pendekatan

| | Cara | Untung | Rugi |
|---|---|---|---|
| A | Skrip khusus per mini boss | Paling cepat untuk dua mini boss | Melanggar prinsip konten-sebagai-data, hampir tidak ada yang terpakai di M5 |
| B | Kerangka boss data penuh: tiap serangan aset data, disusun per fase di Inspector | Paling fleksibel | Paling besar di awal, berisiko melewati ±10 Des untuk satu orang |
| **C (dipilih user)** | **`Enemy` + data mini boss + pelacak fase di Core + komponen serangan kecil yang bisa dipakai ulang + otak tipis per boss** | Sang Pemadam memakai ulang fase, bar HP, telegraph area, panggil musuh; mini boss baru sebagian besar merakit prefab | Sedikit lebih lama dari A |

## 5. Yang sudah diputuskan

### 5.1 Alur ruang mini boss
1. Pemain masuk ruang musuh yang menjadi slot ke-5 atau ke-10. Pintu terkunci seperti biasa.
2. **Tidak ada gelombang biasa.** Setelah layar terang lagi dan jeda `firstWaveDelay`, intro mini boss ±1,5 dtk (5.3, 5.4). Selama intro mini boss kebal dan tidak menyerang; pemain tetap bebas bergerak.
3. Banner nama ("OSSUARIUM HIDUP" / "PEMUNGUT SUMBU") menggantikan banner gelombang, lalu **bar HP boss** tampil di tengah atas sampai mini boss mati. "Ruang n/10" tetap tampil.
4. **Ruangan bersih saat mini boss mati.** Musuh panggilan yang masih hidup ikut runtuh (efek mati masing-masing, tanpa dihitung pemain). Lalu alur ruangan terang M4a/2026-12-03 berjalan seperti ruang musuh lain (bara roh, obor, tulisan dinding ke-n).
5. Mini boss menjatuhkan **1 hati penuh (+2 HP)** memakai pickup hati yang sudah ada (keputusan Claude, disetujui user lewat gambaran).

### 5.2 Aturan bersama kedua mini boss *(angka keputusan Claude, disetel saat playtest)*
- Damage setiap serangan dan sentuhan: **1 HP (setengah hati)**.
- **Tidak terkena knockback** (berat), tetapi kedipan, angka damage, dan hit-stop tetap.
- Aturan cahaya berlaku penuh: Tersingkap +25%, gelap +20% kecepatan. Mata merah selalu tampak.
- Reaksi berlaku normal. Stun (Ledakan Cahaya) membatalkan serangan yang sedang ditelegraph. Buta membuatnya berjalan acak dan tidak menyerang, sama seperti musuh lain.
- Fase ditentukan oleh sisa HP (pelacak fase di Core). Saat melewati batas fase: **kebal 1 dtk** dengan kedipan, lalu efek fase.
- Ukuran: kanvas sprite 48x48 dengan tubuh terlihat ±40 px; Sang Pemadam nanti lebih besar lewat tangan asapnya (keputusan Claude).

### 5.3 Ossuarium Hidup (wujud O1, Gumpalan Tulang)
Bola tulang dan tengkorak dengan tengkorak besar bermata merah di puncak dan inti bara padam di tengah. HP **120** (±10× Tulang Penjaga). Target pertarungan 45–60 dtk.

| Fase (HP) | Perilaku |
|---|---|
| Intro | Serpih tulang dari lantai berkumpul ke titik spawn terjauh dari pemain, lalu menggumpal |
| **1 (100–67%)** | Mengejar pelan (memutari penghalang lewat `EnemyNav`). **Seruduk:** berhenti, garis telegraph terang 0,8 dtk ke arah pemain (arah dikunci), menggelinding lurus cepat sampai menabrak dinding, pilar, sarkofagus, atau nisan, lalu **pusing 1 dtk** (jendela membalas). Batas gelinding 1,5 dtk bila tidak menabrak apa pun. Jeda antar-seruduk ±3 dtk |
| Rontok (67% dan 33%) | Kebal 1 dtk, satu lapisan pecah (serpihan dan guncangan sedang), **2 Tulang Penjaga** bangkit di dekatnya (tetap di bawah batas 12 musuh hidup) |
| **2 (67–33%)** | Seperti fase 1, ditambah **Hujan Serpih** di antara seruduk: telegraph 0,5 dtk (tubuh bergetar), lalu 8 serpih tulang melingkar, lambat, berhenti di dinding |
| **3 (33–0%)** | **Inti terbuka:** inti menjadi sumber cahaya aturan kecil, jadi ia **selalu Tersingkap**. Kecepatan +25%, jeda seruduk ±2 dtk |
| Mati | Runtuh menjadi tumpukan tulang (sisa di lantai seperti abu Tulang Penjaga), inti padam terakhir |

### 5.4 Pemungut Sumbu (wujud P1, Pengumpul Lentera)
Sosok berjubah tinggi, mata merah di dalam tudung, galah berkait dengan **3 lentera berisi nyala curian**. HP **144** (±12× Tulang Penjaga). Target 60–75 dtk.

**Lentera curian (inti strategi).**
- Tiap lentera adalah sasaran kecil terpisah di galah (bagian yang bisa dipecah), pecah oleh **2 tembakan bola api dasar** atau hit skill apa pun. Damage ke lentera tidak mengurangi HP Pemungut.
- Lentera yang pecah menjatuhkan **nyala bebas** di lantai: sumber cahaya aturan radius 2 tile (Light2D dengan radius sama) yang bertahan sampai pertarungan selesai, dan membuat Pemungut **terhuyung 1 dtk**.
- Makin banyak lentera pecah, makin terang ruangannya: Pemungut lebih sering Tersingkap dan kehilangan bonus gelap. Lentera **opsional**: tubuh bisa dilukai langsung, hanya lebih lama.
- Kaca lentera dan mata selalu menyala (unlit), jadi Pemungut tidak pernah hilang di gelap.

| Fase (HP) | Perilaku |
|---|---|
| Intro | Muncul dari gelap di titik spawn terjauh, ketiga lentera menyala satu per satu |
| **1 (100–50%)** | Melayang pelan, menjaga jarak 2–4 tile. **Ayunan Galah:** telegraph busur 0,6 dtk di depannya, sapuan radius 1,8 tile, 120°. **Memungut** setiap ±10 dtk: mendatangi Anglo yang menyala atau Bara terdekat di ruangan, telegraph 0,5 dtk (nyala tersedot), lalu memadamkannya. Bisa dibatalkan dengan stun. Kalau tidak ada yang menyala, dilewati. Pemain bisa menyalakan Anglo lagi dengan api |
| **2 (50–0%)** | Ditambah **Nyala Dingin:** lingkaran telegraph di posisi pemain 0,8 dtk, lalu bola api biru gelap jatuh dan meledak radius 1,5 tile. Sekali saja saat masuk fase 2: memanggil **2 Pelita Sesat** dari gelap |
| Mati | Jubah jatuh lemas, lentera yang tersisa pecah, dan **semua nyala curian terbang ke obor ruangan** memakai bara roh fitur ruangan terang, sebelum lampu ruangan menyala |

### 5.5 Struktur kode (pendekatan C)
- **Core:** `MiniBossPhases` (atau nama setara) menghitung fase dari rasio HP dan daftar batas; event "masuk fase n" terpicu tepat sekali per batas, juga bila satu pukulan melewati dua batas. Diuji EditMode.
- **Data:** aset mini boss (nama banner, `EnemyDefinition`, batas fase, jumlah dan prefab musuh panggilan, durasi kebal fase, hadiah). Angka serangan di komponen prefab, bisa disetel di Inspector.
- **Komponen serangan yang bisa dipakai ulang:** seruduk bertelegraph garis, tembakan melingkar (memakai `EnemyShot`), ayunan busur bertelegraph, lemparan ke titik dengan lingkaran telegraph, panggil musuh, padamkan cahaya (Anglo dan Bara), dan bagian tubuh yang bisa dipecah (lentera).
- **Otak tipis per boss:** hanya mengaktifkan komponen sesuai fase. Menambah mini boss baru = merakit prefab plus satu otak kecil.
- **`Enemy`:** tambahan umum yang juga dipakai M5: keadaan kebal sementara, akses rasio HP, dan pilihan tanpa knockback.
- **`FloorDirector`:** slot mini boss memakai daftar mini boss (indeks 0 = slot ke-5, 1 = slot ke-10). Kalau daftar kosong atau entrinya kosong, tetap gelombang ×1,5 seperti sekarang (test M4a lama tetap berlaku).
- **`Brazier`:** bisa dipadamkan dari luar (saat ini hanya menyala oleh api dan kembali ke awal lewat `RoomEvents.Started`).
- **HUD:** bar HP boss dengan nama di tengah atas.
- **Debug:** menu `Runecrypt/Debug` untuk lompat ke ruang mini boss ke-5 atau ke-10 (memakai menu lompat ruang yang sudah ada).

### 5.6 Visual dan audio
- Sprite 48x48 dari konsep halus, dirapikan lewat codeart2d `--strict-qc`: diam (bergoyang 2–4 frame), telegraph serangan, pusing, dan mati. Lentera Pemungut adalah sprite terpisah (anak objek) supaya bisa pecah sendiri.
- Telegraph memakai gaya yang sudah ada (tanda Mimik, garis kilatan Jubah Guntur), digambar di atas efek pemain.
- SFX sintesis: gemuruh dan derak tulang (seruduk, rontok), desing serpih, desir ayunan galah, kaca pecah (lentera), desis padam (memungut), dentum nyala dingin, dan aksen banner mini boss.

### 5.7 Tes yang wajib
- Core: fase dari rasio HP, setiap batas terpicu tepat sekali, pukulan besar melewati dua batas.
- Lantai: slot ke-5 memunculkan Ossuarium dan slot ke-10 memunculkan Pemungut tanpa gelombang; daftar kosong = gelombang ×1,5; ruangan bersih saat mini boss mati dan musuh panggilan ikut runtuh; ruangan terang dan tulisan ke-5/ke-10 tetap jalan.
- Ossuarium: seruduk berhenti saat menabrak penghalang dan memberi pusing; rontok memanggil 2 Tulang Penjaga; fase 3 membuatnya Tersingkap.
- Pemungut: lentera pecah memberi sumber cahaya aturan dan terhuyung; memungut memadamkan Anglo yang menyala; stun membatalkan telegraph.
- Mini boss tidak terjebak di 10 peta arketipe: tiap peta, titik munculnya terjangkau dan seruduk tidak macet (uji di semua cermin).

## 6. Keputusan Claude (diperiksa user saat membaca)
- Angka HP (120, 144), durasi telegraph, jeda, dan kecepatan adalah angka awal untuk playtest.
- Musuh panggilan ikut runtuh saat mini boss mati, supaya ruangan langsung bersih dan momennya terasa tuntas.
- Mini boss tidak terkena knockback; status stun dan buta berlaku penuh.
- Intro tidak memadamkan Anglo (Anglo di ruangan yang belum bersih memang padam sejak `RoomEvents.Started`); intro Pemungut diganti lentera menyala satu per satu.
- Lentera pecah oleh 2 tembakan bola api dasar, terlepas dari bonus Tersingkap.
- Slot mini boss tetap urut (ke-5 Ossuarium, ke-10 Pemungut), tidak diundi.

## 7. Diserahkan ke pembuat
- Nama kelas dan bentuk aset data mini boss; letak bar HP di hierarki HUD.
- Cara mendeteksi "menabrak" saat seruduk (kontak fisika atau cast di depan) dan cara mencegah macet di sudut.
- Cara lentera menempel di galah dan bergoyang mengikuti animasi.
- Bentuk efek intro (serpih berkumpul, lentera menyala) dan banner.
- Jumlah frame animasi selama tetap terbaca dan lolos QA.

## 8. Perubahan dokumen yang menyertai
- GDD: §6 bagian baru "Mini boss" (ringkasan 5.1–5.4), §8.2 HUD bar HP boss, §9.1 baris mini boss (hapus "sampai itu gelombang ×1,5"), §14 baris versi.
- Roadmap: baris M4c menunjuk spec dan rencana ini.

## Addendum 3 Des 2026: telegraph seruduk "lajur yang terisi"
**Alasan.** Uji user: telegraph seruduk Ossuarium berupa kotak merah muda polos yang tidak memberi tahu *kapan* boss melesat, dan bisa lebih panjang dari jarak gelinding sebenarnya.

**Pendekatan** (dipilih user dari dua opsi):
- **A. Lajur yang terisi (dipilih).** Gaya Hades, Cult of the Lamb, dan Children of Morta.
- B. Chevron berjalan. Ditolak karena kurang jelas kapan boss bergerak.

**Desain.**
- **Tepi lajur:** garis tepi piksel tipis dan terang, selebar badan boss, dari tepi badan sampai ujung jalur. Sprite *sliced* digambar lewat codeart2d, unlit, sorting 9.
- **Isi:** warna merah-jingga transparan yang merambat dari boss ke ujung selama telegraph 0,8 detik. Saat isi penuh, boss melesat. Pemain bisa membaca "ke mana" dari tepi dan "kapan" dari isi.
- **Panjang:** jarak gelinding sebenarnya (kecepatan gelinding × batas 1,5 detik), dipotong di penghalang pertama. Bukan 8 tile tetap.
- **Tanda ujung:** tanda benturan kecil di titik tabrakan, hanya kalau jalur berhenti di penghalang.
- **Ancang-ancang tubuh:** mata bergetar selama telegraph, memakai cara yang sama dengan Hujan Serpih.
- **Test:** panjang lajur tidak melebihi jarak gelinding dan berhenti di depan pilar; isi bertambah dari dekat 0 ke penuh selama telegraph.
- **Di luar cakupan:** busur ayunan dan lingkaran Nyala Dingin Pemungut tetap seperti sekarang. Keduanya bisa memakai bahasa isian yang sama di putaran polish berikutnya.

## Addendum 4–6 Des 2026: tekanan, serangan jarak jauh, efek, dan SFX (hasil playtest)

**Masalah dari playtest user:** kedua mini boss kurang menantang dan jarang mengancam. Ada dua penyebab:
- jeda antar-serangan terlalu panjang;
- serangan bos jarak dekat, padahal pemain menyerang dari jauh (Pemungut hampir tidak pernah mengayun, karena ia menjaga jarak 2–4 tile sedangkan ayunannya hanya 1,8 tile).

Ketiga perubahan di bawah dicoba dulu sebagai spike, lalu disetujui user:

- **Tekanan.**
  - Jeda seruduk 3 → 1,5 detik (fase 3: 1 detik).
  - Fase 3 Ossuarium menyeruduk beruntun 2 kali.
  - Stun atau Buta hanya kena sekali setiap 5 detik (`EnemyDefinition.controlCooldown`).
- **Serangan jarak jauh.**
  - `RadialBurst` kini berbasis data: kipas atau cincin (`fanAngle`), arah ke pemain (`aimAtPlayer`), beberapa gelombang (`waves`, `waveGap`), putaran per gelombang (`spin`), dan titik asal (`origins`). Titik asal yang `BreakablePart`-nya pecah dilewati.
  - Ossuarium: Semburan Serpih, Spiral Tulang, dan cincin 12 serpih saat seruduk menabrak.
  - Pemungut: Rentetan Lentera (dari setiap lentera utuh), Nyala Dingin sejak fase 1, dan Pusaran Nyala di fase 2.
  - Rincian angka ada di GDD §6.5.
- **Efek.**
  - Profil umpan balik untuk muatan, tembakan, pembuka, dan benturan dinding.
  - Sinar muatan dan rune lantai.
  - Gelombang kejut (`ExpandFade`), kepulan, percikan, dan retakan lantai.
  - Peluru berputar dan berjejak, dengan cahaya biasa (bukan cahaya aturan).
- **SFX.** Hasil sintesis ditolak user karena terdengar buatan, lalu diganti potongan rekaman CC0 lewat `ArtSource/scripts/make_sfx_miniboss_cc0.py`.
- **Dihapus:** ArcSwing sapuan yang sempat ditambahkan di spike pertama.

**Test:**
- `Prefab_ValuesMatchSpec` (Ossuarium dan Pemungut) memeriksa angka dan pola baru.
- `RadialBurst_AimedFan_FiresCountTimesWaves_TowardPlayer` memeriksa kipas yang diarahkan ke pemain.
- `ControlCooldown_SecondStunInWindow_Ignored` memeriksa jeda kebal stun.
- Test ini ditulis setelah spike. Test jeda kebal stun sudah dibuktikan bisa gagal dengan mematikan aturannya sementara.

**Risiko yang belum diukur:**
- FPS saat banyak bara bercahaya di layar.
- Guncangan layar yang beruntun selama spiral.
- Ossuarium yang terpojok masih bisa menyeruduk ke penghalang berulang kali.

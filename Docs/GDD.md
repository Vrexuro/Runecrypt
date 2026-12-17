# GAME DESIGN DOCUMENT: RUNECRYPT

> Dokumen ini terus diperbarui. Struktur mengikuti template GDD dari dosen Pengembangan Gim (Game-Design-Document-Template dan materi Pertemuan 10).
> Versi 0.1, 17 November 2026. Riwayat perubahan ada di bagian 14.

| | |
|---|---|
| **Game Name** | Runecrypt (judul sementara, belum dicek apakah sudah dipakai game lain) |
| **Genre** | Roguelite action RPG berbasis ruangan, top-down shooter, dark fantasy |
| **Game Elements** | Menjelajah makam gelap ruang demi ruang, menembakkan sihir api, memakai cahaya untuk melihat musuh, memicu reaksi elemen dengan benda dan musuh di ruangan, mengumpulkan relic yang mengubah cara menyerang, naik level, mengalahkan boss, mengejar peringkat di leaderboard |
| **Player** | 1 pemain. Co-op lokal 2 pemain hanya jika waktu cukup. |

**High concept:** *Makam terkutuk yang menelan cahaya. Satu-satunya penerang adalah sihir api di tanganmu, dan setiap tembakan adalah senjata sekaligus lentera.*

---

## 1. Technical Specs

| | |
|---|---|
| **Technical Form** | 2D pixel art. Tile dan karakter 16x16 piksel, boss 48x48 piksel. |
| **View** | Top-down tiga perempat. Ruangan lebih besar dari satu layar (sekitar 30x17 tile); kamera mengikuti pemain tanpa keluar dari batas ruangan, lalu pindah ke ruangan berikutnya saat pemain lewat pintu (M2.6). |
| **Platform** | PC (Windows), build standalone |
| **Language** | C# |
| **Device** | Laptop. Di expo: 5 laptop dan 1 monitor eksternal. |
| **Engine** | Unity 6000.3.26f1 (Unity 6.3 LTS), Universal Render Pipeline dengan 2D Renderer |
| **Resolusi** | Referensi 320x180 dengan Pixel Perfect Camera, diperbesar bulat 6x menjadi 1920x1080 |
| **Target performa** | Kualitas grafis terbaik. Spesifikasi laptop expo tidak dijadikan batasan (keputusan user, 17 Nov 2026). Target 60 FPS di laptop pengembang (keputusan Claude). |
| **Input** | Unity Input System: keyboard + mouse, dan gamepad |

---

## 2. Game Play

Ruangan pertama hampir gelap total. Yang terlihat hanya lingkaran cahaya jingga di sekitar sang **Pyromancer** dan tulisan kontrol yang terukir samar di lantai batu. Pemain mengarahkan mouse dan menahan klik kiri. Bola api melesat dan menerangi lorong yang dilewatinya. Di ujung jalurnya, dua titik merah ikut menyala: mata seekor **Pelita Sesat** yang langsung menukik ke arah pemain.

Pintu di belakang tertutup jeruji. Pemain menekan Spasi untuk dash melewati serangan, lalu melihat **Genangan Beku** berkilau biru di sudut ruangan. Satu bola api diarahkan ke sana, dan genangan itu meledak menjadi **Uap** putih panas. Uap melukai musuh di dalamnya dan membuat mereka kehilangan jejak pemain. Ruangan sunyi lagi, jeruji terangkat, dan percikan bara dari setiap musuh yang tumbang terbang ke bar XP di pojok kiri atas.

Di ruangan-ruangan berikutnya musuh makin beragam. **Tulang Penjaga** berjalan lambat tapi pantang mundur. **Biarawan Beku** menembakkan serpih es dari kejauhan dan meninggalkan genangan es saat mati. **Jubah Guntur** berkedip-kedip penuh muatan listrik. Kalau Jubah Guntur terkena api, ia memicu **Ledakan Cahaya**: seluruh ruangan terang sesaat, dan semua musuh yang bersembunyi terungkap. Di ruang harta, pemain memilih relic seperti **Bara Kembar**, yang membuat setiap bola api terbelah dua. Saat naik level, pemain memilih satu dari tiga peningkatan api.

Setelah 10 sampai 14 ruangan, pemain sampai di depan **Sang Pemadam**: makhluk berjubah raksasa yang memakan cahaya. Ia memadamkan sebagian cahaya ruangan, dan serangannya ditandai lingkaran terang di lantai. Mengalahkannya membuka tangga ke **lapisan yang lebih dalam**: ruangan lebih gelap dan musuh lebih banyak, sampai pemain akhirnya tumbang. Nama pemain lalu dicatat di leaderboard booth.

### 2.1 Game Play Outline

| Bagian | Isi |
|---|---|
| **Opening the game application** | Layar judul dengan logo Runecrypt yang menyala di atas makam gelap. Pilihan: *Mulai*, *Leaderboard*, *Pengaturan*, *Keluar*. Kalau 60 detik tidak ada input, game masuk mode tontonan (attract mode) yang menampilkan leaderboard, lalu kembali ke layar judul. |
| **Game options** | Volume musik (MUSIC) dan bunyi (SOUND), masing-masing 10 tingkat, dari layar judul dan menu jeda (M5c-1). Petunjuk kontrol mengikuti perangkat terakhir, keyboard atau gamepad. Kecerahan (gamma) untuk ruang expo yang terang diputuskan di M6. |
| **Story synopsis** | Lihat bagian 2.2. |
| **Modes** | *Run* (mode utama). Setelah Sang Pemadam kalah, Gerbang Segel membawa pemain ke **Ruang Terdalam** untuk pertarungan terakhir melawan sang guru yang dirasuki; run berakhir di sana (M5b, 12 Des 2026). |
| **Game elements** | Bergerak, menembak, dash, skill elemen, cahaya, reaksi elemen, relic, level-up, ruangan acak, boss. Rinciannya di bagian 4–6. |
| **Game levels** | Satu lantai berisi 10–14 ruangan yang disusun acak dari prefab buatan tangan. Lapisan lebih dalam memakai prefab yang sama dengan tingkat kesulitan naik. Lihat bagian 9. |
| **Player's controls** | Lihat bagian 8.1. |
| **Winning** | Mengalahkan Sang Pemadam berarti run dianggap menang. Pemain lalu boleh lanjut untuk mengejar skor. |
| **Losing** | HP habis. |
| **End** | Layar akhir menampilkan hasil (CLEAR / BOSS / ROOM n), waktu, jumlah musuh, dan relic yang dikumpulkan. Pemain memasukkan nama 3 huruf, lalu leaderboard tampil dan kembali ke layar judul. |
| **Why is all this fun?** | (1) Cahaya adalah senjata. Setiap tembakan juga mengungkap musuh dan membuatnya lebih rentan, jadi menyerang dan melihat menyatu. (2) Reaksi elemen memberi momen "wah" yang bisa dipicu pemain secara sengaja dari benda di ruangan. (3) Relic bertumpuk membuat setiap run terasa berbeda. (4) Run pendek dengan leaderboard memancing pengunjung untuk mencoba lagi. |

### 2.2 Story Synopsis
Dahulu kala, Runecrypt adalah makam tempat para penjaga api disemayamkan. Suatu malam **Sang Pemadam** turun dari langit. Ia lapar, dan ia memakan cahaya: api di desa padam lebih dulu, lalu ia masuk ke Runecrypt mencari api tertua di dasarnya. Obor makam padam satu per satu, dan para penjaga bangkit sebagai pelayan kegelapan. Pyromancer terakhir turun ke makam membawa bara terakhir di tangannya. Cerita disampaikan lewat **cerita pembuka enam adegan (video pixel 48 detik, bisa dilewati dengan satu tombol; spec `Docs/specs/2026-12-17-m5c2-cerita-design.md`)** dan tulisan di dinding. Adegannya: (1) Sang Pemadam turun dari langit, (2) ia memakan api desa, (3) ia masuk ke makam dan menyedot api tungku, (4) sang guru menyuruh muridnya tinggal lalu turun, (5) hanya lenteranya yang pulang membawa satu bara, (6) sang murid mengambil bara itu dan turun. Pyromancer adalah murid penjaga api terakhir. Gurunya turun ke makam dan tidak kembali. Yang tersisa hanya lenteranya, berisi bara kecil yang condong ke arah makam.

**Cerita per lantai.**
- **Lantai 1:** musuh Tulang adalah para penjaga yang jatuh. Pemain mengalahkan wujud pertama Sang Pemadam. Tungku makam lalu menyala lagi, dan Sang Pemadam mundur ke bawah lewat Gerbang Segel.
- **Ruangan yang menyala lagi (3 Des 2026, spec `Docs/specs/2026-12-03-ruangan-terang-design.md`):** setiap ruang musuh yang dibersihkan menyala kembali. Roh para penjaga yang dikalahkan, berupa bara kecil, pulang ke obor-obor padam di dinding, obor menyala satu per satu, lalu ruangan menghangat. Setelah itu muncul satu baris **tulisan dinding** dari sang guru, yang menggores pesan dengan baranya dan hanya terbaca dalam cahaya. Ruang bersih ke-n selalu memperlihatkan baris ke-n, jadi 10 ruang musuh lantai 1 menceritakan turunnya sang guru sampai ruang terdalam. Naskahnya ada di aset `Data/Rooms/WallScript_Lantai1.asset`.
- **Ruang Terdalam (M5b, spec `Docs/specs/2026-12-11-m5b-akhir-run-design.md`):** setelah Sang Pemadam kalah, tungku arena menyala, peti boss dan Gerbang Segel muncul. Gerbang membawa pemain ke Ruang Terdalam. Di sana Sang Pemadam merasuki sang guru dan menyerap sisa Ossuarium Hidup dan Pemungut Sumbu (cutscene *Penyatuan*). Pemain melawan **THE FALLEN KEEPER**. Setelah ia kalah, kegelapan lepas, sang guru bebas dan menyerahkan baranya, tungku terakhir menyala, dan makam terang (cutscene *Penutup*). Lalu layar VICTORY.
- *Dihapus di M5b:* lantai lebih dalam dan "Lantai 3 sang guru" diganti Ruang Terdalam di lantai yang sama.

Naskah lengkap ada di `Docs/specs/2026-11-18-peti-pintu-cerita-design.md` §8–9.

### 2.3 Key Features
- **Cahaya adalah senjata.** Ruangan gelap gulita. Tubuh pemain dan setiap bola api adalah sumber cahaya. Musuh di gelap hanya terlihat dari mata merahnya dan bergerak lebih cepat, sedangkan musuh yang tersingkap cahaya menerima damage lebih besar (bagian 5.5).
- **Reaksi elemen dari lingkungan.** Api yang mengenai es memicu Uap, api yang mengenai petir memicu Ledakan Cahaya. Ruangan berisi genangan, tiang, dan musuh berelemen yang bisa dipakai pemain.
- **Relic yang mengubah cara menyerang.** Split, pierce, bounce, homing, dan lainnya. Efeknya bertumpuk dan terlihat langsung pada proyektil.
- **Satu lantai sampai boss 3 fase sekitar 20 menit**, lalu lanjut tanpa batas untuk pemain yang jago (bagian 9.4).
- **Leaderboard expo** dengan nama 3 huruf ala arcade.
- **Semua aset buatan sendiri.** Pixel art dan suara dibuat lewat script, jadi gayanya konsisten.

---

## 3. Design Document

### 3.1 Design Guidelines
1. **Gelap tapi terbaca.** Ruang expo terang dan layar laptop sering silau. Pemain dan musuh diberi rim light (garis tepi terang), mata musuh selalu menyala, dan telegraph serangan memakai warna terang. Kecerahan diuji langsung di laptop yang dibawa ke expo.
2. **Bisa dipahami dalam 30 detik tanpa penjelasan.** Kontrol terukir di lantai ruangan pertama. Reaksi pertama dipicu di ruangan tutorial.
3. **Orisinal.** Struktur ruangan acak dan relic bertumpuk mengikuti genre roguelite berbasis ruangan yang dipopulerkan The Binding of Isaac. Tema, karakter, art, item, musik, dan layout ruangan dibuat sendiri dan tidak meniru game tersebut.
4. **Konsisten secara visual.** Semua sprite memakai satu palet dan ukuran 16x16 (boss 48x48). Utamakan makhluk melayang atau berjubah supaya animasinya realistis untuk dibuat. Juice dikerjakan di engine: flash putih saat kena damage, squash and stretch, dissolve saat mati, hit-stop, dan screen shake.
5. **Mudah ditambah.** Relic, musuh, reaksi, upgrade, ruangan, dan class berupa data (ScriptableObject) dan prefab. Menambah konten baru tidak mengharuskan mengubah kode pemain. Lihat bagian 12.
6. **Kualitas grafis terbaik.** Bayangan dinamis, banyak sumber cahaya, dan efek partikel dipakai penuh, tanpa mode kualitas rendah (keputusan user, 17 Nov 2026).

### 3.2 Game Design Definitions
- **Fokus utama:** bertahan dan membersihkan ruangan di dalam gelap dengan memanfaatkan cahaya dan reaksi elemen.
- **Ruangan bersih:** semua musuh di ruangan mati. Jeruji pintu terbuka dan hadiah ruangan muncul.
- **Transisi antar ruangan:** pemain berjalan melewati pintu yang terbuka. Kamera pindah ke ruangan baru (di dalam ruangan kamera mengikuti pemain) dan pintu ruangan baru (kalau ada musuh) tertutup setelah pemain masuk.
- **Akhir lantai (M5b):** setelah Sang Pemadam kalah, Gerbang Segel (Interact, kartu DESCEND) memindahkan pemain lewat fade ke Ruang Terdalam di scene yang sama. Tidak ada lantai baru.
- **Seed:** kode 8 karakter (misalnya `K7Q2-9XMA`) yang menentukan isi satu run: susunan lantai, urutan titik spawn, tawaran relic, isi peti, dan jatuhan. Setiap run mendapat seed acak baru. Run dengan seed yang sama berisi hal yang sama, tetapi jalannya pertarungan tetap ditentukan pemain. Rinciannya di bagian 9.1.
- **Menang:** sang guru (THE FALLEN KEEPER) kalah di Ruang Terdalam dan cutscene penutup selesai.
- **Kalah:** HP pemain mencapai 0.
- **Skor (M5b):** `min(ruang bersih, 10) × 100 + 500 bila Sang Pemadam kalah + musuh × 10`, ditambah `1000 + maks(0, 1500 − detik)` bila menang. Jam run tidak berjalan selama jeda, panel yang menghentikan waktu, dan cutscene, lalu berhenti permanen saat sang guru kalah (menonton cutscene tidak menurunkan skor). *Angka awal, disetel saat playtest. (keputusan Claude)*

### 3.3 Game Flowchart

```mermaid
flowchart TD
    A[1. Layar Judul] -->|Mulai| B[2. Cerita pembuka, bisa dilewati]
    A -->|Leaderboard| L[8. Leaderboard]
    A -->|Pengaturan| S[Pengaturan]
    A -->|60 detik diam| L
    B --> C[3. Ruang Tutorial]
    C --> D{4. Ruangan berikutnya}
    D -->|Ruang musuh| E[5. Pertarungan: pintu terkunci]
    E -->|Musuh mati: XP masuk, level naik = poin| E
    E -->|Kapan saja, tombol C / Y, dunia tetap berjalan| U[Popup: pilih 1 dari 3 upgrade] --> E
    E -->|Semua musuh mati| F[Hadiah: hati]
    F --> D
    D -->|Ruang harta| T[Pilih relic] --> D
    D -->|Ruang boss| G[6. Sang Pemadam, 3 fase]
    G -->|Boss kalah| P[Tungku arena menyala, peti boss: hadiah / Mimik / kutukan] --> H[7. Gerbang Segel]
    H --> R[Ruang Terdalam: cutscene Penyatuan] --> K[THE FALLEN KEEPER, 3 fase]
    K -->|Kalah| Z[Cutscene Penutup] --> I[Layar Akhir]
    K -->|HP habis| I
    E -->|HP habis| I
    G -->|HP habis| I
    I --> N[Masukkan nama 3 huruf] --> L
    L --> A
```

| No. | Elemen flowchart | Dibahas di |
|---|---|---|
| 1 | Layar Judul | 8.2 |
| 2 | Layar Cerita | 2.2 |
| 3 | Ruang Tutorial | 9.2 |
| 4 | Generator ruangan | 9.1 |
| 5 | Pertarungan | 4, 5, 6 |
| 6 | Boss | 6.3 |
| 7 | Gerbang Segel dan Ruang Terdalam | 6.4, 9.3 |
| 8 | Leaderboard | 8.2 |

---

## 4. Player Definition

**Pyromancer** adalah penyihir api berjubah, penjaga bara terakhir. Ia satu-satunya class di MVP. Frost Warden (es) dan Stormcaller (petir) masuk daftar "jika waktu cukup". Ketiga nama class dipertahankan (keputusan user, 25 Nov 2026): "Pyromancer" adalah istilah fantasi umum, dan Stormcaller berbeda dari Stormwarden/Stormblade di Soul Knight Prequel.

### 4.1 Player Definitions

| Definisi | Nilai awal | Keterangan |
|---|---|---|
| **Health** | 6 HP, tampil sebagai 3 hati (1 hati = 2 HP) | Kena serangan biasa −1 HP. Serangan boss −2 HP. |
| **Weapon: Bola Api** | Damage 3, 3 tembakan/detik, jangkauan 7 tile | Menembak ke arah bidikan. Memberi status **Terbakar** (1 damage/detik selama 2 detik). Bola api memancarkan cahaya radius 1,75 tile (M2.6) dan meninggalkan ekor bara. |
| **Skill: Kobaran** | Cooldown 6 detik | Cincin api di sekitar pemain dengan radius 2,5 tile dan damage 6. Cahayanya menerangi radius 4,5 tile selama 1 detik (M2.6), lebih luas dari radius damage supaya musuh di tepi ikut Tersingkap. Kobaran dihitung sebagai api, jadi bisa memicu reaksi. |
| **Skill senjata (2 slot)** | Q/LT dan E/LB, cooldown per skill | Serangan tambahan berelemen api yang dipungut di makam (bagian 5.6). Bola api tetap serangan dasar tanpa cooldown, Kobaran tetap skill bawaan. |
| **Action: Dash** | Jarak 3 tile, cooldown 0,8 detik | Kebal serangan (i-frame) selama 0,2 detik. |
| **Cahaya pemain** | Radius 3 tile, jingga hangat | Sumber cahaya utama. Musuh di dalamnya Tersingkap (bagian 5.5). Radius bisa naik lewat relic atau upgrade, dan turun di lapisan dalam atau fase 3 boss. |
| **Kecepatan gerak** | 5 tile/detik | |

*Semua angka adalah titik awal dan akan disetel saat playtest.*

### 4.2 Player Properties

| Properti | Bisa berubah karena | Feedback ke pemain |
|---|---|---|
| HP | Serangan musuh, Jantung Tungku | Sprite flash putih, layar sedikit berguncang, hati di HUD pecah. Saat HP tinggal 1 hati: detak jantung terdengar dan tepi layar memerah. |
| Damage dan laju tembak | Relic, upgrade | Proyektil membesar atau warnanya makin terang, suara tembakan makin berat |
| Radius cahaya | Relic, upgrade, kedalaman, boss | Lingkaran cahaya melebar atau menyempit secara halus |
| XP dan level (maks. 10) | XP masuk saat musuh mati (Tulang Penjaga 1, Pelita Sesat 1, Biarawan Beku 2, Jubah Guntur 2, Mimik 3, mini boss 10); XP ke level berikutnya 5 + 3 × level | Percikan bara terbang dari musuh ke bar sumbu XP. Saat naik level: bar berkilat, teks LEVEL UP, suara lonceng, dan petunjuk "[C] +n" berkedip di samping label LV. Tidak ada popup otomatis. |
| Cooldown Kobaran dan dash | Relic, upgrade (cooldown Kobaran paling rendah 50% dari dasar) | Ikon di HUD terisi, lalu berkedip saat siap |

### 4.3 Player Rewards (power-ups dan pick-ups)
- **XP:** masuk langsung saat musuh mati, tanpa orb yang harus dipungut (keputusan user 10 Des 2026, spec `Docs/specs/2026-12-10-m4b-progres-pemain-design.md`). Minion yang runtuh karena mini boss mati tidak memberi XP.
- **Hati:** kadang jatuh dari musuh, memulihkan 2 HP.
- **Hati kecil dari Guci Abu** (spec `Docs/specs/2026-12-02-pickup-dan-interaksi-design.md`, cara Nuclear Throne, menggantikan Bara Pemulih 2 Des 2026): peluang 20% + 50% × (HP hilang ÷ HP maksimal), dan setelah 3 guci berturut-turut gagal selama pemain terluka, guci berikutnya pasti menjatuhkan hati *(angka awal Claude, disetel saat playtest)*. Undian dari stream `loot`. Hati 8×8 px (inti putih hangat, tepi jingga, bukan merah) terlempar 0,8–1,2 tile menjauhi guci tanpa menembus dinding, memantul sekali, bisa diambil 0,25 dtk setelah mendarat, lalu ditarik magnet 1,5 tile dan memulihkan 1 HP (setengah hati). **HP penuh:** hati tetap di lantai tanpa batas waktu dan tanpa magnet; disentuh memberi dorongan kecil, bunyi pelan, dan teks "HP penuh". Ruangan yang ditinggal tetap menyimpan hatinya.
- **Relic dan skill di lantai** tidak terambil dengan sentuhan: saat didekati muncul kartu info, dan diambil dengan tombol Interact (F / X). Lihat bagian 5.6 dan 8.2.
- **Relic:** sebelum boss didapat di ruang harta (pilih 1 dari 2) dan dari peti mini boss (bagian 6.4, keputusan user 16 Des 2026). Setiap lantai pasti punya 1 ruang harta, dan ruang harta kedua hanya muncul dengan peluang 10% (keputusan user 18 Nov 2026; angka 10% usulan Claude, disetel saat playtest). Jadi dapat 2 relic sebelum boss itu jarang, tapi bisa. Ruang musuh tidak menjatuhkan relic. Daftarnya di bagian 5.2.
- **Upgrade level-up:** setiap level memberi 1 poin yang disimpan. Poin dipakai kapan saja lewat popup (C / Y) untuk memilih 1 dari 3 upgrade. Daftarnya di bagian 5.3.
- **Skill senjata:** pickup berwarna kelangkaan (bagian 5.6). Sejak M4a, relic dan skill hanya ada di ruang harta: dua tumpuan (satu relic, satu skill), ambil satu dan yang lain lenyap. Sejak 16 Des 2026 keduanya baru muncul setelah peti TREASURE CHEST dibuka; peti ini selalu aman. Ruang musuh tidak memberi hadiah. Arena prototipe M1 masih memakai hadiah bergantian per ruangan.
- **Peti boss:** muncul setelah boss kalah. Isinya diundi: hadiah relic (70%), Mimik (15%), atau kutukan kecil (15%). Detail di bagian 6.4.

---

## 5. Mekanik Inti

### 5.1 Elemen dan Reaksi
Pemain hanya memakai **api**. Elemen kedua datang dari **ruangan dan musuh**. Setiap target (musuh atau benda) bisa punya elemen bawaan. Kalau target berelemen es atau petir terkena serangan api, reaksi terjadi di posisi target.

| Reaksi | Pemicu | Efek | MVP? |
|---|---|---|---|
| **Uap** | Api + Es (Genangan Beku, Kristal Es, Biarawan Beku) | Awan uap radius 2,5 tile selama 3 detik, 2 damage per 0,5 detik. Musuh di dalam uap **buta**: kehilangan jejak pemain dan berjalan acak. | Ya |
| **Ledakan Cahaya** | Api + Petir (Tiang Petir, Jubah Guntur) | Ledakan radius 3 tile dengan damage 10 dan stun 0,5 detik. **Seluruh ruangan terang selama 1,5 detik** dan semua musuh terlihat. Hit ledakan tidak berelemen, jadi Jubah Guntur yang terkena tidak ikut meledak (tidak ada reaksi berantai). Kilat dihitung lebih dulu, jadi musuh yang terkena sudah Tersingkap (+25%, *keputusan Claude*). Tampilan: Global Light naik ke putih-ungu terang lalu memudar dalam 0,4 detik terakhir; aturan terang berakhir bersamaan dengan pudar (keputusan user 1 Des 2026: memudar, tapi tidak lama). Beberapa ledakan sekaligus memakai satu kilat dengan durasi terpanjang, tanpa menumpuk kecerahan. | Ya |
| **Shatter** | Es + Petir | Damage besar ke target beku | Tidak, menunggu class kedua |

Aturan reaksi *(keputusan Claude, dicek user)*:
- **Reaksi tidak melukai pemain.** Pengunjung expo boleh bereksperimen tanpa takut.
- **Musuh berelemen punya muatan.** Setelah memicu reaksi, muatannya kosong selama 4 detik (sprite memudar) dan serangan api biasa berlaku seperti biasa. Dengan begitu Biarawan Beku tidak memicu Uap pada setiap tembakan.

Benda reaksi di lingkungan:
- **Genangan Beku:** tile lantai yang memicu Uap lalu hilang. Muncul kembali setelah 8 detik.
- **Kristal Es:** benda yang bisa dihancurkan. Memicu Uap sekali, lalu pecah. Pecahannya memberi 4 damage ke musuh dalam 1,5 tile dan **tidak melukai pemain** (M3a, *keputusan Claude*: konsisten dengan "reaksi tidak melukai pemain"). Arena prototipe punya dua Kristal Es.
- **Tiang Petir:** benda permanen. Memicu Ledakan Cahaya, lalu perlu 5 detik untuk mengisi muatan lagi. Saat penuh, ujungnya berkilat sehingga juga menjadi sumber cahaya kecil (radius 1,25 tile, *keputusan Claude*). Tiang tetap padat selama mengisi, jadi bola api tetap berhenti di sana. Arena prototipe punya dua Tiang Petir (M3b).
- **Kristal Es dan Tiang Petir juga melukai musuh di dekatnya** (M3, pelajaran dari Soul Knight, keputusan user 25 Nov 2026). Untuk Tiang Petir, ini dipenuhi oleh Ledakan Cahaya itu sendiri (10 damage dalam 3 tile), tanpa damage tambahan (M3b, rekomendasi Claude, diterima user 1 Des 2026). Pemain punya alasan memancing musuh ke dekat benda itu. Pemain sendiri tidak terluka, sesuai aturan "reaksi tidak melukai pemain" (disetujui user bersama rencana M3a, 25 Nov 2026).

### 5.2 Relic (15 untuk MVP)

| # | Nama | Kelangkaan | Efek |
|---|---|---|---|
| 1 | **Bara Kembar** | Langka | Setiap tembakan mengeluarkan 2 bola api yang menyebar 10° (split) |
| 2 | **Taring Obsidian** | Biasa | Bola api menembus 1 musuh tambahan (pierce) |
| 3 | **Cermin Retak** | Langka | Bola api memantul dari dinding 2 kali (bounce) |
| 4 | **Mata Ngengat** | Langka | Bola api berbelok perlahan ke musuh terang terdekat (homing) |
| 5 | **Sumbu Panjang** | Biasa | Jangkauan +30%, cahaya bola api lebih lebar |
| 6 | **Lilin Ganda** | Biasa | Laju tembak +20% |
| 7 | **Abu Pekat** | Biasa | Durasi Terbakar +2 detik |
| 8 | **Arang Berat** | Biasa | Bola api +40% lebih besar dan damage +20%, tapi 15% lebih lambat |
| 9 | **Lentera Tulang** | Biasa | Radius cahaya pemain +25% |
| 10 | **Jantung Tungku** | Langka | Max HP +2 (satu hati) dan pulih penuh |
| 11 | **Mahkota Asap** | Biasa | Radius dan durasi Uap +50% |
| 12 | **Gema Guntur** | Biasa | Ledakan Cahaya: radius +1 tile, terang +1 detik |
| 13 | **Sayap Jelaga** | Biasa | Cooldown dash −30%. Setiap dash selesai meninggalkan 3 petak api di jalurnya selama 2 detik: 2 damage api per 0,5 detik ke musuh di atasnya, ditambah Terbakar. Petak bercahaya kecil (0,75 tile) dan tidak melukai pemain |
| 14 | **Rantai Nyala** | Langka | Musuh yang mati saat Terbakar menularkan Terbakarnya ke 1 musuh **terang** terdekat dalam 4 tile (aturan cahaya 2), dengan garis api singkat. Sasaran yang lalu mati ikut menularkan lagi. Musuh panggilan yang runtuh bersama mini boss tidak menularkan |
| 15 | **Tengkorak Pijar** | Langka | Satu tengkorak mengorbit pemain pada jarak 1,5 tile, satu putaran per 2 detik. Sentuhan memberi 3 damage api (tanpa Terbakar) dengan jeda 0,5 detik per musuh. Cahayanya radius 1 tile, jadi musuh yang disentuh ikut terang. Tidak menahan tembakan musuh |

**Kelangkaan** (M4b-2a, 10 Des 2026): relic Biasa dan Langka diundi dengan bobot 3 : 1 di semua tempat relic muncul (ruang harta, peti, hadiah Mimik), memakai stream yang sama seperti sebelumnya. Kartu relic Langka bertuliskan "RELIC · RARE". Relic 13–15 dibuat sebagai prefab perilaku yang dipasang ke pemain saat diambil (`RelicDefinition.behaviour`), jadi relic berperilaku baru cukup berupa prefab baru tanpa mengubah kode pemain. Angka relic 13–15 keputusan Claude, disetel saat playtest.

Relic bertumpuk: dua relic split menambah jumlah proyektil. Ikon relic tampil di HUD. *Jika waktu cukup:* relic terkutuk dari Shrine (contohnya **Lidah Kegelapan**: damage +50% tapi radius cahaya −40%), dan total 30 relic.

### 5.3 Upgrade Level-up (M4b-1, pilih 1 dari 3)
Level maksimal 10. XP ke level berikutnya = 5 + 3 × level (8, 11, 14, …). Setiap level memberi 1 poin. Tombol **Upgrade (C / Y)** membuka popup kecil di bawah layar; **dunia tetap berjalan**, musuh tetap bergerak, dan pemain masih bisa bergerak tetapi tidak menembak selama popup terbuka (keputusan user 10 Des 2026: membuka popup di tengah pertarungan ada risikonya). Tawaran 3 kartu diundi dari stream `upgrade` dan terkunci sampai dipilih, jadi menutup lalu membuka ulang tidak mengganti pilihan. Popup tidak bisa dibuka saat jeda, saat peta penuh terbuka, saat mati, atau tanpa poin (bunyi "tidak bisa").

Untuk sekarang hanya jalur **api** dan **cahaya** (keputusan user 10 Des 2026). Setiap upgrade punya 3 tingkat dan bertumpuk:

| Upgrade | Jalur | Efek per tingkat |
|---|---|---|
| **Api Membara** | Api | Damage bola api +10% |
| **Bara Tak Padam** | Api | Damage Terbakar +25% (berlaku untuk Terbakar baru) |
| **Napas Tungku** | Api | Cooldown Kobaran −10% (paling rendah 50%) |
| **Cahaya Melebar** | Cahaya | Radius cahaya pemain +10% |
| **Sorot Tersingkap** | Cahaya | Musuh terang menerima damage +5% tambahan |
| **Lidah Terang** | Cahaya | Cahaya bola api +20% |

Tambahan M4b-2a (10 Des 2026). Langkah Ringan dan Nyala Hidup hanya 1 tingkat (keputusan Claude: gerak +30% terasa liar, dan pulih 2 HP tiga kali menjadi obat murah):

| Upgrade | Jalur | Efek | Tingkat |
|---|---|---|---|
| **Uap Mendidih** | Api | Damage Uap +50% per tingkat | 3 |
| **Kilat Mentari** | Cahaya | Damage Ledakan Cahaya +50% per tingkat | 3 |
| **Langkah Ringan** | Api | Kecepatan gerak +10% | 1 |
| **Nyala Hidup** | Cahaya | Pulihkan 2 HP saat diambil | 1 |

### 5.4 Status
- **Terbakar:** damage over time. Musuh yang terbakar memancarkan cahaya redup, jadi ikut terlihat.
- **Buta** (dari Uap): musuh berjalan acak dan tidak menyerang.
- **Stun** (dari Ledakan Cahaya): musuh diam sesaat.

### 5.5 Aturan Cahaya
Cahaya tidak hanya menentukan apa yang terlihat, tapi juga mengubah aturan pertarungan (keputusan user, 17 Nov 2026). Tiga aturan di bawah ini, beserta angkanya, adalah *keputusan Claude*.

**Kapan sebuah titik dihitung terang.** Titik itu harus berada di dalam radius salah satu sumber cahaya dan tidak terhalang dinding. Sumber cahaya meliputi pemain, bola api, Kobaran, Uap, Ledakan Cahaya, Tiang Petir yang bermuatan, musuh yang Terbakar, dan Tengkorak Pijar. Radius aturan diambil dari angka yang sama dengan radius Light2D-nya, jadi area yang tampak terang selalu sama dengan area yang dihitung terang. Tidak ada keadaan "terlihat terang tapi dihitung gelap".

| Aturan | Efek | Feedback |
|---|---|---|
| **1. Tersingkap** | Musuh di area terang menerima damage +25%. Berlaku juga untuk boss. | Tubuh musuh tampil utuh, dan angka damage berwarna kuning terang. Tanpa garis tepi (dihapus 18 Nov 2026, keputusan user: tubuh yang terang sudah cukup membedakan). Musuh di gelap hanya terlihat dari matanya. |
| **2. Bidikan butuh cahaya** | Efek yang mencari sasaran sendiri hanya bisa memilih musuh yang terang. Ini berlaku untuk homing (bola api yang otomatis berbelok mengejar musuh, dari relic Mata Ngengat) dan untuk tularan Rantai Nyala. | Musuh yang sedang dikejar homing diberi penanda kecil berbentuk bara. |
| **3. Gelap menguatkan musuh** | Musuh di area gelap bergerak 20% lebih cepat. | Jejak asap tipis keluar di belakang musuh yang sedang berada di gelap. |

Akibatnya terhadap desain:
- **Ledakan Cahaya** dan kilatan Kobaran menerangi seluruh ruangan atau area di sekitar pemain sesaat, sehingga semua musuh di dalamnya Tersingkap. Momen itu adalah jendela untuk memberi damage besar.
- Relic dan upgrade yang menambah radius cahaya, seperti Lentera Tulang, Sumbu Panjang, dan Cahaya Melebar, kini juga menambah daya serang. Karena itu relic terkutuk Lidah Kegelapan benar-benar menjadi pertukaran yang sulit.
- Cahaya yang menyempit di lapisan lebih dalam dan di fase 2–3 boss membuat pertarungan lebih sulit, bukan hanya lebih gelap.
- **Cahaya dari musuh yang Terbakar ikut membuatnya Tersingkap** (keputusan user, 17 Nov 2026). Jadi setelah kena bola api pertama, musuh itu Tersingkap selama Terbakar aktif. Tembakan berikutnya mendapat +25%, dan damage Terbakar sendiri menjadi 1,25/detik. Api memang dirancang "menandai" sasarannya. Kalau di uji seru (bagian 13) damage api terasa terlalu kuat, angka yang disetel adalah damage dasar atau bonus Tersingkap, bukan aturan ini.
- **Anglo** (M2.5, spec `Docs/specs/2026-11-24-isi-makam-design.md`) adalah sumber cahaya lingkungan. Anglo menyala kalau terkena Bola Api atau Kobaran, lalu menerangi radius 2,5 tile sampai ruangan dimulai ulang. Musuh di dekatnya jadi Tersingkap dan kehilangan bonus kecepatan gelap. Reaksi tidak menyalakan Anglo. Pilar dan sarkofagus memotong cahaya seperti dinding; nisan tidak (setengah tinggi, M4b-2a).
- **Bara** (M3s2, spec `Docs/specs/2026-11-27-efek-skill-design.md`) adalah sumber cahaya aturan kecil di lantai: radius 1,5 tile selama 2–2,5 detik. Bara muncul dari anak panah Busur Arang yang menancap di dinding dan dari kawah Bintang Runtuh, sehingga musuh di dekatnya Tersingkap.
- **Ruang musuh yang sudah bersih** (3 Des 2026) dihitung terang seluruhnya mulai saat lampu ruangannya penuh, sehingga tampilan dan aturan tetap sama. Lampu kecil obor tampak 1–2 detik lebih dulu tanpa cahaya aturan; saat itu tidak ada musuh hidup. Kutukan Redup dan cahaya pemain yang menyempit tidak memengaruhi lampu ruangan.
- **Pengecualian aturan 2 untuk Naga Timur** (keputusan user, 27 Nov 2026). Naga tetap mendahulukan musuh yang terang dalam 7 tile, termasuk musuh yang Terbakar. Kalau tidak ada yang terang, naga mengejar musuh terdekat walaupun gelap. Gigitan ke musuh gelap tetap tanpa bonus +25%, jadi menerangi musuh lebih dulu tetap lebih menguntungkan. Naga tidak punya cahaya aturan sendiri.
- **Pengecualian: kilatan efek** (M2.6). Kilatan moncong, kilatan di titik kena, dan kilatan besar Kobaran memakai Light2D tanpa bayangan dan **tidak** dihitung sebagai sumber cahaya aturan, sama seperti kilatan efek mati di M1.5. Durasinya paling lama 0,2 detik. Kalau ikut aturan, setiap tembakan akan menyingkap musuh di titik kena dan ketegangan gelap hilang *(keputusan Claude)*.

### 5.6 Skill Senjata (M3s, efek M3s2)
Adaptasi senjata Soul Knight menjadi **skill tambahan ber-cooldown** (keputusan user, 26 Nov 2026; spec `Docs/specs/2026-11-26-skill-senjata-design.md`). Efeknya dikembangkan di M3s2 (27 Nov 2026; spec `Docs/specs/2026-11-27-efek-skill-design.md`): setiap skill mengikuti urutan **tanda singkat → aksi tebal → kena → sisa yang memudar**, dengan referensi gaya Soul Knight dan Soul Knight Prequel, tetapi gambar dan namanya orisinal.
- **Dua slot:** Q/LT dan E/LB. Bola api tetap serangan dasar tanpa cooldown, Kobaran tetap skill bawaan class.
- **Semua skill berelemen api** (keputusan user). Variasi datang dari bentuk serangan dan cahaya, jadi aturan "elemen kedua datang dari ruangan dan musuh" tetap berlaku. Semua hit skill bisa memicu Uap; Cakram, Sabit, Busur, dan Bintang menyalakan Anglo dan memecahkan Guci, sedangkan Naga hanya menggigit musuh.
- **Mengambil (sejak 2 Des 2026, spec pickup dan interaksi):** saat pemain dalam 1,25 tile, kartu info muncul di atas pickup (nama berwarna kelangkaan, jenis, kelangkaan, cooldown, efek, "[F] Ambil"; hilang di 1,6 tile; game tetap berjalan). F / X membuka panel **"Pasang X di slot mana?"**: layar meredup, waktu berhenti, Q/LT atau E/LB memilih slot, F atau Esc membatalkan. Slot berisi: skill lama jatuh ke lantai dan bisa diambil lagi. Pilihan selalu lewat panel, juga saat ada slot kosong. Q/E di dekat pickup tetap mengeluarkan skill, tidak menukar. Tombol slot yang baru dipasang memakai skill lagi setelah dilepas. Pickup yang tidak diambil hilang saat ruangan berikutnya dimulai.
- **Pickup di lantai** ±60% ukuran sebelumnya; kilau dan cahaya titiknya tetap supaya terbaca di gelap.
- **Ikon skill (2 Des 2026, konsep pilihan user):** Cakram Bara cakram miring dengan jejak, Sabit Bara bulan sabit dengan serpih, Busur Arang busur ditarik dengan panah menyala, Bintang Runtuh meteor ke target putus-putus, Naga Timur siluet naga tribal berahang terbuka. 16×16, satu set: garis luar 1 px #1A1420, cahaya kiri atas, gradasi api yang sama, tanpa merah mata musuh. Script: `ArtSource/scripts/make_skill_icons.py`.
- **Efek ambil bertingkat** (tanpa guncangan layar): hati pop 1,4× dengan percikan hangat, ikon hati HUD membesar 1,3× dan teks "+1", denting kecil. Skill: hit-stop 60 ms setelah memilih slot, ikon terbang ke slot ±350 ms, banner nama 1,2 dtk, bunyi pasang. Relic: pose mengangkat 0,7 dtk (input mati dan pemain kebal, bisa dilewati dengan tombol apa pun setelah 0,3 dtk), ikon terbang ke HUD ±400 ms, banner nama dan efek 2 dtk, cahaya pemain melebar sesaat (visual saja, radius aturan cahaya tetap), jingle naik.
- **Cooldown mengikuti skill, bukan slot.** Skill hanya memakai stat Terbakar dari relic, tidak stat bola api lain. Cahaya skill tidak menyingkap sasarannya sendiri *(keputusan Claude)*.
- **Pose casting** memakai geser dan mampat sprite pemain ditambah titik tangan menyala, tanpa frame sprite baru *(keputusan Claude)*.
- Semburan Api dan Lentera Terbang (M3s) diganti Cakram Bara dan Bintang Runtuh atas keputusan user di M3s2.

| Skill | Kelangkaan | Cooldown | Bentuk, angka, dan efek *(angka keputusan Claude, disetel saat playtest)* |
|---|---|---|---|
| **Cakram Bara** | Umum | 3 dtk | Lempar 0,1 dtk; cakram berputar pergi 6 tile, berhenti di dinding, lalu kembali ke tangan menembus dinding. 4 damage saat pergi dan 4 lagi saat kembali. Percikan dari ujung pisau, kilat saat ditangkap |
| **Sabit Bara** | Umum | 4 dtk | Ancang-ancang 0,08 dtk, tebasan 180° radius 1,8 tile, 7 damage, hit-stop 0,07 dtk, sayatan X. Serpih es musuh pecah dengan kilat "tink" kebiruan |
| **Busur Arang** | Langka | 5 dtk | Ditahan (gerak 50%): busur bara mengikuti bidikan, tiga titik muatan di atas kepala, kilat saat penuh. Dilepas: anak panah tembus semua, 4–12 damage; **Tembakan Sempurna** 18 bila dilepas ≤ 0,15 dtk setelah penuh. Panah yang menancap di dinding menjadi Bara |
| **Bintang Runtuh** | Langka | 7 dtk | Tanda di titik bidik (1,5–7 tile, berhenti sebelum dinding) selama 0,75 dtk dengan hitung mundur, meteor jatuh: 14 damage dalam 2 tile, hit-stop terlama, kawah dan lahar, lalu Bara 2,5 dtk |
| **Naga Timur** | Epik | 10 dtk | Rune di bawah kaki 0,25 dtk, lalu naga bertanduk dan berkaki empat terbang 3,2 dtk dalam 5 tile dari pemain, memburu musuh terang (atau terdekat bila tidak ada yang terang): 3 damage tiap gigitan |

---

## 6. Musuh dan Boss

Semua musuh punya **mata merah yang selalu menyala** (sprite mata memakai material unlit, jadi terlihat di gelap) dan rim light tipis.

### 6.1 Musuh MVP

| Nama | Wujud | Elemen | Perilaku | HP awal | Gaya mati |
|---|---|---|---|---|---|
| **Pelita Sesat** | Roh api mati berwarna biru kehitaman, rongga mata kosong, jejak asap. Dibuat seram, bukan imut. | — | Melayang diam 1,4 dtk, ancang-ancang 0,35 dtk dengan mata membesar (telegraph, arah dikunci), menukik 0,45 dtk dengan kecepatan ×3, lalu mundur 0,6 dtk. Kecepatan dasar 2,4, damage sentuh 1 tiap 0,8 dtk, biaya budget 1 *(angka keputusan Claude, M3a)*. Mengajarkan pemain untuk dash. | 6 | Nyala padam menjadi asap hitam, mata memudar paling akhir |
| **Tulang Penjaga** | Kerangka penjaga makam berperisai karatan | — | Berjalan lambat dan terus mengejar. Serangan jarak dekat. Sering muncul berkelompok. | 12 | Abu dan serpihan tulang, tumpukan abu berpendar tertinggal (sudah dibuat di M1.5) |
| **Biarawan Beku** | Sosok berjubah biru pucat yang melayang | Es | Menjaga jarak 4–6 tile dan menembakkan 3 serpih es (sebaran 15°, damage 1, kecepatan 6, jangkauan 9) setiap 2,2 dtk kalau pemain dalam 9 tile; tidak menembak saat buta atau stun. Serpih berhenti di dinding dan benda padat. Kecepatan 1,6, biaya budget 2 *(angka keputusan Claude, M3a)*. Saat mati meninggalkan Genangan Beku. Terkena api langsung memicu Uap (muatan elemen, jeda 4 dtk). | 10 | Pecah menjadi serpih es, meninggalkan Genangan Beku |
| **Jubah Guntur** | Jubah kosong yang berkedip, diselimuti listrik | Petir | Berteleportasi pendek, lalu melepas kilatan garis lurus yang di-telegraph 0,6 detik. Terkena api memicu Ledakan Cahaya. Rincian M3b *(angka keputusan Claude, disetel saat playtest)*: mendekat pelan 1,6 dtk, lalu teleport sejauh 4 tile dari pemain ke kiri atau kanan (bergantian), ke sisinya sendiri, atau ke belakang pemain, memilih titik pertama yang tidak menabrak dinding atau benda padat dan masih melihat pemain; kalau semua terhalang ia tetap di tempat. Arah dikunci saat telegraph, kilatan sepanjang 8 tile dan selebar 0,5 tile memberi 1 damage, berhenti di dinding dan benda padat, dan hanya melukai pemain. Jeda 0,8 dtk sebelum mengulang. Stun atau buta membatalkan kilatan. Kecepatan 1,5, biaya budget 2. | 16 | Jubah jatuh lemas sambil memercikkan listrik terakhir |
| **Mimik** | Peti kayu makam dengan gigi, lidah, dan mata merah. Sebelum dibuka, sesekali "bernapas" atau berkilat merah di celah tutupnya. | — | Hanya muncul dari peti boss. Melompat ke arah pemain 3 kali, lalu diam 1,2 detik. Saat mati menjatuhkan hadiah peti. Rincian M3b *(angka keputusan Claude)*: tanda pendaratan merah 0,4 dtk di posisi pemain (paling jauh 3 tile), lompatan 0,35 dtk tepat ke tanda, damage sentuh 1 tiap 0,8 dtk. Stun atau buta membatalkan lompatan dan menyembunyikan tanda. Sebelum peti boss ada (M5), Mimik dicoba lewat peti tidur sementara di arena (lihat 6.4). | 36 (disetel saat playtest) | Berdarah: percikan darah dan genangan yang tertinggal (M3b) |

Gaya mati ditentukan per jenis musuh (keputusan user, 17 Nov 2026): kerangka menjadi abu dan tulang, musuh berdaging berdarah. Mimik adalah satu-satunya musuh MVP yang berdaging, jadi gaya berdarah tampil lewat Mimik. Gaya ini cukup berupa prefab baru di `EnemyDefinition` (`deathEffect`, `remains`) tanpa mengubah kode.

### 6.2 Kemunculan
Musuh muncul di titik spawn yang sudah ditandai di prefab ruangan, dengan efek asap gelap 0,5 detik supaya tidak muncul tiba-tiba di atas pemain. Jumlah dan jenisnya diatur oleh "budget" kesulitan ruangan yang naik seiring urutan ruangan dan kedalaman. Di dalam satu lantai, ruangan berikutnya hanya menambah **jumlah** musuh, tidak menaikkan HP dan damage (keputusan user, 18 Nov 2026). Isi tiap gelombang dipilih acak dari **budget** sebesar ukuran gelombang, memakai biaya tiap jenis musuh (Tulang Penjaga 1, Pelita Sesat 1, Biarawan Beku 2; M3a). Musuh datang dalam **3 gelombang per ruangan**. Gelombang berikutnya mulai saat sisa musuh tinggal 4 atau kurang dan paling sedikit separuh gelombang sebelumnya sudah terbunuh (jadi gelombang kecil di ruangan awal tidak langsung disusul), dan ruangan selesai setelah gelombang terakhir habis. Satu gelombang paling banyak 8 musuh, dan **paling banyak 12 musuh hidup bersamaan** supaya layar tetap terbaca di gelap (M2.6, menggantikan batas 8 per ruangan).

### 6.3 Boss: Sang Pemadam
Makhluk berjubah raksasa berukuran 48x48 piksel. Wajahnya hanya lubang gelap dengan mata merah, dan "tangan"-nya berupa asap. Semua serangannya didahului **telegraph terang** di lantai.

| Fase (sisa HP) | Perilaku |
|---|---|
| **1. Penjaga** (100–66%) | Menembakkan pola proyektil kegelapan melingkar. Memanggil 2 Pelita Sesat setiap 10 detik. |
| **2. Pemadam** (66–33%) | Memadamkan cahaya ruangan: radius cahaya pemain −30%. Memunculkan Kristal Es dan Tiang Petir di arena, jadi pemain didorong memakai reaksi. Menghantam lantai dengan AoE lingkaran besar. |
| **3. Kelaparan** (33–0%) | Kegelapan menutup dari tepi layar. Serangan makin cepat dan AoE beruntun. Damage yang diterimanya −50%, kecuali saat stun. Terkena Ledakan Cahaya membuatnya stun 1,5 detik dan damage yang diterimanya ×1,5 selama stun. Tiang Petir dari fase 2 tetap ada. Boss tetap bisa dikalahkan tanpa reaksi, hanya jauh lebih lama. *(keputusan Claude)* |

**Ruang boss** mengikuti aturan celah 3 petak dari bagian 9.1 (6 Des 2026): empat blok pilar 3x3 digeser satu petak ke dalam, sehingga tubuh boss yang besar tidak tersangkut.

**Angka M5a (11 Des 2026, keputusan Claude, disetel saat playtest):** HP 360, damage sentuh 2, intro kebal 2 detik, fase berganti di 66% dan 33% sisa HP, menjaga jarak 3–6 tile dari pemain. Serangan:
- **Cincin Kelam:** 16 proyektil gelap bertepi ungu, 2 gelombang berselang 0,4 detik, berputar 11°, charge 0,6 detik.
- **Hantaman:** lingkaran telegraph terang 0,9 detik di posisi pemain, radius 1,8. Di fase 2 dipukulkan 3 kali beruntun dengan jeda 0,5 detik.
- **Hantaman Besar** (fase 2 dan 3): lingkaran radius 3 di sekitar boss, telegraph 1,2 detik, damage 2.
- **Fase 1:** Cincin Kelam dan Hantaman bergantian. Setiap 10 detik memanggil 2 Pelita Sesat, paling banyak 4 hidup.
- **Fase 2:** cahaya pemain ×0,7 sampai boss mati, lalu muncul 2 Kristal Es dan 2 Tiang Petir di titik tetap di antara pilar. Pemanggilan berhenti.
- **Fase 3:** jeda antar-serangan ×0,65, damage diterima ×0,5 (×1,5 saat stun). Pengali ini berlaku untuk semua damage setelah bonus Tersingkap. Stun Ledakan Cahaya selalu masuk dan ditahan 1,5 detik. Stun adalah bonus, bukan syarat (keputusan user 11 Des 2026): boss tidak sengaja mendekati tiang.

Boss akhir tidak menjatuhkan hati. Mengalahkannya langsung menyelesaikan run, dan layar akhir muncul. Turun ke lapisan lebih dalam baru ada di M5b. Target pertarungan boss sekitar 90–120 detik.


### 6.3a Boss Akhir: THE FALLEN KEEPER (M5b)
Sang guru sang Pyromancer, dirasuki Sang Pemadam dan menyerap sisa dua mini boss. Sprite 64×64 (4×4 petak) lewat `ArtSource/scripts/codeart_guru.py`: tudung dan warna sang mage, janggut dan tongkat berlentera sang guru, ditambah tengkorak, lentera dingin, asap, dan sisa bara di dada. HP 480, kecepatan 1,4, damage sentuh 2 HP, jeda kebal kontrol 5 detik (stun tetap lolos), tanpa intro (cutscene Penyatuan menjadi intronya), tidak memanggil musuh, tidak menjatuhkan hati. Angka awal, disetel saat playtest.
- **Fase Tulang (100–66%):** ayunan busur bila dekat, seruduk berlajur bila jauh.
- **Fase Sumbu (66–33%):** memadamkan Anglo di keempat sudut Ruang Terdalam dari jauh; cahaya pemain ×0,8.
- **Fase Kelam (di bawah 33%):** Cincin Kelam dan Hantaman bergantian, jeda ×0,65; peredup fase Sumbu dicabut.
Cutscene memakai data (`CutsceneDefinition`, 18 jenis langkah): Penyatuan ±21 detik (versi singkat ±3 detik bila sudah ditonton di sesi ini), Penutup ±30 detik. Skip dengan menahan Confirm/Interact 1 detik; 0,5 detik pertama diabaikan; Esc/Start tetap membuka jeda. Selama cutscene HUD disembunyikan, pelaku berdiri di kolam cahaya, dan dialog memakai kotak berbingkai dengan nama dan potret. Lajur seruduk sang guru digambar sebagai jejak gelap bertepi ungu, bukan kotak polos.

### 6.4 Pintu dan Peti Boss
Keputusan user, 18 Nov 2026. Detail lengkap ada di `Docs/specs/2026-11-18-peti-pintu-cerita-design.md`.

| Pintu | Tampilan | Fungsi |
|---|---|---|
| **Pintu ruangan** | Kayu dan besi gelap, tanpa cahaya | Terkunci sampai musuh habis |
| **Pintu ruang harta** (opsional) | Bingkai bersisik emas | Sama dengan pintu ruangan |
| **Pintu boss** | Mengikuti boss di dalamnya, sebagai petunjuk. Untuk Sang Pemadam: tirai jubah gelap, asap hitam merembes, dan dua mata merah. Obor di sampingnya padam saat pemain mendekat. | Disimpan di data boss, jadi boss baru membawa pintunya sendiri |
| **Gerbang Segel** | Gerbang batu 4x4 petak di dinding atas arena: lengkungan balok, segel kuningan bernyala, dua relung lilin, dan tangga turun dengan bara berdenyut | Muncul setelah boss kalah; segelnya retak dan daun batunya bergeser sekitar 1,3 detik. Kalau pintu masuk arena ada di atas, gerbang bergeser ke kanan. Interact (kartu **DESCEND**) membawa pemain ke Ruang Terdalam. Tidak ada pilihan keluar (M5b). |

**Peti boss** muncul bersama Gerbang Segel. Pemain boleh mengabaikannya. Isinya diundi saat peti muncul:
- **Hadiah (bobot 70):** 1 relic yang belum dimiliki pemain, dengan bobot Biasa : Langka = 3 : 1. Kalau semua relic sudah dimiliki, diganti pemulihan HP penuh.
- **Mimik (bobot 15):** peti hidup menyerang. Kalau dikalahkan, Mimik menjatuhkan hadiahnya: relic yang belum dimiliki dipilih dari stream seed `chest`, atau pemulihan HP penuh kalau semua sudah dimiliki. Bobot Biasa : Langka menyusul bersama kelangkaan relic di M4. *Sementara (M3b, sampai peti boss di M5):* satu peti tidur di arena yang bernapas dan berkilat merah, lalu bangun menjadi Mimik kalau pemain mendekat dalam 1,5 tile atau menembaknya dengan api. Kematian Mimik tidak dihitung sebagai musuh gelombang.
- **Kutukan (bobot 15):** di MVP hanya *Kutukan Redup*, yaitu cahaya pemain ×0,8 sampai akhir run, dengan ikon di bawah hati. Semua peredup cahaya (kutukan, Sang Pemadam fase 2, sang guru fase Sumbu, tirai pintu boss) dikalikan, paling rendah 0,5 (M5b).
- **Peti mini boss (keputusan user 16 Des 2026, spec `Docs/specs/2026-12-16-peti-mini-boss-design.md`):** peti yang sama, dengan bobot 70/15/15 yang sama, muncul setelah mini boss ke-5 dan ke-10 kalah. Letaknya petak lapang terdekat, minimal 3 petak dari pemain dan dari tempat mini boss tumbang. Hati penuh mini boss tetap jatuh. Isinya diundi dari stream `minichest`. Mimik tidak mengunci pintu, tetapi tidak mengikuti pemain ke ruangan lain.
- **Tanpa pengaman:** paling banyak tiga peti berisiko per run. Kalau semuanya dibuka, peluang terkena kutukan sekitar 39%; kutukan tidak menumpuk (cahaya tetap x0,8). Peti dibuka dengan Interact (kartu SEALED CHEST, "Reward or ruin.") dan tidak bangun karena didekati.

**Cutscene peti (M5c-2)** (data `CutsceneDefinition` `PetiHadiah`, `PetiMimik`, dan `PetiKutukan`, total paling lama 2,5 detik, dilewati dengan sekali tekan; berlaku untuk peti boss dan peti mini boss):
- Pembukanya sama untuk semua hasil: peti bergetar dan cahaya merembes dari celah tutupnya.
- Akhirnya berbeda. **Hadiah:** bola cahaya emas naik, lalu relic muncul di depan peti. **Mimik:** cahaya padam, mata merah menyala, dan peti menganga penuh gigi. **Kutukan:** asap bermata merah keluar dan bara pemain tersedot ke dalam peti.
- Melewati cutscene tidak mengubah isi peti: isinya tetap keluar tepat satu kali.
- Selama cutscene, pemain kebal.

### 6.5 Mini Boss
Keputusan user, 3 Des 2026 (M4c). Detail lengkap ada di `Docs/specs/2026-12-03-m4c-mini-boss-design.md`. Angka di bagian ini keputusan Claude dan disetel saat playtest.

**Alur ruang mini boss.** Ruang musuh ke-5 dan ke-10 yang dibersihkan berisi mini boss, bukan gelombang. Setelah layar terang dan jeda singkat, mini boss muncul dengan intro ±1,5 detik (kebal, belum menyerang). Banner namanya ("OSSUARIUM HIDUP" / "PEMUNGUT SUMBU") menggantikan banner gelombang, lalu **bar HP boss** tampil di tengah atas sampai ia mati. Saat mini boss mati, musuh panggilannya ikut runtuh, ia menjatuhkan **1 hati penuh (+2 HP)**, dan ruangan menjadi terang seperti ruang musuh lain.

**Aturan bersama.** Damage setiap serangan dan sentuhan 1 HP (setengah hati). Tidak terkena knockback, tetapi kedipan, angka damage, dan hit-stop tetap ada. Aturan cahaya berlaku penuh, dan mata merahnya selalu tampak. Stun membatalkan serangan yang sedang ditelegraph, sedangkan Buta membuatnya berjalan acak tanpa menyerang. **Tanpa stun-lock** (playtest 4 Des 2026): stun atau Buta hanya bisa mengenai mini boss sekali setiap 5 detik. Fase ditentukan oleh sisa HP. Setiap kali melewati batas fase, ia kebal 1 detik lalu efek fase berjalan. Musuh panggilan tetap dibatasi 12 musuh hidup. Sprite berukuran 48x48 dan digambar lewat codeart2d.

**Ossuarium Hidup** (ruang ke-5, HP 120, target 45–60 detik). Bola tulang dengan tengkorak besar bermata merah dan inti bara padam.

| Fase (HP) | Perilaku |
|---|---|
| Intro | Serpih tulang dari lantai berkumpul ke titik spawn terjauh dari pemain, lalu menggumpal |
| 1 (100–67%) | Mengejar pelan dan bergantian **seruduk** lalu **Semburan Serpih**. **Seruduk:** lajur telegraph 0,8 detik ke arah pemain yang terisi sampai penuh, menggelinding lurus sampai menabrak dinding, pilar, sarkofagus, atau nisan (paling lama 1,5 detik), lalu **pusing 1 detik**. Saat menabrak, **cincin 12 serpih** terlempar ke segala arah. Jeda antar-seruduk ±1,5 detik. **Semburan Serpih:** tubuh bersinar 0,4 detik, lalu 3 gelombang kipas 5 serpih cepat (50°) ke arah pemain. Ia diam selama menembak |
| Rontok (67% dan 33%) | Satu lapisan tulang pecah dan **2 Tulang Penjaga** bangkit |
| 2 (67–33%) | Siklusnya menjadi seruduk → **Spiral Tulang** → Semburan Serpih. **Spiral Tulang:** rune berputar di lantai 0,5 detik, lalu 30 gelombang 3 lengan serpih lambat yang berputar 14° tiap gelombang (±3 detik) |
| 3 (33–0%) | **Inti terbuka** menjadi sumber cahaya aturan kecil, jadi ia selalu Tersingkap. Kecepatan +25%, **seruduk beruntun 2 kali** (telegraph seruduk kedua 60% lebih pendek) sebelum pusing, jeda seruduk ±1 detik |
| Mati | Runtuh menjadi tumpukan tulang |

**Efek serangan** (playtest 4–6 Des 2026): sinar muatan, rune lantai, gelombang kejut, kepulan tulang atau bara, percikan saat tembakan menabrak dinding, retakan lantai sesudah benturan, dan guncangan layar. Semua sprite efek dibuat lewat `ArtSource/scripts/make_fx_miniboss.py`, dan SFX-nya dari rekaman CC0 (bagian 14).

**Pemungut Sumbu** (ruang ke-10, HP 144, target 60–75 detik). Sosok berjubah tinggi bermata merah dengan galah berisi **3 lentera nyala curian**. Setiap lentera bisa dipecah tersendiri oleh 2 bola api dasar atau hit skill apa pun, tanpa mengurangi HP Pemungut. Lentera yang pecah meninggalkan **nyala bebas** (cahaya aturan radius 2 tile) sampai pertarungan selesai dan membuatnya **terhuyung 1 detik**. Makin banyak lentera pecah, makin sering ia Tersingkap. Memecah lentera bersifat opsional.

| Fase (HP) | Perilaku |
|---|---|
| Intro | Muncul dari gelap, ketiga lentera menyala satu per satu |
| 1 (100–50%) | Melayang menjaga jarak 2–4 tile dan bergantian **Rentetan Lentera** lalu **Nyala Dingin**. **Rentetan Lentera:** lentera menyala terang 0,5 detik, lalu setiap lentera yang masih utuh menembakkan 2 gelombang kipas 3 bara (24°) ke arah pemain; lentera yang pecah tidak ikut menembak. **Nyala Dingin:** lingkaran telegraph 0,8 detik di posisi pemain yang berdenyut makin cepat, lalu ledakan api biru gelap radius 1,5 tile (jeda ±2,5 detik). **Ayunan Galah** tetap dipakai bila pemain mendekat: busur telegraph 0,6 detik, sapuan radius 1,8 tile dan 120°. **Memungut** setiap ±10 detik: mendatangi Anglo yang menyala atau Bara terdekat, telegraph 0,5 detik, lalu memadamkannya (bisa dibatalkan stun; dilewati bila tidak ada yang menyala) |
| 2 (50–0%) | Ditambah **Pusaran Nyala** dalam siklus: 24 gelombang 4 lengan bara lambat yang berputar 11° tiap gelombang. Jeda Nyala Dingin menjadi ±1,4 detik. Sekali saja saat masuk fase ini: memanggil **2 Pelita Sesat** |
| Mati | Jubah jatuh lemas, lentera tersisa pecah, dan semua nyala curian terbang ke obor ruangan sebagai bara roh |

---

## 7. Visual dan Audio

### 7.1 Visual
- **Pixel art 16x16**, boss 48x48. Semua dibuat lewat script Python + Pillow di `ArtSource/scripts/`. Hasil awal ada di `ArtSource/prototype/`.
- **Palet:** ungu-hitam gelap untuk makam (`#1A1420`, `#342852`, `#544280`), jingga-kuning untuk api (`#FF8A3D`, `#FFCC66`, `#FFE296`), tulang (`#D9D1BD`), dan merah mata (`#E0474C`). Biru pucat untuk es dan putih-ungu untuk petir ditambahkan dengan gaya yang sama.
- **Cahaya:** Light2D URP. Global light sangat redup. Point light dipasang pada pemain, proyektil, reaksi, Tiang Petir, dan musuh yang terbakar. ShadowCaster2D pada dinding dan pilar.
- **Animasi:** 4 frame untuk diam, gerak, serang, dan mati. Juice di engine (M1.5, angka lengkap di `Docs/specs/2026-11-17-juice-design.md` §5):
  - Kena: kedipan putih 0,08 dtk (penuh saat Tersingkap, redup alpha 0,35 di gelap), hit-stop 0,03 dtk, knockback 4 tile/dtk, percikan bara.
  - Angka damage dari sprite digit buatan sendiri, dibulatkan: kuning besar saat Tersingkap, abu-abu kecil di gelap, jingga untuk Terbakar, putih untuk Uap.
  - Mati: hit-stop 0,06 dtk, guncangan ringan, efek mati dan sisa per jenis musuh (bagian 6.1).
  - Pemain kena: kedipan merah, hit-stop 0,08 dtk, guncangan sedang, lalu berkedip selama kebal 0,8 dtk.
  - Tembakan hanya menyentak kamera 1 piksel (tanpa guncangan) supaya tidak memicu mabuk gerak.
  - Squash and stretch dan dissolve belum dibuat.
- **Kit makam (M2.5):** variasi lantai (biasa ±70%, retak, berlumut, ada tulang, rune pudar), overlay dinding atas (relung berisi tengkorak, obor padam, bata retak), dekorasi lepas (sarang laba-laba, rantai, tulang, panji, lilin padam), debu yang hanya tampak di area terang, dan suara ambien makam. Benda yang bisa dipakai: Anglo (saat padam, bara kecil unlit berkedip di atasnya sebagai petunjuk, tanpa cahaya aturan; satu Anglo sudah berada di dalam cahaya awal pemain), Guci Abu (pecah dan kadang melempar hati kecil +1 HP, bagian 4.3; sampai 2 Des 2026 berupa Bara Pemulih dengan peluang tetap 35%), serta nisan, sarkofagus, dan pilar sebagai tempat berlindung.
- **Efek heboh yang tetap terbaca (M2.6):** tembakan memberi kilatan moncong dan ekor bara; bola api yang kena memberi semburan bara dan kilatan; Kobaran memberi cincin api tebal, kilatan besar, guncangan sedang, dan percikan ke segala arah. Aturannya: efek visual pemain hilang dalam ±0,4 detik; efek padat tidak lebih besar dari radius serangannya; kilatan cahaya ≤ 0,2 detik tanpa bayangan (bagian 5.5); **mata musuh dan telegraph selalu digambar di atas semua efek pemain** (sorting order 10, efek pemain ≤ 5); jumlah partikel dibatasi.
- **Efek skill (M3s2):** aturan keterbacaan M2.6 direvisi. Kilatan ≤ 0,2 dtk; efek aksi ≤ 0,4 dtk dengan order ≤ 5; objek hidup (cakram, naga, meteor, anak panah) mengikuti umurnya; **sisa di lantai** (Bara, kawah, lingkar hangus, panah tertancap, asap) boleh sampai 3 dtk asalkan gelap atau redup dan berada di order ≤ 1. Musuh yang Terbakar memakai ikon api kecil di atas kepala. Kobaran kini memakai gelombang kejut putih, cincin lidah api, dan lingkar hangus.
- **Ruangan terang (3 Des 2026):** setiap ruang musuh punya 4 obor padam di tembok atas (x 4, 9, 20, 25, digeser bila tembok menjorok, tidak di dekat pintu; dua peta yang tembok atasnya menjorok hanya mendapat 2–3). Saat ruangan bersih: jeda 0,6 dtk, bara roh naik dari tempat musuh tumbang lalu terbang melengkung ke obor, berangkat bergiliran tiap 0,25 dtk; obor menyala dengan kilatan kecil dan lidah api 3 frame; setelah obor terakhir, lampu ruangan hangat naik ke intensitas 0,35 dalam 1,2 dtk tanpa bayangan; lalu tulisan dinding kuning hangat bergaris gelap muncul dalam 1 dtk di dekat tembok atas. Total ±3,5 dtk, pintu tetap terbuka saat itu juga, pemain tidak dikunci. *(angka keputusan Claude, disetel saat playtest)*
- **Penghalang setengah tinggi (M4b-2a, 10 Des 2026):** nisan rendah menahan tubuh pemain dan musuh (musuh tetap memutarinya), tetapi **tembakan pemain dan musuh sama-sama menembusnya** (keputusan user), begitu juga cahaya aturan. Bayangan visual nisan tetap ada. Pilar dan sarkofagus menahan semuanya. Teknisnya: nisan ada di layer `LowCover`, yang hanya masuk ke mask gerak dan ruang kosong.
- **Keterbacaan:** benda yang bisa dipakai punya garis terang 1 piksel di sisi atas dan bentuk lebih gemuk; dekorasi lebih gelap dan rata tanpa garis terang. Tidak ada merah terang selain mata musuh.

### 7.2 Audio
SFX sintesis lewat script Python sudah dicoba dan dinilai kurang (17 Nov 2026), jadi **SFX memakai paket gratis berlisensi CC0**. Script `ArtSource/scripts/make_sfx_cc0.py` hanya memotong, mencampur, dan menormalkan file CC0 mentah. Sumber dan lisensinya dicatat di bagian kredit (§14). Musiknya orisinal, gaya campuran: rekaman instrumen CC0 ditambah dengung dan paduan suara sintesis (pilihan user 16 Des 2026).
- **SFX:** tembakan api, kena musuh, Kobaran, dash, Uap (desis), Ledakan Cahaya (dentum dan dengung), musuh mati, pintu jeruji turun/naik, pengambilan relic, level-up, detak jantung saat HP rendah, langkah dari arah gelap.
- **Musik berlapis (M5c-1, 16 Des 2026; spec `Docs/specs/2026-12-16-m5c1-audio-design.md`):** tujuh lagu dalam D Phrygian yang berbagi motif tiga nada sang guru (D, E♭, A), dibuat lewat `ArtSource/scripts/make_music.py`. Semua lapisan satu lagu berjalan serempak dan hanya volumenya yang berubah, jadi musik tidak terputus saat keadaan berganti. Riset 10+ game 2D: `reports/Referensi musik Runecrypt.md`.

| Keadaan | Lagu dan lapisan |
|---|---|
| Layar judul | Judul |
| Menjelajah | Makam, lapisan eksplorasi; variasinya berganti setiap 4 ruang musuh bersih |
| Pintu terkunci | Gendang masuk; mulai gelombang ke-2 gesek ikut masuk |
| Memasuki arena mini boss atau ruang boss | Sunyi, hanya ambien: tanda bahaya |
| Ossuarium dan Pemungut | Penjaga, lapisan kedua masuk di fase berikutnya |
| THE EXTINGUISHER | Musiknya ikut dipadamkan: tema hilang di fase 2, organ dan cello hilang di fase Kelaparan, tinggal dengung, gendang, dan detak jantung |
| Ruang Terdalam sebelum sang guru | Sunyi, hanya ambien |
| THE FALLEN KEEPER | Lagu sedih yang bertambah di tiap fase: gendang, lalu tema yang rusak |
| Menang / tumbang | Fajar (motif yang sama dalam D mayor) / Padam (lonceng rendah dan napas) |

  Saat jeda atau memilih slot musik turun ke 40%. Bunyi besar (pemain terluka, Kobaran, Bintang Runtuh, Ledakan Cahaya, dentum, kemunculan, dan kematian boss) meredam musik sebentar.
- **Bunyi khas musuh, dunia, dan menu (M5c-1):** setiap serangan dengan ancang-ancang punya bunyi peringatan yang lebih keras daripada bunyi mati dan tidak bisa terpotong saat ramai. Setiap jenis musuh dan boss punya bunyi mati sendiri. Dunia: jeruji turun dan naik (sekali per ruangan), peti boss, kutukan, Gerbang Segel, dan tungku. Pemain: dash, detak jantung saat HP 2 atau kurang, dan tumbang. Script: `ArtSource/scripts/make_sfx_m5c.py`.
- **SFX skill (M3s2):** setiap fase skill punya bunyi khas: lempar dan tangkap cakram, sabetan, tarik, "ting", dan lepas busur, desing jatuh dan dentum meteor, raung dan gigitan naga, serta dentum Kobaran. Versi sintesis pertama dinilai user tidak cocok (29 Nov 2026), jadi semuanya dibuat ulang secara **hibrida** sesuai riset `reports/SFX skill api Runecrypt.md`: badan bunyi dari rekaman CC0 (roar makhluk untuk naga, swish untuk cakram dan sabit, ketukan kayu yang makin rapat untuk derit busur, thump batu dan retak untuk meteor), sintesis hanya untuk sub rendah. "Ting" busur penuh, lepas busur, dan desing Bintang Runtuh diganti lagi (29 Nov 2026, masukan user) dengan rekaman Freesound CC0: ping kaca dan lonceng kecil, twang longbow asli dengan wush anak panah, serta gemuruh meteor, wush api, dan siul bom jatuh yang dipadatkan ke 0,6 dtk. Script: `ArtSource/scripts/make_sfx_skills.py`. Sabit dan gigitan naga punya 3 varian acak; "ting" busur dan tink es tanpa variasi pitch. Bersamaan dengan itu tembakan bola api dipendekkan ke 0,2 dtk, Bara Pemulih kini berbunyi tonal, Guci Abu dipendekkan ke 0,55 dtk, dan pemain terluka mendapat bunyi (thud ditambah erangan pendek). Prioritas suara dan ducking ditambahkan di M5c-1.
- **SFX ambil dan ruangan terang (2–3 Des 2026):** denting hati, bunyi pasang skill, jingle relic, desir roh naik, wuss obor menyala, dan akor hangat rendah saat ruangan terang, semuanya disintesis lewat `ArtSource/scripts/make_sfx_pickup.py`.
- Booth expo memakai headphone.

---

## 8. User Interface (UI)

### 8.1 Kontrol

| Aksi | Keyboard + mouse | Gamepad (stasiun monitor) | Cadangan keyboard |
|---|---|---|---|
| Bergerak | WASD | Stik kiri | WASD |
| Bidik dan tembak | Arahkan mouse, tahan klik kiri | Stik kanan (menembak otomatis ke arah stik) | Tombol panah (8 arah) |
| Kobaran | Klik kanan | RT | Shift kiri |
| Skill senjata 1 / pilih slot 1 di panel | Q | LT | Q |
| Skill senjata 2 / pilih slot 2 di panel | E | LB | E |
| Ambil pickup (Interact) / batal panel | F | X (West) | F |
| Dash | Spasi | A | Spasi |
| Jeda / batal panel slot | Esc | Start | Esc |
| Buka/tutup popup upgrade | C | Y (North) | C |
| Pilih upgrade/relic | Klik atau tombol 1–3 | D-pad + A | 1–3 |

Uji tata letak terburuk: pemain yang hanya memakai keyboard laptop tanpa mouse tetap bisa bermain penuh dengan cadangan panah.

**Petunjuk tombol di layar** (permintaan user 10 Des 2026): selama ada gamepad tercolok, semua petunjuk memakai tombol gamepad (slot skill LT/LB, "[Y] +n", footer popup "[D-PAD] PICK  [A] CHOOSE  [B] CLOSE", kartu pickup, peta "RELEASE VIEW"), dan keyboard tetap berfungsi. Tanpa gamepad, petunjuk kembali ke tombol keyboard. Peta penuh: tahan View (gamepad) atau Tab.

### 8.1a Nama tampil di layar (bahasa Inggris)
Dokumen ini memakai nama Indonesia sebagai nama kerja. Di layar game, semua nama tampil dalam bahasa Inggris (disetujui user 10 Des 2026; daftar lengkap di `reports/Daftar nama Inggris.md`).

| Nama kerja (GDD) | Nama di layar |
|---|---|
| Tulang Penjaga | Bone Sentry |
| Pelita Sesat | Lost Lantern |
| Biarawan Beku | Frostbound Monk |
| Jubah Guntur | Thunder Shroud |
| Mimik | Mimic |
| Ossuarium Hidup (mini boss 5) | Living Ossuary |
| Pemungut Sumbu (mini boss 10) | Wick Gatherer |
| Sang Pemadam (boss, M5) | The Extinguisher |
| Cincin Kelam (serangan boss) | Dark Ring |
| Hantaman / Hantaman Besar | Slam / Great Slam |
| Layar akhir | VICTORY / FALLEN |
| Menu judul dan jeda | START, LEADERBOARD, SETTINGS, QUIT, RESUME, QUIT TO TITLE, PAUSED |
| Uap | Steam |
| Shatter | Shatter |
| Ledakan Cahaya | Light Burst |
| Kobaran | Blaze |
| Buta | Blinded |
| Stun | Stunned |
| Tersingkap | Exposed |
| Kutukan Redup | Dimming Curse |
| Abu Pekat | Choking Ash |
| Arang Berat | Heavy Coal |
| Bara Kembar | Twin Embers |
| Cermin Retak | Cracked Mirror |
| Gema Guntur | Thunder Echo |
| Jantung Tungku | Furnace Heart |
| Lentera Tulang | Bone Lantern |
| Lilin Ganda | Double Candle |
| Mahkota Asap | Smoke Crown |
| Mata Ngengat | Moth Eye |
| Sumbu Panjang | Long Wick |
| Taring Obsidian | Obsidian Fang |
| Sayap Jelaga (M4b) | Soot Wings |
| Rantai Nyala (M4b) | Flame Chain |
| Tengkorak Pijar (M4b) | Ember Skull |
| Cakram Bara | Ember Disc |
| Sabit Bara | Ember Scythe |
| Busur Arang | Cinder Bow |
| Bintang Runtuh | Falling Star |
| Naga Timur | Eastern Dragon |
| awal | The Threshold |
| harta | Treasury |
| boss | Sealed Sanctum |
| galeri nisan | Gallery of Graves |
| galeri petir | Storm Gallery |
| kapel empat pilar | Four-Pillar Chapel |
| kolam beku | Frozen Pool |
| ladang kristal | Crystal Field |
| lingkar tiang | Pylon Ring |
| makam tengah | Central Tomb |
| pelataran anglo | Brazier Court |
| pulau terang | Isle of Light |
| ruang terbelah | Sundered Hall |
| salib makam | Cruciform Crypt |
| sarkofagus terjaga | Watched Sarcophagus |
| sudut runtuh | Fallen Corner |
| Anglo | Brazier |
| Guci Abu | Ash Urn |
| Kristal Es | Ice Crystal |
| Tiang Petir | Lightning Pylon |
| Genangan Beku | Frost Puddle |
| Gerbang Segel | Seal Gate |
| Sang Guru (boss akhir) | THE FALLEN KEEPER |
| Ruang Terdalam | The Deepest |
| Peti boss | Sealed Chest ("Reward or ruin.") |
| Kutukan Redup | Dimming Curse |
| Masuk Gerbang Segel | Descend ("The heart of the crypt.") |
| Hasil run | Result: CLEAR / BOSS / ROOM n |
| Shrine | Shrine |
| Ruang 3/10 | Room 3/10 |
| Gelombang 2 dari 3 | Wave II, dengan tiga tengkorak penanda |
| Ruang bersih | Cleared |
| lepas Tab untuk menutup | release Tab to close |
| Api Membara | Searing Fire |
| Bara Tak Padam | Undying Ember |
| Napas Tungku | Furnace Breath |
| Cahaya Melebar | Wider Glow |
| Sorot Tersingkap | Exposing Light |
| Lidah Terang | Bright Shot |
| Uap Mendidih | Boiling Steam |
| Kilat Mentari | Solar Flash |
| Langkah Ringan | Light Step |
| Nyala Hidup | Living Flame |
| Pilih upgrade | Choose an upgrade |

### 8.2 Layar
- **Layar Judul (M5a, scene `Judul`):** logo RUNECRYPT dengan font Batu ukuran besar yang berdenyut emas, di atas latar dinding makam yang diterangi obor berkedip (Light2D). Menu START, LEADERBOARD, SETTINGS, dan QUIT. Pilihan ditandai warna emas. Navigasi memakai mouse, panah/WASD + Enter/Spasi, atau D-pad/stik + A, dan Esc/B untuk kembali. Setelah run selesai, judul langsung membuka leaderboard dengan baris pemain baru berkedip. Attract mode setelah 60 detik tanpa input belum dibuat.
- **HUD Relikui Makam (10 Des 2026, menggantikan HUD dasar M4a; spec `Docs/specs/2026-12-10-hud-inggris-design.md`, mockup `reports/img/hud-relikui-makam.png`):** semua teks layar berbahasa Inggris dengan dua font piksel buatan sendiri, **Batu** (judul, kapital besar) dan **Lilin** (teks kecil). Kiri atas: lentera berkedip lalu hati. Kanan atas: minimap Peta Lentera dengan empat siku sudut, lalu "ROOM n/10" di tengah bawahnya. Kiri bawah: dua slot skill dengan berlian tombol Q/E dan nama skill kapital di bawahnya. Seed redup di kanan bawah. Tengah atas memakai antrean satu elemen: **kartu ruangan** saat pertama kali masuk (THE THRESHOLD, ROOM I–X dengan nama ruangan di bawahnya, TREASURY, SEALED SANCTUM; tidak tampil di arena mini boss), **WAVE n** dengan tengkorak sebanyak jumlah gelombang (yang sudah dimulai menyala), dan **CLEARED** dengan dua lilin yang menyala. Elemen baru memotong elemen lama setelah paling sedikit 0,6 detik. Grup HUD memudar ke 40% saat pemain atau musuh berada di belakangnya. Teks dunia (kartu pickup, panel pilih slot) memakai Lilin; tulisan dinding Guru dan komik tetap berbahasa Indonesia.
- **HUD dasar (M4a, mockup opsi A disetujui user 1 Des 2026; diganti Relikui Makam 10 Des 2026):** hati kiri atas (1 hati = 2 HP), "Ruang n/10" kecil di bawahnya, banner "GELOMBANG n dari m" di tengah atas ±1,5 detik saat gelombang mulai, dua slot skill kiri bawah (ikon, tombol Q/E, nama, bayangan cooldown yang menyusut), minimap kanan atas (diganti Peta Lentera, lihat poin berikut), seed kecil kanan bawah.
- **Peta Lentera (minimap dan peta penuh, disetujui user 8 Des 2026; spec `Docs/specs/2026-12-08-peta-lentera-design.md`):** minimap kanan atas **tanpa latar** (kotak bertepi gelap 1 px, supaya musuh di belakangnya tetap terlihat; disetujui user 9 Des 2026). Ruang bersih menyala amber (sama seperti ruangannya di dunia), ruang dikunjungi yang belum bersih gelap berbingkai bara, ruang terlihat hanya garis ungu, dan ruang saat ini berbingkai emas. Sambungan pintu digambar. **Titik merah bertepi putih tulang** menunjukkan posisi karakter dan bergerak di dalam kotak mengikuti langkahnya. Segel boss tampil redup sejak awal lantai dan berkedip saat terbuka; ruang harta berikon peti; arena mini boss tetap kejutan dan baru berikon mahkota tulang setelah dimasuki. **Peta penuh** muncul selama **Tab / View ditahan**, di tengah layar **tanpa menggelapkan layar**, **tanpa menjeda** permainan, dan tidak bisa dibuka saat layar Tumbang atau transisi ruangan.
- **Bar HP mini boss (M4c, 3 Des 2026):** bar merah berbingkai piksel di tengah atas dengan nama mini boss kecil di bawahnya, tampil sejak banner nama sampai mini boss mati. "Ruang n/10" tetap tampil.
- **Kartu info pickup (2 Des 2026):** kotak kecil world-space di atas relic atau skill terdekat (masuk 1,25 tile, keluar 1,6 tile): nama berwarna kelangkaan, jenis dan kelangkaan (+ cooldown untuk skill), 1–3 baris efek, "[F] Ambil" ("[X] Ambil" bila perangkat terakhir gamepad). Tinggi kartu mengikuti panjang teks efek.
- **Panel pilih slot:** layar meredup, waktu berhenti, judul "Pasang X di slot mana?", dua kolom [Q] dan [E] ([LT]/[LB] di gamepad) berisi ikon dan nama skill terpasang atau "(kosong)", serta keterangan "dijatuhkan ke lantai" bila terisi; bawahnya "[F] atau Esc: batal".
- **Banner ambil:** nama skill (1,2 dtk) atau nama dan efek relic (2 dtk) di tengah atas di bawah banner gelombang; ikon hati yang terisi berdenyut dengan teks "+1".
- **HUD lengkap (target):** hati (kiri atas), bar XP dan level (bawah), ikon cooldown Kobaran, dash, dan dua slot skill senjata dengan ikon dan cooldown (kiri bawah; sementara di prototipe berupa teks), deretan ikon relic (atas), minimap ruangan yang sudah dikunjungi (kanan atas), kedalaman dan timer (kanan atas di bawah minimap).
- **Popup upgrade (M4b-1):** panel kecil di tengah bawah dengan 3 kartu (jalur FIRE/LIGHT, nama dan tingkat Romawi, efek, 3 titik tingkat) dan sisa poin "(+n)". Game **tidak** berhenti. Di HUD, bar sumbu XP 48×3 px ada di bawah hati, label "LV n"/"LV MAX" di sampingnya, dan petunjuk "[C] +n" ("[Y] +n" untuk gamepad) berkedip saat ada poin.
- **Jeda (M5a):** Esc/Start, hanya saat tidak ada panel lain. Waktu berhenti dan jam run ikut berhenti. Pilihan RESUME, SETTINGS, dan QUIT TO TITLE, ditambah seed kecil di pojok kanan bawah.
- **SETTINGS (M5c-1):** panel yang sama di judul dan jeda, dua baris MUSIC dan SOUND berisi 10 kotak. Kiri/kanan atau klik kotak untuk mengubah, Esc/B untuk kembali. Perubahan langsung terdengar dan tersimpan per laptop. Nilai awal 8, dan 0 berarti senyap.
- **Layar Akhir (M5a, M5b):** muncul ±1 detik setelah cutscene penutup (VICTORY) atau pemain tumbang (FALLEN). Setelah itu dunia berhenti. Statistik yang ditampilkan: RESULT (CLEAR bila menang, BOSS bila tumbang di arena Sang Pemadam atau Ruang Terdalam, ROOM n bila tumbang di ruang musuh ke-n), TIME, FOES, RELICS, SEED, dan SCORE. Input nama terdiri dari 3 slot huruf ala arcade: ketik huruf (termasuk WASD), Backspace untuk mundur, panah atau D-pad untuk mengganti huruf dan pindah slot, lalu Enter/A untuk menyimpan. Nama awal diambil dari nama terakhir di laptop itu. Semua run disimpan, lalu game kembali ke judul.
- **Leaderboard:** disimpan lokal per laptop di `Application.persistentDataPath/leaderboard.json`, tanpa jaringan. Berisi 10 besar, diurutkan dari skor tertinggi lalu waktu tercepat, dengan kolom RANK NAME SCORE RESULT TIME. Bila kosong, tampil NO RECORDS YET. File yang rusak, atau file versi lama (sebelum M5b, versi 1), dianggap kosong dan disimpan sebagai `.bak`. Penulisan lewat file sementara.

---

## 9. Level Specs

### 9.1 Generator Lantai
- **Seed run** (keputusan user, 26 Nov 2026): semua keacakan isi run berasal dari satu seed 32 bit, supaya tiap run berbeda tetapi bisa diulang persis.
  - Setiap sistem memakai **stream acak sendiri** yang diturunkan dari seed: `floor` (susunan lantai), `spawn` (urutan titik spawn), `wave` (susunan jenis musuh per gelombang, M3a), `relic` (tawaran relic), `loot` (jatuhan guci), `bosschest` dan `minichest` (undian isi peti boss dan peti mini boss), `chest` (relic dari peti), dan sistem baru dengan nama sendiri. Dengan begitu, undian ke-n setiap sistem selalu sama untuk seed yang sama, dan undian tambahan di satu sistem tidak menggeser sistem lain.
  - Kodenya 8 karakter Crockford base32 (tanpa I, L, O, U) dengan 1 karakter checksum, jadi seed yang diketik dengan satu huruf salah ditolak.
  - Saat ini seed tampil di HUD, dan untuk debug bisa dipaksa lewat field `debugSeed` di ArenaDirector. Input seed oleh pemain di layar judul direncanakan menyusul (M5 atau sesudahnya).
  - Yang **tidak** mengikuti seed: efek kosmetik (guncangan, serpihan, pitch suara) dan gerak musuh per frame, karena gerak bergantung pada fisika dan input pemain.
- Lantai disusun di grid 7x7 (M4a, ala Isaac): tumbuh dari ruang awal, sel yang sudah punya lebih dari satu tetangga dilewati sehingga susunannya pohon tanpa loop. Isinya ruang awal, **10 ruang musuh** (keputusan user 1 Des 2026), 1 ruang harta (10% ada yang kedua), dan ruang boss: 13–14 ruangan. Kalau 200 percobaan gagal, dipakai lantai cadangan buatan tangan.
- **Mini boss** muncul di ruang musuh ke-5 dan ke-10 yang dibersihkan, ke arah mana pun pemain pergi: Ossuarium Hidup (ke-5) dan Pemungut Sumbu (ke-10). Rinciannya di bagian 6.5. Pintu ruang boss terkunci sampai 10 ruang musuh bersih.
- **Arena mini boss** (keputusan user 6 Des 2026, spec `Docs/specs/2026-12-06-arena-mini-boss-design.md`): saat pemain tiba di ruang yang akan menjadi ruang bersih ke-5 atau ke-10, ruangan itu dicetak ulang dengan salah satu arena khusus, supaya mini boss yang besar tidak tersangkut di celah sempit. Arena dipilih dari stream `arena`. Tiga arenanya adalah Pelataran Anglo (enam blok pilar, dua anglo), Galeri Petir (dua baris nisan, dua tiang petir, genangan es), dan Makam Tengah (blok sarkofagus di tengah, nisan di sudut). Ruang musuh biasa tidak berubah. Menambah arena cukup dengan file `arena_<nama>.txt`.
- **Aturan celah 3 petak** untuk arena dan ruang boss: celah antar gugus objek, termasuk dari objek ke tembok, minimal 3 petak, dan dicek otomatis oleh test (`RoomClearanceTests`). Arena tetap mengikuti aturan kepadatan penghalang 8–15% dan wajib punya anglo serta minimal 4 titik spawn.
- **Ruang boss** ditempatkan di ujung buntu terjauh dari ruang awal. **Ruang harta** pasti ada 1 di ujung buntu lain. Ruang harta kedua muncul dengan peluang 10%, kalau masih ada ujung buntu tersisa (bagian 4.3).
- Setiap ruangan adalah **peta teks 30x17** (`Assets/Runecrypt/Data/Rooms/Maps/`, M4a) yang dicap ke Tilemap saat run dimulai, lebih besar dari satu layar (kamera mengikuti pemain; M2.6). Peta menandai pintu di tengah keempat dinding, titik spawn, benda reaksi, dan prop kit makam; pintu yang tidak terhubung ditutup tembok. Menambah ruangan cukup menambah file teks. Layout dicerminkan acak (10 layout = 40 varian) dan tidak berulang dalam satu lantai. Pindah ruangan memakai layar meredup ±0,3 detik; hanya ruangan saat ini yang aktif.
- 10 arketipe ruang musuh (3 mudah, 4 sedang, 3 sulit; riset `reports/Desain ruangan dan lantai roguelite.md`): Kapel Empat Pilar, Galeri Nisan, Ladang Kristal, Ruang Terbelah, Kolam Beku, Sudut Runtuh, Pulau Terang, Salib Makam, Sarkofagus Terjaga, Lingkar Tiang. Ditambah ruang awal, ruang harta, dan ruang boss.
- Prefab ruangan memakai kit makam M2.5 (prefab Anglo, Guci Abu, nisan, sarkofagus, dan sprite dekorasi). Penghalang padat (pilar, sarkofagus, tembok dalam) **juga ditaruh di tengah arena**, 8–15% luas lantai dalam 3–6 gugus, supaya pertarungan terjadi di antara penutup dan bayangan membentuk kantong gelap (keputusan user 1 Des 2026, membalik aturan pinggir-dan-sudut lama). Zona 3,5 tile di depan pintu tetap kosong, titik spawn minimal 6 tile dari pintu, dan tiap ruang musuh punya 1–2 Guci Abu. Saat pemain masuk ruangan, sinyal `RoomEvents.Started` mengembalikan Anglo dan guci ke keadaan awal.

### 9.2 Ruang Tutorial
Kontrol terukir di lantai, dengan ikon yang menyesuaikan perangkat input yang terakhir dipakai. Isinya: 2 Pelita Sesat, 1 Genangan Beku, dan 1 Tiang Petir, supaya pemain langsung memicu kedua reaksi.

### 9.3 Ruang Terdalam (M5b)
Satu ruangan buatan tangan `khusus_terdalam.txt` (30×17, celah 3 petak), di-stamp jauh dari grid lantai, tanpa pintu dan tanpa minimap, kartu THE DEEPEST. Berisi 4 Anglo di sudut, tungku terakhir di atas tengah, sang guru di depannya, dan titik masuk di bawah.

*Dihapus di M5b (dulu "Lapisan Lebih Dalam"):* Setiap kedalaman +1: radius cahaya pemain −10% (minimal 60%), budget musuh +25%, HP musuh +15%, dan boss muncul lagi dengan HP lebih tinggi. Damage pukulan musuh naik setengah hati (1 HP) setiap 2 lantai: 1 HP di lantai 1–2, 2 HP di lantai 3–4, dan 3 HP di lantai 5–6. Damage boss naik dengan cara yang sama (2 → 3 → 4 HP). Prefab yang dipakai tetap sama.

### 9.4 Target Durasi
Satu lantai sampai boss sekitar **20 menit** (keputusan user, 25 Nov 2026). Hitungan kasar: 10–14 ruangan × 60–90 detik, ditambah boss sekitar 2 menit. Ruang harta sekitar 10 detik. Lantai lebih dalam tetap opsional tanpa batas.

Catatan untuk tim: dengan 20 menit per run, satu laptop booth melayani sekitar 3 pengunjung per jam.

---

## 10. Tujuan, Bukan Tujuan, dan Kegagalan

**Tujuan**
- Inti game seru: bertarung di gelap dengan cahaya dan reaksi elemen.
- Pengunjung paham dalam 30 detik, mendapat satu lantai lengkap dalam sekitar 20 menit, dan ingin mencoba lagi.
- GDD lengkap sesuai kaidah dosen (CPMK 3). Hasil playtest dan perbaikannya terdokumentasi (CPMK 4). Game memperlihatkan materi Unity yang diajarkan: scene, kondisional, input, timer, animasi, dan suara (CPMK 2).
- Mudah ditambah konten dan fitur setelah expo.

**Bukan tujuan (MVP)**
- Mode online, leaderboard bersama lewat jaringan, progres yang tersimpan antar run, dukungan platform selain Windows.
- Bantuan bidik (aim assist) untuk gamepad (keputusan user, 25 Nov 2026).

**Dianggap gagal walaupun game jalan**
- Terlihat atau terasa seperti tiruan The Binding of Isaac.
- Terlalu gelap untuk dibaca di layar laptop di ruangan terang.
- Patah-patah saat dimainkan.
- Pengunjung bingung harus apa di ruangan pertama.

---

## 11. Scope dan Pembagian Kerja

**MVP (wajib):** 1 class (Pyromancer), generator lantai, 5 musuh (termasuk Mimik), 15 relic, peti boss dengan Mimik dan kutukan, 3 jenis pintu dan Gerbang Segel, cerita pembuka, cutscene peti, 2 reaksi (Uap, Ledakan Cahaya), 1 boss 3 fase, HUD, leaderboard lokal, SFX dan musik dasar, lapisan lebih dalam (dibuat dengan prefab yang sama).

**Urutan pemotongan kalau jadwal tertinggal** *(keputusan Claude)*: attract mode → pintu ruang harta → cerita pembuka tanpa adegan 3 → tulisan dinding → peta penuh (minimap tetap) → minimap → gamepad (keyboard+mouse tetap) → prefab ruang musuh dari 10 menjadi 6 → relic dari 15 menjadi 10 → lapisan lebih dalam. Yang **tidak pernah dipotong**: loop ruangan, cahaya, 2 reaksi, 5 musuh, boss, peti boss dengan ketiga hasilnya, Gerbang Segel, leaderboard, dan suara.

**Ditambahkan 26 Nov 2026:** skill senjata M3s (4 skill api, 2 slot), dikerjakan sebelum M3b. Skill ke-5 Api Hitam masuk daftar "jika waktu cukup".

**Diubah 27 Nov 2026 (M3s2):** pool skill menjadi 5 (Cakram Bara, Sabit Bara, Busur Arang, Bintang Runtuh, Naga Timur) dengan efek baru. Naga Timur dikerjakan terakhir dan bisa dikeluarkan dari pool lewat data kalau tidak terbaca sebagai naga.

**Jika waktu cukup (berurutan):** Shrine dan relic terkutuk → class kedua (Frost Warden) dan reaksi Shatter → Shop → 30 relic → Stormcaller → co-op lokal 2 pemain → lantai kedua dengan tema baru.

**Tim (5 orang)**

| Peran | Siapa |
|---|---|
| Pengembangan di Unity (dibantu Claude: kode, aset, audio) | Pemilik proyek |
| Penulisan dan perapian GDD, presentasi progres | Anggota tim |
| Playtest mingguan dan pencatatan hasil (bagian 13) | Anggota tim |
| Booth expo: poster, headphone, papan leaderboard, monitor | Anggota tim |
| Rekaman suara tambahan (opsional) | Anggota tim |

*Pembagian anggota ke peran diputuskan oleh tim.*

---

## 12. Pendekatan Teknis

### 12.1 Pendekatan yang dipertimbangkan
| Pendekatan | Kelebihan | Kekurangan | Keputusan |
|---|---|---|---|
| **A. Berbasis data**: relic, musuh, reaksi, upgrade, dan class sebagai ScriptableObject. Ruangan sebagai prefab. | Konten bisa ditambah tanpa mengubah kode pemain. Anggota tim bisa ikut menambah konten. | Butuh "mesin" di awal, jadi 1–2 minggu pertama lebih lambat. | **Dipilih**, karena game harus tetap mudah ditambah fitur setelah jadi. |
| B. Script khusus per relic dan musuh | Prototipe paling cepat | Setiap konten baru berarti menulis kode, dan interaksi antar relic mudah rusak | Ditolak |
| C. Prototipe cara B lalu dirapikan ke A | Inti cepat diuji | Ada pekerjaan menulis ulang di jadwal yang sempit | Ditolak |

### 12.2 Yang sudah diputuskan
- Data konten memakai ScriptableObject. Menambah relic atau musuh baru cukup dengan membuat aset data atau prefab baru.
- Ruangan memakai prefab Tilemap dengan penanda pintu, spawn, dan benda reaksi.
- Cahaya memakai Light2D dan ShadowCaster2D URP dengan kualitas penuh, tanpa mode kualitas rendah.
- Aturan cahaya (bagian 5.5) dihitung di kode, bukan dibaca dari Light2D, karena Light2D tidak bisa ditanya dari kode. Setiap sumber cahaya mendaftarkan posisi dan radiusnya. Pertanyaan "apakah titik ini terang?" dijawab dengan jarak ke setiap sumber ditambah raycast ke layer dinding. Radius yang sama dipakai untuk Light2D. Logika ini diuji dengan EditMode test. *(keputusan Claude)*
- Input memakai Unity Input System dengan skema keyboard+mouse, gamepad, dan cadangan panah.
- Logika inti (damage, reaksi, tumpukan relic, generator lantai, skor) diuji dengan EditMode test (Unity Test Framework).
- Leaderboard disimpan sebagai JSON lokal.

### 12.3 Diserahkan ke pembuat
Struktur kelas dan nama script, angka-angka balancing, layout tiap prefab ruangan, detail sprite dan animasi, serta cara implementasi efek visual.

---

## 13. Evaluasi dan Playtest (CPMK 4)
Playtest dilakukan minimal sekali seminggu setelah prototipe jalan, terutama di sesi 25–26. Penguji bukan anggota tim. Setiap temuan dicatat di tabel berikut, dan GDD diperbarui jika desain berubah.

| Tanggal | Penguji | Build | Temuan | Perbaikan | Hasil setelah perbaikan |
|---|---|---|---|---|---|
| 17 Nov 2026 | User (anggota tim, belum penguji luar) | M1-baseline (`feature/m1-prototipe`, tanpa juice dan SFX), ±5 menit, charger tercolok | (1) 30 detik pertama tidak membingungkan. (2) Tidak ada bagian yang terlalu gelap, tetapi tembok kiri dan kanan sulit dibedakan dari latar, sehingga pemain kadang tersangkut. (3) Mulai bosan karena hanya satu arena, tanpa ruangan berikutnya dan tanpa SFX. (4) Perbedaan musuh terang dan gelap terasa. Pertanyaan "ingin mencoba lagi?" dan "sengaja menembak genangan es?" belum terjawab jelas. | SFX dan efek pukulan: M1.5. Ruangan berikutnya: M2 (generator). Kontras tembok: kandidat perbaikan, misalnya rim light atau tepi terang pada tile tembok. | Dibandingkan pada uji M1.5 (Task 9) |
| 18 Nov 2026 | User (anggota tim) | M2 (`feature/m2-mesin-konten`, relic 1–10, Kobaran, garis tepi Tersingkap) | (1) Garis tepi jingga pada musuh terang dirasa tidak perlu. (2) Relic dari setiap gelombang terasa salah; relic seharusnya langka. (3) Dinding ruangan bisa ditembus di keempat sisi. | (1) Garis tepi dihapus (899604f). (2) Relic sebelum boss hanya dari ruang harta, 1 pasti dan ruang kedua 10% (§4.3, dikerjakan di M4; pickup tiap gelombang tetap dipakai sementara untuk mencoba relic). (3) Bug sejak M1: collider dinding tidak pernah dibangun builder, diperbaiki dengan test regresi (7de92dd). | Belum diuji ulang |
| 25 Nov 2026 | User (anggota tim) | M2.5 Isi Makam (`feature/m2-5-isi-makam`), diuji bersama M2.6 | (2) User sengaja menyalakan Anglo karena tahu Anglo ada, tetapi pemain yang tidak tahu kemungkinan tidak menemukannya. Pertanyaan (1), (3), dan (4) dijawab lewat uji M2.6. | Bara petunjuk unlit berkedip di atas Anglo padam, tanpa Light2D sehingga aturan cahaya tidak berubah, dan satu Anglo dipindah ke (2,5; −1,5), di dalam cahaya awal pemain (spec `2026-11-25-petunjuk-anglo-design.md`) | Belum diuji dengan pemain baru |
| 25 Nov 2026 | User (anggota tim) | M2.6 Skala dan Efek (`feature/m2-6-skala-dan-efek`) | (1)(2) Kesan arena dan efek sudah lebih baik dari sebelumnya, tetapi masih jauh dibanding Soul Knight. (3) Belum dijawab. | Belum diputuskan; perlu dirinci bagian mana yang paling terasa beda (jumlah dan ragam musuh, senjata dan skill, kepadatan efek, atau isi ruangan) | Belum diuji ulang |
| 26 Nov 2026 | User (anggota tim) | M3a Musuh Baru dan Sisi Es (`feature/m3a-musuh-es`) | "Sejauh ini sudah oke." Tidak ada masalah yang dilaporkan. Usulan baru dari user: item seperti senjata ala Soul Knight (dibahas lewat brainstorming). | Tidak ada perbaikan | — |
| 27 Nov 2026 | User (anggota tim) | M3s Skill Senjata, dibahas lewat mockup efek | Efek skill masih tipis; "jangan cuma heboh, tapi juga keren". Semburan Api dan Lentera Terbang kurang bagus. Naga versi pertama terlihat seperti cacing | M3s2 Efek Skill: bahasa efek tanda-aksi-kena-sisa, Cakram Bara dan Bintang Runtuh menggantikan dua skill, Naga Timur (Epik) berbentuk naga, SFX khas | Menunggu uji M3s2 |
| *(menunggu)* | User | M3s2 Efek Skill (`feature/m3s2-efek-skill`) | Pertanyaan: (1) apakah tiap skill terasa keren dan berbeda; (2) apakah Naga Timur terbaca sebagai naga; (3) apakah Tembakan Sempurna terasa; (4) apakah Bintang Runtuh terlalu kuat; (5) apakah SFX sintesis cukup | | |
| *(menunggu)* | User | M3s Skill Senjata (`feature/m3s-skill-senjata`) | Pertanyaan: (1) apakah keempat skill terasa berbeda satu sama lain; (2) apakah menukar skill dengan Q/E jelas; (3) apakah Kobaran tetap dipakai; (4) apakah game terasa lebih seru dibanding M3a | | |
| 1 Des 2026 | User (anggota tim) | M3b Sisi Petir (`feature/m3b-sisi-petir`) | Jubah Guntur, Tiang Petir, Ledakan Cahaya, Mimik, Gema Guntur, dan hitungan musuh gelombang semuanya oke, tetapi permainan **terasa terlalu mudah**: (1) pemain diberi terlalu banyak kesempatan; Tiang Petir terisi lagi tiap 5 detik sehingga gelap tidak terasa mengancam. (2) RNG belum terasa, kemungkinan karena baru satu ruangan. (3) Serangan monoton; perlu relic yang mengubah serangan menjadi unik, dan relic itu harus langka. (4) Gerakan musuh mudah ditebak. (5) Arena terlalu datar. | Ditunda ke milestone terjadwal, belum ada perubahan kode (keputusan user). Penyebab dari kode: pickup relic sementara masih muncul tiap ruangan, dan kesulitan baru naik +1 musuh per ruangan (`1 + ruangan + urutan gelombang`, maksimal 8). (1) Jeda isi ulang Tiang Petir (`respawnSeconds` 5) disetel saat balancing M6. (2) Generator lantai dan rumus kesulitan per ruangan dan per lantai di M4. (3) Relic langka dari ruang harta dan 15 relic berkelangkaan di M4; relic pengubah bentuk serangan masih usulan. (4)(5) Usulan, lihat di bawah tabel. | Belum diuji ulang |
| *(menunggu)* | User | M4c Mini Boss (`feature/m4c-mini-boss`), menu debug "Ke Ruang Mini Boss 5/10" | Pertanyaan: (1) apakah kedua mini boss terasa berbeda dari ruang gelombang; (2) apakah telegraph seruduk dan ayunan galah cukup terbaca; (3) apakah memecah lentera Pemungut terasa bermanfaat dan ditemukan tanpa diberi tahu; (4) apakah lama pertarungan pas (target 45–60 dan 60–75 detik); (5) apakah satu hati penuh sebagai hadiah terasa cukup. Catatan verifikasi Claude: telegraph seruduk yang berhenti dekat penghalang tampak seperti kotak pendek, dan lentera ketiga Pemungut tampak di tangan, bukan di galah | | |
| *(menunggu)* | User, lalu penguji luar, memakai headphone | M5c-1 Audio (`feature/m5c-audio`) | Pertanyaan: (1) apakah sunyi sebelum boss terasa menegangkan; (2) apakah musik membosankan setelah 20 menit; (3) apakah peringatan serangan terdengar di tengah musik; (4) apakah sambungan ulang lagu Makam setelah 64 detik terdengar putus; (5) apakah bunyi saat THE EXTINGUISHER kalah terlalu ramai (boss mati, jeruji, tungku, dan Gerbang Segel berbunyi bersamaan) | | |
| 17 Des 2026 | User (anggota tim) | M5c-2 Cerita, dinilai lewat video pratinjau | Gerakan berbalik sang guru (detik 25) dan sang murid (detik 43) terlihat aneh. Penyebabnya: gambar digepengkan saat berputar, dan keduanya berjalan ke samping sambil membelakangi penonton | Digambar ulang tampak samping dengan pose kunci (`cerita_samping.py`) | Dinilai sesuai |
| *(menunggu)* | User, lalu penguji luar | M5c-2 Cerita di dalam game | Pertanyaan: (1) apakah cerita dipahami tanpa penjelasan; (2) apakah 48 detik terlalu lama untuk booth; (3) apakah pengunjung tahu cerita bisa dilewati; (4) apakah cutscene peti terasa mengganggu setelah dilihat berkali-kali | | |
| | | | | | |

Pertanyaan tetap untuk penguji: Apa yang membingungkan di 30 detik pertama? Bagian mana yang terlalu gelap? Kapan terasa bosan? Apakah ingin mencoba lagi? Khusus prototipe M1: apakah genangan es sengaja ditembak, dan apakah terasa beda musuh di terang dan di gelap?

Usulan desain dari sesi baseline (belum diputuskan, dibahas lewat brainstorming): peti harta setelah boss dengan isi acak yang bisa kosong (zonk), titik spawn musuh dan boss yang acak dan tidak berulang di satu tempat, pintu ke ruangan berikutnya terbuka setelah musuh habis, dan musuh yang makin kuat (HP dan damage) di setiap tahap berikutnya.

Usulan dari sesi M3b (1 Des 2026, belum diputuskan): musuh berperisai atau dengan pola gerak yang sulit ditebak; jebakan lingkungan yang tidak bisa diserang atau dihancurkan tetapi bisa dihindari (berbeda dari objek elemen yang bereaksi saat ditembak); dan relic langka yang mengubah bentuk serangan, bukan hanya menambah angka.

---

## 14. Riwayat Perubahan dan Kredit

| Versi | Tanggal | Perubahan |
|---|---|---|
| 0.1 | 17 Nov 2026 | Draf pertama GDD versi 2D (pindah dari konsep 3D) |
| 0.2 | 17 Nov 2026 | M1.5 juice dan suara: angka feedback, gaya mati per musuh, SFX dari CC0, kredit aset |
| 0.3 | 18 Nov 2026 | Dari usulan user setelah baseline M1: kenaikan kesulitan per ruangan dan per lantai, batas 8 musuh, 3 jenis pintu dan Gerbang Segel, peti boss (hadiah, Mimik, kutukan), cutscene peti, komik pembuka, cerita per lantai |
| 0.4 | 18 Nov 2026 | M2 mesin konten: relic sebagai data (daftar modifier stat yang bertumpuk), relic 1–10 bisa dimainkan, Kobaran (klik kanan / RT / Shift kiri), status Stun, garis tepi jingga untuk musuh Tersingkap |
| 0.5 | 18 Nov 2026 | Dari uji user M2: relic sebelum boss hanya dari ruang harta (1 pasti, ruang kedua 10%), ruang musuh tidak menjatuhkan relic, garis tepi Tersingkap dihapus |
| 0.6 | 24 Nov 2026 | M2.5 Isi Makam: kit makam (variasi lantai dan dinding, dekorasi, debu, ambien), Anglo sebagai sumber cahaya lingkungan, Guci Abu dan Bara Pemulih, nisan dan sarkofagus sebagai tempat berlindung; versi expo tetap 2D |
| 0.7 | 25 Nov 2026 | M2.6 Skala dan Efek, dari analisis Soul Knight: arena 30x17 dengan kamera mengikuti pemain, 3 gelombang per ruangan dengan batas 12 musuh hidup, satu lantai sampai boss sekitar 20 menit, cahaya bola api 1,75 dan Kobaran 4,5 tile, efek heboh dengan aturan keterbacaan, pengecualian kilatan efek dari aturan cahaya, rencana objek elemen yang melukai semua dan penghalang setengah tinggi, nama class dipertahankan, tanpa aim assist |
| 0.8 | 26 Nov 2026 | Seed run: semua keacakan isi run dari satu seed dengan stream per sistem, kode seed 8 karakter dengan checksum, seed tampil di HUD (input seed oleh pemain menyusul). Perbaikan bug: musuh memutari penghalang alih-alih macet mengejar garis lurus |
| 0.9 | 26 Nov 2026 | M3a Musuh Baru dan Sisi Es: Pelita Sesat (menukik bertelegraph) dan Biarawan Beku (serpih es, genangan saat mati), muatan elemen musuh 4 dtk, Kristal Es yang pecah melukai musuh, gelombang campuran dari budget, relic Mahkota Asap, sprite dari codeart2d |
| 1.0 | 26 Nov 2026 | M3s Skill Senjata: dua slot skill berelemen api (Q/LT, E/LB) dengan cooldown per skill, empat skill (Semburan Api, Sabit Bara, Lentera Terbang, Busur Arang), pickup dan menukar skill, hadiah ruangan bergantian skill dan relic, sprite codeart2d |
| 1.1 | 27 Nov 2026 | M3s2 Efek Skill: bahasa efek tanda-aksi-kena-sisa, pool 5 skill (Cakram Bara dan Bintang Runtuh menggantikan Semburan Api dan Lentera Terbang, Naga Timur Epik), Tembakan Sempurna, Bara sebagai cahaya aturan kecil, pengecualian aturan 2 untuk Naga, pose casting, efek Kobaran baru, aturan keterbacaan untuk sisa di lantai, SFX skill sintesis |
| 1.2 | 29 Nov 2026 | SFX skill dibuat ulang secara hibrida dari rekaman CC0 (riset SFX), tembakan dipendekkan, Bara Pemulih tonal, Guci Abu dipendekkan, SFX pemain terluka, kredit 6 paket CC0 baru |
| 1.3 | 29 Nov 2026 | Ting dan lepas busur serta desing Bintang Runtuh diganti rekaman Freesound CC0, kredit 9 file Freesound |
| 1.4 | 1 Des 2026 | M3b Sisi Petir: reaksi Ledakan Cahaya dengan kilat seluruh ruangan yang memudar, Tiang Petir (permanen, cahaya ujung saat bermuatan), Jubah Guntur (teleport dan kilatan bertelegraph), Mimik (lompat bertanda, mati berdarah, hadiah relic dari stream `chest`) lewat peti tidur sementara, relic Gema Guntur. Perbaikan: musuh di luar gelombang tidak lagi mengurangi hitungan musuh hidup arena |
| 1.5 | 2 Des 2026 | M4a Lantai dan HUD dasar: generator lantai 10 ruang musuh dari peta teks, mini boss di ruang bersih ke-5 dan ke-10, penghalang di tengah arena, hadiah hanya di ruang harta, HUD opsi A dan minimap |
| 1.6 | 3 Des 2026 | Pickup dan interaksi: hati kecil dari guci dengan peluang ala Nuclear Throne dan jaminan (menggantikan Bara Pemulih), kartu info dan tombol Interact (F / X) untuk relic dan skill, panel pilih slot Q/E yang menghentikan waktu, efek ambil bertingkat, pickup skill 60%, lima ikon skill baru, SFX ambil sintesis |
| 1.8 | 3 Des 2026 | M4c Mini Boss: Ossuarium Hidup (ruang ke-5) dan Pemungut Sumbu (ruang ke-10) dengan fase dari sisa HP, intro kebal, musuh panggilan, lentera yang bisa dipecah menjadi nyala bebas, hadiah satu hati penuh, bar HP boss di HUD, sprite codeart2d, dan SFX sintesis (§6.5, §8.2) |
| 1.7 | 3 Des 2026 | Ruangan terang setelah bersih: obor dinding yang dinyalakan roh penjaga, lampu ruangan hangat, ruang bersih dihitung terang, 10 tulisan dinding sang guru (satu per ruang bersih, lapisan dalam tanpa tulisan), tiga SFX sintesis |
| 1.9 | 8 Des 2026 | Peta Lentera: minimap baru (ruang bersih menyala, titik merah posisi karakter yang bergerak di dalam kotak, segel boss redup sejak awal, mini boss tetap kejutan) dan peta penuh selama Tab/View ditahan tanpa jeda |
| 1.10 | 9 Des 2026 | Peta Lentera tanpa latar: pelat minimap dan penggelap peta penuh dihapus, kotak berlubang bertepi gelap 1 px |
| 1.12 | 10 Des 2026 | M4b-1 Progres pemain: XP langsung dari musuh dengan percikan ke HUD (tanpa orb), level maks. 10, poin upgrade yang disimpan dan dipakai kapan saja lewat popup C/Y tanpa menghentikan dunia, 6 upgrade api dan cahaya bertingkat 3, bar XP dan petunjuk poin, SFX level-up sintesis; Uap Mendidih, Kilat Mentari, Langkah Ringan, Nyala Hidup dipindah ke M4b-2 |
| 1.13 | 10 Des 2026 | M4b-2a: upgrade Uap Mendidih, Kilat Mentari, Langkah Ringan, Nyala Hidup; relic Sayap Jelaga, Rantai Nyala, Tengkorak Pijar sebagai prefab perilaku (15 relic lengkap); kelangkaan relic Biasa : Langka = 3 : 1; nisan setengah tinggi ditembus tembakan dan cahaya. Pintu dan kesulitan per lantai dipindah ke M4b-2b |
| 1.15 | 12 Des 2026 | M5b Akhir run: peredup cahaya bertumpuk (batas 0,5), skor tanpa kedalaman dan kolom RESULT di leaderboard (file lama ke `.bak`), pemutar cutscene berbasis data, peti boss 70/15/15 tanpa pengaman dan Kutukan Redup sampai akhir run, Gerbang Segel dan Ruang Terdalam, sang guru THE FALLEN KEEPER 3 fase, cutscene Penyatuan dan Penutup, pintu ruang harta berbingkai emas, tirai pintu boss yang memadamkan obor. Lapisan lebih dalam dihapus. Referensi cutscene dari 13 game 2D: `reports/Referensi cutscene boss akhir.md` |
| 1.16 | 16 Des 2026 | M5c-1 Audio: tujuh lagu orisinal berlapis yang mengikuti ruangan dan fase boss, SETTINGS (MUSIC, SOUND) di judul dan jeda, 34 SFX CC0 baru untuk musuh, boss, pemain, dunia, dan menu, prioritas bunyi dan ducking, ambien makam di lantai |
| 1.17 | 16 Des 2026 | Tungku, peti boss, dan Gerbang Segel digambar ulang; peti berisiko setelah mini boss ke-5 dan ke-10; hadiah ruang harta keluar dari peti yang aman; sang guru (manusia dan dirasuki) digambar ulang sekeluarga dengan sang mage |
| 1.18 | 16 Des 2026 | Cutscene Penyatuan dan Penutup dipentaskan ulang: pelaku terlihat di kolam cahaya, HUD disembunyikan, dialog berbingkai dengan nama dan potret, arwah dua mini boss tampil sebelum terserap, ruangan akhir tetap terang; lajur seruduk sang guru digambar; "main lagi" memakai cutscene versi singkat |
| 1.19 | 17 Des 2026 | M5c-2 Cerita: cerita pembuka enam adegan menggantikan komik 5 panel (Sang Pemadam turun dari langit), diputar setelah START dan dilewati dengan sekali tekan; cutscene peti untuk hadiah, Mimik, dan kutukan |
| 1.14 | 11 Des 2026 | M5a Boss dan run lengkap: Sang Pemadam 3 fase di ruang boss (angka di §6.3), vignette Kelaparan, layar judul (scene `Judul`), jeda, layar akhir VICTORY/FALLEN dengan nama 3 huruf, leaderboard 10 besar lokal, bonus waktu skor dengan batas 1500 detik, sprite boss lewat `make_pemadam.py`, latar judul lewat `make_title.py` |
| 1.11 | 10 Des 2026 | HUD Relikui Makam: font piksel Batu dan Lilin, kartu ruangan, WAVE dengan tengkorak, CLEARED dengan lilin, HUD memudar saat tertutup, semua teks layar berbahasa Inggris (tabel nama di 8.1a) |
**Kredit aset:** semua sprite dibuat sendiri lewat script Python. Cerita pembuka (M5c-2) juga digambar seluruhnya lewat kode (`ArtSource/scripts/cerita_*.py` dan `make_cerita.py`), tanpa model gambar, dengan musik dan SFX yang sudah ada di game. Gambar cutscene peti dibuat lewat `make_peti_cutscene.py`. Font piksel **Batu** dan **Lilin** juga dibuat sendiri (`ArtSource/scripts/make_fonts.py`), tanpa font pihak ketiga. Sejak 25 Nov 2026 sprite baru (petunjuk Anglo, musuh M3a dan M3b, Kristal Es, serpih es, Tiang Petir, peti Mimik, Ledakan Cahaya, kilatan, efek mati, ikon dan efek skill senjata M3s dan M3s2) digambar lewat kode dengan skill codeart2d dari [agent-sprite-forge](https://github.com/0x0funky/agent-sprite-forge) (MIT), tanpa model gambar; spesifikasinya di `ArtSource/codeart/`. SFX memakai paket berikut, semuanya berlisensi CC0 (domain publik, dicek di halaman OpenGameArt dan Freesound 29 Nov 2026), dipotong dan dicampur lewat `ArtSource/scripts/make_sfx_cc0.py` dan `make_sfx_skills.py`. SFX ambil pickup (denting hati, bunyi pasang skill, jingle relic; 3 Des 2026) disintesis murni lewat `ArtSource/scripts/make_sfx_pickup.py` tanpa bahan luar. SFX level-up, ambil upgrade, dan "tidak bisa" (M4b-1, 10 Des 2026) juga disintesis murni lewat `ArtSource/scripts/make_sfx_progress.py`. Sprite petak api dan Tengkorak Pijar (M4b-2a) dibuat lewat `ArtSource/scripts/make_relic_m4b2.py`. Sprite dan SFX mini boss M4c (3 Des 2026) juga dibuat sendiri: sprite lewat `ArtSource/scripts/codeart_m4c.py` (codeart2d), SFX-nya sejak 6 Des 2026 dipotong dari rekaman CC0 di tabel ini lewat `ArtSource/scripts/make_sfx_miniboss_cc0.py` (versi sintesis ditolak saat playtest karena terdengar buatan); hanya gemuruh banner dan muatan seruduk lama yang masih sintesis (`make_sfx_miniboss.py`). Paket 7 Assorted Sound Effects (Joth) sudah diunduh tetapi belum dipakai:

| Paket | Pembuat | Lisensi | Dipakai untuk |
|---|---|---|---|
| [Fire Staff Collection](https://opengameart.org/content/fire-staff-sound-effects) | LEGIT Audio | CC0 | Tembakan bola api, ekor desis saat kena, Anglo menyala, Bara Pemulih diambil, gemeretak api di semua SFX skill, desing Bintang Runtuh, sisa api semburan dan ayunan Pemungut |
| [Deep Bone Crack/Break SFX](https://opengameart.org/content/deep-bone-crackbreak-sfx) | Zane Little Music | CC0 | Kematian Tulang Penjaga, retak serpih tulang dan dentum Ossuarium, ledakan Nyala Dingin |
| [Bones Rattle](https://opengameart.org/content/bones-rattle) | congusbongus | CC0 | Klik tulang saat kena dan saat mati, semburan dan rontokan tulang Ossuarium |
| [Steam Release Sounds](https://opengameart.org/content/steam-release-sounds) | bart | CC0 (pembuat meminta atribusi) | Uap, desis anglo dipadamkan Pemungut, ekor Nyala Dingin |
| [75 CC0 breaking / falling / hit sfx](https://opengameart.org/content/75-cc0-breaking-falling-hit-sfx) | rubberduck | CC0 | Guci Abu pecah, tangkap Cakram, hantaman Bintang Runtuh, derit Busur, gigitan Naga, Kobaran, pemain terluka, batu remuk dan tabrakan Ossuarium, lentera pecah |
| [80 CC0 RPG SFX](https://opengameart.org/content/80-cc0-rpg-sfx) | rubberduck | CC0 | Desing bilah Sabit dan Cakram, roar Naga Timur, serpih meteor, api Kobaran, Bara Pemulih, semburan bara lentera Pemungut, kerikil tabrakan Ossuarium |
| [80 CC0 creature SFX](https://opengameart.org/content/80-cc0-creature-sfx) | rubberduck | CC0 | Roar rendah dan gigitan Naga Timur |
| [Swishes Sound Pack](https://opengameart.org/content/swishes-sound-pack) | artisticdude | CC0 | Putaran Cakram Bara, tebasan Sabit Bara, wush anak panah, ayunan tongkat Pemungut |
| [Ice breaking/shattering](https://opengameart.org/content/ice-breakingshattering) | IgnasD | CC0 | "Tink" serpih es yang ditebas, es pecah Nyala Dingin |
| [Gem collect SFX](https://opengameart.org/content/gem-collect-sfx) | Bobjt | CC0 | Kilau Bara Pemulih |
| [Hurt Sound Effects](https://opengameart.org/content/hurt-sound-effects) | EZduzziteh | CC0 | Erangan pemain terluka |
| [UI Hover Glass Ping](https://freesound.org/s/878247/) (Freesound, preview HQ) | Qvantor | CC0 | Ping kaca "ting" Busur Arang penuh |
| [Cartoon Wink Ting](https://freesound.org/s/882268/) (Freesound, preview HQ) | Qvantor | CC0 | Lonceng kecil berkilau di "ting" Busur Arang |
| [Arrow - Bow manipulation & tree branch](https://freesound.org/s/734609/) (Freesound, preview HQ) | Vrymaa | CC0 | Derit tali menegang di "ting" Busur Arang |
| [Arrow Loose](https://freesound.org/s/394185/) (Freesound, preview HQ) | saturdaysoundguy | CC0 | Twang lepas Busur Arang |
| [OWI_Bow String 2](https://freesound.org/s/542517/) (Freesound, preview HQ) | matthewHoldenSound | CC0 | Bobot senar lepas Busur Arang |
| [Arrow Whoosh 2](https://freesound.org/s/391444/) (Freesound, preview HQ) | saturdaysoundguy | CC0 | Wush anak panah |
| [SCI-FI Falling meteor](https://freesound.org/s/496908/) (Freesound, preview HQ) | Quezthepoet | CC0 | Gemuruh Bintang Runtuh yang mendekat |
| [Magic - Blast or Whoosh](https://freesound.org/s/802725/) (Freesound, preview HQ) | Vrymaa | CC0 | Wush api Bintang Runtuh |
| [Falling Bomb](https://freesound.org/s/506313/) (Freesound, preview HQ) | Daleonfire | CC0 | Siul jatuh Bintang Runtuh |
| [Civilian Stun Gun 1/2 second zap](https://freesound.org/s/265247/) (Freesound, preview HQ) | AnthonyChan0 | CC0 | Listrik Jubah Guntur |
| [Tesla Coil Arc](https://freesound.org/s/881275/) (Freesound, preview HQ) | Qvantor | CC0 | Peringatan kilatan Jubah Guntur |
| [Lightning Gun Shot](https://freesound.org/s/881279/) (Freesound, preview HQ) | Qvantor | CC0 | Kilatan Jubah Guntur, Ledakan Cahaya |
| [thunder3](https://freesound.org/s/475094/) (Freesound, preview HQ) | Josh74000MC | CC0 | Kilatan Jubah Guntur, Ledakan Cahaya, The Extinguisher kalah |
| [Gates of Hell 2 (Gate Slam 2)](https://freesound.org/s/530061/) (Freesound, preview HQ) | magnuswaker | CC0 | Jeruji pintu menutup |
| [door creak 1](https://freesound.org/s/647646/) (Freesound, preview HQ) | soundofsong | CC0 | Mimik bersiap, peti boss dibuka |
| [Canvas Dropcloth Snap 2](https://freesound.org/s/428336/) (Freesound, preview HQ) | zembacraftworks | CC0 | Jubah jatuh, dash |
| [Single Heartbeat Clean HQ_BeatSmith](https://freesound.org/s/22440/) (Freesound, preview HQ) | Lunardrive | CC0 | Detak jantung saat HP rendah |
| [VSCO 2 Community Edition](https://github.com/sgossner/VSCO-2-CE) | Versilian Studios | CC0 | Cello, viola, bass, gendang besar, dan instrumen lain di semua lagu |
| [Versilian Community Sample Library](https://github.com/sgossner/VCSL) | Versilian Studios | CC0 | Organ, lonceng tabung, gong, gendang raksasa, dan frame drum di semua lagu; lonceng dan gong di SFX boss |
| [Loopable Dungeon Ambience](https://opengameart.org/content/loopable-dungeon-ambience) | JaggedStone | CC0 | Suara ambien makam (angin rendah dan tetesan air) |
| [Ghost breath](https://opengameart.org/content/ghost-breath) | qubodup | CC0 (dicatat saat riset 29 Nov 2026; halaman tidak bisa dibuka otomatis 6 Des, perlu dicek ulang) | Napas hantu saat mini boss menghimpun serangan |

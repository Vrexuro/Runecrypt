# Desain M5c-1: Audio (musik berlapis, SETTINGS, SFX yang belum ada)

Ditulis 16 Des 2026 dari percakapan dengan user. Yang ditandai *(usulan)* berasal dari Claude dan belum dibantah user. Roadmap M5c dibagi dua: **M5c-1 Audio** (dokumen ini) dikerjakan dulu, lalu **M5c-2 Cerita** (komik pembuka, cutscene peti, tulisan dinding).

## 1. Maksud

Musik Runecrypt belum ada, banyak serangan musuh masih bisu, dan volume tidak bisa diatur. Pengunjung expo bermain dengan headphone sekitar 20 menit. Audio harus membuat makam terasa mencekam, memberi tahu bahaya sebelum kena, dan tidak melelahkan.

## 2. Tujuan, bukan tujuan, anti-tujuan

**Tujuan**
- Musik berubah mengikuti keadaan ruangan tanpa terasa terputus.
- Setiap serangan yang punya ancang-ancang punya bunyi peringatan.
- Musuh, boss, dan benda penting bisa dikenali dari bunyinya. Sekarang semua musuh mati dengan bunyi tulang yang sama.
- Volume musik dan SFX bisa diatur dari layar judul dan menu jeda.
- Lagu baru atau bunyi baru ditambahkan sebagai data, tanpa mengubah kode pemutar.

**Bukan tujuan**
- Komik, cutscene peti, naskah dinding (M5c-2).
- AudioMixer: asetnya tidak bisa dibuat lewat script; bisa ditambahkan nanti.
- Pengaturan kecerahan: ditunda ke M6, saat diuji di ruangan terang *(usulan)*.
- Suara dari arah kiri/kanan sesuai posisi musuh.

**Anti-tujuan**
- Musik menutupi bunyi peringatan serangan.
- Satu potongan musik terdengar berulang sampai mengganggu dalam satu run.
- Musik yang meniru melodi game lain. Semua lagu orisinal.

## 3. Pendekatan

| Cara | Untung | Rugi |
|---|---|---|
| **1. Lapisan diatur kode (dipilih user 16 Des 2026)** | Gendang masuk saat pintu terkunci, bisa diuji otomatis, semua dibuat lewat script | Peredaman musik ditulis sendiri |
| 2. AudioMixer Unity | Memperlihatkan fitur Unity, efek tersedia | Aset harus dibuat manual di Editor; lapisan tetap butuh kode |
| 3. Lagu utuh bergantian | Paling sederhana | Musik terputus di setiap ruangan |

**Sumber musik:** gaya **C, campuran** dari sampel 16 Des 2026. User menilai gayanya "sudah pas". Lagu orisinal dari script, dimainkan rekaman instrumen CC0 (VSCO 2 CE, VCSL) ditambah dengung dan paduan suara sintesis. Riset: `reports/Referensi musik Runecrypt.md`.

## 4. Lagu

Semua lagu dalam D Phrygian dan memakai motif tiga nada sang guru (D, E♭, lalu turun ke A). Panjang dan tempo di bawah *(usulan)*.

| Lagu | Lapisan | Panjang |
|---|---|---|
| **Judul** | Dengung, paduan suara, lonceng membawa motif | 64 dtk, berulang |
| **Makam** (eksplorasi dan pertarungan, grid 120 BPM) | 3 variasi eksplorasi; 2 lapisan pertarungan: *Gendang* dan *Gesek* | 64 dtk, berulang |
| **Penjaga** (dua mini boss, 120 BPM) | Dasar; lapisan fase | 64 dtk, berulang |
| **The Extinguisher** (132 BPM) | Dengung+gendang; cello; organ; tema; detak jantung (hanya fase 3) | sekitar 58 dtk, berulang |
| **The Fallen Keeper** (80 BPM) | Dasar sedih; cello; gendang; tema rusak | 48 dtk, berulang |
| **Fajar** (menang) | Satu lagu hangat, motif yang sama dalam D mayor | sekitar 40 dtk, sekali |
| **Padam** (kalah) | Lonceng rendah dan napas | sekitar 6 dtk, sekali |

Lapisan dalam satu lagu wajib sama panjang sampai ke jumlah sampelnya.

## 5. Kapan musik berubah

| Kejadian | Musik |
|---|---|
| Layar judul | Judul |
| Masuk lantai, ruang awal, ruang harta, ruang bersih | Makam, lapisan eksplorasi saja |
| Pintu terkunci di ruang musuh biasa (`RoomEvents.Started`) | *Gendang* naik dalam 0,6 dtk |
| Gelombang kedua dan seterusnya | *Gesek* ikut naik |
| Ruangan bersih | Lapisan pertarungan turun dalam 3 dtk |
| Setiap 4 ruang musuh bersih | Variasi eksplorasi berganti, saat layar gelap pindah ruangan |
| Masuk arena mini boss atau ruang boss | Musik turun sampai sunyi; sunyi menjadi tanda bahaya |
| Boss muncul (banner nama) | Lagu boss mulai dari awal |
| Mini boss berganti fase | Lapisan fase naik |
| The Extinguisher fase 2 | Tema hilang, seolah ikut dipadamkan |
| The Extinguisher fase 3 (Kelaparan) | Organ dan cello hilang; tinggal dengung, gendang, dan detak jantung |
| The Extinguisher kalah | Sunyi 2 dtk, lalu Makam lapisan eksplorasi pelan |
| Masuk Ruang Terdalam dan cutscene Penyatuan | Musik turun; hanya ambien |
| The Fallen Keeper muncul, fase 2, fase 3 | Dasar dan cello, lalu gendang, lalu tema rusak |
| Sang guru kalah | Sunyi 1,5 dtk, lalu Fajar mengiringi cutscene Penutup dan layar VICTORY |
| Pemain tumbang | Semua berhenti dalam 0,3 dtk, lalu Padam |
| Jeda atau panel pilih slot | Musik turun ke 40%, kembali saat ditutup |

Kalau dua keadaan terjadi bersamaan, urutannya: pemain tumbang, lalu run selesai, lalu jeda, lalu boss, lalu ruangan. Ini perlu karena pemain tumbang juga menyalakan `GamePause`.

Melewati cutscene tidak mengubah urutan ini, karena pemicunya kejadian di permainan, bukan langkah cutscene.

**Ducking:** bunyi besar (pemain terluka, Kobaran, Bintang Runtuh, Ledakan Cahaya, dentum boss) menurunkan musik sebentar. Besarnya satu angka di `FeedbackProfile`, 0 berarti tidak meredam.

## 6. Cara kerja

- **`MusicTrack`** (ScriptableObject): daftar lapisan (nama, klip, volume), berulang atau tidak, lama fade. Menambah lagu cukup membuat aset.
- **`MusicScore`** (kelas murni di Core): menerima keadaan permainan, mengembalikan lagu dan volume sasaran tiap lapisan. Semua aturan tabel §5 ada di sini dan diuji tanpa Unity berjalan.
- **`MusicDirector`** (komponen di scene judul dan lantai): mendengarkan `FloorDirector`, `MiniBoss`, `FinaleDirector`, dan `RunSession`, lalu menjalankan hasil `MusicScore`. Semua lapisan satu lagu dimulai dengan `PlayScheduled` pada waktu `dspTime` yang sama, terus berjalan, dan hanya volumenya yang berubah. Fade memakai waktu nyata, jadi tidak terganggu hit-stop dan jeda.
- **`GameAudio`** (statis): volume musik dan SFX, disimpan di PlayerPrefs. Menggantikan `SfxPlayer.MasterVolume`.
- Tanpa `MusicDirector` atau tanpa aset lagu, permainan tetap berjalan tanpa musik (scene uji lama dan test).
- Tiga sumber bunyi melewati pengatur volume dan harus ikut diatur: langkah SFX cutscene (`PlayClipAtPoint`), dentum prefab `ColdFlame` milik `LobStrike` (AudioSource dengan *play on awake*), dan ambien makam. Ambien mengikuti volume SFX.

**Berkas:** klip musik disimpan sebagai OGG (perkiraan total di bawah 25 MB), karena WAV untuk semua lapisan bisa lebih dari 150 MB di repo. Impor Vorbis, *Compressed In Memory*, *preload* aktif. Sambungan loop OGG di Unity belum pernah diuji di proyek ini: panjang klip dicek lewat test, dan sambungannya didengarkan di build.

## 7. SETTINGS

- Dua baris: **MUSIC** dan **SOUND**, masing-masing 10 kotak. Kiri/kanan mengubah satu langkah, mouse bisa mengklik kotak, Esc/B kembali. Nilai awal 8.
- Dibuka dari layar judul (item SETTINGS yang sekarang redup) dan dari menu jeda (item baru di antara RESUME dan QUIT TO TITLE). Keduanya memakai panel yang sama.
- Perubahan langsung terdengar. Mengubah SOUND membunyikan satu contoh.
- 0 berarti benar-benar senyap. Volume nyata = (nilai/10)², supaya setiap langkah terasa seimbang di telinga.

## 8. SFX baru

Bahannya rekaman CC0, seperti keputusan 17 Nov dan 6 Des 2026 (versi sintesis dinilai kurang). Utamakan paket yang sudah ada di `ArtSource/cc0_raw`. Kalau kurang, cari di Freesound dengan lisensi CC0 dan catat di GDD §14.

| Pemilik | Bunyi |
|---|---|
| Pelita Sesat | Ancang-ancang (desis tertarik), menukik (wush), mati (nyala padam) |
| Biarawan Beku | Menembak serpih, mati (es pecah) |
| Jubah Guntur | Teleport, telegraph (gemercik listrik), kilatan, mati (kain jatuh dan percikan) |
| Mimik | Ancang-ancang, mendarat (gigitan), mati (basah) |
| Ossuarium, Pemungut, The Extinguisher, The Fallen Keeper | Muncul dan mati, khas tiap boss |
| Reaksi Ledakan Cahaya | Dentum listrik sendiri (sekarang meminjam bunyi Kobaran) |
| Pemain | Dash; detak jantung saat HP 2 atau kurang; tumbang |
| Dunia | Jeruji turun dan naik; peti boss dibuka; kutukan kena; Gerbang Segel muncul dan dimasuki; tungku menyala |
| Menu | Pindah, pilih, kembali |

Tulang Penjaga tetap memakai bunyi sekarang. Bunyi peringatan mendapat volume lebih tinggi daripada bunyi mati. Jeruji hanya berbunyi sekali per ruangan, bukan sekali per pintu.

## 9. Urutan persetujuan bunyi

Claude tidak bisa mendengar hasilnya, hanya mengukur nada, volume, dan keseimbangan frekuensi. Jadi **user mendengar semua lagu dan SFX baru sebagai berkas sebelum dipasang ke game**, dan yang ditolak dibuat ulang.

## 10. Pengujian

- `MusicScore`: setiap baris tabel §5, termasuk ruang mini boss, variasi yang berganti, dan pemain tumbang di tengah boss.
- `MusicDirector` di Play mode: lapisan satu lagu mulai serempak, musik tetap berjalan saat `timeScale` 0, aman tanpa aset, dan event dilepas saat scene berganti.
- Konten: semua lapisan satu lagu punya jumlah sampel yang sama; setiap musuh dan boss punya bunyi mati; tidak ada dua jenis musuh dengan bunyi mati yang sama.
- SETTINGS: nilai tersimpan, berlaku untuk ketiga sumber bunyi di §6, dan bisa dipakai dari judul maupun jeda.
- Manual oleh user: satu run penuh memakai headphone.

## 11. Risiko

- **Berat di memori atau CPU:** paling banyak sekitar 8 lapisan berjalan bersamaan saat pindah lagu; dicek di Profiler.
- **Sambungan loop terdengar:** kalau OGG bermasalah, klip itu diganti WAV.
- **Musik masih membosankan setelah 20 menit:** variasi eksplorasi ditambah, cukup lewat aset.

## 12. Diserahkan ke pembuat

Aransemen rinci tiap lagu, klip CC0 yang dipilih, angka volume akhir, dan pembagian berkas kode.

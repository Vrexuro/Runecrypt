# Desain M5b: Akhir Run (Peti Boss, Ruang Terdalam, Sang Guru, Cutscene, Pintu)

Disetujui bagian per bagian dalam percakapan 11 Des 2026. Isi yang ditandai *(keputusan Claude)* adalah usulan yang belum dibantah user. Spec ini **menggantikan** bagian spec `2026-11-18-peti-pintu-cerita-design.md` tentang Gerbang Segel (§5), lantai lebih dalam dan kenaikan kesulitan per lantai (§4 per lantai), serta susunan cerita lantai 2+ (§9). Rumus kesulitan per ruangan tetap berlaku.

## 1. Maksud

Pengunjung expo memainkan satu run sekitar 20 menit. Run itu harus berakhir dengan **penutup cerita yang jelas**, bukan pilihan turun tanpa batas. Akhir run menyatukan semua benang cerita yang sudah ada: lentera di komik pembuka, sepuluh tulisan dinding sang guru, dan Sang Pemadam.

**Alur baru setelah Sang Pemadam kalah:**
1. Tungku mati di arena boss menyala lagi (efek visual). **Peti boss** muncul. **Gerbang Segel** terbuka.
2. Gerbang membawa pemain ke **Ruang Terdalam**, satu ruangan besar di lantai yang sama (tanpa ganti scene, tanpa membangun lantai baru).
3. **Cutscene penyatuan:** Sang Pemadam masuk ke tubuh **sang guru**, menarik sisa Ossuarium Hidup dan Pemungut Sumbu, dan sang guru berubah menjadi boss besar.
4. **Pertarungan sang guru**, tiga fase, setiap fase meminjam serangan khas satu boss.
5. **Cutscene penutup:** kegelapan lepas, sang guru bebas dan menyerahkan baranya kepada muridnya, tungku terakhir menyala, makam terang. Lalu layar VICTORY, isi nama, dan leaderboard (M5a).

## 2. Tujuan, bukan tujuan, anti-tujuan

**Tujuan**
- Setiap run yang menang berakhir di cutscene penutup yang sama dan terasa layak sebagai akhir.
- Kedua cutscene bisa dilewati dan tidak pernah diputar penuh dua kali dalam satu sesi pengunjung.
- Peti boss dengan ketiga hasilnya (bagian yang tidak pernah dipotong menurut spec 18 Nov).
- 3 jenis pintu tetap masuk M5b.

**Bukan tujuan (dibatalkan oleh user 11 Des 2026)**
- Lantai lebih dalam tanpa batas, kenaikan kesulitan per lantai, Tangga Keluar, bonus Keluar Makam +1500.
- Unity Timeline. Cutscene memakai pemutar langkah berbasis data (pilihan user).

**Anti-tujuan**
- Cutscene panjang yang menahan antrean booth: total waktu tanpa kontrol per run lebih dari sekitar 1 menit.
- Boss akhir yang tidak terbaca di ruang terang: tumpukan efek peredup cahaya sampai layar hampir hitam.
- Pemain tumbang di boss akhir lalu harus menonton cutscene penuh lagi.

## 3. Batasan

- Unity 6000.3, URP 2D, Input System. Tidak ada paket baru.
- Sprite dari script Python di `ArtSource/scripts/`, tidak diedit tangan.
- Konten adalah data atau prefab yang dibangun builder Editor (pola M4c/M5a).
- Teks layar berbahasa Inggris (font Batu/Lilin). Tulisan guru dan dialog cutscene berbahasa Indonesia, seperti tulisan dinding dan komik (GDD §8).
- Font Batu tidak punya glyph `> < ( +`.

## 4. Pendekatan

**Perpindahan ke Ruang Terdalam.** Pilihan user: tetap di scene yang sama.
1. *Dipilih:* FloorDirector membuat Ruang Terdalam sebagai ruangan tambahan (anak FloorDirector seperti ruangan lain), pemain dipindah lewat fade. HP, relic, level tetap karena objek pemain sama.
2. Muat ulang scene dengan salinan keadaan pemain. Ditolak: setiap relic harus bisa disalin, bertentangan dengan prinsip "relic baru tanpa ubah kode pemain".
3. DontDestroyOnLoad. Ditolak: referensi HUD dan kamera putus.

**Cutscene.** Pilihan user: (1).
1. *Dipilih:* daftar langkah dalam aset data (ScriptableObject), dijalankan satu pemutar coroutine. Bisa dibangun dan diuji lewat builder, skip mudah, bisa dipakai ulang untuk komik pembuka.
2. Unity Timeline. Ditolak: sulit dirakit dan diuji lewat script, rawan rusak saat prefab dibangun ulang.

**Boss akhir.** Pilihan user: (B).
- *Dipilih:* satu boss gabungan, yaitu sang guru yang dikuasai Sang Pemadam. Kerangka MiniBoss dan komponen serangan yang sudah ada.
- Ditolak: ketiga boss sekaligus. Efek peredup bertumpuk, tiga pola serangan bersamaan tidak terbaca, dan tidak adil setelah 20 menit bermain.

Referensi cutscene: `reports/Referensi cutscene boss akhir.md` (13 game 2D).

## 5. Peti boss

- Muncul di arena boss saat Sang Pemadam kalah, di antara titik tengah arena dan Gerbang Segel *(keputusan Claude: posisi tepat diserahkan ke builder, tidak menghalangi jalan ke gerbang)*.
- Isi diundi **saat peti muncul**, dari stream acak run (seed), dengan tabel data: **Hadiah 70 / Mimik 15 / Kutukan 15**. **Tanpa pengaman** karena hanya ada satu peti per run (keputusan user 11 Des; pengaman "peti pertama selalu Hadiah" dan "setelah zonk pasti Hadiah" dihapus).
- **Hadiah:** 1 relic dari kumpulan yang belum dimiliki, bobot kelangkaan Biasa 3 : Langka 1. Kumpulan habis: pulih HP penuh.
- **Mimik:** peti bangun menjadi Mimik (prefab M3b). Kalau kalah, menjatuhkan Hadiah (`ChestReward`). Gerbang Segel **tetap terbuka** selama Mimik hidup *(keputusan Claude: peti opsional, pemain boleh kabur)*.
- **Kutukan:** 1 kutukan dari daftar data. MVP: **Kutukan Redup**, radius cahaya pemain −20% sampai sang guru kalah (akhir run). Ikon kutukan di HUD. Dihitung setelah batas minimal cahaya yang sudah ada.
- Peti boleh diabaikan. **Dibuka dengan Interact** (F / X) lewat kartu info **SEALED CHEST** ("Reward or ruin."); isinya tidak terlihat sebelum dibuka. Peti boss **tidak** bangun karena didekati, berbeda dari `MimicSleeper` di arena *(keputusan Claude: supaya pemain yang lewat ke gerbang tidak memicu Mimik)*.
- Tanda Mimik sebelum dibuka mengikuti GDD §6.4 (peti tidur bergetar pelan) *(keputusan Claude: pakai tanda yang sudah ada di `MimicSleeper`)*.
- Cutscene peti (spec 18 Nov §7) **tidak** dibuat di M5b; buka peti memakai efek pickup yang sudah ada *(keputusan Claude, supaya waktu cutscene dipakai untuk dua cutscene akhir)*.

## 6. Gerbang Segel dan tungku

- Gerbang Segel muncul di arena boss setelah Sang Pemadam kalah: batu besar dengan rune api yang menyala, sekaligus sumber cahaya (Light2D). *(16 Des 2026: digambar ulang 4x4 petak dan menempel ke dinding atas; tersegel lalu terbuka.)*
- Interact (F / tombol X gamepad) dengan kartu info **DESCEND** ("The heart of the crypt."). Tidak ada pilihan keluar.
- Masuk gerbang: fade keluar, pemain dipindah ke Ruang Terdalam, fade masuk, cutscene penyatuan dimulai.
- Tungku mati di arena boss menyala lagi saat boss kalah (sprite dan Light2D, tanpa cutscene).

## 7. Ruang Terdalam

- Satu tata letak buatan tangan `arena_terdalam.txt`, cukup besar untuk boss sekitar 64×64 piksel (4×4 petak) dan tiga fase serangan *(keputusan Claude: ukuran sama dengan ruang boss atau lebih besar; mengikuti aturan celah 3 petak dan `RoomClearanceTests`)*.
- Isi: **tungku terakhir** yang mati di sisi atas, sang guru berdiri di depannya, titik masuk pemain di sisi bawah. Tidak ada pintu keluar.
- Diletakkan jauh dari grid lantai (tidak terhubung pintu di peta) dan tidak muncul di minimap *(keputusan Claude)*. Kartu ruangan: **THE DEEPEST** *(keputusan Claude)*.
- Pemain tumbang di Ruang Terdalam: run selesai seperti biasa (FALLEN). Tidak ada checkpoint.

## 8. Sang Guru (boss akhir)

- Nama di layar: **THE FALLEN KEEPER** *(keputusan Claude; nama Indonesia "Sang Guru"; masuk `reports/Daftar nama Inggris.md`)*.
- Dirakit dari `MiniBoss` + `MiniBossDefinition` + otak baru `GuruBrain`, memakai komponen serangan yang ada (`ArcSwing`, `ChargeAttack`, `LightSnuffer`, `RadialBurst`, `LobStrike`). Builder `Runecrypt/M5b/Build Sang Guru`.
- Sprite sekitar **64×64** dari `ArtSource/scripts/codeart_guru.py`: idle, siluet gelap (dipakai cutscene), wujud menyala, mata, dan mati/bebas. Boss sebesar ini belum pernah diuji: **uji ukuran dan keterbacaan lebih dulu** sebelum animasi lengkap.
- **Tiga fase** (ambang 0,66 / 0,33 seperti Sang Pemadam):
  - Fase 1 *Tulang*: ayunan dan serangan khas Ossuarium Hidup.
  - Fase 2 *Sumbu*: pemadaman cahaya khas Pemungut Sumbu. Ruang Terdalam punya **4 anglo** di sudut yang dipadamkan sang guru lewat `LightSnuffer`; pemain bisa menyalakannya lagi dengan api seperti di arena Pemungut *(keputusan Claude)*. Fase ini juga memasang peredup pemain ×0,8 lewat aturan §8a.
  - Fase 3 *Kelam*: Cincin Kelam dan Hantaman Sang Pemadam, lebih rapat.
  - Pergantian fase tanpa cutscene: flash, shake singkat, sprite atau warna mata berganti, nama fase tidak ditampilkan *(keputusan Claude, dari referensi: fase 2 dan 3 tanpa cutscene)*.
- HP, damage, cooldown: angka awal ditetapkan builder dan disetel saat playtest. Target lama pertarungan 2–3 menit *(keputusan Claude)*.
- Tidak menjatuhkan hati atau relic. Kalah: cutscene penutup.
- Tidak memanggil musuh tambahan *(keputusan Claude: satu ancaman di layar)*.

## 8a. Aturan cahaya pemain *(keputusan Claude, dari pemeriksaan builder)*

- Skala cahaya pemain dihitung dari **daftar sumber peredup**, masing-masing dengan kunci dan pengali: Kutukan Redup ×0,8, fase 2 Sang Pemadam ×0,7, fase 2 sang guru ×0,8, pintu boss (dekat) ×0,9.
- Nilai akhir = hasil kali semua pengali, **paling rendah 0,5**.
- Setiap sumber hanya mencabut kuncinya sendiri. Kematian boss tidak menghapus Kutukan Redup.
- `PlayerController.LightRadiusScale` diubah menjadi hasil hitung itu; `PemadamBrain` dipindah ke aturan yang sama.

## 9. Pemutar cutscene

- Aset `CutsceneDefinition` (ScriptableObject) berisi daftar langkah. `CutscenePlayer` menjalankannya dengan coroutine.
- Setiap langkah punya `Play()` dan `Complete()`. `Complete()` langsung menerapkan keadaan akhir langkah, dipakai saat skip.
- Semua langkah memakai **waktu nyata** (unscaled) supaya tidak beku oleh jeda atau hit-stop.
- Jenis langkah minimum (dari referensi; builder boleh menggabung yang mirip): Letterbox, LockInput/UnlockInput, Fade, Flash, Shake, CameraPan, MoveActor, SpriteSwap, LightTween (satu lampu dan cahaya global), SpawnParticles (serap/pancar), ShowLine (teks dialog), ShowTitle (nama boss dan bar HP), PlaySfx, Wait.
- **Skip:** tahan tombol Confirm/Interact sekitar **1 detik** dengan lingkaran progres di pojok; input diabaikan pada **0,5 detik pertama**; tekan sekali hanya mempercepat teks. **Esc / Start tetap membuka menu jeda**, tidak melewati cutscene.
- **Sudah ditonton:** flag per sesi run (statis, direset saat kembali ke layar judul), bukan PlayerPrefs. Penyatuan yang sudah ditonton diputar versi singkat sekitar **5 detik**.
  - Dalam MVP pemain yang tumbang tidak kembali ke Ruang Terdalam dalam run yang sama, jadi versi singkat hanya terpakai bila nanti ada coba lagi. Tetap dibuat karena murah *(keputusan Claude)*.
- **Jeda saat cutscene:** Esc / Start membuka menu jeda dan cutscene ikut berhenti sampai jeda ditutup *(keputusan Claude)*.
- **Jam run berhenti** selama cutscene berjalan, dan berhenti permanen saat sang guru kalah *(keputusan Claude: menonton cutscene tidak boleh menurunkan skor)*.
- Teks dialog: kecepatan sekitar 30–40 karakter per detik, maksimal 2 baris, font Lilin 2x. Kotak berbingkai di atas bar bawah, nama pembicara menempel di tepi atas kotak, potret di kiri *(perbaikan 16 Des 2026)*.
- **HUD disembunyikan** selama cutscene dan sejak titik gelap perpindahan ke Ruang Terdalam, lalu muncul kembali bersama kontrol *(16 Des 2026)*.
- **Lampu panggung** di titik sang guru: subjek selalu lebih terang dari lantai sebelum ada yang bicara *(16 Des 2026)*.
- "Main lagi" mempertahankan catatan "sudah ditonton"; hanya layar judul yang menghapusnya *(bug diperbaiki 16 Des 2026)*.

## 10. Naskah cutscene (Bahasa Indonesia, kata-kata final disetel saat implementasi)

> Pementasan diubah 16 Des 2026: sang guru terlihat penuh di kolam cahaya sejak awal dengan bara di tangannya, sosok Ossuarium lalu Pemungut muncul dulu di sisinya sebelum terurai mengalir ke tubuhnya, dan judul berwarna emas. Di Penutup, sang guru bebas di tempat ia kalah, baranya benar-benar berpindah dari tangannya ke pemain, dan ruangan tetap terang sampai layar gelap.

**Penyatuan (sekitar 25 detik)**
1. Kunci input, letterbox masuk, kamera geser ke tungku terakhir. Sang guru berdiri gelap, hanya terlihat dari bara lentera yang redup.
2. Sang Pemadam (asap gelap) melayang masuk dan menyelimuti sang guru. Satu baris guru: ia mengenali muridnya dan meminta muridnya lari.
3. Sisa Ossuarium (tulang) dan Pemungut (sumbu padam) terserap ke tubuhnya sebagai partikel dari dua sisi ruangan.
4. Flash putih, shake, sprite diganti di balik flash. Muncul siluet besar dengan mata merah, lalu tubuhnya menyala ungu-gelap.
5. Nama **THE FALLEN KEEPER** dan bar HP muncul, letterbox keluar, kontrol kembali.

**Penutup (sekitar 32 detik)**
1. Hit-stop, flash, kegelapan pecah keluar dari tubuh guru sebagai partikel yang menghilang.
2. Sang guru, kini manusia yang lemah, berlutut. Satu sampai dua baris: ia bangga, dan meminta muridnya menjaga api.
3. Bara dari lenteranya melayang ke Pyromancer. Cahaya pemain membesar sebentar.
4. Pemain (otomatis) atau bara itu menyalakan tungku terakhir. Cahaya global makam naik perlahan ke terang.
5. Fade ke layar VICTORY (M5a).

## 11. Skor dan leaderboard

- `RunScore` tidak lagi memakai kedalaman *(keputusan Claude)*:
  - 100 per ruang musuh bersih (maks 10), +500 Sang Pemadam kalah, +1000 sang guru kalah (menang), 10 per musuh (panggilan boss tidak dihitung, M5a), bonus waktu tetap (maks 1500 − detik, hanya saat menang).
- Entri leaderboard: kolom **DEPTH** diganti **RESULT**: **CLEAR** bila menang, **BOSS** bila tumbang di Ruang Terdalam atau di arena Sang Pemadam, **ROOM n** bila tumbang di ruang musuh ke-n.
- Skema JSON berubah dan diberi kolom **`version`** (2). File tanpa versi atau versi lain (format M5a) dipindah ke `.bak` dan papan dimulai kosong. Ini juga menutup temuan minor M5a (format objek lama tidak dipindah).
- Layar akhir M5a: baris DEPTH diganti RESULT.
- Layar akhir saat menang muncul setelah cutscene penutup, bukan 1 detik setelah boss kalah.

## 12. Pintu

- **Pintu ruangan:** yang sudah ada (jeruji).
- **Pintu ruang harta:** pintu ruangan dengan bingkai bersisik emas. Perilaku sama.
- **Pintu boss Sang Pemadam:** tirai jubah gelap, asap hitam merembes, dua mata merah di baliknya. Saat pemain dalam jarak sekitar 3 petak, obor kiri dan kanan pintu padam dan cahaya pemain sedikit meredup (angka disetel saat playtest). Prefab pintu disimpan di data boss.
- **Gerbang Segel:** §6.

## 13. Cerita dan GDD

- GDD: alur §3.3 (flowchart: tanpa simpul "Turun lebih dalam?"), §4 skor, §6 boss akhir, §8 layar akhir, cerita §2.2 dan tabel lantai, riwayat versi.
- Spec 18 Nov §9: baris "Lantai 3 sang guru" dan "Dasar makam" diganti oleh Ruang Terdalam.
- Roadmap: M5b diganti "Akhir run"; M5c dan seterusnya disesuaikan.

## 14. Bukti selesai

- EditMode test untuk: undian peti (tabel, tanpa pengaman, kumpulan habis), Kutukan Redup aktif sampai akhir run, Gerbang Segel memindahkan pemain dan memulai cutscene, pemutar cutscene (urutan langkah, skip memanggil `Complete()` semua sisa langkah, jeda tidak melewati, input 0,5 detik pertama diabaikan, versi singkat saat sudah ditonton), fase sang guru dan pemulihan cahaya, skor baru, RESULT di leaderboard, file leaderboard lama ke `.bak`, layar akhir menang setelah cutscene penutup.
- Seluruh suite EditMode hijau.
- Run debug dari ruang awal sampai VICTORY lewat Ruang Terdalam, dengan screenshot kedua cutscene.

## 15. Diserahkan ke pembuat

- Angka HP, damage, cooldown sang guru; posisi peti dan Gerbang Segel; ukuran tepat Ruang Terdalam.
- Detail gerak dan pose sprite sang guru, dengan syarat uji ukuran lebih dulu.
- Kata-kata final dialog cutscene (pendek, maksimal 2 baris per kalimat).
- Jenis langkah tambahan bila naskah membutuhkannya.

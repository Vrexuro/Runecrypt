# Referensi wujud mini boss M4c: Ossuarium Hidup dan Pemungut Sumbu

Disusun 3 Des 2026 untuk brainstorming M4c. Tujuannya mencari wujud dan pola serangan yang cocok dengan Runecrypt: pixel art 16x16 (mini boss kemungkinan 32x32), makam gelap, aturan cahaya (GDD §5.5), dan ruang mini boss yang diambil acak dari 10 arketipe berpilar.

**Catatan metode.** Pencarian web untuk tema ini hanya menghasilkan sedikit tulisan desain (kebanyakan devlog itch.io, lihat Sumber). Ringkasan game di bawah sebagian besar berasal dari pengetahuan Claude tentang game-game tersebut dan belum dicek ulang satu per satu. Yang diambil hanya **gagasan mekanik dan siluet umum**. Nama, gambar, dan layout game lain tidak disalin (aturan orisinalitas CLAUDE.md).

## 1. Game yang dirujuk (13 game 2D)

| # | Game | Musuh/boss | Gagasan yang berguna |
|---|---|---|---|
| 1 | Castlevania: Symphony of the Night | Gumpalan mayat raksasa yang lapisannya rontok jadi musuh kecil sampai intinya terbuka | Boss berlapis: HP terlihat dari lapisan yang hilang, serpihannya jadi musuh |
| 2 | Castlevania (seri) | Tiang tengkorak bertumpuk yang menyemburkan api | Boss diam berbentuk menara, ancaman dari proyektil |
| 3 | Terraria | Tengkorak raksasa melayang dengan dua tangan tulang yang terpisah | Satu tubuh + dua bagian yang bisa diincar, berputar saat marah |
| 4 | Undertale | Serangan pola tulang ala bullet hell | Tulang sebagai proyektil berpola yang terbaca |
| 5 | Hades | Hydra tulang yang kepalanya tumbuh lagi dan arenanya berubah | Bagian tubuh yang dikalahkan bisa kembali; fase mengubah ruang |
| 6 | Enter the Gungeon | Empat pilar yang bergantian menembak; naga kerangka | Boss majemuk dari beberapa benda diam; telegraph pola peluru |
| 7 | Hollow Knight | Pengumpul makhluk dalam toples yang melempar toplesnya; rombongan sirkus api yang "mengumpulkan nyala"; ksatria penjaga | Boss "pengumpul" yang melepas koleksinya sebagai musuh; tema mengumpulkan api |
| 8 | Dead Cells | Alkemis pengumpul sel; raksasa penjaga yang menghantam dengan gelombang kejut | Telegraph besar yang jelas; "pemungut" sebagai sosok tamak |
| 9 | Darkest Dungeon | Pengumpul kepala yang memanggil kepala-kepala koleksinya; meteran obor yang bisa dipadamkan musuh; makhluk yang muncul saat obor habis | Musuh yang **menurunkan cahaya** pemain; bahaya naik saat gelap |
| 10 | Blasphemous | Tiga saudari yang menyatu jadi satu; rumah tulang (ossuarium) tempat tulang dikembalikan | Beberapa sosok jadi satu di fase akhir; nama "ossuarium" sebagai tempat |
| 11 | Don't Starve | Makhluk yang hanya menyerang di kegelapan total | Gelap = bahaya nyata, cahaya = perlindungan |
| 12 | Spelunky 2 | Level gelap dengan obor yang dibawa pemain; hantu yang datang kalau terlalu lama | Sumber cahaya yang bisa direbut atau hilang |
| 13 | Shovel Knight | Ksatria hantu bersabit yang menghilang dan muncul lagi | Teleport + tebasan bertelegraph, siluet "pemungut" bersabit |

Pola dari devlog indie (Sumber): boss tulang dari potongan kerangka dengan proporsi yang sengaja janggal supaya terasa tidak wajar; perisai serpih tulang yang harus dipecah dulu; boss yang "mematikan lampu" ternyata membuat pemain frustrasi kalau gelapnya total. Pelajaran terakhir penting untuk Pemungut Sumbu: **mata musuh dan telegraph tetap harus terlihat**.

## 2. Tiga saran: Ossuarium Hidup (ruang bersih ke-5)

Cerita: para penjaga api yang jatuh (Tulang Penjaga) menumpuk dan menyatu menjadi rumah tulang yang hidup. Tulisan dinding ke-5 sudah menyebut "penjaga terkuat".

**O1. Gumpalan Tulang berinti bara padam** *(ref. 1, 5, devlog Osteoma)*
Bola besar dari tengkorak dan tulang rusuk yang berguling dan melayang pelan. Di tengahnya ada inti merah yang tertutup. Setiap sepertiga HP, satu lapisan rontok dan bangkit sebagai 2–3 Tulang Penjaga. Di fase akhir intinya terbuka: bergerak lebih cepat, tetapi damage yang diterima intinya lebih besar. Serangan: menggelinding menyeruduk dengan garis telegraph, dan semburan serpih tulang melingkar.
- Kelebihan: HP terbaca dari bentuknya, memakai ulang prefab Tulang Penjaga, sprite bulat mudah dianimasi (berputar dan bergoyang).
- Biaya: sedang.

**O2. Tengkorak Penjaga Agung dengan dua tangan tulang** *(ref. 3, 4, 7)*
Tengkorak besar berhelm penjaga yang melayang, ditemani dua tangan dari tumpukan tulang. Tangan bergantian menghantam lantai (lingkaran telegraph lalu gelombang tulang) atau menyapu. Tengkorak menembakkan pola tulang. Tangan bisa dihancurkan untuk sementara, lalu tumbuh lagi.
- Kelebihan: pertarungan paling "boss", sekaligus menjadi latihan sistem bagian tubuh dan telegraph AoE untuk Sang Pemadam (M5).
- Biaya: besar (tiga objek, tiga set sprite, koordinasi serangan).

**O3. Menara Tengkorak yang menggali** *(ref. 2, 6)*
Tiang tengkorak bertumpuk yang tidak berjalan. Ia tenggelam ke lantai, muncul lagi di titik spawn lain (didahului retakan dan debu), lalu tengkorak-tengkoraknya bergantian menembak. Setiap kali HP turun, satu tengkorak teratas jatuh dan menggelinding sebagai bom kecil. Di fase akhir ia muncul lebih sering dan memanggil tangan tulang dari lantai.
- Kelebihan: cocok dengan semua peta berpilar (muncul di titik spawn yang sudah teruji keterjangkauannya), tanpa animasi berjalan, HP terlihat dari tinggi menara.
- Biaya: kecil sampai sedang.

## 3. Tiga saran: Pemungut Sumbu (ruang bersih ke-10)

Cerita: pelayan Sang Pemadam yang memunguti setiap sumbu dan nyala api di makam. Ia adalah pengantar sebelum boss yang "memakan cahaya", jadi pertarungannya sebaiknya **memainkan aturan cahaya** (GDD §5.5).

**P1. Pengumpul Lentera** *(ref. 7, 8, 9)*
Sosok kurus berjubah, tinggi, membawa galah berkait dengan beberapa lentera kecil berisi nyala curian. Ia memadamkan Anglo di ruangan dan menyerap Bara. Lenteranya bisa ditembak: lentera yang pecah melepas cahaya permanen di lantai (radius kecil), jadi semakin lama ruangan semakin terang dan ia semakin rentan (+25% Tersingkap) serta kehilangan bonus gelap. Serangan: ayunan galah bertelegraph dan lemparan lentera yang meledak menjadi api biru gelap.
- Kelebihan: aturan cahaya menjadi inti strategi, ceritanya jelas ("membebaskan cahaya para penjaga"), siluet berjubah mudah dianimasi.
- Biaya: sedang.

**P2. Penghisap Nyala bertangan pemadam** *(ref. 9, 11, 12)*
Makhluk asap tanpa tubuh jelas, hanya mata merah dan beberapa lengan panjang berujung tudung pemadam lilin. Ia menarik napas (telegraph: asap tersedot) dan **mengecilkan radius cahaya pemain** selama beberapa detik, lalu menerjang dari gelap. Menyalakan Anglo atau memicu Ledakan Cahaya membuatnya terpental dan stun.
- Kelebihan: paling seram dan paling dekat dengan hook "makam yang menelan cahaya".
- Risiko: mengecilkan cahaya pemain bisa terasa tidak adil di ruang expo yang terang (pelajaran devlog). Perlu batas minimal radius dan mata yang selalu menyala.
- Biaya: sedang (efek asap, pengubah radius cahaya pemain yang nanti juga dipakai fase 2 Sang Pemadam).

**P3. Pemungut Bayang Kembar** *(ref. 10, 13)*
Pemungut bersabit yang membelah diri menjadi 3–4 bayangan di gelap. Hanya yang asli tampak utuh saat terkena cahaya. Bayangan palsu buyar kalau tersinari, sedangkan yang asli tidak. Serangan: semua bayangan bergantian menebas dengan sabit bertelegraph, dan hanya tebasan yang asli yang melukai (palsu hanya menakut-nakuti).
- Kelebihan: aturan "cahaya mengungkap" tampil paling elegan; bola api pemain menjadi senter.
- Risiko: membingungkan untuk pengunjung yang baru mencoba; butuh petunjuk visual yang sangat jelas.
- Biaya: sedang sampai besar.

## 4. Rekomendasi Claude

- **Ossuarium Hidup: O1 (Gumpalan Tulang)**, karena paling hemat, HP-nya terbaca dari bentuk, dan memakai ulang Tulang Penjaga. O3 adalah alternatif termurah.
- **Pemungut Sumbu: P1 (Pengumpul Lentera)**, karena aturan cahaya menjadi strategi tanpa menghukum pemain dengan gelap total, dan ceritanya langsung menyambung ke obor yang menyala lagi (spec ruangan terang).
- Ukuran sprite yang diusulkan: 32x32 untuk kedua mini boss (di antara musuh 16x16 dan boss 48x48), sekaligus uji pertama sprite besar.

## Sumber

- [Fallen Worlds devlog "Spare Ribs?"](https://precipice-games.itch.io/fallen-worlds/devlog/144636/spare-ribs): boss Osteoma dari potongan kerangka.
- [Game Developer: "Boss fights will never be the same"](https://gamedeveloper.com/design/boss-fights-will-never-be-the-same): hydra tulang Hades dan arena yang berubah.
- [Vault of Monsters update](https://www.backerkit.com/c/projects/dungeonmasteruk/vault-of-monsters/updates/40230): konsep amalgam tulang berproporsi janggal.
- [Emberglass devlog: light eaters](https://riddlefoxgames.itch.io/emberglass/devlog/136513/light-eaters-and-the-labyrinth-of-the-blind-witch): musuh pemakan cahaya lampu.
- [Komentar itch.io tentang boss yang mematikan lampu](https://itch.io/post/10455044) dan [itch.io post lain](https://itch.io/post/5979517): gelap total cenderung membuat frustrasi.
- [Game Developer: Hyper Light Drifter, difficulty vs fairness](https://gamedeveloper.com/design/how-i-hyper-light-drifter-i-balances-difficulty-with-fairness) dan [catatan desain boss](https://scoutski.github.io/posts/boss-design/): keterbacaan telegraph.
- [Inverse: wawancara concept art Cult of the Lamb](https://www.inverse.com/gaming/cult-of-the-lamb-concept-art-interview-massive-monster/amp): mini boss yang khas.

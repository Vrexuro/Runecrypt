# Cutscene 2D yang terlihat di game sangat gelap (bukti baru, di luar 13 game di reports/Referensi cutscene boss akhir.md)

Catatan jujur: sekitar 28 pencarian/fetch. Hampir tidak ada sumber yang menjelaskan pencahayaan, HUD, atau kotak dialog cutscene di game 2D tertentu secara langsung (Hollow Knight, Hyper Light Drifter, Katana Zero, Blasphemous, Signalis, Sea of Stars, Octopath, Darkest Dungeon, Celeste, Salt and Sanctuary, Moonlighter/Eastward/CrossCode: pencarian tidak menemukan detail yang relevan). Yang kuat: prinsip kontras, aksesibilitas, pola UI dialog, dokumentasi Light2D. Sisanya ditandai inferensi.

## 1. Pencahayaan: menjaga subjek terlihat di kegelapan

### Takeaway
Pola yang terdokumentasi: satu titik fokus hangat/terang di atas latar dingin-gelap, rim light tipis yang kekuatannya mengikuti pentingnya subjek, dan lantai ambient yang dinaikkan sedikit sebagai tint (bukan pengangkat kecerahan). Tidak ada angka value baku di sumber manapun; angka di bawah adalah inferensi.

### Cited Findings
- Dead Cells: adegan pembuka memasangkan cahaya hangat di sekitar protagonis dengan bangkai raksasa di bayangan warna dingin; musuh, proyektil, dan sihir musuh diberi saturasi, kontras, dan kecerahan tertinggi; objek penting (air mancur, makam) diberi bentuk lebih tegas dan lebih terang; background dan collision harus sekontras mungkin — [Game Developer, Dead Cells art deep dive](https://gamedeveloper.com/production/art-design-deep-dive-giving-back-colors-to-cryptic-worlds-in-i-dead-cells-i-)
- Dead Cells memakai normal map gambar tangan supaya permukaan merespons cahaya obor/sihir, dan opasitasnya bisa diatur untuk menaikkan keterbacaan background — [sumber yang sama](https://gamedeveloper.com/production/art-design-deep-dive-giving-back-colors-to-cryptic-worlds-in-i-dead-cells-i-)
- Panduan lighting 2D (blog Gamineai, sumber sekunder): pikirkan tiga pita value (shadow floor, midtone, highlight cap), jaga pita lebih sempit dari naluri seniman; "Use ambient as a tint, not a brightness elevator"; kalau siluet luntur turunkan ambient/exposure dulu sebelum rim/bloom; rim glow harus ketat ("edge and not halo soup"), kekuatan rim mengikuti pentingnya encounter; di pixel art pakai lebar rim integer; tes siluet = squint sampai warna hilang, apakah hero dan ancaman masih terpisah; tes dengan 3 palet tile berbeda di belakang hero; tes filter deuteranopia — [Gamineai](https://gamineai.com/blog/lighting-2d-action-game-silhouettes-rim-ambient-shader-basics-2026)
- Gamineai juga menyarankan momen lighting "flashy" dipicu di "cutscene layer with its own grade", terpisah dari tumpukan gameplay — [Gamineai](https://gamineai.com/blog/lighting-2d-action-game-silhouettes-rim-ambient-shader-basics-2026) (tidak ada angka)
- Gaya siluet 2D (Limbo): karakter gelap di latar lebih terang menciptakan misteri, tapi karakter bisa hilang di depan objek foreground gelap sehingga desainer harus memastikan pemain tetap menemukannya — [Giant Bomb, Silhouetted 2D](https://giantbomb.com/wiki/Concepts/Silhouetted_2D)
- Limbo: cahaya, bayangan, dan ruang negatif dipakai mengarahkan pemain; palet abu-abu terbatas — [Girls on Games](https://girlsongames.ca/2017/04/27/art-examination-playdead-limbo)
- Inside: pencahayaan dari lapisan efek yang ditaruh tangan (rim light, bounce, specular, AO), bukan GI otomatis; detail dipusatkan di tempat pemain harus melihat; kamera side-scroll yang diketahui memungkinkan efek disetel per sudut; bayangan obor ikut obor dan kaki karakter — [Playdead blog](https://blog.playdead.com/articles/the_lighting_of_inside/lighting_of_inside.html)
- Sea of Stars memulai produksi dari pencahayaan dinamis; Boulanger: "doing things that 2D sprite games shouldn't do with lighting" — [MobileSyrup](https://mobilesyrup.com/2023/09/11/sea-of-stars-level-design-sabotage-studio-thierry-boulanger-interview/), [Nintendo Life](https://www.nintendolife.com/news/2020/03/hands_on_first_impressions_of_sea_of_stars_the_next_project_from_the_messenger_dev_sabotage). Tidak ada detail cutscene.
- Hollow Knight: lingkungan umumnya gelap, warna lebih terang disimpan untuk adegan yang harus menonjol (sumber sekunder, ringkasan hasil pencarian) — [Medium, Art of Hollow Knight](https://medium.com/3d-environmental-art/the-art-of-hollow-knight-f4c05dda3882) (halaman penuh 403; hanya dari snippet pencarian)
- Unity URP 2D: Global Light 2D menerangi seluruh adegan rata dengan Intensity (default 1); satu global light per blend style per sorting layer; tutorial Unity menduplikasi global light jadi fill redup (Intensity 0.1, abu-abu) untuk layer Background; secara default Light2D mempengaruhi semua objek 2D — [Unity Docs, 2D light properties](https://docs.unity.com/en-us/engine/6000.3/manual/unity2d/2d-urp/2d-index/2dlight-properties), [Unity Learn](https://learn.unity.com/tutorial/add-global-lighting)

### Inferences
- Untuk Runecrypt: dalam cutscene, nyalakan "cutscene fill" lewat Global Light 2D di sorting layer Aktor/Karakter (bukan lantai), dengan intensitas rendah (kisaran tebakan 0.15–0.3), sehingga aktor selalu terbaca meski lantai tetap gelap. Angka perlu dikalibrasi dengan screenshot, bukan klaim sumber.
- Satu key light hangat kecil pada subjek (guru) + rim dingin tipis di sisi berlawanan meniru pola Dead Cells (hangat vs dingin) dan memenuhi "kontras sebagai fokus".
- Siluet terbaca bila latar di belakangnya sedikit lebih terang (kolam cahaya di lantai di belakang sosok, bukan hanya di sosok), cara Limbo; mata merah tetap sebagai aksen, bukan satu-satunya bukti keberadaan.
- Objek misterius (lingkaran lentera) perlu "dijelaskan" lewat urutan: lentera menyala dulu satu per satu, dan kamera/sorot membingkainya, baru bergerak. Tidak ada sumber, ini desain.

### Gaps
- Tidak menemukan teknik pencahayaan cutscene Hollow Knight, Blasphemous, Hyper Light Drifter, Signalis, Katana Zero, Octopath dari sumber primer.
- Tidak ada angka value/luminansi (mis. berapa persen kecerahan minimum) dari developer manapun.

## 2. HUD: kapan disembunyikan, ukuran letterbox

### Takeaway
Bukti langsung untuk 2D hampir tidak ada. Satu data point: Cult of the Lamb mencatat perbaikan "Player GUI should hide while cinematic is going during boss" (artinya HUD memang harus disembunyikan di sinematik boss, dan gagal bila tidak). Aturan umum: sembunyikan semua HUD gameplay, bukan hanya letterbox.

### Cited Findings
- Changelog Cult of the Lamb (v0.2.2.62, 11/11/2025) memuat "Player GUI should hide while cinematic is going during boss"; satu laporan bug komunitas: HUD tetap tersembunyi dan kamera menempel setelah fase dua boss — [itch.io changelog/laporan](https://itch.io/post/10042531) (sumber anekdotal)
- Di Unreal, opsi Hide HUD tidak selalu menyembunyikan semuanya; widget screen-space ikut tampil dan harus dimatikan satu per satu (pelajaran: kumpulkan semua elemen HUD di satu CanvasGroup supaya satu panggilan cukup) — [Unreal forum](https://forums.unrealengine.com/t/hide-screen-space-widgets-during-level-sequence/2280573)
- Star Wars Outlaws: mode sinematik membuat HUD/UI mengecil di antara bar hitam (HUD tetap ada tetapi disesuaikan) — [GamesRadar via hasil pencarian](https://www.gamesradar.com/games/action/star-wars-outlaws-black-bars-aspect-ratio-fill-screen); Hellblade 2 anamorphic 2.39:1 — [Prima Games](https://primagames.com/tips/how-to-remove-hellblade-2-letterbox-effect-pc)
- Silksong: kursor mouse ketinggalan di cutscene (contoh kebocoran UI di cutscene) — [GamesRadar](https://www.gamesradar.com/games/action/team-cherry-accidentally-left-a-mouse-cursor-on-screen-in-a-silksong-cutscene-earning-its-very-own-game-of-thrones-coffee-cup-moment)

### Inferences
- Hitung sendiri (bukan dari sumber): gambar 2.35:1 di layar 16:9 memakai sekitar 75,6% tinggi, sisa sekitar 12,2% per bar (24% total). 2.39:1 sekitar 12,8% per bar. Untuk game top-down pixel dengan HUD, bar 10–12% cukup; bar yang memotong HUD adalah tanda HUD belum disembunyikan.
- Urutan aman: fade HUD (CanvasGroup alpha) 0,3 detik, baru letterbox masuk; saat keluar, letterbox keluar dulu lalu HUD fade in setelah input dikembalikan. Semua HUD (ikon skill, minimap, kursor) dalam satu root CanvasGroup. Nilai durasi: usulan.

### Gaps
- Tidak ada sumber tentang tinggi letterbox di game 2D pixel (Hollow Knight, Dead Cells dll.) maupun waktu HUD kembali.

## 3. Kotak dialog

### Takeaway
Praktik umum yang konsisten: kotak di bawah, nama pembicara sebagai tab/banner yang menempel pada kotak, portrait di kiri/kanan di dalam kotak, teks putih di latar gelap semi-solid, indikator lanjut di kanan bawah, dua tahap tekan (isi penuh lalu lanjut).

### Cited Findings
- Kotak di bawah layar; 1–2 kalimat: sekitar 15–20% tinggi layar, jangan lebih dari 30–35%; nama dalam tab/banner kecil di atas kotak, gaya sama dengan kotak; warna nama konsisten per karakter; portrait 64–128 px; indikator lanjut kanan bawah; dua tahap input; teks putih di latar gelap semi-transparan paling aman; kontras WCAG AA 4.5:1; hindari teks berwarna untuk isi, simpan warna untuk nama — [Abratabia, Dialogue UI](https://www.abratabia.com/game-ui-design/dialogue-ui.php) (satu panduan generik, bukan otoritas)
- Portrait + nama pada setiap baris membantu pemain mengenali siapa yang bicara; label nama memberi redundansi — [Pazzi Conspiracy devlog](https://haleyrp1803.itch.io/the-pazzi-conspiracy/devlog/241622/ui-dialogue)
- Ikenfell: portrait didorong turun ke dalam kotak teks (bukan menumpuk di atas adegan) untuk menghemat ruang; portrait dan kotak masuk bersama, teks muncul setelah jeda singkat agar mata ke wajah dulu; dialog dipecah pendek agar ekspresi berganti — [Game Developer, Ikenfell](https://gamedeveloper.com/design/the-art-visual-language-of-ikenfell)
- Deltarune: bentuk kotak teks berganti (hitam bergaris putih vs bingkai perak) untuk menandai pergeseran dunia — [TV Tropes](https://tvtropes.org/pmwiki/pmwiki.php/VideoGame/Deltarune) via hasil pencarian (sekunder)
- Xbox XAG 102: teks subtitle wajib 4.5:1 (3:1 untuk teks besar: 36 px di 1080p PC); bila di atas latar tidak rata, ukur terhadap bagian dengan kontras terendah; sediakan latar solid; teks tidak boleh bagian dari gambar — [Microsoft Learn XAG 102](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102)
- Unity: subtitle sekitar 40 karakter per baris, maks 2 baris, sentence case, latar solid — [Unity blog](https://unity.com/blog/video-game-accessibility-basics)

### Inferences
- Nama pembicara yang "di luar kotak" = bug umum; solusi: jadikan child dari kotak (tab menempel di tepi atas, tumpang tindih 1–2 px dengan border) dan ukur ulang ancho-nya di dalam satu panel. Bukan dari sumber.
- Letterbox bawah bisa jadi tempat kotak dialog: kotak di atas bar bawah atau memakai bar sebagai latar, sehingga tidak menutupi aktor. Prompt skip kanan bawah di luar kotak, berukuran kecil tapi 4.5:1.
- Warna per pembicara + tiga nilai kontras tinggi lebih penting daripada dekorasi (Abratabia: kotak indah dengan teks tak terbaca gagal).

### Gaps
- Katana Zero, Hollow Knight, Signalis, Octopath: tidak menemukan sumber tentang tata letak kotak dialog.
- Letak prompt skip: tidak ditemukan panduan spesifik (sumber hanya menyebut indikator lanjut kanan bawah).

## 4. Adegan transformasi / penyerapan

### Takeaway
Satu-satunya urutan yang terverifikasi di luar laporan lama adalah Omega Flowey; sumber lain hanya memberi prinsip umum (hening sebelum benturan).

### Cited Findings
- Omega Flowey: enam SOUL muncul sebentar lalu memudar, layar berkedip merah-hitam, Flowey turun sebagai siluet, wajahnya mengerut saat menyerap SOUL; teks tampil dengan tempo patah tanpa bunyi mesin ketik — [Undertale Wiki](https://undertale.wiki/w/Omega), [Undertale Fandom](https://undertale.fandom.com/wiki/Omega_Flowey)
- Elyrien (indie pixel RPG): ada beat hening sebelum boss masuk fase "fury", slow motion dan finisher — [ModDB](https://www.moddb.com/news/boss-and-mobs-gifs-galore) (devlog developer kecil)
- Tears of the Kingdom: cutscene transformasi dibuat atmosferik, lalu musik fase berikutnya memakai materi senar dari tema sebelumnya (kontinuitas musik melintasi cut) — [Zelda Dungeon](https://www.zeldadungeon.net/storytelling-through-sound-halloween-edition-a-look-at-tears-of-the-kingdoms-final-boss-music/) (3D)
- Super Metroid: keheningan tertentu membuat cue keras terasa lebih dramatis — [Paste Magazine](https://www.pastemagazine.com/games/metroid/the-strength-of-super-metroids-soundtrack-is-in-its-silences)
- Celeste (Badeline): penggabungan setelah musik memuncak lalu turun ke piano tiga nada; hasil gameplay: dash kedua — [Celeste Wiki Ch.6](https://celestegame.fandom.com/wiki/Chapter_6:_Reflection), [WKNC](https://wknc.org/2023/01/20/celeste-tackling-anxiety-with-synths/)
- Hollow Knight (ending Embrace the Void): setelah Radiance jatuh, sosok Void merobek wajah Radiance, lalu ia menjadi Essence — [Hollow Knight Wiki](https://hollowknight.wiki/w/Endings_(Hollow_Knight)) (deskripsi, bukan teknik/durasi)

### Inferences
- Struktur 5 beat yang cocok untuk "fusi": (1) hening/musik turun, (2) benda ditarik satu per satu dengan jeda tiap tarik (shake naik), (3) tahan 0,5–1 detik gelap sebelum flash, (4) flash + swap sprite, (5) siluet lalu mata menyala. Tidak ada sumber yang memberi durasi per beat; angka hanya usulan.
- Lantern yang diserap: nyalakan setiap lantera sebelum ditarik (kamera menahan 0,3–0,5 detik), sehingga pemain mengerti "benda ini bagian dari sisa boss"; ini menjawab masalah objek misterius.

### Gaps
- Tidak ada sumber untuk jumlah shot, gerak kamera, atau durasi detik di game 2D manapun. Hollow Knight/Blasphemous: tidak menemukan detail cutscene transformasi.

## 5. Ending tenang: cahaya kembali

### Takeaway
Pola yang terkonfirmasi hanya di level narasi: cahaya/warna kembali bertahap atau lewat satu kilatan. Detail staging (durasi, intensitas) tidak ditemukan.

### Cited Findings
- Gris: ending membawa warna kembali; level mengikuti lima tahap duka (abu-abu, merah, hijau, biru, kuning), dan ending ditafsirkan sebagai tahap Acceptance yang kuning; sutradara menyebutnya ending terbuka — [Plitch interview via hasil pencarian](https://blogs.plitch.com/en/blog/interview-with-nomada-studio), [Gamereactor](https://www.gamereactor.eu/what-does-gris-mean-we-talk-to-nomada-studio/)
- Ori: kilatan terang dari Spirit Tree memadamkan api dan memulihkan hutan — [Wikipedia](https://en.wikipedia.org/wiki/Ori_and_the_Blind_Forest); tiap aset di Blind Forest diterangi manual — [The Gamer](https://www.thegamer.com/ori-and-the-will-of-the-wisps-art-interview/)
- Hollow Knight: ending alternatif bersuasana tenang (dunia melanjutkan hidup) bila Delicate Flower diberikan — [Rogueranker](https://rogueranker.com/hollow-knight-endings/) (sumber yang internal-nya tidak konsisten)

### Inferences
- Untuk Runecrypt, "cahaya kembali" paling mudah terbaca bila kontras ditinggikan bertahap: tungku menyala dulu (sumber titik), lalu Global Light dan obor menyusul berurutan, bukan satu lompatan. Ini sejalan dengan Gris (bertahap) dan Ori (kilatan), tapi urutan ini inferensi.
- Beri 1–2 detik tenang tanpa teks setelah cahaya penuh agar pemain sempat melihat ruangan.

### Gaps
- Tidak ada angka durasi/intensitas dari game manapun untuk momen "cahaya kembali".

## 6. Kesalahan umum dan aksesibilitas (ruang expo terang, proyektor)

### Takeaway
Dasar yang terdokumentasi: kontras 4.5:1/3:1/7:1, kilatan maks sekitar 3 per detik, latar solid di belakang teks. Sumber tidak memberi angka khusus untuk ruang terang; tetapi XAG menyebut layar berglare dan jarak jauh sebagai kondisi yang diuntungkan oleh kontras tinggi.

### Cited Findings
- XAG 102: kontras minimum 4.5:1 teks standar, 3:1 teks besar, 7:1 mode kontras tinggi; contoh nyata: teks kontras kuat jauh lebih terbaca pada blur 74% (simulasi sinar matahari/jarak); pemain di "screen with glare" atau jarak jauh disebut diuntungkan; sarankan outline karakter (Eagle Island: outline putih + backdrop bisa digelapkan) — [Microsoft Learn XAG 102](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102)
- Fotosensitivitas: kilatan tidak lebih dari sekitar 3 per detik, area sekitar 20% layar atau lebih jadi perhatian (Xbox); sumber lain memakai 25% dan durasi >5 detik; WCAG 2.3.2 (AAA) melarang >3 kilatan/detik tanpa syarat — [Xbox XAG 118](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/118), [W3C 2.3.1](https://www.w3.org/WAI/WCAG21/Understanding/three-flashes-or-below-threshold)
- Siklus terang-gelap-terang dihitung sebagai satu kilatan (forum informal) — [itch.io](https://itch.io/post/16532862)
- Unity: jangan hanya andalkan warna, tes dengan filter buta warna; Gamineai: tambah cadangan luminansi bila rim hanya berbeda merah-hijau — [Gamineai](https://gamineai.com/blog/lighting-2d-action-game-silhouettes-rim-ambient-shader-basics-2026)

### Inferences
- Kesalahan yang dialami proyek ini cocok dengan temuan umum: (a) HUD tidak disembunyikan, (b) nama di luar kotak, (c) subjek hanya sinyal merah di gelap (tidak lulus tes siluet/squint), (d) objek tanpa penjelasan. Uji cepat: ambil screenshot, turunkan kecerahan monitor 50% atau squint, apakah aktor dan teks masih terbaca.
- Di expo terang, jangan mengandalkan perbedaan value sangat rendah; pastikan setiap subjek punya sedikitnya satu bidang terang/tepi (rim atau kolam cahaya), dan teks 4.5:1 minimum, target 7:1 di latar solid. Flash putih penuh: satu kali, bukan berulang (flicker tanda kutip tidak lebih dari 3/detik).

### Gaps
- Tidak ada panduan spesifik proyektor/ruang terang untuk game; yang ada hanya prinsip kontras dan glare.
- Hyper Light Drifter, Katana Zero, Octopath, Signalis, Darkest Dungeon, Salt and Sanctuary, Moonlighter, CrossCode, Eastward, Death's Gambit, Children of Morta: tidak ada bukti spesifik yang ditemukan untuk pertanyaan ini.

## 7. Studi visual 40 tangkapan layar (16 Des 2026)

Dilihat langsung: Hollow Knight, Hyper Light Drifter, Blasphemous, Enter the Gungeon, Undertale, Deltarune, Celeste, Sea of Stars, Octopath Traveler, Shovel Knight, Final Fantasy VI, Zelda: A Link to the Past, Castlevania: Symphony of the Night, Signalis, Axiom Verge, OneShot, EarthBound. Gambarnya tidak disimpan di repo (hak cipta).

| Pola yang berulang | Dipakai di Runecrypt |
|---|---|
| Tidak ada HUD selama cutscene | HUD memudar 0,25 detik, kembali bersama kontrol |
| Subjek selalu lebih terang dari latar, berdiri di kolam atau berkas cahaya | Lampu panggung di titik sang guru |
| Siluet gelap hanya dipakai di atas lantai yang lebih terang | Sosok baru muncul sebagai siluet, lalu tubuhnya dinyalakan |
| Kotak dialog berbingkai, nama menempel, sering dengan potret | Kotak 360 px, tab nama, potret 40 px |
| Letterbox tipis, tidak memotong teks | Bar 30 px; petunjuk lewati berada di dalam bar |
| Sosok diperlihatkan dulu sebelum berubah jadi efek | Arwah dua mini boss tampil dulu, lalu terurai mengalir |

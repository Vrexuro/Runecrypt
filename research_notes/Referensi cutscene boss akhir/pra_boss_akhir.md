# Cutscene sebelum boss akhir di game 2D (fusi, transformasi, mentor/sekutu yang dirasuki)

Cakupan: 8 game 2D/pixel art (Undertale, Enter the Gungeon, Dead Cells, Hollow Knight, Blasphemous, Celeste, Children of Morta, Hades). Hyper Light Drifter dan Death's Door dicari tapi sumbernya tidak memberi detail cutscene (Death's Door juga isometrik 3D, jadi di luar batasan). Banyak halaman wiki (fandom Celeste/Undertale, hollowknight.wiki, TV Tropes, Kotaku) menolak diambil (402/403), jadi beberapa detail visual yang umum diketahui pemain dipindah ke Gaps karena tidak bisa diverifikasi.

## 1. Apa yang terjadi di layar per game, dan bagaimana fusi/kerasukan ditampilkan dengan murah

### Takeaway
Game 2D jarang memakai cutscene sinematik panjang. Fusi atau kerasukan biasanya ditunjukkan dengan beberapa beat pendek di dalam engine: objek/jiwa tampil lalu menghilang, wajah atau sprite berubah, layar berkedip, lalu sprite baru muncul sebagai siluet sebelum diterangi. Ada juga trik "memindahkan arena" (tangan menarik pemain, teleport ke arena baru) sebagai pengganti animasi transformasi yang mahal.

### Cited Findings
**Undertale (Omega/"Photoshop" Flowey), rute Neutral**
- Setelah melawan Asgore, Flowey menyerap enam SOUL manusia sambil wajahnya berubah jadi seperti tengkorak dan tertawa; di PC game lalu menutup sendiri, di konsol kembali ke intro. — [Undertale Wiki (undertale.wiki)](https://undertale.wiki/w/Omega)
- Intro pembuka diputar ulang dalam versi rusak (gambar glitch, wajah tertutup, narasi terpotong), judul jendela berganti karakter acak, ada suara tersendat sampai pemain menekan tombol; lalu menu palsu dengan satu file simpan milik Flowey. — [Undertale Wiki](https://undertale.wiki/w/Omega)
- Pemain muncul di ruang hitam dengan Save Point; saat disentuh, antarmuka simpan retak dan wajah Flowey yang membesar menerobos kotak dialog. — [Undertale Wiki](https://undertale.wiki/w/Omega); [StrategyWiki](https://strategywiki.org/wiki/UNDERTALE/Flowey)
- Pembukaan fight: enam SOUL muncul sebentar lalu memudar, layar berkedip merah-hitam, boss turun sebagai siluet, lalu "layar" di tubuhnya menyala dan bentuk penuhnya baru terlihat. — [Undertale Wiki](https://undertale.wiki/w/Omega)
- Bentuk boss sengaja berbeda gaya dari sisa game (campuran tumbuhan, organ, mesin); art-nya digarap seniman tamu. — [Undertale Fandom via search](https://undertale.fandom.com/wiki/Omega_Flowey)

**Enter the Gungeon (Lich, boss akhir)**
- Setelah fase 1 kalah, ada jeda singkat, lalu tangan menyembul dari lantai dan menyeret pemain ke arena fase 2 (nama internal "Megalich"). Fase 3 ("Infinilich") muncul di arena baru lagi. — [Enter the Gungeon Wiki (wiki.gg)](https://enterthegungeon.wiki.gg/wiki/Lich)
- Transisi ini bisa bug/softlock bila pemain jatuh ke lubang tepat sebelum digenggam, membuka peta, atau quick-restart di tengah transisi. — [Enter the Gungeon Wiki](https://enterthegungeon.wiki.gg/wiki/Lich)
- Lich punya kartu intro boss (bosscard); wiki hanya menyebut detail kecil (pistol di tangan kiri), bukan cara animasinya. — [Enter the Gungeon Wiki](https://enterthegungeon.wiki.gg/wiki/Lich)

**Dead Cells (Hand of the King)**
- Intro pertama: Hand mengurung Raja di dalam pelindung, melompat ke pemain, menghantam tanah, lalu memberi isyarat menantang. Pendek dan seluruhnya pakai animasi sprite boss. — [Dead Cells Wiki](https://deadcells.wiki.gg/wiki/Hand_of_the_King)
- Intro kunjungan ulang (setelah Raja mati) berbeda: Hand menoleh ke tempat Raja, tidak menemukan apa-apa, memukul tanah, lalu melompat. — [Dead Cells Wiki](https://deadcells.wiki.gg/wiki/Hand_of_the_King)
- Ada intro khusus berupa beberapa baris dialog bila pemain memakai kostum Raja (boss bingung lalu marah). Lore-nya terkait kerasukan: pelindung harus dihancurkan agar Raja bisa dirasuki. — [Dead Cells Wiki](https://deadcells.wiki.gg/wiki/Hand_of_the_King)

**Hollow Knight (Hollow Knight lalu Radiance), contoh "sekutu/saudara yang dirasuki"**
- Hollow Knight disegel dan dirantai di Temple of the Black Egg; Radiance dan Infeksi tersegel di dalam tubuhnya, cangkangnya retak dan termakan infeksi. — [Hollow Knight Wiki (Fextralife)](https://hollowknight.wiki.fextralife.com/Hollow+Knight)
- Setiap fase diawali boss mendongak dan meraung; nama boss muncul di layar, musik berganti, jalan keluar arena tertutup. — [Fextralife](https://hollowknight.wiki.fextralife.com/Hollow+Knight)
- Dengan Void Heart, Hornet datang di akhir pertarungan dan menahan (pin) boss; pemain tetap memegang kontrol dan harus memakai Dream Nail pada jendela itu. Kalau terlalu lama atau malah memukul, boss lepas, Hornet pingsan, fight lanjut. — [Endings, hollowknight.wiki (snippet pencarian)](https://hollowknight.wiki/w/Endings_(Hollow_Knight)); [Rogueranker](https://rogueranker.com/dream-no-more-hollow-knight/)
- Dream Nail memindahkan pertarungan ke dalam mimpi melawan Radiance (5 fase, fase akhir memanjat platform sambil dikejar sinar). — [Fextralife Radiance](https://hollowknight.wiki.fextralife.com/The+Radiance)

**Blasphemous (Escribar lalu Last Son of the Miracle)**
- Setelah Escribar kalah, pemain langsung dipindah ke arena boss sebenarnya; belati emas boss muncul saat fight mulai. — [Blasphemous Wiki (Fextralife)](https://blasphemous.wiki.fextralife.com/Last+Son+of+the+Miracle)
- Cutscene pendek memperkenalkan boss, lalu nama dan bar HP muncul di tengah bawah layar. Saat kalah muncul teks besar penutup, wajah merah boss meleleh, tubuh asli Escribar terlihat. — [Fextralife](https://blasphemous.wiki.fextralife.com/Last+Son+of+the+Miracle)
- Crisanta (ksatria pemimpin pasukan Escribar) adalah boss sebelum terakhir; ada adegan percakapan dengannya setelah Escribar kalah. — [Blasphemous Fandom](https://blasphemous.fandom.com/wiki/Crisanta_of_the_Wrapped_Agony); [Gamer Walkthroughs](https://gamerwalkthroughs.com/blasphemous/part-16-endings/)

**Celeste (Badeline, bab 6)**
- Fight Badeline berakhir dengan pelukan, bukan pukulan terakhir; Madeline menyatu dengan Badeline dan mendapat dash kedua di udara (fusi = power-up yang langsung dipakai main). — [Celeste Wiki (Rock Bottom)](https://celestegame.fandom.com/wiki/Rock_Bottom); [analisis Case Western](https://scalar.case.edu/aiqs-final-project---brandon-mica-reid/work-together)
- Cutscene bab ini bisa diputar atau dilewati (skip). — [TrueAchievements walkthrough](https://www.trueachievements.com/game/Celeste/walkthrough/8)
- Seorang pemain melaporkan musik fight sengaja "glitch" tiap Badeline terkena pukulan. — [Steam discussion](https://steamcommunity.com/app/504230/discussions/0/1692669912396891616)

**Children of Morta (Ou, boss akhir bertema korupsi)**
- Cutscene muncul di tengah fight saat HP boss turun ke 20%; pertarungan lalu pindah ke lingkaran yang dibuat roh angin, dan anggota keluarga lain ikut bertarung. — [Yekbot boss guide (satu sumber)](https://www.yekbot.com/children-of-morta-boss-guide/)

**Hades (fight Hades)**
- Hampir setiap boss diawali dialog singkat bersuara, bukan splash screen. — [Game Developer](https://gamedeveloper.com/design/boss-fights-will-never-be-the-same)
- Dialog pembuka berbeda di tiap percobaan; ada momen cerita yang baru terpicu setelah fight diulang berkali-kali. — [The Mary Sue](https://www.themarysue.com/hades-fun-details/); [TV Tropes](https://www.tvtropes.org/pmwiki/pmwiki.php/VideoGame/Hades)

### Inferences
- Resep fusi murah yang berulang: (1) tampilkan "bahan" fusi (jiwa/orb) sebentar, (2) potong ke flash atau kedip layar, (3) munculkan sprite baru sebagai siluet gelap, (4) baru nyalakan warna/mata. Untuk Runecrypt, langkah 3–4 cocok sekali dengan aturan cahaya: boss muncul gelap dengan mata merah, lalu menyala.
- Gungeon dan Blasphemous menghindari animasi transformasi dengan memindahkan pemain ke arena baru. Ini hemat untuk tim 1 orang: cukup fade/flash + teleport + sprite fase baru.
- Undertale menunjukkan bahwa "merusak" UI sendiri (kotak dialog retak, HUD glitch) bisa lebih berkesan daripada animasi mahal, tapi hal seperti menutup game tidak cocok untuk expo.
- Hollow Knight adalah contoh terbaik "sekutu dirasuki": momen dramatisnya terjadi di dalam gameplay (sekutu menahan boss, pemain memberi pukulan penentu) tanpa merebut kontrol.

### Gaps
- Detail visual Hollow Knight yang umum diketahui (boss menusuk dirinya sendiri di fase akhir, cahaya putih saat masuk mimpi Radiance) tidak bisa diverifikasi karena halaman wiki menolak diakses.
- Adegan penggabungan Celeste (pose, efek cahaya, durasi) tidak dijelaskan di sumber mana pun yang bisa dibaca.
- Isi cutscene akhir Hyper Light Drifter (Judgement) tidak ditemukan; hanya ringkasan cerita di [TV Tropes](https://tvtropes.org/pmwiki/pmwiki.php/VideoGame/HyperlightDrifter).
- Undertale rute True Pacifist (transformasi Asriel) tidak tercakup di halaman yang terbaca.
- Eitr, Salt and Sanctuary, Moonlighter, Katana Zero tidak sempat diteliti.

## 2. Berapa lama, dan bisakah dilewati (terutama saat retry)

### Takeaway
Intro boss di game 2D yang sering diulang cenderung pendek (beberapa detik animasi sprite atau beberapa baris dialog). Game yang serius soal retry memendekkan atau mengubah intro pada kunjungan berikut dan mengingat progres agar pemain tidak menonton ulang hal yang sama.

### Cited Findings
- Undertale mengingat segmen SOUL yang sudah selesai walau pemain mati atau menutup game; kalau mati setelah keenamnya selesai, cutscene SOUL dilewati. Ejekan Flowey berubah sesuai jumlah kematian. — [Undertale Wiki](https://undertale.wiki/w/Omega)
- Dead Cells memakai intro berbeda (lebih pendek secara naratif) untuk kunjungan ulang setelah Raja mati. — [Dead Cells Wiki](https://deadcells.wiki.gg/wiki/Hand_of_the_King)
- Celeste menyediakan skip untuk cutscene. — [TrueAchievements](https://www.trueachievements.com/game/Celeste/walkthrough/8)
- Hades mengganti dialog pembuka di tiap percobaan sehingga pengulangan terasa baru; tidak ditemukan sumber resmi tentang tombol skip. — [The Mary Sue](https://www.themarysue.com/hades-fun-details/); [hasil pencarian Hades](https://gamedeveloper.com/design/boss-fights-will-never-be-the-same)
- Transisi berbasis cutscene di tengah fight bisa jadi sumber bug (Gungeon: softlock saat quick-restart atau jatuh ke lubang di tengah transisi). — [Enter the Gungeon Wiki](https://enterthegungeon.wiki.gg/wiki/Lich)

### Inferences
- Untuk expo (pengunjung bergantian, waktu main ~20 menit), cutscene pra-boss sebaiknya 5–10 detik, bisa di-skip dengan tombol yang sama di keyboard dan gamepad, dan versi pendek otomatis bila boss sudah pernah ditemui di laptop itu.
- Selama transisi, kunci input dan nonaktifkan pause/peta/pit agar tidak terjadi softlock seperti Gungeon.

### Gaps
- Durasi persis (detik) tiap cutscene tidak ada di sumber teks; perlu ditonton dari video gameplay.
- Tidak ditemukan postmortem/GDC talk developer yang membahas desain intro boss game-game ini.

## 3. Bagaimana game memberi tanda "fight terakhir dimulai"

### Takeaway
Tanda yang paling sering: nama boss muncul di layar (kartu intro atau teks besar), bar HP boss muncul, musik berganti, dan pintu arena terkunci. Beberapa menambah raungan/animasi menantang sebagai "beat" terakhir sebelum kontrol penuh.

### Cited Findings
- Hollow Knight: nama boss tampil, musik berganti ke tema boss, jalan keluar tertutup; boss meraung di awal tiap fase. — [Fextralife](https://hollowknight.wiki.fextralife.com/Hollow+Knight)
- Blasphemous: cutscene pendek pengenalan, lalu nama + bar HP di tengah bawah; teks besar saat boss kalah. — [Fextralife Blasphemous](https://blasphemous.wiki.fextralife.com/Last+Son+of+the+Miracle)
- Enter the Gungeon: setiap boss punya kartu intro (bosscard) sendiri; fight Double Lich punya tema musik unik. — [Enter the Gungeon Wiki](https://enterthegungeon.wiki.gg/wiki/Lich)
- Dead Cells: boss memberi isyarat "ayo serang" sebagai penanda selesai intro. — [Dead Cells Wiki](https://deadcells.wiki.gg/wiki/Hand_of_the_King)
- Undertale: boss turun sebagai siluet dan "menyala" sebelum fight; tema berbeda dari seluruh game. — [Undertale Wiki](https://undertale.wiki/w/Omega)
- Hades: dialog singkat bersuara menggantikan splash screen. — [Game Developer](https://gamedeveloper.com/design/boss-fights-will-never-be-the-same)

### Inferences (teknik yang bisa ditiru tim kecil, tanpa meniru art/cerita)
- Urutan cutscene pra-boss untuk Runecrypt (semua di engine, ~8 detik): kunci input dan munculkan letterbox → kamera pan/zoom ke boss → boss gelap, hanya mata merah terlihat → partikel cahaya dari ruangan tersedot ke boss (fusi) → flash putih + screen shake + sting musik, sprite ditukar di balik flash → boss menyala (Light2D) → kartu nama + bar HP → letterbox keluar, kontrol kembali.
- Mentor yang dirasuki: tiru struktur Hollow Knight/Dead Cells, bukan ceritanya. Satu baris dialog sebelum fight, lalu fase terakhir di mana mentor sempat "melawan" kerasukan (boss diam beberapa detik) sebagai jendela pukulan penentu, kontrol tetap di pemain.
- Fase berikut cukup "flash + pindah arena atau tukar sprite", seperti Gungeon/Blasphemous, daripada animasi transformasi frame-per-frame.
- Simpan flag "boss sudah dilihat" di save lokal; kunjungan berikut pakai intro pendek dan tombol skip (pola Undertale/Dead Cells/Celeste).

### Gaps
- Pemakaian letterbox dan pan kamera di game-game ini tidak disebut eksplisit di sumber teks yang terbaca; perlu dicek dari video.
- Tidak ada data tentang efektivitas teknik ini di lingkungan expo (ramai, terang).

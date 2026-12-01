# Satu ide per ruangan mengusir arena datar

Semua game pembanding memakai pola yang sama: **ruangan tempur dibuat dan diuji dengan tangan, lalu generator hanya merangkainya** di atas graf kecil yang selalu punya ujung buntu untuk boss dan hadiah. Isaac menumbuhkan lantai di grid 9×8 dengan aturan "lewati sel yang sudah punya lebih dari satu tetangga" sehingga hasilnya pohon tanpa putaran, lalu menaruh boss di ujung buntu terakhir. Gungeon memilih dari hampir 300 ruangan buatan tangan dan tidak memakai ruangan yang sama dua kali dalam satu lantai. Hades memberi setiap ruangan perlengkapan kecil (penutup penuh, penutup setengah, jebakan yang juga melukai musuh) dan menyalakan bahaya baru setiap kali satu gelombang habis. Soul Knight, sejauh sumber yang bisa diakses, memakai level kecil berisi 5 ruangan atau lebih dengan 1–3 gelombang per ruang musuh. Prequel meninggalkan pola ini demi zona terbuka, jadi untuk Runecrypt hanya menu ruang khususnya yang berguna. Untuk M4a, rekomendasi saya adalah 10 layout ruang musuh berukuran 30×17. Setiap layout punya satu ide, 8–15% lantai tertutup penghalang dalam 3–6 gugus (minimal satu gugus di sepertiga tengah), satu zona terang dan satu kantong gelap, serta 1–3 benda elemen. Generatornya meniru Isaac dengan grid 7×7, validasi yang membuang hasil gagal lalu mengulang, dan tingkat kesulitan ruangan yang mengikuti jarak dari ruang awal. Diagnosis terpenting dari playtest 1 Desember: arena terasa datar sebagian karena **GDD §9.1 sendiri menyuruh penghalang ditaruh di pinggir dan sudut**. Aturan itu perlu dibalik. Catatan metode: kalimat yang diberi tautan adalah fakta bersumber, sedangkan kalimat bertanda *(inferensi)* adalah kesimpulan saya yang belum diuji. Hampir semua angka tata letak di laporan ini termasuk inferensi dan harus dibuktikan lewat playtest.

## Soul Knight memakai level kecil berkoridor, sedangkan Prequel meninggalkan run

Sumber Soul Knight untuk topik ini lemah. Halaman Fandom, NamuWiki, dan speedrun.com menolak akses otomatis, jadi sebagian besar fakta di bawah berasal dari potongan hasil mesin pencari, bukan halaman yang dibaca utuh. Menurut potongan itu, **setiap level punya minimal 5 ruangan termasuk pintu masuk dan keluar** ([Fandom: Level Mode](https://soul-knight.fandom.com/wiki/Level_Mode)), **minimal 2 ruang musuh, dan minimal 3 di level boss** ([ReChording, Room Patterns and Generation](https://soul-knight.fandom.com/wiki/User_blog:ReChording/Room_Patterns_and_Generation)). Ruangan pertama setelah ruang awal selalu berisi musuh dan bercabang ke 1–3 ruangan lain, dan ruang boss hanya ada di level x-5, menggantikan ruang portal ([ReChording](https://soul-knight.fandom.com/wiki/User_blog:ReChording/Room_Patterns_and_Generation); [Level Mode](https://soul-knight.fandom.com/wiki/Level_Mode)). Pintu masuk dan portal diletakkan paling berjauhan, ruang peti emas ada tepat satu, dan penghalang menutup begitu pemain masuk ruang bermusuh ([Fandom: HUD](https://soul-knight.fandom.com/wiki/HUD); [Fandom: Environmental Features](https://soul-knight.fandom.com/wiki/Environmental_Features)). Ruang musuh dibersihkan dalam **1–3 gelombang** ([NamuWiki: Dungeon](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8/%EB%8D%98%EC%A0%84)). Ada juga angka grid maksimal 5×5, sisi ruangan 15, 21, atau 25 tile, dan koridor selebar 5 tile, tetapi angka itu berasal dari PDF anonim yang isinya tampak disalin dari wiki penggemar ([PDF wsimg](https://img1.wsimg.com/blobby/go/b298ce5b-3c11-48f0-9704-0e059e7cfa1a/downloads/soul_knight_secret_levels.pdf)). Angka itu hanya cocok dipakai sebagai skala kasar.

Tentang isi ruang tempur, satu-satunya sumber Soul Knight yang konkret adalah daftar benda lingkungannya. Peti biasa ber-HP 4 bisa dipakai berlindung, peti berbahaya ber-HP 1 melukai semua pihak termasuk musuh, dan objek setengah tinggi seperti meja menghalangi gerak tetapi meloloskan sebagian peluru ([Environmental Features](https://soul-knight.fandom.com/wiki/Environmental_Features)). Mode The Origin memakai layout ruangan yang sama di setiap percobaan, sedangkan musuhnya tetap acak ([Fandom: The Origin](https://soul-knight.fandom.com/wiki/The_Origin)). Artinya layout tetap bisa digabung dengan spawn acak, dan pola itu murah untuk Runecrypt. Jumlah musuh per gelombang, kepadatan penghalang, dan aturan titik spawn Soul Knight tidak ditemukan di sumber mana pun.

Prequel tidak lagi tersusun dari rangkaian ruangan per run. Pemain berangkat dari desa ke sekitar 23 dungeon terbuka berkabut perang ([NamuWiki: Prequel](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8%20%ED%94%84%EB%A6%AC%ED%80%84); [Talk Android](https://www.talkandroid.com/37077-soul-knight-prequel-gameplay-guide/)). Bagian yang bisa dipinjam adalah ruang rahasianya, yang dibuka dengan memukul kotak "?" kuning. Isinya bisa ruang patung, ruang satu gelombang berhadiah, ruang dua miniboss, atau **ruang tiga gelombang yang memulihkan HP setiap kali satu gelombang habis dan berhadiah 2 peti perak serta 1 peti emas** ([itemlevel.net](https://itemlevel.net/soul-knight-prequel-how-to-get-to-hidden-room-in-season-1-rewards/)). *(Inferensi)* Ruang tantangan seperti ini adalah cara murah untuk mengisi ujung buntu yang tersisa setelah MVP.

## Gungeon, Isaac, Hades, dan Nex Machina menyerahkan kualitas ke ruangan, bukan ke algoritma

Dave Crooks dari Dodge Roll menyatakan ruangan Gungeon lebih "more fun and more fair if we hand designed the rooms", dan setiap ruangan dimainkan berulang kali sebelum dipakai ([Game Developer Q&A](https://www.gamedeveloper.com/design/q-a-the-guns-and-dungeons-of-i-enter-the-gungeon-i-)). Tujuannya adalah membuat tempat baku tembak terasa penting, misalnya meja yang bisa dibalik, tong peledak, dan lampu gantung yang bisa dijatuhkan. Meja yang dibalik juga menghapus peluru musuh dalam radius kecil. Generatornya merangkai ruangan dari graf "flow" buatan tangan, 4 flow untuk The Hollow dan 8 untuk Gungeon Proper. Ruangan dibagi menjadi tipe normal, hub, hadiah, boss, dan konektor tanpa musuh. Ruang khusus disisipkan dengan peluang tertentu, misalnya ruang rahasia dengan peluang 90% yang biasanya muncul di ujung buntu. **Stage 1 punya hampir 300 kandidat ruangan, dan satu ruangan tidak dipilih dua kali dalam satu lantai** ([Boris the Brave: Gungeon](https://www.boristhebrave.com/2019/07/28/dungeon-generation-in-enter-the-gungeon/)). Rekreasi Gungeon di Edgar for Unity, yang bukan kode resmi, memunculkan 4–7 musuh per ruang tempur dan menutup pintu sampai semua musuh mati ([Edgar-Unity](https://ondrejnepozitek.github.io/Edgar-Unity/docs/examples/enter-the-gungeon)).

Isaac adalah model yang paling dekat dengan rencana M4. Lantainya berada di **grid 9×8 sel**, dengan ruang awal kira-kira di tengah dan target jumlah ruangan `random(2) + 5 + level × 2,6`. Pertumbuhannya memakai antrean. Untuk setiap sel yang diambil dari antrean, keempat tetangganya dilewati kalau sudah terisi, kalau tetangga itu sudah punya lebih dari satu tetangga terisi, atau karena undian 50%. Selain itu, ruangan baru diisi dan dimasukkan ke antrean. Sel yang tidak menambah ruangan dicatat sebagai ujung buntu. **Aturan tetangga inilah yang menjamin tidak ada putaran dan banyak ujung buntu.** Lantai dibuat ulang dari nol kalau jumlah ruangannya salah atau ruang boss bersebelahan dengan ruang awal. Boss ditaruh di ujung buntu terakhir, yaitu yang terjauh karena pertumbuhannya breadth-first, dan ruang khusus lain di ujung buntu acak ([Boris the Brave: Isaac](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)). Layout ruang normal diambil dari pool mudah, sedang, dan sulit. Stage pertama tiap chapter memakai mudah dan sedang, stage kedua memakai sedang dan sulit, dan Basement saja punya 174 layout. **Setiap layout normal harus bisa dimasuki dari keempat arah, dengan pintu di tengah dinding** ([Boris the Brave: Isaac](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)). Ruang normal Isaac berisi 13×7 tile, dan ruang 2×2 dirender sekitar 30×18 tile ([Isaac wiki: Module:Room layout](https://bindingofisaacrebirth.wiki.gg/wiki/Module:Room_layout)). *(Inferensi)* Ruangan Runecrypt 30×17 dengan area main 28×15 sekitar 4,6 kali luas ruang normal Isaac, kira-kira seukuran ruang 2×2-nya. Ruang sebesar itu butuh lebih banyak fitur supaya tidak terasa kosong.

Hades menunjukkan bagaimana sedikit jenis benda bisa menghasilkan banyak ruangan berbeda. Kit-nya terdiri dari dinding penutup penuh yang menahan gerak dan proyektil, penutup setengah yang hanya menahan gerak, jebakan, pilar, guci, dan pintu keluar. Titik spawn diletakkan desainer dengan tangan, dan setiap kategori musuh lebih suka titik spawn yang sesuai. Chamber di awal bioma lebih kecil dan membesar seiring naiknya encounter. **Jebakan bersifat netral sehingga bisa dipakai melawan musuh, dan di Asphodel ruangan dimulai tenang lalu bahaya baru menyala setiap kali satu gelombang habis.** Ruang Styx berisi satu gelombang per layar sebelum chamber akhir yang lebih besar, dan arena Tisiphone menyempit selama pertarungan ([Ed Gorinstein, Blocktober](https://threadreaderapp.com/thread/1311777010239193088)). Nex Machina memberi angka yang paling berguna untuk tempo. Layout yang padat menaikkan ketegangan, situasi harus terbaca dalam **kurang dari satu detik**, dan satu level berlangsung sekitar **15–30 detik**. Spawn diberi telegraph berbentuk yang dikenali, dikumpulkan di area kecil, dan ditaruh untuk **menarik pemain melintasi ruangan menjauhi posisinya**. Setiap jenis musuh mendapat giliran tampil, dan fase diakhiri jeda beberapa detik ([Game Developer: Nex Machina](https://www.gamedeveloper.com/design/game-design-deep-dive-maintaining-tension-in-i-nex-machina-i-)). Nex Machina sengaja tidak memberi tempat bersembunyi, sedangkan Gungeon dan Hades memberi penutup. Jadi kepadatan penutup adalah pilihan desain, bukan hukum genre. Nuclear Throne memakai walker yang menggali gua dari dinding padat ([IndieDB devlog](https://www.indiedb.com/news/devlog-221)). *(Inferensi)* Cara itu tidak cocok untuk Runecrypt, karena lantai Runecrypt tersusun dari ruangan berpintu.

## Arena Runecrypt datar karena aturannya sendiri, bukan karena ukurannya

Playtest M3b (1 Des 2026) mencatat lima keluhan: terlalu mudah, RNG belum terasa, serangan monoton, gerak musuh mudah ditebak, dan arena terlalu datar (GDD §13). Penyebab yang tercatat dari kode adalah pickup relic yang masih muncul di setiap ruangan, kesulitan yang hanya naik +1 musuh per ruangan (`1 + ruangan + urutan gelombang`, maksimal 8), dan Tiang Petir yang terisi lagi setiap 5 detik. *(Inferensi)* Ada penyebab keempat yang belum tercatat. GDD §9.1 menulis bahwa benda penahan gerak "ditaruh di pinggir dan sudut, menjauhi titik spawn dan pintu". Akibatnya bagian tengah ruangan, tempat sebagian besar pertarungan terjadi, menjadi lantai kosong. Musuh bisa berjalan lurus ke pemain, sehingga geraknya mudah ditebak, dan ShadowCaster2D tidak punya benda untuk membuat bayangan, sehingga kantong gelap hampir tidak ada. Gungeon, Hades, dan Isaac menaruh penutup di tempat pertarungan terjadi. Aturan pinggir dan sudut cocok untuk dekorasi, tetapi tidak cocok untuk penutup.

Ada dua angka proyek lain yang mengubah cara ruangan harus dirancang. Pertama, kamera memakai resolusi referensi 320×180 pada 16 PPU (`Assets/Runecrypt/Editor/M1Builder.cs`), jadi layar hanya menampilkan sekitar **20×11 tile**. Ruangan 28×15 berarti sekitar sepertiga lebar ruangan selalu di luar layar. *(Inferensi)* Spawn di sisi jauh perlu tanda suara atau kilau mata merah, sesuai saran Nex Machina tentang telegraph. Kedua, target GDD §9.4 adalah 10–14 ruangan × 60–90 detik, dengan 3 gelombang dan batas 12 musuh hidup (`WaveSchedule`). *(Inferensi)* Satu gelombang yang berlangsung 20–30 detik pas dengan panjang level Nex Machina. Karena itu, 3 gelombang di ruang sulit masuk akal, tetapi ruang mudah cukup 2 gelombang. Perbedaan jumlah gelombang juga menambah variasi yang langsung terasa sebagai RNG.

## Dua belas aturan tata letak untuk area main 28×15

Semua angka di tabel ini adalah *(inferensi)*. Angka itu diturunkan dari sumber di kolom terakhir dan harus disetel lewat playtest. Bentuknya sengaja dibuat bisa diperiksa dengan EditMode test, sesuai aturan TDD proyek.

| # | Aturan | Angka | Dasar |
|---|---|---|---|
| 1 | Slot pintu di tengah keempat dinding, slot yang tidak terhubung ditutup tembok | atas/bawah x 14–15, kiri/kanan y 7–9 | Isaac: semua layout bisa dimasuki dari 4 arah |
| 2 | Zona bersih di setiap pintu, tanpa penghalang, bahaya, atau spawn | radius 3–4 tile | Isaac/SK: pintu terkunci saat masuk, jadi pemain butuh ruang aman |
| 3 | Penghalang padat (pilar, sarkofagus, reruntuhan) | 8–15% dari 420 tile (35–65 tile) dalam 3–6 gugus | Isaac 2×2 dan Hades: ruang besar perlu lebih banyak fitur |
| 4 | Minimal satu gugus di sepertiga tengah (x 10–19, y 5–11) | ≥ 1 | Kebalikan aturan pinggir dan sudut di GDD §9.1; Gungeon dan Hades menaruh penutup di arena |
| 5 | Lorong antara gugus, dan antara gugus dan tembok | ≥ 2 tile | Supaya pemain dan musuh tidak tersangkut |
| 6 | Garis pandang lurus tanpa terputus melintasi tengah ruangan | ≤ 14 tile, kecuali arketipe Galeri | Pilar dan sudut cembung sebagai penutup ([Gorinstein](https://threadreaderapp.com/thread/1311777010239193088)) |
| 7 | Penutup setengah (nisan: menahan gerak, tembus tembakan) | 0–8 tile | Kit Hades, objek setengah tinggi Soul Knight |
| 8 | Titik spawn per layout | 6–10 titik, ≥ 6 tile dari setiap pintu, ≥ 2 di setiap belahan ruangan | Nex Machina: spawn menarik pemain melintasi ruangan |
| 9 | Pemilihan spawn saat main (stream `spawn`) | 3–4 titik per gelombang, ≥ 5 tile dari pemain, utamakan sisi yang berlawanan dengan pemain | Nex Machina: spawn tidak di atas pemain |
| 10 | Cahaya | ≥ 1 zona terang tetap (Anglo atau sumber lain) dan ≥ 1 kantong gelap minimal 4×4 di balik penutup | Aturan cahaya Runecrypt; zona terang yang jauh dari pintu ikut menarik pemain masuk |
| 11 | Benda elemen | 1–3 per ruangan, Tiang Petir paling banyak 1 kecuali arketipe Lingkar Tiang, ≥ 1,5 tile dari spawn, di luar zona pintu | Jebakan netral Hades; keluhan Tiang Petir terlalu sering terisi |
| 12 | Identitas | Satu ide per ruangan dan bentuk asimetris yang dikenali dalam < 1 detik | Gungeon (lingkungan penting), Nex Machina (terbaca < 1 detik) |

Dua aturan tambahan membuat RNG terasa tanpa menambah layout. **Cerminkan layout secara horizontal dan vertikal.** Karena pintu berada di tengah dinding, posisinya tidak berubah saat dicerminkan, jadi 10 layout menjadi 40 varian. Isaac juga memakai rotasi untuk ruang besarnya ([Isaac wiki: Rooms](https://bindingofisaacrebirth.wiki.gg/wiki/Rooms)). **Pakai shuffle bag tanpa pengulangan per lantai,** seperti Gungeon. Lantai 14 ruangan berisi 1 ruang awal, 1 ruang boss, dan 1–2 ruang harta, sehingga tersisa 10–11 ruang musuh. Kalau ada ruang ke-11, ambil ulang layout yang sudah dipakai dalam versi cermin yang lain. *(Inferensi)* Gelombang juga bisa dibedakan dengan cara Hades: ruang sulit mulai tenang, lalu gelombang 2 atau 3 menyalakan Tiang Petir atau memunculkan Genangan Beku. Bahaya itu ikut menerangi sebagian ruangan, jadi pemain mendapat peluang sekaligus ancaman.

Contoh peta teks untuk arketipe pertama di bawah ini sudah dicek: 30×17 karakter, 43 tile terblokir (10%), semua spawn berjarak ≥ 6 tile dari pintu. Legendanya: `#` tembok, `D` slot pintu, `.` lantai, `P` pilar (ShadowCaster2D), `n` nisan, `A` Anglo, `~` Genangan Beku, `K` Kristal Es, `T` Tiang Petir, `S` titik spawn.

```
##############DD##############
#............................#
#...S....................S...#
#............................#
#......PPP..........PPP......#
#......PPP~........~PPP......#
#......PPP..........PPP......#
D...........n....n...........D
D.............A..............D
D...........n....n...........D
#......PPP..........PPP......#
#..K...PPP..........PPP...T..#
#......PPP..........PPP......#
#............................#
#...S....................S...#
#............................#
##############DD##############
```

## Sepuluh arketipe ruang musuh, tiga tingkat kesulitan

Arketipe ini adalah *(inferensi)* yang menggabungkan stempel interior Soul Knight, tipe ruangan Gungeon, kit Hades, dan aturan cahaya Runecrypt. Bentuk luar tetap 30×17. L dan salib dibuat dengan mengisi sudut dengan tembok padat. Isaac juga punya ruangan berbentuk L, lorong sempit, dan "closet" ([Isaac wiki: Rooms](https://bindingofisaacrebirth.wiki.gg/wiki/Rooms)), tetapi cara mengisi sudut di dalam kerangka tetap ini adalah pilihan saya. Tembok pengisi sudut dihitung sebagai bentuk ruangan, bukan sebagai penghalang pada aturan 3, dan zona bersih pintu tetap berlaku. Nama dan layout-nya orisinal dan tidak menyalin ruangan game mana pun.

| # | Nama | Ide inti | Fitur dan angka | Peran cahaya dan elemen | Tier |
|---|---|---|---|---|---|
| 1 | Kapel Empat Pilar | Empat pilar 3×3 mengelilingi Anglo | Peta di atas; 43 tile terblokir | Pilar membuat 4 kantong gelap; dua Genangan Beku di sisi dalam pilar | Mudah |
| 2 | Ladang Kristal | Penutup yang habis selama pertarungan | 5–7 Kristal Es tersebar ditambah 2 gugus pilar kecil | Ruangan makin terbuka saat kristal pecah; pecahan melukai musuh | Mudah |
| 3 | Galeri Nisan | Tiga lajur horizontal | Dua baris nisan sepanjang 8–10 tile dengan celah 2 tile; satu-satunya ruang dengan garis pandang panjang | Cocok untuk Biarawan Beku dan Jubah Guntur yang menembak dari lajur lain | Mudah |
| 4 | Ruang Terbelah | Dinding tengah dengan dua celah | Tembok vertikal x 14–15 dari y 5 sampai 11, berhenti di luar zona pintu atas dan bawah sehingga tersisa dua celah; spawn gelombang 1 di belahan seberang pintu | Tiang Petir di salah satu celah, jadi melewatinya adalah keputusan | Sedang |
| 5 | Kolam Beku | Separuh ruangan adalah zona reaksi | Gugus 6–10 tile Genangan Beku di satu belahan, sarkofagus di belahan lain | Satu bola api memicu rantai Uap; Biarawan Beku menambah genangan | Sedang |
| 6 | Sudut Runtuh | Ruangan berbentuk L | Satu kuadran sekitar 10×6 diisi reruntuhan padat, jadi jalurnya panjang dan berbelok | Siku L dibuat gelap; Anglo di ujung kaki L | Sedang |
| 7 | Pulau Terang | Satu pulau cahaya di tengah kegelapan | Cincin penutup setengah di sekeliling pusat (radius sekitar 4), tepi ruangan kosong dan gelap | Musuh di tepi bergerak +20% lebih cepat; pemain harus memilih antara bertahan di pulau atau mengejar | Sedang |
| 8 | Salib Makam | Ruangan berbentuk plus | Empat sudut sekitar 7×4 diisi tembok, musuh datang dari keempat lengan | Persimpangan tengah terang, lengan gelap | Sulit |
| 9 | Sarkofagus Terjaga | Penyergapan bertelegraph | 4–6 sarkofagus sebagai titik spawn gelombang 2–3, tutupnya bergetar 1 detik sebelum terbuka, tetap ≥ 5 tile dari pemain | Mata merah menyala di celah tutup sebagai tanda spawn di luar layar | Sulit |
| 10 | Lingkar Tiang | Bahaya yang bangun per gelombang | 3–4 Tiang Petir melingkari pusat: padam di gelombang 1, satu menyala di gelombang 2, semua di gelombang 3 | Setiap tiang yang bangun menerangi sebagian ruangan, jadi ruangan makin terang sekaligus makin berbahaya | Sulit |

Pembagian 3 mudah, 4 sedang, dan 3 sulit meniru pool bertingkat Isaac. *(Inferensi)* Konektor tanpa musuh ala Gungeon, misalnya lorong gelap berisi genangan, tidak perlu masuk MVP, tetapi cocok untuk lantai yang lebih dalam.

## Generator lantai: pertumbuhan ala Isaac dengan validasi dan percobaan ulang

Langkah di bawah ini adalah *(inferensi)* yang diadaptasi dari algoritma Isaac yang didokumentasikan Boris the Brave. Bagian yang diambil dari Isaac adalah aturan tetangga, percobaan ulang saat gagal, boss di ujung buntu terjauh, dan pool bertingkat. Ukuran grid, batas jarak, dan pembagian tier adalah pilihan saya untuk lantai 10–14 ruangan. Semua undian memakai stream `floor` dari seed run (GDD §9.1), dan pemilihan layout memakai stream yang sama supaya satu seed selalu menghasilkan lantai yang sama.

```
N = 10 + rand(0..4)
ulangi sampai 200 kali:
  grid 7x7 kosong; start = (3,3); dist[start] = 0; antrean = [start]
  selama antrean tidak kosong dan jumlah < N:
    sel = ambil(antrean); tambah = 0
    untuk arah dalam acak([A, B, Ki, Ka]):
      t = sel + arah
      lewati jika t di luar grid, t terisi, tetangga_terisi(t) > 1,
             jumlah == N, atau rand < 0.5
      isi t; dist[t] = dist[sel] + 1; masukkan(antrean, t); tambah++
    jika antrean kosong dan jumlah < N: masukkan(antrean, start)   # trik Isaac
  buntu = sel != start dengan tepat 1 tetangga terisi
  tolak jika jumlah != N, |buntu| < 2, atau max(dist[buntu]) < 3
  boss = buntu dengan dist terbesar (seri: acak)
  harta1 = buntu lain, utamakan yang tidak bersebelahan dengan boss dan dist >= 2
  harta2 = buntu sisa dengan peluang 10% (GDD §4.3)
  sisa sel = ruang musuh; tier = dist / dist[boss]: < 0.34 mudah, < 0.67 sedang, sisanya sulit
  layout diambil dari shuffle bag tier itu, versi cermin acak; pintu di tengah dinding bersama
  kembalikan lantai
cadangan: seed lantai bawaan yang sudah lolos test
```

Ada beberapa alasan di balik keputusan itu. Grid 7×7 dengan ruang awal di tengah memberi jarak maksimum 6 langkah ke tepi. Itu cukup untuk 14 ruangan dan mencegah sulur yang terlalu panjang. Grid Isaac 9×8 dirancang untuk lantai yang lebih besar. Syarat `dist[boss] ≥ 3` lebih ketat daripada aturan Isaac yang hanya melarang boss bersebelahan dengan ruang awal, karena lantai Runecrypt harus memberi minimal dua ruang musuh sebelum boss, seperti Soul Knight. Ruang musuh tidak memakai koridor, berbeda dengan Soul Knight. Ruangan bertetangga langsung berbagi pintu seperti Isaac, karena kamera per ruangan dan transisi lewat pintu sudah ada sejak M2.6. Tier yang dihitung dari jarak menggantikan rumus `+1 musuh per ruangan`. Ruang sulit tetap bisa muncul lebih awal di cabang yang panjang, dan itu menambah rasa acak tanpa membuat awal run tidak adil. Tidak ada sumber yang mengukur seberapa sering algoritma Isaac menghasilkan minimal 2 ujung buntu pada 10–14 ruangan. Karena itu, angka 200 percobaan dan grid 7×7 harus dicek dengan test sebelum dipercaya.

Test EditMode yang saya sarankan ada dua kelompok. Untuk generator, jalankan 1000 seed dan pastikan jumlah ruangan 10–14, semua ruangan terhubung, boss berada di ujung buntu dengan jarak terbesar, ruang harta tidak sama dengan ruang boss, `dist[boss] ≥ 3`, seed yang sama menghasilkan lantai yang sama, dan tingkat jatuh ke seed cadangan di bawah 1%. Untuk setiap peta teks, pastikan ukurannya 30×17, keempat slot pintu terbuka, flood fill dari setiap pintu menjangkau semua lantai dan semua titik spawn dalam keempat versi cerminnya, persentase blokir 8–15%, dan aturan jarak 2, 8, dan 11 di tabel di atas terpenuhi. Test kedua ini membuat aturan tata letak tidak bisa dilanggar diam-diam ketika layout ke-11 ditambahkan, sesuai prinsip arsitektur proyek bahwa konten baru tidak boleh menuntut perubahan kode.

## Kesimpulan

Riset ini menggeser letak masalah. Keluhan "arena datar" dan "musuh mudah ditebak" tidak mengharuskan ruangan diperbesar atau AI musuh ditulis ulang. Keduanya bisa diatasi dengan geometri. Begitu penutup dipindah ke tengah ruangan, pilar memotong jalur lurus musuh, ShadowCaster2D mendapat benda untuk membuat kantong gelap, dan aturan "musuh di gelap +20% lebih cepat" mulai punya tempat untuk bekerja. Bagi Runecrypt, cahaya adalah aturan tata letak yang tidak dimiliki Soul Knight, Gungeon, maupun Isaac, karena setiap pilar sekaligus menjadi penutup dan pembuat bayangan. Karena itu, aturan cahaya (zona terang dan kantong gelap) layak diuji sama ketatnya dengan aturan pintu.

Keluhan "RNG belum terasa" lebih banyak diatasi oleh susunan daripada oleh jumlah konten. Sepuluh layout yang dicerminkan menjadi 40 varian, ditambah shuffle bag, tier berdasarkan jarak, jumlah gelombang yang berbeda per tier, dan bahaya yang bangun per gelombang. Semua itu memberi kombinasi yang jauh lebih banyak daripada 10 ruangan tetap, tanpa satu aset baru. Celah riset terbesar ada di Soul Knight: tidak ada sumber terbuka tentang isi ruang tempurnya, dan angka ruangan 15/21/25 tile belum terverifikasi. Cara yang paling murah untuk menutupnya adalah mengukur sendiri beberapa video gameplay. Langkah berikutnya lebih penting: menulis dua atau tiga peta teks, memainkannya, lalu baru menyetel angka-angka di atas.

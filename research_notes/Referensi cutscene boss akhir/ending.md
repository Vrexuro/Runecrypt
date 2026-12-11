# Cutscene ending setelah boss akhir di game 2D (indie / pixel art): pembebasan, penyerahan kekuatan, cahaya dan warna kembali

Cakupan: 10 game 2D di luar daftar peneliti lain (Hyper Light Drifter, Dead Cells, Enter the Gungeon, Hollow Knight): Undertale, Ori and the Blind Forest, Gris, Celeste, Shovel Knight, Cave Story, Blasphemous, Death's Door, Owlboy, Hades. Children of Morta dicoba tapi tidak ada sumber yang bisa dipakai.

Catatan metode: banyak halaman wiki (Celeste fandom, TV Tropes) menolak diambil (402/403). Ringkasan di bawah memakai cuplikan hasil pencarian dan halaman yang berhasil dibuka. Detail yang hanya berasal dari ingatan peneliti, tanpa sumber, ditaruh di bagian Inferences dan diberi label "belum diverifikasi".

## Bagaimana ending memperlihatkan cahaya atau dunia yang pulih dengan efek 2D murah?

### Takeaway
Polanya hampir sama di semua contoh: satu kilatan cahaya (flash putih) menjadi "momen pemulihan", lalu beberapa shot statis atau lambat memperlihatkan dunia yang sudah pulih, misalnya hutan tumbuh lagi, matahari terbenam, atau warna yang kembali. Tidak perlu animasi mahal. Yang bekerja adalah kontras antara keadaan sebelum dan sesudah, ditambah musik yang naik.

### Cited Findings
- **Ori and the Blind Forest:** setelah api dari gunung menyebar, Kuro membawa Sein kembali ke Spirit Tree. Pohon itu melepaskan kilatan cahaya yang memadamkan api dan memulihkan hutan, dan Kuro hancur oleh cahaya tersebut. Setelahnya Ori menyaksikan roh-roh baru lahir, dan telur terakhir Kuro mulai menetas — [Wikipedia](https://en.wikipedia.org/wiki/Ori_and_the_Blind_Forest)
- Ori: hutan pulih setelah Spirit Tree memancarkan cahaya terang yang memadamkan api; shot akhir memperlihatkan Ori menonton generasi roh berikutnya lahir — [Wikipedia via hasil pencarian](https://wikipedia.com/wiki/Ori_and_the_Blind_Forest); [Ultimate Pop Culture Wiki](https://ultimatepopculture.fandom.com/wiki/Ori_and_the_Blind_Forest)
- **Gris:** setiap kali satu tahap selesai, satu warna baru "merembes" kembali ke dunia yang semula abu-abu. Di adegan terakhir, lagu (Gris bernyanyi bersama sosok patung/ibu) mengusir kegelapan, lalu Gris naik ke jalur rasi bintang — [The Artifice](https://the-artifice.com/?p=138955); [GDC Game Narrative Review (Emma Stone)](https://media.gdcvault.com/gdc2020/GameNarrativeReview/Emma%20Stone.pdf); [TV Tropes](https://tvtropes.org/pmwiki/pmwiki.php/VideoGame/GRIS)
- Gris: sumber tidak sepakat soal urutan warna. Ada yang menyebut merah muncul saat Gris mendapatkan suaranya kembali, ada yang menaruh kuning di tahap akhir "Acceptance" — [GDC Game Narrative Review](https://media.gdcvault.com/gdc2020/GameNarrativeReview/Emma%20Stone.pdf); bertentangan dengan [ringkasan tahap duka](https://amritbirdi.substack.com/p/how-the-game-gris-transforms-grief)
- **Undertale (True Pacifist):** penghalang (barrier) dihancurkan, lalu pemain berjalan ke permukaan. Begitu melewati gerbang, adegan permukaan dimulai: semua tokoh menonton matahari terbenam dari tebing gunung. Ini simbol "keluar dari kegelapan bawah tanah" — [Undertale Wiki: True Pacifist](https://undertale.wiki/w/True_Pacifist)
- **Cave Story (best ending):** pulau berhenti jatuh, dan Balrog, yang kini bebas dari kutukan, terbang membawa Quote dan Curly keluar. Credits diiringi ilustrasi statis dari adegan-adegan penting game — [Tropedia](https://tropedia.fandom.com/wiki/Cave_Story); [Cave Story Tribute Site: Ending Illustrations](https://www.cavestory.one/game-info/ending-illustrations.php)
- **Blasphemous (Ending A):** Penitent One menanggung dosa Cvstodia, sehingga Zaman Korupsi berakhir. Pemulihan dunia di sini berupa pengorbanan, bukan cahaya literal — [TV Tropes Characters](https://www.tvtropes.org/pmwiki/pmwiki.php/Characters/Blasphemous)

### Inferences
- Teknik murah yang paling sering muncul adalah **flash putih penuh layar → fade out → shot "sesudah"**, seperti di Ori. Untuk Runecrypt ini cocok: saat boss mati, Light2D global naik ke intensitas maksimum (flash), lalu ruangan makam yang tadinya gelap ditampilkan terang.
- Gris memperlihatkan bahwa **warna yang kembali** bisa dibuat dengan mengubah saturasi atau color grading secara bertahap. Di URP 2D, hal ini bisa dibuat dengan menaikkan Global Light2D serta mengubah warna dan intensitasnya lewat tween, tanpa aset baru.
- Undertale dan Cave Story memperlihatkan bahwa "keluar ke langit atau matahari" sudah cukup sebagai simbol pembebasan. Untuk Runecrypt (makam yang menelan cahaya), padanan murahnya adalah satu panel atau ruangan permukaan dengan langit fajar. Ini cocok dengan hook "cahaya kembali".
- (Belum diverifikasi, ingatan peneliti) Dalam Undertale, langit senja di permukaan adalah satu latar statis dengan sprite tokoh yang berbaris. Biaya art-nya kecil.

### Gaps
- Tidak ada sumber yang menyebut detail teknis (shader, palette swap) dari pemulihan warna di Gris atau Ori. Pemakaian palet atau color grading hanya inferensi.
- Halaman Celeste fandom dan TV Tropes Ori menolak diambil (402/403).
- Children of Morta: pencarian tidak menemukan sumber yang relevan.

## Bagaimana momen perpisahan mentor atau orang tua dan penyerahan item atau kekuatan dipentaskan dengan sedikit atau tanpa voice acting?

### Takeaway
Game-game ini memakai **gestur dan blocking sprite** (berbaring di samping, memeluk, berjalan pincang menghampiri, mengambil item dari tubuh), **teks pendek**, dan **satu narator** sebagai pengganti voice acting. Penyerahan item sering diperlihatkan sebagai objek fisik yang ditinggalkan di tanah, misalnya kunci atau relik, dan bisa sekaligus menjadi kait ke post-game.

### Cited Findings
- **Shovel Knight:** saat menara runtuh, Shield Knight menahan serangan terakhir, sedangkan Black Knight membawa Shovel Knight yang pingsan ke tempat aman, meninggalkannya di api unggun, lalu pergi. Setelah credits selesai, Shield Knight yang terluka berjalan pincang ke api unggun dan berbaring di samping Shovel Knight. Begitulah game berakhir — [TV Tropes](https://tvtropes.org/pmwiki/pmwiki.php/Videogame/ShovelKnight); [Wikipedia](https://www.wikipedia.com/wiki/Shovel_Knight); [Heroes Wiki](https://hero.fandom.com/wiki/Shovel_Knight)
- Sumber tidak sepakat apakah Shield Knight "berhasil lolos" (Wikipedia) atau "tertinggal lalu muncul di stinger" (TV Tropes). Keduanya sepakat bahwa ia muncul kembali setelah credits — [Wikipedia](https://www.wikipedia.com/wiki/Shovel_Knight); [TV Tropes](https://tvtropes.org/pmwiki/pmwiki.php/Videogame/ShovelKnight)
- **Death's Door:** sesaat setelah credits, cutscene singkat memperlihatkan Lord of Doors meninggalkan sebuah kunci saat ia diseret pergi. Kunci itu membuka gerbang menara lonceng, dan pemain dikembalikan ke kamp gagak dengan dunia dalam keadaan pasca-tamat — [SVG](https://svg.com/892864/deaths-door-heres-how-to-get-the-secret-ending); [Game Informer Afterwords](https://www.gameinformer.com/afterwords/2021/09/22/afterwords-deaths-door)
- Death's Door: pengembang (David Fenn) mengatakan cutscene pasca-credits sengaja dipakai sebagai petunjuk bahwa masih ada sesuatu di dunia, dan bahwa post-game yang sesuai lore membuatnya lebih menarik — [Game Informer Afterwords](https://www.gameinformer.com/afterwords/2021/09/22/afterwords-deaths-door)
- **Blasphemous:** di scene pasca-credits Ending A, Crisanta mengambil pedang Mea Culpa dari tubuh Penitent One yang sudah mati. Penyerahan senjata dilakukan tanpa dialog panjang — [Blasphemous Wiki: Crisanta](https://blasphemous.fandom.com/wiki/Crisanta_of_the_Wrapped_Agony)
- **Undertale:** Asriel mengembalikan semua SOUL dan meminta pemain meninggalkannya. Pemain *boleh memilih* untuk memeluknya sebelum ia pergi. Di permukaan, Asgore meminta pemain menjadi duta, lalu tokoh-tokoh pamit satu per satu lewat kotak teks — [Undertale Wiki](https://undertale.wiki/w/True_Pacifist)
- **Ori:** seluruh cerita dinarasikan oleh "suara Spirit Tree". Ini satu narator untuk seluruh game, termasuk ending — [Wikipedia](https://en.wikipedia.org/wiki/Ori_and_the_Blind_Forest)
- **Gris:** tanpa dialog. Perpisahan dengan sosok ibu disampaikan lewat lagu bersama yang mengusir kegelapan. Ada adegan tersembunyi yang mengungkap siapa patung itu, tapi sebagian besar pemain tidak akan menemukannya tanpa panduan — [The Artifice](https://the-artifice.com/?p=138955); [Medium: A Critique of GRIS](https://medium.com/@danielmayfair/a-critique-of-gris-3ad3b2600349)
- **Owlboy:** ending berupa "mimpi" yang menampilkan tokoh-tokoh dan menyebut orang tua Otus. Reviewer menilai ending ini ambigu: banyak tokoh tidak mendapat perpisahan yang layak dan penutupannya kurang tuntas. Ini contoh yang perlu dihindari — [Owlboy Wiki](https://owlboy.fandom.com/wiki/Owlboy); [GoombaStomp](https://goombastomp.com/owlboy/); [Steam diskusi](https://steamcommunity.com/app/115800/discussions/0/154642321538156985)
- **Hades:** true ending baru terbuka setelah 10 kali kabur dan 10 kali berbicara dengan Persephone. Persephone kembali ke takhtanya di Dunia Bawah. Ini rekonsiliasi keluarga, bukan dunia yang bercahaya — [Fextralife Hades Endings](https://hades.wiki.fextralife.com/Endings); [We Got This Covered](https://wegotthiscovered.com/?p=1694749)

### Inferences
- Untuk Runecrypt, **objek yang ditinggalkan** (gaya Death's Door: kunci di tanah) adalah cara termurah untuk menggambarkan "penyerahan kekuatan". Cukup satu sprite item yang jatuh dan berpendar, lalu karakter pemain memungutnya. Ini cocok dengan hook elemen: misalnya sang penjaga makam yang dibebaskan menyerahkan bara atau kristal terakhir.
- **Gestur sederhana dengan sprite** (Shovel Knight: berjalan pincang lalu berbaring berdampingan) menyampaikan emosi tanpa animasi wajah. Cukup sprite jalan yang diperlambat dan satu pose duduk atau berbaring.
- **Pilihan kecil yang interaktif** (pelukan di Undertale) memberi pemain rasa ikut terlibat dengan biaya rendah: satu prompt tombol saat cutscene.
- Pelajaran dari Owlboy: tutup dengan jelas. Di booth expo pemain hanya main sekali, jadi ending yang ambigu akan terasa "belum selesai".

### Gaps
- Tidak ditemukan sumber tentang cara teknis pementasan (jumlah frame, kecepatan teks) untuk adegan-adegan ini.
- Detail ending utama Death's Door (sebelum credits) tidak dijelaskan oleh sumber yang berhasil dibuka. Game Informer hanya membahas bagian pasca-credits.

## Berapa lama ending berjalan, dan bagaimana alurnya masuk ke credits atau layar skor?

### Takeaway
Sumber hampir tidak pernah menyebut durasi dalam menit. Yang terdokumentasi adalah **strukturnya**, dan pola yang berulang adalah: cutscene inti → credits (sering diselingi ilustrasi atau adegan) → **stinger pasca-credits** yang memberi penutupan emosional atau kait ke post-game → layar statistik atau kembali ke dunia.

### Cited Findings
- **Celeste:** Epilogue adalah chapter terpisah yang diputar *setelah* credits, berisi cutscene singkat ditambah layar akhir. Isinya makan pai stroberi bersama tokoh-tokoh lain, dan tampilan pai berubah sesuai jumlah stroberi yang dikumpulkan. Ambang jumlahnya berbeda antar-sumber — [Celeste Wiki: Epilogue](https://celestegame.fandom.com/wiki/Epilogue) (via cuplikan pencarian, halaman 402); bertentangan dengan [Gamers Decide](https://gamersdecide.com/articles/celeste-endings-guide-all-celeste-endings)
- **Undertale:** sebelum keluar, pemain bebas berjalan kembali melewati dunia bawah tanah dan berbicara dengan NPC. Credits menggulirkan nama-nama monster yang dikelompokkan per area, diselingi adegan animasi tokoh utama. Bagian akhirnya berupa segmen bullet-hell berisi nama pendukung Kickstarter. Wiki tidak menyebut durasi — [Undertale Wiki](https://undertale.wiki/w/True_Pacifist)
- **Cave Story:** credits ditemani 17 ilustrasi ending dari adegan-adegan game. Versi komersial menambah 3 ilustrasi khusus kalau tamat memakai Mimiga Mask — [Cave Story Tribute Site](https://www.cavestory.one/game-info/ending-illustrations.php)
- **Shovel Knight:** adegan penutup emosional (Shield Knight datang ke api unggun) sengaja ditaruh *setelah* credits — [Heroes Wiki](https://hero.fandom.com/wiki/Shovel_Knight)
- **Death's Door:** cutscene pasca-credits mengarah ke post-game. Pemain respawn di kamp, bukan sebelum boss — [Game Informer](https://www.gameinformer.com/afterwords/2021/09/22/afterwords-deaths-door)
- **Blasphemous:** adegan Crisanta mengambil Mea Culpa ada di pasca-credits — [Blasphemous Wiki](https://blasphemous.fandom.com/wiki/Crisanta_of_the_Wrapped_Agony)
- Cave Story: sebagian fan menilai best ending terasa antiklimaks dan terburu-buru — [Cave Story forum via pencarian](https://forum.cavestory.org/goto/post?id=357349)

### Inferences
- Untuk booth expo dengan antrean, struktur yang cocok untuk Runecrypt adalah **cutscene inti pendek → credits singkat (atau langsung ke layar skor) → stinger 5–10 detik**. Credits panjang ala Undertale tidak cocok untuk sesi expo.
- Variasi kecil berdasarkan performa (pai di Celeste, topeng di Cave Story) bisa ditiru dengan murah: satu panel atau teks ending berubah berdasarkan skor, kedalaman, atau jumlah relic. Ini nyambung dengan layar skor atau leaderboard yang sudah ada.
- (Belum diverifikasi, ingatan peneliti) Ending Ori dan Shovel Knight terasa berlangsung sekitar 1–3 menit sebelum credits. Angka ini tidak bersumber, jadi jangan dikutip di GDD.
- Cutscene sebaiknya bisa di-skip. Kritik "terburu-buru" untuk Cave Story menunjukkan bahwa ending terlalu pendek juga merugikan. Cari titik tengah: satu momen klimaks yang diberi napas (musik naik dan jeda), lalu potong.

### Gaps
- Tidak ditemukan sumber dengan durasi ending dalam menit atau detik untuk game mana pun. Mengukurnya butuh menonton video longplay, dan itu di luar jangkauan riset ini.
- Tidak ditemukan postmortem pengembang (selain kutipan Game Informer untuk Death's Door) yang membahas keputusan pacing ending.
- Apakah pemain bisa bergerak di adegan permukaan Undertale tidak disebut di wiki.

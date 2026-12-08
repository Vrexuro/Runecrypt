# Minimap dan peta penuh Runecrypt: kondisi sekarang, referensi, dan saran

Tanggal: 7 Des 2026. Cabang acuan: `feature/m4c-mini-boss` (PR Vrexuro/Runecrypt#6).
Mockup: `reports/img/minimap-mockup.png` (tiga arah, minimap dan peta penuh) dan `reports/img/minimap-mockup_B_zoom.png`. Script pembuatnya ada di `reports/img/minimap_mockup.py`, digambar di resolusi acuan HUD 480x270 lalu diperbesar.

## 1. Minimap yang ada sekarang

Sumber: `HudView.BuildMinimap` dan `OnRoomEntered` (`Assets/Runecrypt/Scripts/Game/UI/HudView.cs`), serta `MinimapModel` (`Core/Rooms/MinimapModel.cs`). Saya juga melihatnya lewat screenshot Play Mode di `M4_Lantai`, di ruang awal.

- **Posisi dan ukuran.** Kanan atas, sel 10x6 piksel acuan dengan jarak 1. Di layar 1080p, satu sel sekitar 40x24 px. Seluruh peta 7x7 lebarnya kurang dari 80 px acuan (sekitar 16% lebar layar). Di ruang awal hanya tampil bentuk plus kecil, sekitar 2% lebar layar.
- **Status.** Ada empat status: saat ini (emas), dikunjungi (ungu `#544280`), terlihat (ungu dengan alpha 35%), dan tersembunyi. Spec M4a §6.7 meminta garis putus-putus untuk ruang terlihat, tetapi kodenya memakai isian samar (sudah ditandai `shortcut` di kode).
- **Kontras terhadap lantai gelap `#07060B`.** Emas 13,5:1 (bagus). Ungu dikunjungi 2,4:1, dan ungu terlihat hanya 1,2:1, sehingga hampir tidak tampak, apalagi di ruang expo yang terang. Minimap juga tidak punya pelat latar, jadi selnya langsung menempel di atas permainan.
- **Ikon.** Belum ada ikon. Ruang harta dan boss ditandai bingkai 1 px emas atau merah, dan hanya setelah ruangnya terlihat. Ruang awal juga tidak bertanda.
- **Yang belum tampil.** (a) Ruangan yang sudah bersih tidak dibedakan dari yang sekadar dikunjungi, padahal "ruangan terang setelah bersih" adalah fitur khas Runecrypt. (b) Sambungan pintu tidak digambar. Pada lantai berbentuk pohon, tetangga grid memang selalu tersambung, tetapi tanpa garis sambung pemain sulit membaca jalur. (c) Tidak ada peta besar, karena spec M4a §6.9 memutuskan "selalu tampil, tanpa tombol". Permintaan ini mengubah keputusan itu.
- **Batasan data.** Ruang mini boss **tidak tetap di layout**. `FloorDirector.SwapToArenaIfMiniBossSlot` menentukannya saat pemain masuk ruang setelah 4 atau 9 ruang bersih. Akibatnya, ikon mini boss tidak bisa dipasang di peta sebelum ruangnya dimasuki.
- **Input bebas.** `RunecryptControls` belum memakai Tab, M, dan `<Gamepad>/select` (tombol View atau Back). Tombol `<Gamepad>/start` sudah dipakai untuk Restart (lihat risiko di §5).

## 2. Referensi dari 12 game 2D

Ada tiga tingkat keyakinan: **[sumber]** sudah dicek di web, **[ingatan]** berasal dari pengetahuan umum tentang game itu dan belum dicek ulang, sedangkan **[?]** berarti tidak ketemu atau tidak pasti.

| # | Game | Minimap saat main | Peta penuh | Keterbacaan / catatan |
|---|---|---|---|---|
| 1 | The Binding of Isaac: Rebirth/Repentance (roguelite ruangan) | Kanan atas, satu kotak per ruang di grid. Ruang tetangga tampil sebagai siluet sebelum dimasuki. Ikon harta, toko, dan boss muncul begitu ruangnya terlihat. Ruang saat ini menyala [ingatan] | Tab memperbesar peta di tempat dan menampilkan semua ikon. Komunitas menyebut Tab sebagai toggle sekaligus pengganti gaya tampilan, dan ada opsi transparansi peta. Game tidak dijeda [sumber: wiki Map, StrategyWiki, Steam] | Kontras tinggi dan ikon tebal. Ini model struktur Runecrypt, jadi tampilannya **tidak boleh disalin** |
| 2 | Enter the Gungeon (roguelite ruangan) | Kanan atas, siluet bentuk ruang yang sebenarnya, bukan kotak [ingatan] | Tahan Tab di PC, Select atau LT di gamepad, lalu muncul overlay peta [sumber: Steam, DefKey]. Peta penuh bisa dipakai untuk teleport antar-teleporter [ingatan]. Jeda saat terbuka [?] | Tahan-untuk-lihat membuat pemain cepat melirik lalu kembali bermain |
| 3 | Dead Cells (roguevania) | Kanan atas, bisa dimatikan [ingatan] | Peta bioma menampilkan semua area yang sudah dijelajahi, teleporter aktif, toko, dan ruang harta. Teleporter bisa dipakai untuk fast travel [sumber: wiki, Neoseeker]. Tombol dan jeda [?] | Ikon titik penting (POI) sebagai tujuan, bukan cuma bentuk ruang |
| 4 | Hollow Knight (metroidvania) | Tidak ada minimap [ingatan] | Tahan tombol peta: karakter berhenti dan membuka peta, sementara dunia tetap berjalan. Peta harus dibeli dari kartografer, lalu diperbarui di bangku. Posisi pemain hanya tampil kalau memakai charm kompas [ingatan] | Peta adalah bagian dari tema dan cerita, tetapi terlalu menghukum untuk pemain expo yang baru 5 menit |
| 5 | Super Metroid (metroidvania) | Kanan atas, potongan 5x3 kotak grid di sekitar pemain [ingatan] | Di layar jeda, berupa layar sendiri. Map Station mengungkap seluruh area [ingatan] | Grid kotak sederhana tetap terbaca di resolusi sangat rendah. Mirip batasan pixel art 16x16 |
| 6 | Axiom Verge (metroidvania) | Kanan atas, grid kotak kecil dengan pemain berkedip [ingatan] | Di menu jeda, dengan persentase penjelajahan [ingatan] | Kedipan posisi pemain efektif di sel yang kecil |
| 7 | Rogue Legacy 2 (roguelite) | Kanan atas, bentuk ruang dengan ikon peti dan rintangan [ingatan] | Tombol peta khusus membuka peta besar. Komunitas mengeluh minimap tidak bisa diatur [sumber: Reddit]. Jeda [?] | Banyak ikon membuat peta padat. Pelajarannya: batasi jumlah jenis ikon |
| 8 | Soul Knight (roguelite ruangan) | Kanan atas, kotak ruang disambung koridor. Warna ruang aktif, dikunjungi, dan belum dimasuki dibedakan. Ikon untuk pintu masuk, portal, boss, peti, dan ruang khusus. Label lantai "1-3" di bawahnya [sumber: Fandom HUD, laporan Soul Knight] | Ketuk minimap di mobile untuk membesarkannya [ingatan] | Garis koridor membuat jalur langsung terbaca. Ini dasar ide sambungan pintu di arah B |
| 9 | Hyper Light Drifter (action) | Tidak ada minimap [ingatan] | Peta di menu jeda dengan penanda tujuan [ingatan] | Fokus ke layar tengah, tetapi pemain sering tersesat. Ini kritik yang umum |
| 10 | Animal Well (metroidvania) | Tidak ada minimap [ingatan] | Peta didapat sebagai item. Layar penuh, dan pemain bisa memberi stempel tanda sendiri [ingatan] | Peta sebagai hadiah. Menarik, tetapi tidak cocok untuk sesi expo |
| 11 | Moonlighter (roguelite dungeon ruangan) | [?] | Peta dungeon bisa langsung terungkap penuh lewat item atau peta dari pedagang [sumber: panduan dtgre 2018] | Mengungkap peta adalah hadiah. Bisa jadi ide relic di masa depan |
| 12 | Terraria (2D sandbox) | Kanan atas, bingkai bisa diganti [sumber: wiki Minimap frames] | Toggle peta layar penuh dengan ping [sumber: wiki Minimap, Map Ping]. Game tidak dijeda [ingatan] | Bingkai tebal memisahkan peta dari dunia di belakangnya |

**Pola yang muncul.**
1. Hampir semua roguelite ruangan menaruh minimap di **kanan atas** dengan **satu kotak per ruang**. Runecrypt sudah benar di bagian ini.
2. Ruang yang **terlihat tapi belum dimasuki** paling sering digambar sebagai siluet atau garis, bukan isian samar.
3. Peta penuh di roguelite aksi biasanya **tahan tombol, overlay, tanpa jeda** (Isaac, Gungeon, Hollow Knight). Metroidvania lebih sering memakai **layar jeda tersendiri** (Super Metroid, Axiom Verge, HLD).
4. Yang paling membantu pemain baru adalah **ikon tujuan** (boss, harta, teleporter), bukan detail bentuk ruang.
5. **Pelat atau bingkai** di belakang minimap (Terraria, Soul Knight) menjaga keterbacaan di atas adegan apa pun.

## 3. Tiga arah saran

Ketiganya memakai `MinimapModel` yang sudah ada dan tetap uGUI di `HudView`, tanpa paket baru.

**A. Rapikan gaya Isaac.** Ukuran dan tata letak minimap tetap, ditambah pelat gelap berbingkai. Ruang terlihat digambar dengan garis putus-putus ungu terang (kontras 5,4:1, sesuai spec M4a). Ikon peti dan tengkorak 5x5 ditambahkan. Peta penuh muncul saat **Tab atau View ditahan**: minimap yang sama diperbesar sekitar 2,6x di tengah layar, latar digelapkan 55%, dan game tetap berjalan.

**B. Peta Lentera (rekomendasi).** Minimap memakai bahasa cahaya game ini:
- Ruang **bersih** berwarna amber terang (6,4:1), sama dengan ruangan yang menyala setelah bersih.
- Ruang yang **dikunjungi tapi belum bersih** gelap dengan bingkai bara.
- Ruang **terlihat** hanya berupa garis ungu terang.
- Ruang **saat ini** berbingkai emas dengan api kecil 3x3 yang berkedip sebagai posisi pemain.
- **Sambungan pintu** digambar sebagai garis 2 px. Garisnya amber kalau kedua ruang sudah bersih.
- **Segel boss** tampil redup sejak awal sebagai tujuan, dengan ikon tengkorak bergaris putus-putus merah. Ini sesuai Gerbang Segel yang terkunci sampai 10 ruang bersih.
- Ikon peti untuk ruang harta.
- Semuanya di atas pelat gelap berbingkai.

Peta penuh muncul saat **Tab atau View ditahan**: overlay di tengah sekitar 2,7x dengan pelat sendiri, latar digelapkan 70%, dan satu baris info "Ruang n/10" dengan petunjuk "lepas untuk menutup". Legenda tidak diperlukan karena warnanya mengikuti aturan cahaya yang sudah dilihat pemain di dunia.

**C. Peta di layar jeda.** Minimap seperti arah A. Peta penuh menjadi **layar jeda sendiri** dengan toggle M atau View, panel legenda, dan judul "JEDA · PETA MAKAM". Gaya sel bisa memakai A atau B.

| Kriteria | A. Rapikan gaya Isaac | **B. Peta Lentera** | C. Peta di layar jeda |
|---|---|---|---|
| Terbaca di expo yang terang | Baik. Pelat dan garis 5,4:1 memperbaiki masalah utama | **Paling baik.** Amber 6,4:1 dan emas 13,5:1 di atas pelat, sambungan pintu memperjelas jalur | Peta penuh paling jelas karena besar dan diam. Minimapnya sama dengan A |
| Cocok dengan tema gelap | Netral, terasa seperti "peta Isaac berwarna ungu" | **Kuat.** Peta ikut menyala saat ruang bersih, jadi peta sendiri menceritakan "cahaya merebut kembali makam" | Netral. Layar jeda memutus ketegangan |
| Pixel art 16x16 | Ikon 5x5, mudah | Ikon 5x5 dan api 3x3, semua digambar di script, jadi tetap konsisten | Butuh panel dan tata letak teks yang rapi di 480x270 |
| Input (Input System) | 1 action `Map` (Tab, `<Gamepad>/select`), tahan | Sama dengan A | Toggle, ditambah interaksi dengan `GamePause`, hit-stop, dan Restart. Lebih banyak kasus tepi |
| Biaya kerja 1 orang | **±0,5–1 hari** | **±1,5–2 hari** (event ruang bersih dari `FloorDirector`, status `Cleared` di `MinimapModel` dan tesnya, ikon, overlay) | ±3–4 hari (layar jeda, legenda, navigasi gamepad, tes jeda) |
| Risiko | Kecil. Tampilannya paling dekat ke Isaac, jadi perlu ikon dan warna sendiri | Kecil. Satu event baru di `FloorDirector` | Sedang. Jeda bertabrakan dengan sistem jeda yang sudah ada (layar Tumbang, hit-stop) |

**Rekomendasi: B, Peta Lentera.** Alasannya:
1. Hanya arah ini yang menjadikan minimap bagian dari hook Runecrypt (cahaya adalah aturan main). Penguji di expo langsung melihat kemajuannya sebagai peta yang makin terang.
2. Arah ini memperbaiki masalah keterbacaan yang terukur (1,2:1 dan 2,4:1 menjadi 5,4–13,5:1) dengan pelat yang tahan terhadap latar apa pun.
3. Peta penuh dengan tombol tahan tanpa jeda adalah pola roguelite aksi yang paling umum. Biayanya juga jauh di bawah C, sehingga cocok dengan waktu 1 orang menjelang expo.
4. Konsepnya cocok untuk penilaian CPMK 2 (input dan kondisional) tanpa fitur baru yang besar.

## 4. Pertanyaan untuk tahap brainstorming

- Jeda saat peta ditahan: **tidak dijeda** (saran saya, supaya peta tidak dipakai untuk "membekukan" pertarungan), atau dijeda (lebih ramah pemula)?
- Segel boss tampil sejak awal (saran saya) atau baru setelah terlihat (seperti sekarang)?
- Ikon mini boss: karena slotnya dinamis, cukup ditandai setelah arena dimasuki? Atau diberi tanda pada label "Ruang 4/10", misalnya "ruang berikutnya terasa berat"?
- Ukuran minimap: tetap seperti sekarang (sekitar 84 px acuan) atau sedikit diperbesar?

## 5. Temuan di luar scope

- **Restart memakai `<Gamepad>/start` dengan sekali tekan.** Tombol View, yang diusulkan untuk peta, letaknya bersebelahan dengan Start di stik Xbox. Di stasiun monitor expo, salah tekan bisa me-restart run pengunjung. Saran: Restart dibuat tahan 1 detik atau dipindah ke menu. Ini perlu dibahas terpisah.

## Sumber

- [Binding of Isaac wiki: Map](https://bindingofisaacrebirth.wiki.gg/wiki/Map), [StrategyWiki: Repentance Controls](https://strategywiki.org/wiki/The_Binding_of_Isaac:_Repentance/Controls), [Steam: diskusi Tab map](https://steamcommunity.com/app/250900/discussions/0/613940477998353064)
- [Steam: Enter the Gungeon controls](https://steamcommunity.com/app/311690/discussions/0/364042262878553313/), [DefKey: Enter the Gungeon](https://defkey.com/enter-the-gungeon-shortcuts)
- [Dead Cells wiki: Pickups](https://deadcells.wiki.gg/wiki/Pickups), [Neoseeker: Mini-Map and Points of Interest](https://www.neoseeker.com/dead-cells/Basics/Mini-Map_and_Points_of_Interest)
- [Reddit r/RogueLegacy2: minimap](https://axebps-redlib.hf.space/r/RogueLegacy2/comments/1fy2107/help_please)
- [Soul Knight Fandom: HUD](https://soul-knight.fandom.com/wiki/HUD) (lewat `reports/Analisis Soul Knight dan Prequel.md`)
- [dtgre: Moonlighter map](https://www.dtgre.com/2018/05/find-secret-rooms-and-dungeon-locations.html)
- [Terraria wiki: Minimap](https://terraria.wiki.gg/wiki/Minimap), [Minimap frames](https://terraria.wiki.gg/wiki/Minimap_frames), [Map Ping](https://terraria.wiki.gg/wiki/Map_Ping)

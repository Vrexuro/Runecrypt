# Ruangan terang setelah bersih: referensi game 2D

Disusun 3 Des 2026 untuk permintaan user: setelah semua gelombang di satu ruangan selesai, ruangan menjadi terang, tidak seketika, dan punya alasan cerita (lore). Sumber utamanya wiki dan panduan komunitas, jadi angka dan detail kecil bisa berbeda antarversi game.

## Yang sudah ada di Runecrypt
- Lore (GDD §2.2): Sang Pemadam memakan cahaya, **obor padam satu per satu**, para penjaga api bangkit sebagai Tulang. Di akhir lantai 1 **tungku makam menyala lagi**.
- Dinding sudah punya overlay **obor padam** dan **relung berisi tengkorak** (kit makam M2.5). Lantai punya varian **rune pudar**. Anglo menyala oleh api dan menerangi 2,5 tile.
- Saat ini ruangan bersih hanya membuka pintu (`FloorDirector.RoomCleared`). Global Light tetap redup. `RoomFlash` (Ledakan Cahaya) sudah bisa menaikkan Global Light lalu memudarkannya.

## Referensi (10 game 2D + 1 pembanding)
| Game | Apa yang terjadi | Pelajaran untuk Runecrypt |
|---|---|---|
| Ori and the Will of the Wisps | Mouldwood Depths gelap mematikan sampai Mora dikalahkan. Wisp yang dibebaskan lalu menerangi seluruh area, dan kegelapan terangkat ([gamerwalkthroughs](https://gamerwalkthroughs.com/ori-and-the-will-of-the-wisps/mouldwood-depths/), [TV Tropes](https://tvtropes.org/pmwiki/pmwiki.php/VideoGame/OriAndTheWIllOfTheWisps)) | Cahaya kembali **karena sesuatu dibebaskan**, bukan karena tombol. Paling dekat dengan "penjaga yang jatuh" di Runecrypt. |
| Hollow Knight | Lampu mercusuar di Abyss harus dinyalakan dengan tuas di puncak menara setelah melewati musuh; baru setelah itu danau gelap bisa diseberangi ([holdtoreset](https://holdtoreset.com/hollow-knight-guide/6/), [gamerwalkthroughs](https://gamerwalkthroughs.com/hollow-knight/the-abyss/)) | Satu sumber cahaya besar menyala dan menerangi ruangan dari satu titik. |
| Spelunky 2 | Di level gelap, obor dinding di latar tidak menyala dan harus disulut dengan api; menyulutnya kadang memberi sedikit emas ([Spelunky Wiki](https://spelunky.fandom.com/wiki/File:Torch_S2.png)) | Obor dinding yang padam bisa menjadi "lampu" ruangan; cocok dengan overlay obor padam yang sudah ada. |
| Kingdom Two Crowns | Malam diisi serangan Greed; fajar datang dan lonceng pagi berbunyi, tetapi lonceng tidak berbunyi selama masih ada Greed ([Kingdom wiki: Dawn](https://kingdomthegame.fandom.com/wiki/Dawn)) | Pola "terang hanya setelah musuh benar-benar habis", dengan isyarat suara yang jelas. |
| Gris | Setiap bab yang selesai mengembalikan satu warna ke dunia yang tadinya kelabu ([Giant Bomb](https://www.giantbomb.com/profile/mento/blog/indie-game-of-the-week-204-gris/252070/), [TV Tropes](https://tvtropes.org/pmwiki/pmwiki.php/VideoGame/GRIS)) | Pemulihan bertahap terasa sebagai kemajuan cerita, bukan sekadar efek. |
| Child of Light | Ratu Malam mencuri matahari, bulan, dan bintang; tokoh utama harus mengembalikan cahaya Lemuria ([Wikipedia](https://en.wikipedia.org/wiki/Child_of_Light)) | Premis "cahaya dicuri, dikembalikan sedikit demi sedikit" sejalan dengan Sang Pemadam. |
| Hyper Light Drifter | Setelah boss area kalah, pilar di dekatnya bisa diaktifkan dan naik dari tanah; pintu pusat menyalakan penanda untuk area yang selesai ([wiki](https://hyperlightdrifter.fandom.com/wiki/File:HLD_East.png), Reddit FAQ) | Tanda selesai yang monumental dan terlihat di peta/pintu. |
| Darkest Dungeon | Tingkat cahaya obor 0–100 memengaruhi stres dan kekuatan musuh; cahaya rendah memberi jarahan lebih baik ([gamepressure](https://www.gamepressure.com/darkestdungeon/light-level-and-its-influence/z28424)) | Cahaya sebagai aturan main yang dirasakan, bukan hanya visual. |
| Blasphemous 2 | Membayar upeti menyalakan lampu baru dan meningkatkan Prie Dieu ([indiegameculture](https://indiegameculture.com/guides/blasphemous-2-cobijada-locations)) | Lampu yang menyala sebagai tanda kemajuan yang tersimpan. |
| Enter the Gungeon | Ruang tempur mengunci pintu sampai musuh habis; saat bersih, pintu terbuka dan kadang muncul peti hadiah ([wiki Chests](https://enterthegungeon.wiki.gg/wiki/Chests), [Edgar-Unity](https://ondrejnepozitek.github.io/Edgar-Unity/docs/examples/enter-the-gungeon)) | Irama "ruangan bersih" standar genre ini; momen terang Runecrypt bisa menumpang di detik yang sama dengan pintu terbuka. |
| *Pembanding 2.5D:* Curse of the Dead Gods | Obor pemain menyulut anglo di ruangan; di gelap pemain menerima damage lebih besar dan jebakan tak terlihat ([Prima Games](https://primagames.com/gaming/curse-of-the-dead-gods-corruption-curses-guide)) | Paling mirip Runecrypt secara mekanik (anglo, gelap berbahaya). |

## Pola yang muncul
1. **Cahaya kembali karena sebab di dunia game** (wisp dibebaskan, mercusuar dinyalakan, warna dipulihkan), bukan layar yang tiba-tiba terang.
2. **Bertahap dan berurutan**: satu sumber dulu, lalu menyebar (Ori, Gris, Hollow Knight).
3. **Hanya setelah musuh benar-benar habis**, dengan isyarat suara (Kingdom: lonceng; Gungeon: pintu).
4. **Sumber cahayanya terlihat** di ruangan (obor dinding Spelunky, pilar HLD, lampu Blasphemous), jadi pemain tahu dari mana terangnya.

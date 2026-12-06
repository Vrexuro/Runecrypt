# Arena mini boss dan aturan celah 3 petak (desain singkat)

Tanggal: 6 Des 2026. Status: disetujui user 6 Des 2026, diimplementasikan (rencana `Docs/plans/2026-12-06-arena-mini-boss.md`). Cabang: `feature/m4c-mini-boss`.

## Maksud
Mini boss berbadan besar (Ossuarium berjari-jari 1,1, jadi lebarnya sekitar 2,2 petak) sering tersangkut di antara makam, pilar, dan tembok. Penyebabnya, mini boss muncul di ruang musuh biasa yang kebetulan menjadi ruang bersih ke-5 atau ke-10, padahal celah di layout biasa hanya 1–2 petak. Permintaan user (6 Des 2026): ruang mini boss dan ruang boss harus punya jarak antar objek yang lebih lebar.

## Sasaran
- Pertarungan mini boss selalu berlangsung di arena dengan celah minimal **3 petak**, diukur antar objek dan dari objek ke tembok.
- Aturan yang sama dipakai di ruang boss (`khusus_boss`, sekarang celah terkecilnya 2 petak).
- Aturan dicek otomatis oleh test, supaya arena baru yang dibuat nanti tidak melanggarnya.

## Bukan sasaran
- Layout ruang musuh biasa tidak diubah, supaya tetap rapat dan menegangkan.
- AI gerak boss tidak diubah.

## Pendekatan
- **A. Arena khusus (dipilih user).** Ruang yang akan menjadi ruang mini boss diganti isinya dengan salah satu layout arena saat pemain masuk.
  - Ruang biasa tetap seperti sekarang.
  - Perlu kode kecil untuk mencetak ulang ruangan.
- B. Lebarkan semua 11 layout. Tanpa kode, tetapi ruang biasa jadi kosong dan mudah.
- C. Menghapus otomatis objek yang terlalu rapat. Ditolak karena hasilnya bisa merusak desain ruangan.

## Cara kerja (keputusan)
- **Kapan ditukar.** Saat pemain tiba di ruang musuh yang belum bersih dan `FloorProgress.PlanNext().MiniBossSlot` bernilai benar, ruang itu dicetak ulang memakai layout arena:
  - sisi pintu yang terbuka tetap sama;
  - obor, bara, dan lampu ruangan dipasang ulang.
- **Pemilihan arena.** Arena dipilih acak dari stream RNG sendiri bernama `arena`, sehingga stream lain tidak bergeser. Dengan seed yang sama, arenanya juga sama. Arena tidak dicerminkan.
- **Jenis data.** Arena adalah `RoomLayoutDefinition` dengan jenis baru `RoomKind.Arena`. Dengan begitu tidak ikut kantong layout ruang musuh biasa. Menambah arena cukup dengan file teks dan aset baru, tanpa kode baru.
- **Aturan celah.** Objek penghalang yang bersentuhan (8 arah) dihitung sebagai satu gugus. Tembok dan pintu dihitung sebagai satu gugus cincin. Jarak Chebyshev antar dua gugus dikurangi 1 harus ≥ 3. Lantai, titik spawn, dan genangan es tidak dihitung sebagai penghalang.
- **Unsur yang tetap ada di setiap arena:**
  - Anglo (A), karena Pemungut memadamkan anglo dan pemain butuh cahaya;
  - titik spawn (S) untuk gelombang pengawal;
  - di salah satu arena, sumber elemen (tiang petir T, genangan es ~) supaya reaksi tetap bisa dipicu.

## Arena (semua lolos celah ≥ 3 dan aturan kepadatan penghalang 8–15%)

Revisi saat implementasi: versi awal terlalu kosong untuk aturan kepadatan penghalang yang sudah ada (`RoomRules`, 8–15% tile penutup), jadi setiap arena kini punya 36 tile penutup (8,6%). Lingkar Petir diganti Galeri Petir dengan 2 tiang petir.

**Pelataran Anglo** (enam blok pilar, dua anglo):
```
##############DD##############
#............................#
#..S......................S..#
#............................#
#....PP.......PP.......PP....#
#....PP.......PP.......PP....#
#....PP.......PP.......PP....#
D............................D
D.......S.A........A.S.......D
D............................D
#....PP.......PP.......PP....#
#....PP.......PP.......PP....#
#....PP.......PP.......PP....#
#............................#
#..S......................S..#
#............................#
##############DD##############
```

**Galeri Petir** (dua baris nisan, dua tiang petir, genangan es untuk reaksi):
```
##############DD##############
#............................#
#..S......................S..#
#............................#
#...nnnnnnnnn....nnnnnnnnn...#
#............................#
#..........~~....~~..........#
D............................D
D....T..S.....A.....S...T....D
D............................D
#..........~~....~~..........#
#............................#
#...nnnnnnnnn....nnnnnnnnn...#
#............................#
#..S......................S..#
#............................#
##############DD##############
```

**Makam Tengah** (blok sarkofagus di tengah, nisan di sudut):
```
##############DD##############
#............................#
#..S......................S..#
#............................#
#...nnn.......A........nnn...#
#...nnn................nnn...#
#............................#
D............................D
D.......S....XxXx...S........D
D............XxXx............D
#............XxXx............#
#...nnn................nnn...#
#...nnn................nnn...#
#............................#
#..S......................S..#
#............................#
##############DD##############
```

**Ruang boss, versi baru** (blok pilar digeser satu petak ke dalam; sebelumnya celah ke tembok 2 petak):
```
##############DD##############
#............................#
#..S......................S..#
#............................#
#....PPP..............PPP....#
#....PPP..............PPP....#
#....PPP..............PPP....#
D............................D
D.......S..S......S..S.......D
D............................D
#....PPP..............PPP....#
#....PPP..............PPP....#
#....PPP..............PPP....#
#............................#
#..S......................S..#
#............................#
##############DD##############
```

## Diserahkan ke pembangun
- Cara mencetak ulang ruangan memakai `RoomStamper` dan `RoomIllumination` yang sudah ada.
- Menu debug "Ke Ruang Mini Boss 5/10" tetap mengarah ke arena.
- Test EditMode:
  - aturan celah untuk semua arena dan `khusus_boss`;
  - test Play Mode bahwa ruang slot mini boss memakai layout arena.
- GDD: aturan celah 3 petak dicatat di bagian level dan ruang boss.

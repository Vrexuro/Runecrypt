# Efek Skill dan Pool Baru (M3s2): desain

> Status: draf untuk disetujui user (27 Nov 2026). Sudah melalui builder check: pose casting dan filter prop menjadi keputusan Claude (§5.3, §5.4); perilaku Naga tanpa sasaran terang dijawab user. Lanjutan M3s Skill Senjata (`2026-11-26-skill-senjata-design.md`), dikerjakan **sebelum M3b**. Mockup acuan ada di `.superpowers/brainstorm/769-1795786400/content/` (`efek-detail.html`, `cakram-naga.html`, `naga-v2.html`); file ini git-ignored, jadi angka dan urutan fase yang mengikat ada di dokumen ini.

## 1. Maksud dan alasan
Setelah M3s, user menilai efek semua skill masih tipis: "jangan cuma heboh, tapi juga keren". Acuannya Soul Knight (original dan Prequel), ditambah referensi lain hasil riset (Hades, Wizard of Legend, prinsip *game feel*).

Yang membuat efek terasa keren, dan berlaku untuk semua skill di dokumen ini, adalah urutan yang jelas: **tanda singkat → aksi tebal → kena → sisa yang memudar.** Banyaknya partikel bukan ukurannya.

Selama brainstorming, user juga mengganti dua skill yang terasa kurang bagus. Semburan Api diganti Cakram Bara, dan Lentera Terbang diganti Bintang Runtuh. Naga Timur ditambahkan sebagai skill ke-5.

## 2. Keputusan user
- Efek harus **keren, bukan sekadar heboh**. Gaya dasarnya B "Tajam": tanda, aksi cepat, kena, sisa.
- Referensi gayanya Soul Knight dan Soul Knight Prequel, boleh ditambah game lain. **Gambar, bentuk, dan nama tetap orisinal.**
- **Busur Arang:** saat tombol ditahan, panah api muncul di depan pemain dan arahnya mengikuti bidikan bola api.
- **Animasi casting:** skill yang memanggil sesuatu punya animasi casting, seperti yang dulu diminta user untuk Lentera.
- **Tambahan bertanda ★ disetujui:** Tembakan Sempurna, panah yang menancap menjadi Bara, dan Bara di akhir skill (sekarang dipakai Bintang Runtuh, §5.4).
- **Pool skill menjadi 5:**

  | Skill | Rarity |
  |---|---|
  | Cakram Bara | Common |
  | Sabit Bara | Common |
  | Busur Arang | Rare |
  | Bintang Runtuh | Rare |
  | Naga Timur | Epic |

  Semburan Api dan Lentera Terbang **dihapus**. Kelima skill adalah skill terpisah di pool, bukan satu skill gabungan.
- **Naga** memakai bentuk **Naga Timur**: kepala besar, rahang terbuka, tanduk, kumis, empat kaki bercakar, duri api di punggung, jumbai di ekor. Bentuk ini menggantikan versi "cacing".
- **Naga memilih sasaran:** musuh terang lebih dulu. Kalau tidak ada yang terang, naga **mengejar musuh terdekat walaupun gelap** (jawaban user atas builder check, 27 Nov).
- **Naga Timur dikerjakan paling akhir.** Kalau gagal (tidak terbaca atau waktu habis), naga dibuang dari pool dan Bintang Runtuh tetap ada.
- **Kobaran** ikut diperbarui efeknya, tetapi tetap skill bawaan, bukan isi pool.
- **Cara membangun:** pendekatan **A** (§4).

## 3. Tujuan, bukan tujuan, anti-tujuan
- **Tujuan:**
  - Kelima skill dan Kobaran terasa keren dan berbeda satu sama lain.
  - Setiap skill terbaca dalam satu kali pakai oleh pengunjung expo.
  - Menambah skill baru tetap cukup lewat data dan prefab (prinsip arsitektur CLAUDE.md).
- **Bukan tujuan:**
  - upgrade atau penggabungan skill;
  - skill berelemen lain;
  - HUD berikon (M5);
  - peti atau ruang harta sebagai sumber skill (M4);
  - mode kualitas rendah (keputusan user 17 Nov).
- **Anti-tujuan:**
  - efek yang menutupi mata merah musuh (order 10) atau serpih es (order 9);
  - efek yang membuat layar ramai tanpa titik fokus (gaya "A. Heboh" yang ditolak);
  - delay input yang terasa lambat pada skill bertahan (Sabit, Kobaran).

## 4. Pendekatan yang dipertimbangkan
| | Pendekatan | Untung | Rugi |
|---|---|---|---|
| **A (dipilih)** | Sprite codeart2d untuk bentuk tetap, ParticleSystem buatan builder untuk partikel, dan script kecil per skill untuk perilaku | Sama dengan pipeline yang ada (`M1JuiceBuilder`, `M3sSkillBuilder`); mockup bisa diterjemahkan hampir satu banding satu; efek dinamis (busur mengikuti bidikan, ruas naga) mudah dibuat | Partikel Unity tidak setajam mockup, jadi ukuran dan filternya perlu disetel |
| B | Hampir semua efek berupa flipbook codeart2d | Paling konsisten pixel art | Jumlah frame sangat banyak; efek yang ukurannya berubah atau mengikuti bidikan jadi kaku; terlalu berat untuk 1 orang |
| C | VFX Graph / Shader Graph | Efek kaya | Butuh paket baru (izin user); dukungan 2D URP terbatas; tidak tajam seperti pixel |

## 5. Desain

### 5.1 Bahasa efek bersama
Bagian-bagian ini dipakai ulang oleh semua skill:
- **Kena:**
  - musuh berkedip putih (`HitFlash` sudah ada);
  - hit-stop dan guncangan dari `FeedbackProfile` per skill;
  - percikan bergaris searah serangan;
  - 2–4 bara yang jatuh karena gravitasi;
  - angka damage (`DamageNumbers` sudah ada).
- **Terbakar:** musuh yang terbakar mendapat ikon api kecil 3 frame di atas kepala, yang menyala bersama `burnLight` yang sudah ada. Bara menetes dari tubuhnya.
- **Palet api** (sama dengan mockup):
  - inti `#FFFFFF`/`#FFF3B0`;
  - kuning `#FFD060`;
  - jingga `#FF9A3C`/`#FF5A1F`;
  - merah tua `#B8301A`/`#5A1612`;
  - asap `#4A4048`→`#2A2428`.
- **Cahaya visual dan cahaya aturan:**
  - Kilatan dan cahaya efek memakai `FlareFade` atau Light2D **tanpa** `LightSourceBehaviour` (LSB).
  - Hanya **Bara**, anak panah Busur, dan cahaya Kobaran yang memakai LSB.
  - Prinsip lama tetap berlaku: cahaya skill tidak menyingkap sasarannya sendiri.

### 5.2 Aturan keterbacaan (revisi M2.6 §5.4)
| Lapisan | Durasi | Sorting order | Contoh |
|---|---|---|---|
| Kilatan | ≤ 0,2 dtk, tanpa bayangan, tanpa LSB | ≤ 5 | flash dampak, kilat penuh busur |
| Aksi (sapuan, cincin, gelombang kejut, semburan percikan) | ≤ 0,4 dtk; `startLifetime` partikel ≤ 0,4 | ≤ 5 | tebasan Sabit, cincin Kobaran |
| Objek hidup (punya umur sendiri) | sesuai skill | ≤ 5 | cakram, naga, meteor, anak panah |
| **Sisa di lantai** *(baru)* | boleh > 0,4 dtk (≤ 3 dtk) | ≤ 1, warna gelap atau redup | kawah, bekas hangus, Bara, panah tertancap |

Mata musuh (10) dan serpih es (9) tetap di atas semuanya. Partikel asap dan bara yang hidup lebih dari 0,4 dtk dianggap sisa, jadi harus berada di order ≤ 1. Tes `SkillAssetTests.SkillEffects_ReadabilityRules` disesuaikan dengan tabel ini.

### 5.3 Perubahan infrastruktur skill
- **`SkillCast.Target` (Vector2) baru:** titik bidik di dunia.
  - Mouse: posisi kursor di dunia.
  - Stik atau panah: `Origin + Aim * 4,5 tile`.
  - Dipakai oleh Bintang Runtuh. Diisi oleh `PlayerController` untuk semua skill, jadi skill baru tetap tidak mengubah `PlayerController`.
- **`SkillEffect.Hold(in SkillCast)` baru (virtual, kosong secara default):** dipanggil setiap frame selama skill bertipe `IsHeld` ditahan, dengan `Aim` dan `HeldSeconds` terbaru. Busur Arang memakainya supaya busur mengikuti bidikan.
- **`SkillEffect.CastDelay` (float, default 0) baru:** jeda antara tombol ditekan dan serangan pertama yang menimbulkan damage. Selama jeda, pemain tetap bisa bergerak. Cooldown mulai saat tombol ditekan (atau dilepas, untuk skill yang ditahan), sama seperti M3s.
- **`PlayerPose` baru: pose pemain untuk casting** *(keputusan Claude; dijawab dari builder check)*
  - **Tanpa frame sprite pemain baru.** Komponen kecil di pemain menyediakan tiga hal:
    - offset visual sprite (px), untuk ancang-ancang dan tolakan;
    - skala *squash* (memampat);
    - **titik tangan menyala**, yaitu anak sprite kecil 2×2 dengan glow yang bisa dipindah ke "depan" (dekat sisi bidik) atau "terangkat" (di atas kepala).
  - "Tangan terangkat", "lengan ditarik", "pemain memampat", "tersentak", dan "terdorong mundur" di §5.4–5.5 semuanya diwujudkan lewat tiga hal itu, dan kembali ke netral dengan sendirinya.
  - `SkillEffect` menggerakkannya lewat `SkillCast.Caster`, jadi `PlayerController` cukup diubah sekali.
  - Sprite pemain dari pipeline Pillow tidak disentuh.
- **`EmberPatch` (Bara) baru:** prefab bersama berupa sumber cahaya aturan kecil di lantai.
  - LSB radius **1,5 tile**, umur diatur pemanggil (2–2,5 dtk).
  - Berkedip, meneteskan bara naik, dan meredup lalu hilang.
  - Musuh di dalam radiusnya Tersingkap (+25%, bisa dikejar homing dan Naga).
  - Sisa di lantai: order ≤ 1, dan cahayanya dihitung lewat LSB.

### 5.4 Kelima skill *(angka keputusan Claude dari mockup, disetel saat playtest; semua angka berupa field data)*
Semua hit memberi `HitInfo` Api dan Terbakar dengan stat Terbakar pemain, persis seperti M3s. Karena itu reaksi (Uap) dan penyalaan Anglo tetap berlaku.

**Siapa yang bisa kena** *(keputusan Claude; dijawab dari builder check)*: semua skill memakai filter `IDamageable` yang sama dengan `SkillHits`, yaitu semua yang bisa dipukul kecuali pemain. Jadi **Anglo menyala dan Guci pecah** kalau terkena:
- Cakram, saat pergi maupun kembali;
- tebasan Sabit;
- anak panah Busur;
- hantaman Bintang Runtuh, dalam radius 2 tile.

"Tidak melukai pemain" di Bintang berarti tidak ada *friendly fire*, bukan "hanya musuh". Pengecualiannya **Naga Timur**: ia hanya menggigit musuh yang menjadi sasarannya (§5.4 Naga), karena sasarannya dipilih menurut aturan cahaya.

#### Cakram Bara — Common, cooldown 3 dtk (menggantikan Semburan Api)
1. **Lempar (`CastDelay` 0,1 dtk):** lengan ditarik ke belakang (pergeseran sprite 2 px), tangan menyala, dan cakram kecil terbentuk lalu mulai berputar.
2. **Pergi:** meluncur ke arah bidik sejauh **6 tile** dalam 0,45 dtk dengan *ease-out*, sedikit melengkung ke samping (±0,25 tile).
   - Berputar 26 rad/dtk dengan tiga mata pisau dan bayangan gerak.
   - Percikan terlempar menyinggung dari ujung pisau, dan meninggalkan jejak bara.
   - Kalau menabrak dinding, cakram langsung masuk tahap puncak.
3. **Puncak:** tertahan 0,12 dtk sambil memercik.
4. **Kembali:** kecepatan naik sampai 20 tile/dtk dengan percepatan 56 tile/dtk², menuju tangan pemain (posisi saat ini). Pada tahap ini cakram **menembus dinding**.
5. **Tangkap:** terjadi dalam jarak 0,3 tile. Tangan berkilat, muncul cincin kecil dan letupan bara, dan pemain tersentak 1,5 px.
6. **Batas umur:** 2,5 dtk. Kalau habis, misalnya pemain lari jauh, cakram pecah menjadi bara di tempat.

- **Damage:** **4** per lintasan, setiap musuh paling banyak kena sekali saat pergi dan sekali saat kembali. Knockback ringan searah gerak cakram. Hit-stop 0,035 dtk.
- **Cahaya:** visual saja (Light2D tanpa LSB).

#### Sabit Bara — Common, cooldown 4 dtk (angka M3s tetap: radius 1,8, busur 180°, damage 7, menghancurkan serpih es)
1. **Ancang-ancang (`CastDelay` 0,08 dtk):** pemain memampat dan bara berkumpul ke tangan.
2. **Damage:** setelah jeda, `SkillHits.Strike` dijalankan sekali seperti sekarang.
3. **Sapuan visual 0,13 dtk:** sapuan bergerak dari −100° ke +100° relatif terhadap arah bidik, dengan *ease-out*. Lapisannya:
   - tepi depan putih;
   - inti kuning;
   - tepi luar merah tua;
   - ekor sepanjang ±1,7 rad yang menipis.

   Percikan terlempar searah sapuan. Setelah selesai, busur memudar 0,14 dtk sambil sedikit melebar.
4. **Kena:**
   - **hit-stop terpanjang di antara skill jarak dekat: 0,07 dtk**;
   - sayatan X putih-jingga 0,18 dtk;
   - angka besar;
   - knockback kuat.
5. **Tangkis:** setiap serpih es yang dihancurkan memunculkan kilat silang "tink" kebiruan (`#9FD3E6`), 10 kepingan es yang jatuh, dan hit-stop 0,03 dtk.

#### Busur Arang — Rare, cooldown 5 dtk (angka M3s tetap; tambahan ★)
1. **Tahan:**
   - busur dari bara muncul di tangan dan **menunjuk ke arah bidik setiap frame** (lewat `Hold`);
   - talinya tertarik 1→6 px, dan panah memanjang serta makin terang dalam 3 tahap (1/3, 2/3, penuh);
   - **tiga titik muatan di atas kepala** terisi, dengan letupan kecil di setiap tahap;
   - bara tersedot ke panah, dan ujung busur meneteskan bara;
   - gerak pemain 50%, seperti sebelumnya.
2. **Penuh (1 dtk):** cincin kilat putih, percikan, guncangan kecil, dan panah berkedip putih.
3. **★ Tembakan Sempurna:** kalau dilepas dalam **0,15 dtk setelah penuh** (1,00–1,15 dtk), damage = **12 × 1,5 = 18**.
   - Anak panahnya putih membara dan angkanya lebih besar.
   - Lewat dari jendela itu, damage kembali ke 12.
   - Rumus `ChargeShot` mendapat parameter jendela dan pengali (EditMode test).
4. **Lepas:**
   - kilatan di mulut busur, pemain terdorong mundur 3 px (visual), dan guncangan;
   - ekor api berlapis (putih→kuning→jingga→bara jatuh);
   - setiap musuh yang ditembus kena hit-stop 0,05 dtk dan semburan percikan searah panah.
5. **★ Menancap:**
   - kalau anak panah menabrak **dinding**, ia menancap selama 2 dtk dengan percikan memantul dan debu;
   - di titik itu muncul **Bara** (`EmberPatch`, 2 dtk);
   - kalau anak panah habis jarak tanpa menabrak dinding, tidak ada Bara.

#### Bintang Runtuh — Rare, cooldown 7 dtk (menggantikan Lentera Terbang)
1. **Sasaran:** `SkillCast.Target`, dibatasi 1,5–7 tile dari pemain dan di dalam ruangan. Meteor jatuh dari atas, jadi tidak butuh garis pandang.
2. **Casting dan tanda (`CastDelay` 0,75 dtk total):**
   - tangan terangkat 0,15 dtk;
   - **lingkaran tanda** di titik sasaran selama 0,6 dtk: cincin luar putus-putus dan cincin dalam berputar berlawanan arah;
   - **empat panah yang menyempit ke tengah** sebagai hitung mundur, berkedip makin cepat dengan warna jingga→kuning;
   - bayangan meteor membesar di tanah, dan lantai di bawahnya makin terang (visual saja).
3. **Jatuh:** meteor batu berbalut api datang miring dari kiri atas dan makin cepat (k²), dengan ekor api, asap, dan percikan.
4. **Hantam:**
   - radius **2 tile**, damage **14**, knockback, dan Terbakar;
   - hanya mengenai musuh dan tidak melukai pemain;
   - **hit-stop terpanjang (0,08 dtk)** dan guncangan paling kuat di antara semua skill;
   - kilat putih besar (`FlareFade` ≤ 0,2), gelombang kejut, batu terlempar, percikan, dan cincin debu.
5. **Sisa:**
   - kawah dengan retakan dan bibir batu selama 3 dtk;
   - genangan lahar yang padam dalam 2 dtk;
   - **Bara** di tengah kawah selama 2,5 dtk. Inilah peran cahaya yang dulu dipegang Lentera.

#### Naga Timur — Epic, cooldown 10 dtk (dikerjakan terakhir)
1. **Panggil (`CastDelay` 0,25 dtk):** tangan terangkat dan cincin rune muncul di bawah kaki. Naga meletup keluar dari telapak dengan kilat silang dan percikan.
2. **Bentuk:**
   - kepala sprite ±12×9 px dengan rahang terbuka bergigi, tanduk ke belakang, dan mata putih, yang berputar mengikuti arah gerak; saat bergerak ke kiri, sprite dicerminkan supaya tidak terbalik;
   - dua kumis yang melambai dan surai api yang menyembur dari leher;
   - **14 ruas** berjarak 3,5 px, mengecil dari 3 ke 1 px dengan warna kuning→jingga→merah tua, perut kuning, dan sisik berselang;
   - **duri api di punggung**, **kaki bercakar di ruas 3 dan 8** yang mengayuh, dan **jumbai api tiga cabang** di ekor;
   - tubuhnya berombak.
3. **Gerak:**
   - kecepatan 6,5 tile/dtk dengan belok maksimum 6,5 rad/dtk;
   - umur 3,2 dtk;
   - naga adalah roh: ia menembus prop dan dinding, tetapi tetap berada di dalam batas ruangan.
4. **Sasaran (aturan cahaya):**
   - hanya musuh yang **`IsLit`** dalam 7 tile; terdekat lebih dulu, dan musuh yang baru digigit dilewati selama 0,55 dtk;
   - termasuk musuh yang terbakar, karena `burnLight` musuh sudah berupa LSB 0,75 tile;
   - naga tidak punya LSB sendiri, jadi cahayanya visual saja;
   - sasaran yang sedang dikejar ditandai bidikan sudut kuning yang berkedip;
   - **kalau tidak ada musuh yang terang, naga mengejar musuh terdekat walaupun gelap** *(keputusan user 27 Nov)*. Begitu ada musuh yang terang dalam 7 tile, naga langsung berpindah ke musuh itu;
   - kalau tidak ada musuh sama sekali, naga terbang lurus ke arah bidik dan berbelok di batas ruangan.
   - **Pengecualian aturan cahaya:** aturan GDD §5.5 nomor 2 ("homing dan efek pencari sasaran hanya bisa memilih musuh terang") tidak berlaku penuh untuk Naga, karena musuh gelap boleh menjadi sasaran cadangan. Pengecualian ini dicatat di GDD §5.5. Gigitan ke musuh gelap tetap tanpa bonus +25%, sehingga menerangi musuh lebih dulu tetap lebih menguntungkan.
5. **Gigit:** dalam jarak 0,55 tile dari kepala, damage **3**, Terbakar, hit-stop 0,035 dtk, dan semburan api pendek dari mulut.
6. **Akhir:** ruas hancur menjadi bara dari ekor ke kepala dalam 0,3 dtk, lalu kepala meledak menjadi cincin percikan dengan guncangan kecil.
7. **Gagal:** user memutuskan saat playtest. Kalau naga dibuang, asetnya dikeluarkan dari pool lewat data (`skillPool`), tanpa mengubah kode lain.

### 5.5 Kobaran (efek baru, angka M2 tetap)
- **Tanpa delay input**, karena Kobaran adalah tombol panik *(keputusan Claude)*. Memampatnya pemain dan sedotan bara terjadi bersamaan dengan ledakan, bukan sebelumnya.
- **Ledakan:**
  - kilat terang ≤ 0,12 dtk;
  - **gelombang kejut putih putus-putus** di depan cincin;
  - **cincin dari 52 lidah api yang menghadap keluar** dan berkedip, membesar dengan *ease-out* sampai radius ring dalam 0,16 dtk;
  - 44 percikan memancar;
  - guncangan paling kuat di antara skill jarak dekat.
- **Kena:** musuh terpental keluar, berkedip, dan terbakar. Ini yang sudah ada.
- **Sisa:** lingkar hangus dengan bara yang berkedip selama 1,6 dtk, dan asap naik dari cincin.

### 5.6 Suara
Sesuai CLAUDE.md, SFX dibuat lebih dulu lewat script Python di `ArtSource/scripts/`. Bahannya sintesis atau potongan dari paket CC0 yang sudah ada; tidak ada unduhan baru tanpa izin user. Setiap skill mendapat satu bunyi khas untuk tiap fase:

| Skill | Bunyi |
|---|---|
| Cakram | lempar berdesing, tangkap |
| Sabit | sabetan |
| Busur | tarik, "ting" penuh, lepas |
| Bintang | desing jatuh, dentum hantam |
| Naga | raung pendek saat dipanggil, gigit |
| Kobaran | dentum |

Kalau hasilnya kurang, pakai ulang SFX yang ada dan catat sebagai minor.

### 5.7 Yang dihapus
- `FlameSpray`, `FloatingLantern`, beserta prefab, aset `SkillDefinition`, test, dan art-nya:
  - `skill_spray`, `skill_lantern`, `lantern_orb` (spec dan PNG);
  - entrinya di `DEST` `export_codeart.py`.
- Referensi di GDD §5.6 diganti.

## 6. Batasan
- Unity 6.3, URP 2D, tanpa paket atau asset pack baru.
- Art hanya lewat codeart2d (selalu gratis; memori `sprite-forge-always-free`). PNG tidak boleh diedit tangan.
- TDD untuk logika: EditMode, ditambah PlayMode mengikuti pola yang ada (memori `unity-playmode-test-gotchas`).
- Keacakan isi run tetap lewat `Run.Random.Stream(...)`. Partikel kosmetik boleh memakai `Random` biasa.
- **Branch `feature/m3s2-efek-skill`**, dicabang dari `feature/m3s-skill-senjata` (belum di-merge). Sebelum merge, ambil dan integrasikan `origin/main` (memori `teammate-pushes-main`).
- Churn `rid` ShadowCaster, CRLF, dan `VersionControlSettings.asset` tidak di-commit.
- UnityMCP harus tersambung sebelum implementasi.

## 7. Urutan pengerjaan
1. Infrastruktur: `SkillCast.Target`, `Hold`, `CastDelay`, `PlayerPose`, `EmberPatch`, revisi aturan keterbacaan, ikon terbakar.
2. Bintang Runtuh.
3. Cakram Bara.
4. Busur Arang (visual dan ★).
5. Sabit Bara (visual dan tangkis).
6. Kobaran (visual).
7. Hapus Semburan dan Lentera, susun ulang pool menjadi 4 skill.
8. SFX.
9. **Naga Timur** (masuk pool menjadi 5).
10. GDD dan roadmap.

Langkah 1–8 menghasilkan game yang lengkap tanpa naga, jadi naga bisa dibuang tanpa sisa.

## 8. Bukti selesai
- **EditMode:**
  - `ChargeShot` dengan jendela sempurna (tepat 1,00 → 18; 1,15 → 18; 1,16 → 12; 0,5 → 8);
  - pemilihan sasaran Naga sebagai fungsi murni:
    - yang terang menang atas yang gelap walaupun lebih jauh;
    - yang baru digigit dilewati;
    - kalau tidak ada yang terang, memilih yang gelap terdekat;
    - kalau tidak ada musuh, tidak ada sasaran;
  - penjepitan sasaran Bintang (1,5–7 tile);
  - aturan keterbacaan yang direvisi untuk semua prefab skill;
  - pool berisi 5 skill dengan rarity sesuai §2.
- **PlayMode:**
  - Cakram mengenai musuh yang sama dua kali (pergi dan kembali), lalu kembali ke tangan;
  - panah Busur yang menabrak dinding membuat `EmberPatch` yang menyingkap musuh di dekatnya;
  - Bintang memberi 14 damage dalam radius 2 tile setelah 0,75 dtk dan meninggalkan `EmberPatch`;
  - Naga mendahulukan musuh yang terbakar atau terang daripada musuh gelap yang lebih dekat, dan tetap menggigit musuh gelap kalau hanya itu yang ada;
  - Sabit tetap menghancurkan serpih es;
  - Kobaran tetap tanpa delay input.
- **Visual:** screenshot setiap skill di arena, dengan mata musuh tetap terbaca.
- **Playtest user (GDD §13):**
  - apakah tiap skill terasa keren dan berbeda;
  - apakah Naga terbaca sebagai naga;
  - apakah Tembakan Sempurna terasa;
  - apakah Bintang terlalu kuat.

## 9. Perubahan GDD dan roadmap
- **GDD:**
  - §5.6 Skill Senjata: tabel 5 skill dan fase efeknya;
  - §5.5 aturan cahaya: Bara, dan pengecualian Naga untuk aturan 2;
  - §8.2 keterbacaan, sesuai tabel §5.2;
  - §13 (baris playtest);
  - §14 versi.
- **Roadmap:** baris **M3s2 Efek Skill** setelah M3s, lalu M3b digeser.

## 10. Diserahkan ke builder
- Bentuk persis sprite codeart2d dan parameter partikel, selama mengikuti fase, palet, dan §5.2.
- Cara teknis ruas naga mengikuti jalur, misalnya riwayat posisi atau LineRenderer berpixel.
- Pembagian `FeedbackProfile` per skill dan nama asetnya.

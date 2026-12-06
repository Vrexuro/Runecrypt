# Skill Senjata (M3s): desain

> Status: draf untuk disetujui user (26 Nov 2026). Dikerjakan **sebelum M3b** (keputusan user). Sudah melalui builder check; jawabannya dicatat sebagai keputusan Claude di §5.1, §5.2, §5.3, dan §7.

## 1. Maksud dan alasan
User ingin item seperti senjata di Soul Knight karena membuat game lebih seru. Hasil brainstorming 26 Nov 2026 mengadaptasinya ke Runecrypt sebagai **skill senjata**: serangan tambahan ber-cooldown yang dipungut di makam, bukan pengganti bola api. Keseruannya datang dari gaya bermain yang berbeda-beda, bukan dari jumlah senjata.

## 2. Keputusan user
- Senjata menjadi **serangan tambahan berbentuk skill dengan cooldown**. **Bola api tetap serangan dasar tanpa cooldown.**
- Pemain bisa membawa **dua skill sekaligus**.
- **Semua skill berelemen api.** Variasi datang dari bentuk serangan dan cahaya, bukan dari elemen lain. Ini menjaga aturan "elemen kedua datang dari ruangan dan musuh" serta identitas class Frost Warden dan Stormcaller.
- Dikerjakan **sebelum M3b**.
- Pendekatan **A**: setiap skill berupa data dan prefab dengan perilaku sendiri.

## 3. Tujuan, bukan tujuan, anti-tujuan
- **Tujuan:**
  - 4 skill yang terasa jelas berbeda.
  - Mudah dipahami pengunjung dalam satu kali pakai.
  - Menambah skill baru cukup dengan data dan prefab, tanpa mengubah kode pemain (prinsip arsitektur CLAUDE.md).
- **Bukan tujuan (MVP):**
  - energi atau amunisi;
  - upgrade atau penggabungan skill;
  - skill berelemen lain;
  - menu inventori;
  - HUD final dengan ikon (M5);
  - peti dan ruang harta sebagai sumber skill (M4);
  - skill ke-5 Api Hitam (kalau sempat).
- **Anti-tujuan:**
  - efek skill yang menutupi layar sampai mata musuh atau serpih es tidak terbaca;
  - skill yang membuat Kobaran tidak berguna;
  - aturan menukar skill yang membingungkan atau terjadi tanpa sengaja.

## 4. Pendekatan yang dipertimbangkan
| | Pendekatan | Untung | Rugi |
|---|---|---|---|
| **A (dipilih)** | Tiap skill = `SkillDefinition` (data) + prefab efek dengan script perilaku sendiri | Skill bebas berbeda (jarak dekat, ditahan, orb lambat); skill baru tanpa ubah kode pemain | Satu script kecil per skill |
| B | Satu script serbaguna dengan banyak pengaturan | Kode awal paling sedikit | Skill terasa mirip; tebasan dan tembakan ditahan butuh banyak kasus khusus |
| C | Skill = rentetan bola api dengan stat berbeda | Paling cepat | Variasi sempit; Sabit dan Busur tidak bisa dibuat |

## 5. Mekanik

### 5.1 Slot dan kontrol
- **Slot 1:** Q / LT. **Slot 2:** E / LB.
- **Kobaran** tetap skill bawaan class di R2/RT, klik kanan, dan Shift kiri, dan tidak menempati slot.
- Skill dipakai ke **arah bidikan saat ini**, sama dengan arah bola api (mouse, stik kanan, atau panah).
- Cooldown **mengikuti skill, bukan slot** *(keputusan Claude)*. Menukar skill lalu memungutnya lagi tidak mengatur ulang cooldown-nya; pickup yang jatuh membawa sisa cooldown-nya. Cooldown mulai saat skill dipakai. Untuk skill yang ditahan, cooldown mulai saat tombol dilepas.

### 5.2 Mengambil dan menukar *(keputusan Claude)*
- Menyentuh pickup skill saat ada slot kosong: skill langsung masuk ke slot kosong pertama.
- Menyentuh pickup saat kedua slot penuh: muncul tulisan "Tukar dengan Q atau E". Selama masih berdiri di atas pickup, menekan Q/LT atau E/LB menukar skill di slot itu.
  - Skill lama jatuh di tempat sebagai pickup, jadi tidak ada yang hilang tanpa sengaja.
  - Menukar tidak langsung memakai skill. Tombol itu baru memakai skill lagi setelah dilepas dan ditekan ulang.
- Skill yang sudah dibawa tidak ditawarkan lagi oleh pickup baru (seperti relic).
- Skill yang belum pernah dipakai dimulai dalam keadaan siap.
- **Pickup skill yang tidak diambil** (termasuk skill lama yang jatuh karena ditukar) **hilang saat ruangan berikutnya dimulai** (`RoomEvents.Started`) *(keputusan Claude)*. Lantai tetap bersih, dan pemain tidak menukar tanpa sengaja saat lewat di atas pickup lama ketika gelombang baru datang.
- Pool tidak menawarkan skill yang sedang dibawa **atau yang sedang tergeletak di lantai**. Pickup skill tidak terikat pada slot `currentPickup` milik relic.

### 5.3 Empat skill MVP *(angka keputusan Claude, disetel saat playtest; semuanya field data)*
Semua serangan skill memberi `HitInfo` berelemen **Api** dan Terbakar (memakai stat Terbakar pemain). Karena itu skill bisa memicu Uap pada Genangan Beku, Kristal Es, dan Biarawan Beku, serta menyalakan Anglo.

| Skill | Kelangkaan | Bentuk | Angka | Cahaya | Peran |
|---|---|---|---|---|---|
| **Semburan Api** | Umum | Kerucut 60° di depan, langsung kena | Jarak 3 tile, damage 5 ke setiap musuh di kerucut, cooldown 3 dtk | Kilatan visual 0,2 dtk (tidak ikut aturan cahaya) | Membersihkan musuh yang mengepung dari dekat |
| **Sabit Bara** | Umum | Tebasan setengah lingkaran (180°) ke arah bidik | Radius 1,8 tile, damage 7, knockback kuat, **menghancurkan serpih es musuh** di area tebasan, cooldown 4 dtk | Kilatan visual 0,2 dtk | Bertahan dari Biarawan Beku dan dari Pelita yang menukik |
| **Lentera Terbang** | Langka | Bola api lambat yang melayang lurus | Kecepatan 2,5, jarak 6 tile, hidup ±3 dtk; damage 2 per 0,5 dtk ke musuh yang disentuh; cooldown 8 dtk | **Sumber cahaya aturan** radius 3,5 selama hidup: musuh di sekitarnya Tersingkap (+25%) | Menerangi area gelap dan menyiapkan damage besar |
| **Busur Arang** | Langka | Ditahan untuk mengisi (maks. 1 dtk), dilepas untuk menembakkan anak panah yang menembus semua musuh | Damage 4 (tanpa isi) sampai 12 (isi penuh), kecepatan 14, jarak 12, cooldown 5 dtk; selama mengisi, gerak pemain 50% | Anak panah adalah sumber cahaya aturan radius 1,5 | Tembakan jarak jauh untuk musuh berbaris atau Biarawan di kejauhan |

- Skill tidak dipengaruhi relic atau stat bola api (split, pierce, bounce, homing, **dan `Stat.Damage`**, misalnya Arang Berat), kecuali stat Terbakar (durasi dan damage) *(keputusan Claude)*. Angka skill tetap; skalanya disetel lewat data.
- **Cahaya skill tidak menyingkap sasarannya sendiri**, sama seperti bola api (`Fireball` mematikan cahayanya sebelum mengenai sasaran) *(keputusan Claude)*. Cahaya Lentera Terbang dan anak panah Busur Arang menyiapkan damage +25% untuk serangan lain (bola api, skill lain, Kobaran), tetapi tick Lentera dan anak panah itu sendiri tidak mendapat bonus dari cahayanya sendiri. Kobaran tetap seperti sekarang.
- Kobaran tetap unik: satu-satunya serangan melingkar penuh yang menerangi 4,5 tile.

### 5.4 Keterbacaan (aturan M2.6 §5.4 berlaku)
- Efek visual skill hilang dalam ≤ 0,4 detik, kecuali Lentera Terbang yang memang objek hidup.
- Sorting order efek skill ≤ 5. Mata musuh (10) dan serpih es (9) tetap di atas.
- Kilatan ≤ 0,2 detik, tanpa bayangan, dan tanpa `LightSourceBehaviour`.
- Cahaya aturan (Lentera, Busur) memakai `LightSourceBehaviour`, sehingga area yang tampak terang sama dengan area yang dihitung terang.

### 5.5 Sumber skill di arena prototipe *(keputusan Claude; shortcut sampai M4)*
- Ruangan yang selesai bergantian memberi **skill** (ruangan 1, 3, 5, …) dan **relic** (ruangan 2, 4, …). Dengan begitu pemain sudah punya dua skill di ruangan 3 untuk playtest.
- Skill dipilih dari pool yang belum dibawa, memakai stream seed `skill` (aturan seed run GDD).
- Di M4, sumbernya pindah ke ruang harta dan peti, dengan kelangkaan berwarna.

### 5.6 Tampilan
- **Pickup:** ikon skill 16x16 dengan cahaya pinggir sesuai kelangkaan (Umum abu-abu terang, Langka biru es, Epik jingga). Warnanya tidak merah, supaya tidak tertukar dengan mata musuh.
- **HUD sementara** (teks OnGUI seperti HUD arena sekarang):
  - `Q: Semburan Api (siap)` atau `E: Busur Arang (2,4 dtk)`;
  - kalimat tukar saat berdiri di atas pickup.

  HUD berikon menyusul di M5.
- **Sprite:** dibuat dengan codeart2d (gratis): 4 ikon, partikel semburan, busur sabit, bola lentera, dan anak panah arang.
- **Suara:** memakai ulang SFX api yang sudah ada (tembakan, Anglo menyala). Tidak ada aset suara baru.

## 6. Arsitektur
- **Core (logika murni, EditMode test):**
  - `SkillDefinition` (ScriptableObject): nama, deskripsi, ikon, kelangkaan, cooldown, prefab efek.
  - `SkillLoadout` (class murni): dua slot, ambil ke slot kosong, tukar slot, dan cooldown per slot.
  - `ChargeShot` (fungsi murni): damage dari lama mengisi.
- **Game:**
  - `SkillEffect` (MonoBehaviour abstrak) menerima konteks: pemain, posisi, arah bidik, stat Terbakar. Ada dua tahap, mulai dan lepas, supaya skill yang ditahan bisa dibuat.
  - Empat turunan: `FlameSpray`, `EmberScythe`, `FloatingLantern`, `CharcoalBow`.
  - `SkillPickup` mengikuti pola `RelicPickup`.
  - `PlayerController` memegang `SkillLoadout` dan membaca aksi `Skill1` dan `Skill2`. Skill baru tidak mengubah `PlayerController`.
- **Input:** aksi baru `Skill1` (Q, `<Gamepad>/leftTrigger`) dan `Skill2` (E, `<Gamepad>/leftShoulder`). Wrapper C# dibuat ulang otomatis oleh Unity.
- **Builder:** `M3sSkillBuilder` membuat aset definisi, prefab efek dan pickup, lalu memasang pool skill di `ArenaDirector`.

## 7. Batasan
- Unity 6.3, URP 2D, tanpa paket atau asset pack baru. Art hanya lewat codeart2d (selalu gratis; memori `sprite-forge-always-free`).
- TDD untuk logika (EditMode, ditambah test PlayMode mengikuti pola yang ada).
- Keacakan isi run memakai `Run.Random.Stream(...)`.
- Rekan tim ikut mengirim ke `main`. Sebelum merge, ambil `origin/main` dan integrasikan dulu (memori `teammate-pushes-main`).
- Perubahan yang belum di-commit di `main` hanya churn `rid` ShadowCaster, CRLF, dan `VersionControlSettings.asset`. Semuanya tidak di-commit, sesuai kebiasaan proyek.

## 8. Bukti selesai
- **EditMode:**
  - `SkillLoadout` (isi slot kosong, tukar, tidak menawarkan skill yang sudah dibawa, cooldown per slot);
  - `ChargeShot` (4 sampai 12);
  - pickup bergantian skill dan relic per ruangan;
  - setiap skill memberi hit Api yang memicu Uap pada Genangan Beku;
  - Sabit menghancurkan serpih es;
  - cahaya Lentera menyingkap musuh, sedangkan kilatan Semburan tidak;
  - efek skill ≤ 0,4 dtk dan sorting order ≤ 5.
- **Play mode:** screenshot keempat skill dipakai di arena, dengan mata musuh tetap terbaca.
- **Playtest user (GDD §13):**
  - apakah skill terasa berbeda satu sama lain;
  - apakah menukar skill jelas;
  - apakah Kobaran tetap dipakai.

## 9. Perubahan GDD dan roadmap
- **GDD:**
  - §4.1 (slot skill dan tombol);
  - §4.3 (skill sebagai hadiah);
  - §5.6 baru: Skill Senjata;
  - §8.1 (kontrol);
  - §8.2 (HUD);
  - §11 (scope);
  - §14 (versi 1.0).
- **Roadmap:** sisipkan **M3s Skill Senjata** sebelum M3b, lalu geser M3b dan M4.

## 10. Diserahkan ke builder
- Bentuk persis partikel dan sprite, selama mengikuti §5.4.
- Cara membaca tombol yang ditahan untuk Busur Arang.
- Posisi pickup skill di arena, selama ≥ 1,5 tile dari spawn dan benda lain.

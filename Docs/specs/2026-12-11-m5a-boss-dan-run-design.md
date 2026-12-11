# Desain M5a: Boss Sang Pemadam dan Run Lengkap

Status: menunggu persetujuan user (11 Des 2026; dua pertanyaan reviewer sudah dijawab user). Bagian dari M5 yang dipecah menjadi M5a–M5d (keputusan user 11 Des 2026).

## 1. Maksud
Pengunjung expo bisa memainkan satu run utuh: layar judul → lantai → Sang Pemadam → layar akhir → nama 3 huruf → leaderboard → kembali ke judul. Ini juga bahan utama presentasi progres (sesi 24, ±18 Des 2026).

**Tujuan**
- Ruang boss sementara (satu gelombang biasa) diganti Sang Pemadam 3 fase sesuai GDD §6.3.
- Layar judul, jeda, layar akhir (menang dan tumbang), input nama 3 huruf, leaderboard 10 besar tersimpan lokal.
- Bisa dimainkan penuh dengan mouse+keyboard, gamepad, dan keyboard saja (panah).

**Bukan tujuan M5a** (pindah ke paket lain)
- Tangga ke lapisan lebih dalam, peti boss, pilihan *Keluar Makam*, Kutukan Redup, Gerbang Segel, 3 jenis pintu, kesulitan per lantai → **M5b**.
- Komik pembuka, cutscene peti, tungku menyala, tulisan dinding baru, AudioMixer, menu volume, musik, SFX musuh M3 → **M5c**.
- Ikon relic, ikon cooldown Kobaran dan dash, kedalaman, timer di HUD → **M5d**.
- Attract mode, input seed oleh pemain.

**Dianggap gagal walaupun jalan**
- Boss bisa dikalahkan tanpa pernah bergerak, atau tidak bisa dikalahkan tanpa reaksi.
- Serangan boss mengenai pemain tanpa telegraph yang terlihat di ruangan gelap.
- Leaderboard hilang atau rusak setelah laptop dimatikan, atau file rusak membuat game crash.
- Pengunjung terjebak di layar mana pun tanpa jalan kembali ke judul.

## 2. Batasan
- Unity 6000.3, URP 2D, uGUI dengan font piksel Batu dan Lilin (sama seperti HUD). Tanpa paket baru.
- Konten sebagai data/prefab lewat Editor builder; sprite dari script Python di `ArtSource/scripts/`.
- Semua teks layar bahasa Inggris (GDD §8.1a, ditegakkan oleh `ScreenTextTests`). Nama baru masuk `reports/Daftar nama Inggris.md`.
- Seed: serangan boss yang acak memakai stream sendiri `boss`.
- Test EditMode/EnterPlayMode untuk logika (fase, skor, leaderboard, input nama).

## 3. Pendekatan (dipilih user: A)
- **A. Scene judul terpisah (dipilih).** `Judul.unity` jadi scene build pertama; *Mulai* memuat `M4_Lantai`. Layar akhir dan input nama tampil sebagai panel di atas game, lalu kembali ke `Judul` yang menampilkan leaderboard dengan baris baru disorot. Komponen tampilan leaderboard dipakai di kedua tempat. Hasil run dibawa lewat data statis kecil (`RunResult.Last`). Mulai ulang selalu bersih karena scene dimuat ulang.
- B. Semua di dalam `M4_Lantai` (ditolak): perpindahan instan, tetapi setiap run harus mereset seluruh keadaan lantai, rawan sisa keadaan.

## 4. Sang Pemadam (GDD §6.3)
Dibangun di atas kerangka mini boss: `MiniBoss` + `MiniBossDefinition` (fase dari sisa HP, intro kebal, bar HP boss di HUD, `Defeated`). Serangan memakai komponen `BossAttack` yang ada (`RadialBurst`, `LobStrike`, `LightSnuffer`) ditambah komponen baru bila perlu. Otak boss baru `PemadamBrain`, setara `OssuariumBrain`/`PemungutBrain`.

*Angka di bawah keputusan Claude, disetel saat playtest. Target pertarungan 90–120 detik.*

| | Nilai |
|---|---|
| HP | 360 (Pemungut 144) |
| Ukuran | sprite 48x48, collider ±1,4 tile |
| Gerak | melayang pelan 1,2 menjaga jarak 3–6 tile |
| Damage kontak/proyektil | 2 HP (1 hati) |
| Intro | 2 dtk, banner "THE EXTINGUISHER" |

- **Fase 1 Penjaga (100–66%)**: bergantian **Cincin Kelam** (RadialBurst 16 proyektil gelap, 2 gelombang berselang 0,4 dtk, putar 11°, charge 0,6 dtk) dan **Hantaman** (LobStrike: lingkaran telegraph terang 0,9 dtk di posisi pemain, radius 1,8). Setiap 10 dtk memanggil 2 Pelita Sesat (maks. 4 panggilan hidup).
- **Fase 2 Pemadam (66–33%)**: saat masuk fase, radius cahaya pemain ×0,7 sampai boss mati; memunculkan 2 Kristal Es dan 2 Tiang Petir di titik tetap arena boss. Serangan: Cincin Kelam, Hantaman beruntun 3 kali (jarak 0,5 dtk), dan **Hantaman Besar** (lingkaran radius 3 di sekitar boss, telegraph 1,2 dtk). Pemanggilan berhenti.
- **Fase 3 Kelaparan (33–0%)**: vignette gelap merapat dari tepi layar; jeda antar-serangan −35%; damage yang diterima ×0,5, kecuali saat stun. Terkena Ledakan Cahaya → stun 1,5 dtk dan damage diterima ×1,5 selama stun (efek "Tersingkap" boss). Tiang Petir dari fase 2 tetap ada dan bisa diisi ulang. Stun adalah **bonus**, bukan syarat (keputusan user 11 Des 2026): boss tidak sengaja mendekati tiang; pemain yang memancingnya ke dekat tiang mendapat pertarungan lebih cepat.
- **Pengali damage (keputusan Claude):** pengali fase 3 (×0,5) dan stun (×1,5) berlaku untuk **semua** damage yang diterima boss (tembakan, Terbakar, reaksi, Kobaran, skill), dikalikan setelah bonus Tersingkap, di satu titik di `Enemy`/boss. Stun 1,5 dtk dari Ledakan Cahaya tidak terkena jeda kebal kontrol (`controlCooldown`) boss.
- **Kematian**: musuh panggilan runtuh (`CollapseSummoned`), dissolve 1,5 dtk, cahaya pemain kembali normal, lalu **layar kemenangan** (§6). Tidak ada hati jatuhan.
- **Ruang boss**: memakai `khusus_boss.txt` yang ada (aturan celah 3 petak). Pintu terkunci selama pertarungan.
- Sprite: jubah raksasa berlubang wajah gelap, mata merah, tangan asap; animasi melayang 4 frame, charge 2 frame, mati 4 frame. Proyektil kelam 8x8 dengan tepi terang (terbaca di gelap).

## 5. Layar Judul (`Judul.unity`)
- Logo RUNECRYPT menyala di atas latar makam gelap (sprite statis + Light2D berkedip).
- Menu vertikal: **START**, **LEADERBOARD**, **SETTINGS** (redup, belum aktif sampai M5c), **QUIT**. Navigasi: mouse, panah/WASD + Enter/Spasi, D-pad/stik + A. Esc/B di sub-layar kembali ke menu.
- LEADERBOARD menampilkan panel leaderboard 10 besar.
- QUIT menutup aplikasi (di Editor: berhenti Play).
- Setelah run selesai, judul dibuka langsung dengan panel leaderboard dan baris pemain baru berkedip.

## 6. Jeda dan Layar Akhir (di `M4_Lantai`)
- **Jeda** (Esc/Start, saat tidak ada panel lain): waktu berhenti (`GamePause`), panel **RESUME**, **QUIT TO TITLE**, dan seed kecil di pojok. Tidak bisa dibuka saat layar akhir.
- **Layar akhir** muncul saat pemain tumbang (menggantikan prompt Restart) atau boss kalah. Judul **VICTORY** atau **FALLEN**, lalu statistik: kedalaman, waktu run, musuh dikalahkan, jumlah relic, seed, dan skor.
- **Input nama**: 3 slot huruf A–Z ala arcade. Panah atas/bawah (atau D-pad/stik) ganti huruf, panah kiri/kanan pindah slot, konfirmasi Enter/A; mengetik huruf keyboard (termasuk W, A, S, D) langsung mengisi slot lalu maju ke slot berikutnya; Backspace mundur. *(keputusan Claude)* Default nama terakhir yang dipakai di laptop itu ("AAA" bila belum ada).
- Setelah konfirmasi: simpan ke leaderboard, lalu muat `Judul` dengan leaderboard terbuka.
- Restart cepat (tombol Restart yang ada) tetap ada untuk debug, tidak ditampilkan.

## 7. Skor dan Leaderboard
- Skor = `kedalaman × 1000 + musuh dikalahkan × 10 + bonus waktu` (GDD §4). Bonus waktu = maks(0, 1500 − detik sampai boss kalah) × 1; 0 bila tidak menang. *(batas 1500 dtk = 25 menit untuk run ±20 menit; keputusan Claude)*. Bonus *Keluar Makam* +1500 baru ada di M5b.
- Kedalaman di M5a selalu 1.
- **Jam run (keputusan Claude):** mulai saat `M4_Lantai` selesai dimuat dari START, tidak berjalan selama jeda atau panel yang menghentikan waktu, berhenti saat boss kalah atau pemain tumbang.
- **Semua run masuk leaderboard** (keputusan user 11 Des 2026), termasuk yang tumbang di ruangan pertama; hanya 10 skor teratas yang disimpan, jadi run pendek tergeser sendiri.
- File JSON di `Application.persistentDataPath/leaderboard.json`: daftar entri {nama, skor, kedalaman, detik, musuh, menang, seed, tanggal}. Disimpan 10 besar, urut skor lalu waktu lebih cepat.
- File rusak atau tidak terbaca → dianggap kosong, file lama diganti nama `.bak`, game tetap jalan. Penulisan lewat file sementara lalu ganti nama, supaya mati listrik tidak merusak file.

## 7a. Build
Target expo adalah build Windows standalone (M7). M5a memastikan `Judul` scene pertama di Build Settings dan QUIT bekerja di build; uji build di laptop booth tetap di M7. Pengembangan dan test di Editor.

## 8. Bukti selesai
- Run penuh bisa dimainkan dari judul sampai leaderboard dengan ketiga skema kontrol.
- Test: fase boss pada 66%/33%, cahaya ×0,7 di fase 2, damage ×0,5 di fase 3 dan ×1,5 saat stun, boss kalah → layar akhir menang, pemain mati → layar akhir tumbang; perhitungan skor; urutan dan batas 10 leaderboard; file rusak tidak crash; input nama huruf dan navigasi; jeda menghentikan waktu.
- GDD (§6.3 angka, §8.2 layar, §4 skor, §14 riwayat) dan roadmap diperbarui.

## 9. Diserahkan ke pembuat
Posisi Kristal Es dan Tiang Petir di arena boss, pola gerak boss persisnya, tampilan detail panel (mengikuti gaya HUD Relikui Makam), dan nama prefab/komponen baru.

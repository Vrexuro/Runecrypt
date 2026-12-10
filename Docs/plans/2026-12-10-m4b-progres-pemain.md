# M4b-1 Progres Pemain Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Musuh yang mati memberi XP. Level naik sampai 10, dan setiap level memberi poin upgrade. Poin dipakai kapan saja lewat popup pilih 1 dari 3 (tombol C/Y) tanpa menghentikan dunia. Pool berisi 6 upgrade api/cahaya, masing-masing bertingkat I–III.

**Architecture:**
- **Logika murni di `Runecrypt.Core`** (diuji EditMode):
  - `PlayerProgress`: XP, level, poin;
  - `UpgradeDeck`: tingkat, undian, dan tawaran yang dikunci;
  - `UpgradeDefinition`: aset data.
- **`PlayerController`** memiliki satu `PlayerProgress` dan satu `UpgradeDeck`. Keduanya ikut mati bersama pemain, jadi otomatis reset setiap run. XP masuk lewat `Enemy.AnyDied`. Upgrade masuk ke `PlayerStats` yang sama dengan relic.
- **`UpgradePanel`** adalah UI yang membangun dirinya sendiri, mengikuti pola `SlotChooser`, tetapi tanpa `GamePause`. Bar XP, label LV, dan petunjuk tombol ditambahkan ke `HudView`.

**Tech Stack:** Unity 6000.3.26f1, uGUI `Text` + font piksel (`PixelFonts`), Input System (wrapper `RunecryptControls` di-generate ulang), Python 3.12 + Pillow/numpy untuk art dan SFX, Unity Test Framework lewat MCP.

**Spec:** `Docs/specs/2026-12-10-m4b-progres-pemain-design.md` (disetujui user 10 Des 2026).

**Penyimpangan dari spec §5.2:** spec menyebut status progres disimpan di `Run`. Rencana ini menaruhnya di `PlayerController`, karena pemain dibuat ulang setiap run (scene dimuat ulang), sehingga reset terjadi dengan sendirinya. `Run` hanya menyimpan seed dan stream acak. Struktur ini diserahkan ke builder (spec §8).

## Global Constraints
- Teks layar bahasa Inggris dengan `PixelFonts.Use`. `ScreenTextTests` harus tetap hijau. Nama baru masuk `reports/Daftar nama Inggris.md` dan GDD §8.1a.
- Konten berupa data. Menambah upgrade = menambah aset, tanpa mengubah kode pemain.
- Nilai enum `Stat` baru hanya ditambah di ujung.
- Art dan suara hanya dari script di `ArtSource/scripts/`. Tanpa aset pihak ketiga dan tanpa paket baru.
- Acak lewat `Run.Random.Stream("upgrade")`, bukan `UnityEngine.Random`.
- Popup tidak boleh mengubah `Time.timeScale` atau `GamePause`.
- Angka dari spec:
  - XP naik dari level L = `5 + 3·L`;
  - level maksimal 10;
  - XP musuh: Bone Sentry 1, Lost Lantern 1, Frostbound Monk 2, Thunder Shroud 2, Mimic 3, mini boss 10;
  - cooldown Kobaran paling rendah 50% dari nilai dasar.
- Commit tanpa atribusi Claude dan tanpa push. Jangan commit `Art/Enemies/*.png.meta`, `M1_Prototype.unity`, dan `ProjectSettings/VersionControlSettings.asset`.

## Review Focus
1. **Satu kematian besar memberi beberapa level**, misalnya mini boss di level 1: kelebihan XP terbawa dan poin bertambah sesuai jumlah level. Test: `AddXp_OverflowGivesSeveralLevels` (Task 1).
2. **Minion yang runtuh bersama mini boss** tidak memberi XP. Test: `CollapsedMinion_GivesNoXp` (Task 2).
3. **Klik yang memilih kartu tidak ikut menembak**, baik di frame yang sama maupun saat tombol dilepas. Test: `ChoosingCard_DoesNotFire` (Task 4).
4. **Buka-tutup popup tidak mengacak ulang** tawaran. Test: `Offer_IsLockedUntilTaken` (Task 1) dan `Reopen_ShowsSameCards` (Task 4).
5. **Pemain mati atau peta dibuka saat popup terbuka:** popup tertutup dan poin tidak hilang. Test: `PlayerDeath_ClosesPanelKeepsPoints` (Task 4).

---

### Task 0: Cabang
- [ ] Minta izin user, lalu `git checkout -b feature/m4b-progres` dari HEAD `feature/hud-inggris` (16c0335). Spec dan rencana ini ikut di-commit sebagai commit pertama: `docs: spec dan rencana M4b-1 progres pemain`.

### Task 1: Logika inti (Core)
**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/PlayerProgress.cs`, `Assets/Runecrypt/Scripts/Core/UpgradeDefinition.cs`, `Assets/Runecrypt/Scripts/Core/UpgradeDeck.cs`
- Modify: `Assets/Runecrypt/Scripts/Core/Stats.cs` (enum `Stat`: tambah `ExposedDamage` di ujung), `Assets/Runecrypt/Scripts/Core/LightRules.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/ProgressionTests.cs`

**Interfaces:**
- Produces:
  - `public class PlayerProgress`:
    - `const int MaxLevel = 10`;
    - `static int XpToNext(int level)` (= 5 + 3·level);
    - `int Level` (mulai 1), `int Xp` (XP di dalam level sekarang), `int Points`, `bool IsMax`;
    - `int AddXp(int amount)`: mengembalikan jumlah level yang naik. Mengabaikan amount ≤ 0. Di level 10 XP tidak bertambah;
    - `bool SpendPoint()`;
    - `float Fill` (0..1; 1 saat max).
  - `public enum UpgradePath { Fire, Light }`.
  - `[CreateAssetMenu(menuName = "Runecrypt/Upgrade")] public class UpgradeDefinition : ScriptableObject`:
    - `string displayName, description`;
    - `UpgradePath path`;
    - `int maxTier = 3`;
    - `StatMod[] mods` (ditambahkan sekali setiap kali tingkat diambil).
  - `public class UpgradeDeck`:
    - `UpgradeDeck(IReadOnlyList<UpgradeDefinition> pool)`;
    - `int TierOf(UpgradeDefinition u)`;
    - `bool AnyLeft`;
    - `IReadOnlyList<UpgradeDefinition> CurrentOffer` (null kalau belum diundi);
    - `IReadOnlyList<UpgradeDefinition> Offer(System.Random rng)`: mengembalikan `CurrentOffer` kalau ada. Kalau belum, mengundi maksimal 3 upgrade berbeda yang `TierOf < maxTier`;
    - `bool Take(UpgradeDefinition u)`: hanya kalau `u` ada di `CurrentOffer`. Tingkat +1 dan `CurrentOffer` dikosongkan.
  - `LightRules.ApplyDamage(float baseDamage, bool lit, float extraBonus = 0f)`: hasilnya `lit ? base × (1 + exposedDamageBonus + extraBonus) : base`.

- [ ] **Step 1: Tulis test yang gagal** di `ProgressionTests`:
  - `XpToNext_FollowsCurve`: `XpToNext(1)==8`, `XpToNext(9)==32`, dan jumlah level 1..9 = 180.
  - `AddXp_LevelsUpAndGivesPoint`: `new PlayerProgress().AddXp(8)` → mengembalikan 1, `Level==2`, `Xp==0`, `Points==1`.
  - `AddXp_OverflowGivesSeveralLevels`: `AddXp(20)` di level 1 → mengembalikan 2, `Level==3`, `Xp==1`, `Points==2`.
  - `AddXp_StopsAtMax`: `AddXp(1000)` → `Level==10`, `IsMax`, `Points==9`, `Fill==1`. `AddXp(5)` berikutnya mengembalikan 0.
  - `SpendPoint_FalseWhenEmpty`.
  - `Offer_GivesThreeDistinct`: pool 6 → 3 upgrade berbeda.
  - `Offer_IsLockedUntilTaken`: dua kali `Offer` dengan rng berbeda mengembalikan daftar yang sama. Setelah `Take`, `CurrentOffer == null`.
  - `Take_RejectsNotOffered`: `Take` upgrade yang tidak ditawarkan → false, tingkat tetap.
  - `Offer_SkipsMaxedAndShrinks`: dari pool 2 dengan satu sudah tingkat 3, `Offer` mengembalikan 1 upgrade. Saat semua penuh, `AnyLeft == false` dan `Offer` mengembalikan daftar kosong.
  - `LightRules_ExtraBonusAddsWhenLit`: `ApplyDamage(10, true, 0.05f) == 13`, dan `ApplyDamage(10, false, 0.05f) == 10`.
- [ ] **Step 2:** Jalankan `ProgressionTests` (EditMode lewat `run_tests`). Harapannya: FAIL karena tipe belum ada (kompilasi).
- [ ] **Step 3:** Implementasikan tiga file dan dua perubahan sesuai Interfaces.
- [ ] **Step 4:** Jalankan `ProgressionTests`. Harapannya: semua PASS. Jalankan juga test yang memakai `LightRules` (`EnemyReactionPlayModeTests`, `CombatPlayModeTests`). Harapannya: PASS.
- [ ] **Step 5:** Commit `feat: logika XP, level, dan dek upgrade`.

### Task 2: Pemain dan musuh
**Files:**
- Modify:
  - `Assets/Runecrypt/Scripts/Core/EnemyDefinition.cs`: `[Tooltip("XP saat mati karena damage (M4b-1).")] public int xp;`
  - `Assets/Runecrypt/Scripts/Game/Enemy.cs`: flag `Collapsed`, bonus terang dari pemain.
  - `Assets/Runecrypt/Scripts/Game/PlayerController.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/ProgressionPlayModeTests.cs`

**Interfaces:**
- Consumes: Task 1.
- Produces:
  - `Enemy.Collapsed` (`internal bool`). Diset `true` di `Collapse()` sebelum `TakeDamage`.
  - `PlayerController`:
    - `PlayerProgress Progress`, `UpgradeDeck Upgrades`;
    - `[SerializeField] List<UpgradeDefinition> upgradePool`;
    - `event Action<int> LeveledUp` (argumen = level baru);
    - `bool TakeUpgrade(UpgradeDefinition u)`: berhasil hanya kalau `Progress.Points > 0`, `Upgrades.Take(u)` berhasil, dan pemain hidup. Setelah itu `SpendPoint`, `Stats.Add(u.mods)`, dan `Recalculate()`;
    - `internal void SetUpgradePoolForTests(List<UpgradeDefinition> pool)` (membuat ulang `Upgrades`).
- **XP masuk** di handler `Enemy.AnyDied`. `PlayerController` subscribe di `OnEnable` dan unsubscribe di `OnDisable`. Handler mengabaikan `Collapsed` dan pemain yang mati, lalu memanggil `Progress.AddXp(e.Definition.xp)` dan memunculkan `LeveledUp` untuk setiap level yang naik.
- **`Enemy.TakeHit`** memakai `lightRules.ApplyDamage(hit.Damage, lit, PlayerController.Instance != null ? PlayerController.Instance.Stats.Get(Stat.ExposedDamage, 0f) : 0f)`.
- **`Recalculate()`:** `blaze.Seconds = Mathf.Max(blazeCooldown * 0.5f, Stats.Get(Stat.BlazeCooldown, blazeCooldown))`.

- [ ] **Step 1: Tulis test yang gagal.** Gunakan pola scene uji dari `CombatPlayModeTests`.
  - `KillingEnemy_GivesDefinitionXp`: musuh dengan `xp=8` dibunuh dengan damage → `Progress.Level==2`, dan `LeveledUp` terpanggil sekali dengan argumen 2.
  - `CollapsedMinion_GivesNoXp`: `Collapse()` pada musuh `xp=5` → `Progress.Xp==0`.
  - `TakeUpgrade_AppliesStatsAndSpendsPoint`: pool berisi satu upgrade `LightRadius Percent 0.1`, poin 1, `Upgrades.Offer(rng)` → `TakeUpgrade` true, `Points==0`, dan radius lentera = dasar × 1,1.
  - `TakeUpgrade_FailsWithoutPoint`.
  - `ExposedDamage_RaisesLitHit`: `Stats.Add(ExposedDamage Add 0.05)`, lalu pukul musuh terang dengan damage 10 → HP berkurang 13.
  - `BlazeCooldown_FloorsAtHalf`: `Stats.Add(BlazeCooldown Percent -0.9)` → cooldown Kobaran = `blazeCooldown × 0.5`.
- [ ] **Step 2:** Jalankan `ProgressionPlayModeTests`. Harapannya: FAIL (kompilasi atau assert).
- [ ] **Step 3:** Implementasikan sesuai Interfaces.
- [ ] **Step 4:** Jalankan `ProgressionPlayModeTests`, `OssuariumPlayModeTests`, `PemungutPlayModeTests`, dan `CombatPlayModeTests`. Harapannya: semua PASS.
- [ ] **Step 5:** Commit `feat: XP dari musuh dan upgrade masuk ke stat pemain`.

### Task 3: Konten (6 upgrade dan XP musuh)
**Files:**
- Create: `Assets/Runecrypt/Editor/M4bProgressBuilder.cs`, dengan `public static List<UpgradeDefinition> BuildUpgrades()` dan menu `[MenuItem("Runecrypt/M4b/Build Upgrades")]`. Aset disimpan di `Assets/Runecrypt/Data/Upgrades/`.
- Modify:
  - `M1ActorBuilder.cs`: panggil `BuildUpgrades` saat membangun prefab Player, lalu isi `upgradePool` lewat `SerializedObject`. Set `tulang.xp = 1` tanpa syarat setelah `LoadOrCreate`.
  - `M3aContentBuilder.cs`: `pelitaDef.xp = 1`, `monkDef.xp = 2`.
  - `M3bContentBuilder.cs`: `jubahDef.xp = 2`, `mimicDef.xp = 3`.
  - `M4cMiniBossBuilder.cs`: `EnemyDef` mini boss `xp = 10`. Minion panggilan tetap 0, karena mereka runtuh lewat `Collapse`.
  - `reports/Daftar nama Inggris.md`: 6 nama baru.
- Test: `Assets/Runecrypt/Tests/EditMode/UpgradeContentTests.cs`

**Isi aset.** Nama mengikuti spec §5.5. Pola `LoadOrCreate`, lalu nama, deskripsi, dan mods diset tanpa syarat.

| File | displayName | description | path | mods |
|---|---|---|---|---|
| ApiMembara | Searing Fire | Fireball damage +10%. | Fire | Damage Percent 0.10 |
| BaraTakPadam | Undying Ember | Burn damage +25%. | Fire | BurnDamage Percent 0.25 |
| NapasTungku | Furnace Breath | Blaze cooldown -10%. | Fire | BlazeCooldown Percent -0.10 |
| CahayaMelebar | Wider Glow | Your light radius +10%. | Light | LightRadius Percent 0.10 |
| SorotTersingkap | Exposing Light | Lit enemies take +5% more damage. | Light | ExposedDamage Add 0.05 |
| LidahTerang | Bright Shot | Fireballs cast 20% more light. | Light | ProjectileLight Percent 0.20 |

- [ ] **Step 1: Tulis test yang gagal**:
  - `UpgradePool_HasSixWithThreeTiers`: muat semua `UpgradeDefinition` di `Data/Upgrades` → 6 aset, semuanya `maxTier==3` dan `mods.Length>0`, 3 berjalur Fire dan 3 Light.
  - `EnemyXp_MatchesSpec`: muat aset musuh dan cek angka sesuai Global Constraints.
  - `PlayerPrefab_HasUpgradePool`: prefab Player memiliki 6 upgrade di `upgradePool`.
- [ ] **Step 2:** Jalankan. Harapannya: FAIL karena aset belum ada.
- [ ] **Step 3:** Implementasikan builder, lalu jalankan menu `Runecrypt/M1/Build All`, `Runecrypt/M4c/Build Mini Boss`, dan `Runecrypt/M4a/Build Lantai` lewat MCP `execute_menu_item`. Periksa `read_console`. Harapannya: tidak ada error.
- [ ] **Step 4:** Jalankan `UpgradeContentTests` dan `ScreenTextTests`. Harapannya: semua PASS (`AllDataNamesEnglish` membaca daftar nama).
- [ ] **Step 5:** Commit `feat: 6 upgrade api dan cahaya serta XP musuh` (aset, builder, daftar nama).

### Task 4: Input dan popup upgrade
**Files:**
- Modify:
  - `Assets/Runecrypt/Input/RunecryptControls.inputactions`: action Button `Upgrade` dengan binding `<Keyboard>/c` dan `<Gamepad>/buttonNorth`. Setelah import, wrapper `Scripts/Game/Input/RunecryptControls.cs` di-generate ulang (`generateWrapperCode: 1`). Commit hasil generate-nya.
  - `PlayerController.cs`: selama `UpgradePanel.IsOpen`, Fire (termasuk `AutoFire`), Blaze, Skill1, Skill2, dan Dash diabaikan, sedangkan Move tetap jalan. Pada frame `UpgradePanel.ClosedFrame` dan selama tombol Fire masih ditekan sejak popup ditutup, Fire juga diabaikan.
  - `InteractionService.cs`: anggap tidak ada fokus selama `UpgradePanel.IsOpen`.
  - `HudView.cs`: membuat `UpgradePanel` sebagai anak root kanvas saat `Build`, dan meneruskan status peta lewat `UpgradePanel.MapShown = FullMapShown` setiap frame.
- Create: `Assets/Runecrypt/Scripts/Game/UI/UpgradePanel.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/UpgradePanelPlayModeTests.cs`

**Interfaces:**
- Consumes: `PlayerController.Progress`, `Upgrades`, `TakeUpgrade`, `Died`; `Roman.Of`; `PixelFonts`.
- Produces: `public class UpgradePanel : MonoBehaviour` with:
  - `static bool IsOpen`, `static int ClosedFrame`;
  - `bool MapShown { set; }`;
  - `bool TryOpen()`: gagal kalau poin 0, pemain mati, `GamePause.IsPaused`, atau peta tampil;
  - `void Close()`;
  - `bool Choose(int index)`;
  - `IReadOnlyList<UpgradeDefinition> Shown`;
  - `int Highlight`;
  - `internal void PressUpgradeForTests()`.

**Perilaku** (spec §5.6, §5.8):
- **Tombol Upgrade** membuka atau menutup popup. Tanpa poin, yang terdengar hanya bunyi "tidak bisa".
- **Pilih kartu:** tombol 1/2/3, klik kartu lewat `Button` uGUI dengan EventSystem yang dipastikan ada, D-pad kiri/kanan + A, atau `Keyboard.enterKey`.
- **Tutup:** B, Esc, atau tombol Upgrade.
- **Setelah memilih:** kalau masih ada poin, tawaran berikutnya langsung diundi (`Upgrades.Offer(Run.Random.Stream("upgrade"))`). Kalau tidak, popup tertutup.
- **Pemain mati atau peta tampil:** popup tertutup.
- **Panel** berada di tengah bawah dengan overlay hitam alpha 0,25:
  - judul "CHOOSE AN UPGRADE" + " (+n)" kalau poin > 1;
  - 3 kartu: jalur "FIRE" `#FF8A3D` atau "LIGHT" `#FFE9A8`, nama + " " + `Roman.Of(tier+1)`, deskripsi, dan 3 pip;
  - petunjuk bawah "[1-3] CHOOSE  [C] CLOSE" untuk keyboard, atau "[A] CHOOSE  [B] CLOSE" untuk gamepad, sesuai perangkat terakhir;
  - pool kosong: "NOTHING LEFT TO LEARN".
- **Warna dan bingkai** mengikuti `SlotChooser` dan `PickupCard`. Font: Batu untuk judul, Lilin untuk isi.

- [ ] **Step 1: Tulis test yang gagal**:
  - `Open_NeedsPoint`: tanpa poin `TryOpen()==false`. Dengan 1 poin `true`, `Shown.Count==3`, dan `Time.timeScale==1`.
  - `Reopen_ShowsSameCards`: buka, `Close`, buka lagi → `Shown` sama.
  - `Choose_AppliesAndCloses`: 1 poin, `Choose(0)` → popup tertutup, `Points==0`, dan tingkat upgrade itu = 1.
  - `Choose_WithTwoPoints_StaysOpenWithNewOffer`.
  - `ChoosingCard_DoesNotFire`: buka popup, panggil `Choose(0)` di frame yang sama ketika Fire ditekan (`InputTestFixture` atau simulasi state mouse). Tidak ada `Fireball` yang muncul di frame itu dan frame berikutnya selama tombol masih ditekan.
  - `Movement_ContinuesWhileOpen`: dengan Move ditekan, posisi pemain berubah selama popup terbuka.
  - `PlayerDeath_ClosesPanelKeepsPoints`: pemain mati → `IsOpen==false`, poin tetap.
  - `MapShown_BlocksAndCloses`: `MapShown=true` → `TryOpen()==false`, dan popup yang terbuka jadi tertutup.
- [ ] **Step 2:** Jalankan. Harapannya: FAIL.
- [ ] **Step 3:** Edit inputactions, tunggu import dan compile (`is_compiling == false`), lalu implementasikan.
- [ ] **Step 4:** Jalankan `UpgradePanelPlayModeTests`, `InteractionPlayModeTests`, `HudPlayModeTests`, dan `ScreenTextTests` (cakupan glyph untuk teks baru). Harapannya: semua PASS.
- [ ] **Step 5:** Commit `feat: popup upgrade dengan tombol C/Y tanpa menghentikan dunia`.

### Task 5: HUD XP, umpan balik, dan suara
**Files:**
- Modify:
  - `ArtSource/scripts/make_hud.py`: sprite `hud_xp_wick_empty.png` (48x3, sumbu gelap) dan `hud_xp_wick_lit.png` (48x3, bara menyala, dipotong lewat `Image.fillAmount` horizontal). Keluaran di `Assets/Runecrypt/Art/UI/`.
  - `HudView.cs`:
    - bar di `topLeft` posisi (20, −22) di bawah hati;
    - label LV (Lilin) di kanan bar (x = 20 + 48 + 3), isinya `"LV " + Level` atau `"LV MAX"`;
    - petunjuk `"[C] +n"` / `"[Y] +n"` di kanan label, hanya kalau `Points > 0`, alpha berkedip 1↔0,5 sekitar 1 Hz;
    - kilatan bar 0,2 detik saat `LeveledUp`.
  - `PlayerController.cs`: saat `LeveledUp`, `FloatingLabel.Show("LEVEL UP", pos + up 1, #FFCC66)` dan `FeedbackPlayer.Play(levelUpProfile, pos)`. Saat `TakeUpgrade`, `FeedbackPlayer.Play(upgradeProfile, pos)`.
  - `M1ActorBuilder.cs`/`M1JuiceBuilder.cs`: `FeedbackProfile` `LevelUp`, `UpgradeTaken`, dan `UpgradeDenied` dengan klip baru, dipasang ke Player dan `UpgradePanel` (lewat `HudView`).
- Create: `ArtSource/scripts/make_sfx_progress.py`, mengikuti gaya `make_sfx_pickup.py` (sintesis numpy, WAV 44,1 kHz mono, puncak −6 dBFS). Keluaran: `sfx_level_up.wav` (lonceng naik 3 nada), `sfx_upgrade_take.wav`, `sfx_upgrade_denied.wav`.
- **Percikan XP:** saat musuh mati dengan `xp > 0`, `HudView` memunculkan `Image` bara 2x2 di kanvas. Posisi awalnya dari `Camera.main.WorldToScreenPoint(posisi musuh)`, lalu bergerak ke label LV dalam 0,4 detik dan dihapus. Hanya kosmetik: angka XP tidak menunggu percikan ini. Untuk mendapat posisi mayat, `HudView` subscribe `Enemy.AnyDied`.
- Test: tambahkan ke `Assets/Runecrypt/Tests/EditMode/HudPlayModeTests.cs`.

- [ ] **Step 1: Tulis test yang gagal**:
  - `XpBar_FillFollowsProgress`: `AddXp(4)` → fill bar = 0,5.
  - `LevelLabel_ShowsMax`: `AddXp(1000)` → label "LV MAX".
  - `PointHint_OnlyWithPoints`: hint tidak aktif saat poin 0. Saat poin 2, hint aktif dengan teks "[C] +2".
  - `KillSpawnsSparkThatExpires`: membunuh musuh `xp=1` memunculkan 1 percikan, yang hilang setelah 0,5 detik (gunakan pola waktu dari `HudFades_WhenPlayerUnderTopLeft`).
  - `XpUi_FadesWithTopLeft`: bar adalah anak `topLeft`, jadi ikut `HudFade`.
- [ ] **Step 2:** Jalankan. Harapannya: FAIL.
- [ ] **Step 3:** Jalankan `python ArtSource/scripts/make_hud.py` dan `python ArtSource/scripts/make_sfx_progress.py`, implementasikan, lalu jalankan `Runecrypt/M1/Build All` dan `Runecrypt/M4a/Build Lantai`.
- [ ] **Step 4:** Jalankan `HudPlayModeTests`, `HudLogicTests`, dan `ScreenTextTests`. Harapannya: semua PASS. Masuk Play mode di scene lantai, bunuh musuh sampai naik level, lalu ambil screenshot `Captures/m4b_hud.png` (bar, LV, dan petunjuk) dan `Captures/m4b_popup.png` (popup terbuka dengan musuh terlihat). Bandingkan dengan spec §5.7–5.8.
- [ ] **Step 5:** Commit `feat: bar XP, petunjuk poin, dan umpan balik level-up` (sprite, WAV, script, kode, aset).

### Task 6: Dokumen
**Files:**
- Modify:
  - `Docs/GDD.md` §4.2, §4.3, §5.3, flowchart §6, §8.1a, riwayat versi, dan kredit SFX.
  - `Docs/plans/2026-11-17-roadmap.md`: pecah baris M4b menjadi M4b-1 (selesai) dan M4b-2.
  - `Docs/specs/2026-12-10-m4b-progres-pemain-design.md`: ubah status menjadi "disetujui user 10 Des 2026".
- [ ] **Step 1:** Perbarui dokumen:
  - orb XP diganti "XP masuk saat musuh mati, percikan ke HUD";
  - panel hanya lewat tombol Upgrade (C/Y);
  - pool §5.3 diganti 6 upgrade bertingkat;
  - Uap Mendidih, Kilat Mentari, Langkah Ringan, dan Nyala Hidup dipindah ke "kalau sempat";
  - kontrol C/Y ditambahkan ke tabel kontrol GDD.
- [ ] **Step 2:** Jalankan seluruh suite EditMode di background (sekitar 15 menit). Harapannya: semua PASS.
- [ ] **Step 3:** Commit `docs: GDD dan roadmap M4b-1`.

# M5a Boss dan Run Lengkap — Rencana Implementasi

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Satu run utuh bisa dimainkan: judul → lantai → Sang Pemadam → layar akhir → nama 3 huruf → leaderboard → judul.

**Architecture:** Logika murni (skor, leaderboard, input nama, kursor menu) di `Scripts/Core/Run/` dengan test EditMode. Sang Pemadam memakai kerangka `MiniBoss` dan dimunculkan `FloorDirector` di ruang boss lewat jalur mini boss yang sudah ada. Layar dibangun dengan uGUI dari kode (pola `HudView`), input menu dibaca langsung dari Input System (pola `UpgradePanel`, tanpa EventSystem). Scene baru `Judul.unity` dibuat oleh Editor builder.

**Tech Stack:** Unity 6000.3, URP 2D, uGUI, Input System, Unity Test Framework (EditMode + EnterPlayMode), Python 3.12 + Pillow untuk sprite.

**Spec:** `Docs/specs/2026-12-11-m5a-boss-dan-run-design.md`

## Global Constraints
- Branch `feature/m5a-boss-run` dibuat dari `feature/m4b2-progres` (89f8da0). Jangan push. Commit tanpa atribusi Claude. Jangan commit `Assets/Runecrypt/Art/Enemies/*.png.meta`, `M1_Prototype.unity`, `ProjectSettings/VersionControlSettings.asset`, atau file untracked sesi lain.
- Semua teks layar bahasa Inggris; setiap nama baru masuk `reports/Daftar nama Inggris.md` (dibaca `ScreenTextTests`).
- Acak boss dari `Run.Random.Stream("boss")`.
- Konten dibangun lewat Editor builder (menu `Runecrypt/...`); PNG hanya dari script Python di `ArtSource/scripts/`.
- Tanpa paket baru. Enum `Stat` hanya boleh bertambah di akhir (tidak perlu di M5a).
- Setelah setiap pindah scene, `Time.timeScale = 1` dan `GamePause.IsPaused = false`.

## Review Focus
1. File `leaderboard.json` rusak, kosong, atau skemanya lama → tidak crash, dianggap kosong, file lama jadi `.bak`.
2. Pemain tumbang di frame yang sama saat boss kalah → hanya satu layar akhir (menang diutamakan bila boss sudah `Defeated`).
3. QUIT TO TITLE saat `timeScale = 0` (jeda, tumbang, panel slot) → scene judul berjalan normal, tidak beku.
4. Jeda ditekan saat popup upgrade, panel slot, peta penuh, atau layar akhir terbuka → jeda tidak terbuka / tidak bertumpuk.
5. Skor sama → yang waktunya lebih cepat di atas; entri ke-11 dibuang; nama dengan huruf non A–Z ditolak.

---

### Task 1: Logika run murni (skor, leaderboard, nama, kursor menu)

**Files:**
- Create: `Scripts/Core/Run/RunScore.cs`, `Scripts/Core/Run/Leaderboard.cs`, `Scripts/Core/Run/NameEntry.cs`, `Scripts/Core/Run/MenuCursor.cs`
- Test: `Tests/EditMode/RunLogicTests.cs`

**Interfaces — Produces:**
- `RunScore.Compute(int depth, int kills, float secondsToBoss, bool won) : int` = `depth*1000 + kills*10 + (won ? max(0, 1500 - floor(secondsToBoss)) : 0)`.
- `[Serializable] class LeaderboardEntry { string name; int score; int depth; float seconds; int kills; bool won; string seed; string date; }`
- `class Leaderboard { const int Max = 10; IReadOnlyList<LeaderboardEntry> Entries; int Add(LeaderboardEntry e) /* rank 0-based atau -1 bila tidak masuk */; static Leaderboard Load(string path); void Save(string path); }` — urut skor turun, lalu `seconds` naik. Load: file tidak ada → kosong; JSON gagal parse → kosong + file dipindah ke `path + ".bak"`. Save: tulis `path + ".tmp"` lalu `File.Replace`/`File.Move` ke `path`.
- `class NameEntry { NameEntry(string initial); string Name; int Cursor; void Up(); void Down(); void Left(); void Right(); bool Type(char c) /* A–Z saja, isi lalu maju */; void Back(); }` — huruf berputar Z↔A, `initial` non-valid → "AAA".
- `class MenuCursor { MenuCursor(int count, Func<int,bool> enabled); int Index; void Next(); void Prev(); }` — melompati item nonaktif, berputar.

- [ ] Tulis test: `Score_WinnerGetsTimeBonus` (1, 50, 1200, true → 1000+500+300=1800), `Score_LoserNoTimeBonus`, `Score_SlowWinClampsToZero` (2000 dtk → bonus 0), `Leaderboard_SortsByScoreThenTime`, `Leaderboard_KeepsTenAndReturnsMinusOneWhenOut`, `Leaderboard_RoundTripsFile`, `Leaderboard_CorruptFile_EmptyAndBackup`, `Leaderboard_MissingFile_Empty`, `NameEntry_UpWrapsAtoZ`, `NameEntry_TypeFillsAndAdvances`, `NameEntry_RejectsNonLetter`, `NameEntry_BackMovesLeft`, `NameEntry_BadInitialBecomesAAA`, `MenuCursor_SkipsDisabled`, `MenuCursor_Wraps`. Path file test di `Application.temporaryCachePath`.
- [ ] Jalankan `RunLogicTests` via MCP `run_tests`. Expected: FAIL (tipe belum ada → stub dulu supaya kompilasi, lalu gagal karena nilai).
- [ ] Implementasi keempat kelas.
- [ ] Jalankan lagi. Expected: PASS semua.
- [ ] Commit `feat: logika skor, leaderboard, input nama, dan kursor menu`.

### Task 2: Sesi run (jam, statistik, hasil terakhir)

**Files:**
- Create: `Scripts/Game/RunSession.cs`
- Modify: `Scripts/Game/Rooms/FloorDirector.cs` (mulai sesi saat lantai dibangun; `FloorCompleted` dan `player.Died` diteruskan)
- Test: `Tests/EditMode/RunSessionPlayModeTests.cs`

**Interfaces — Produces:**
- `class RunSession : MonoBehaviour` — satu di scene lantai. `static RunSession Current`; `float Seconds` (bertambah dengan `Time.unscaledDeltaTime` hanya bila `!GamePause.IsPaused && Time.timeScale > 0`); `int Kills` (dari `Enemy.AnyDied`, semua musuh termasuk panggilan); `bool Ended`; `event Action<RunResultData> Ended`; `void Finish(bool won)` (sekali saja; kedua kalinya diabaikan).
- `struct RunResultData { bool won; int depth; float seconds; int kills; int relics; string seed; int score; }`
- `static class RunResult { static RunResultData? Last; static int HighlightRank = -1; }` — dibawa ke scene judul; direset di `SubsystemRegistration`.
- FloorDirector: `FloorCompleted` → `Finish(true)`; `OnPlayerDied` → `Finish(false)` kecuali sudah `Ended`.

- [ ] Test: `Clock_StopsWhilePaused`, `Kills_CountsEveryEnemyDeath`, `Finish_OnlyOnce_WinFirstWins` (Finish(true) lalu Finish(false) → won tetap true), `Result_ScoreUsesRunScore`.
- [ ] RED, implementasi, GREEN.
- [ ] Commit `feat: sesi run dengan jam dan statistik`.

### Task 3: Pengali damage boss dan skala cahaya pemain

**Files:**
- Modify: `Scripts/Game/Enemy.cs` (sekitar baris 93 dan 150), `Scripts/Game/PlayerController.cs:160`
- Test: `Tests/EditMode/BossModifierPlayModeTests.cs`

**Interfaces — Produces:**
- `Enemy.DamageTakenScale { get; set; } = 1f` — dikalikan ke `applied` (setelah aturan cahaya/Tersingkap) di jalur tembakan dan tick Terbakar, sebelum angka damage dan `ApplyDamage`.
- `Enemy.IsStunned` (getter publik bila belum ada).
- `PlayerController.LightRadiusScale { get; set; } = 1f` — dikalikan ke radius cahaya di baris 160.

- [ ] Test: `DamageScale_HalvesHit`, `DamageScale_HalvesBurnTick`, `DamageScale_AppliesAfterExposedBonus` (musuh terang +25% lalu ×0,5 → 0,625×), `LightRadiusScale_ShrinksPlayerLight` (×0,7).
- [ ] RED, implementasi, GREEN.
- [ ] Commit `feat: pengali damage musuh dan skala cahaya pemain`.

### Task 4: Otak Sang Pemadam

**Files:**
- Create: `Scripts/Game/Bosses/PemadamBrain.cs`
- Test: `Tests/EditMode/PemadamPlayModeTests.cs`

**Interfaces:**
- Consumes: `MiniBoss` (`Phase`, `PhaseEntered`, `Summon`, `CollapseSummoned`, `Dying`), `RadialBurst`, `LobStrike`, `Enemy.DamageTakenScale`, `Enemy.IsStunned`, `PlayerController.LightRadiusScale`.
- Produces: `PemadamBrain : MonoBehaviour, IEnemyBrain` dengan `[SerializeField] RadialBurst darkRing; LobStrike slam; LobStrike bigSlam; Enemy pelitaPrefab; GameObject iceCrystalPrefab, pillarPrefab; Vector2[] propOffsets /* 2 kristal lalu 2 tiang, relatif tengah ruangan */; float summonEvery = 10f; int maxSummons = 4; float phase3CooldownScale = 0.65f; float stunHold = 1.5f;` dan `static event Action<bool> HungerChanged` (true saat fase 3 mulai, false saat mati/dihancurkan) untuk vignette HUD.

Perilaku (spec §4): gerak `Steer` menjaga jarak 3–6 tile dengan kecepatan 1,2; tidak menyerang saat intro, stun, atau buta. Fase 0: Cincin Kelam ↔ Hantaman, panggil 2 Pelita Sesat tiap 10 dtk bila panggilan hidup < 4. Fase 1 (masuk): `LightRadiusScale = 0.7`, munculkan 4 prop di `propOffsets`; siklus Cincin → Hantaman ×3 (jeda 0,5) → Hantaman Besar; tidak memanggil. Fase 2 (masuk): `HungerChanged(true)`, jeda serangan ×0,65; tiap frame `DamageTakenScale = IsStunned ? 1.5f : 0.5f`; saat stun baru terdeteksi, perpanjang stun ke `now + stunHold`. Mati/`OnDestroy`: `LightRadiusScale = 1`, `HungerChanged(false)`, `DamageTakenScale = 1`.

- [ ] Test (boss dirakit dari komponen di test, pola `OssuariumPlayModeTests`): `Phase1_SummonsTwoPelitaEveryTen_MaxFour`, `Phase2_ShrinksPlayerLightTo70`, `Phase2_SpawnsTwoCrystalsTwoPillars`, `Phase3_HalvesDamage`, `Phase3_StunnedTakesOneAndHalf`, `Phase3_StunExtendedToOneAndHalfSeconds`, `Death_RestoresLightAndScale`, `Intro_NoAttacks`.
- [ ] RED, implementasi, GREEN.
- [ ] Commit `feat: otak Sang Pemadam tiga fase`.

### Task 5: Sprite, prefab, dan ruang boss

**Files:**
- Create: `ArtSource/scripts/make_pemadam.py` (output ke `Assets/Runecrypt/Art/Enemies/`: `pemadam_0..3` melayang 48x48, `pemadam_charge_0..1`, `pemadam_death_0..3`, `pemadam_eyes_0..3`, `dark_orb_0..1` 8x8), `Editor/M5aBossBuilder.cs`
- Modify: `Editor/M1ActorBuilder.cs` (Build All memanggil `M5aBossBuilder.BuildAll()`), `Scripts/Game/Rooms/FloorDirector.cs` (`BeginCombat`), `reports/Daftar nama Inggris.md` (Sang Pemadam → The Extinguisher, Cincin Kelam → Dark Ring, Hantaman → Slam, Hantaman Besar → Great Slam)
- Test: `Tests/EditMode/PemadamContentTests.cs`, `Tests/EditMode/FloorDirectorPlayModeTests.cs`

**Interfaces:**
- Produces: `Data/MiniBosses/SangPemadam.asset` (`displayName` "The Extinguisher", `phaseThresholds {0.66, 0.33}`, `introSeconds 2`), `Data/Enemies/SangPemadam.asset` (maxHp 360, `controlCooldown 0`, damage 2, `ignoresKnockback`), `Prefabs/SangPemadam.prefab` (MiniBoss + Enemy + PemadamBrain + serangan + mata menyala unlit + collider ±1,4).
- `FloorDirector`: `[SerializeField] MiniBoss finalBoss`; di `BeginCombat`, bila `room.Kind == RoomKind.Boss && finalBoss != null` → `plan = new RoomPlan(1, true, _ => 0)` dan `pendingMiniBoss = finalBoss`. Fallback lama (gelombang `bossWaveBudget`) tetap bila `finalBoss` null.

- [ ] Test: `Pemadam_DataMatchesSpec` (HP 360, ambang 0,66/0,33, intro 2, nama), `Pemadam_PropOffsetsLandOnFloor` (setiap offset di `khusus_boss.txt` adalah sel lantai, tidak di pilar/pintu, ≥ 3,5 tile dari pintu), `BossRoom_SpawnsPemadam_AndClearCompletesFloor`, `BossRoom_NoArenaSwap`.
- [ ] RED; jalankan `python ArtSource/scripts/make_pemadam.py`; implementasi builder dan FloorDirector; `Runecrypt/M1/Build All`; GREEN.
- [ ] Cek visual Play mode di ruang boss (`Runecrypt/Debug/...` lompat ke ruang boss bila ada, atau tambah menu debug `Runecrypt/Debug/Room/Ke Ruang Boss`); screenshot ke `Temp/Screens`, hapus setelahnya.
- [ ] Commit `feat: Sang Pemadam di ruang boss`.

### Task 6: Jeda

**Files:**
- Modify: `Input/RunecryptControls.inputactions` (aksi `Pause`: `<Keyboard>/escape`, `<Gamepad>/start`) dan wrapper C#-nya
- Create: `Scripts/Game/Ui/PauseMenu.cs`, `Scripts/Game/Ui/MenuInput.cs` (baca Up/Down/Confirm/Back dari keyboard panah+WASD+Enter/Spasi+Esc, gamepad D-pad/stik kiri+A+B, mouse hover/klik pada `RectTransform` item; dipakai PauseMenu, EndScreen, TitleMenu)
- Modify: `Scripts/Game/Ui/HudView.cs` (membangun PauseMenu dan vignette Kelaparan yang mendengar `PemadamBrain.HungerChanged`)
- Test: `Tests/EditMode/PausePlayModeTests.cs`

**Interfaces — Produces:**
- `PauseMenu.IsOpen` (static), `Open()`, `Close()`; item RESUME, QUIT TO TITLE; seed kecil di pojok. Buka: `GamePause.IsPaused = true; Time.timeScale = 0`. Tidak bisa dibuka bila `UpgradePanel.IsOpen`, panel slot terbuka, peta penuh terbuka, atau `RunSession.Current.Ended`.
- `SceneFlow.LoadTitle()` / `SceneFlow.LoadFloor()` (static, di `Scripts/Game/SceneFlow.cs`) — reset `timeScale`/`GamePause`/`PauseMenu` lalu `SceneManager.LoadScene`.

- [ ] Test: `Pause_StopsTimeAndResumeRestores`, `Pause_BlockedWhileUpgradeOpen`, `Pause_BlockedAfterRunEnded`, `SceneFlow_ResetsTimeScale`, `Hunger_ShowsVignette`.
- [ ] RED, implementasi, GREEN.
- [ ] Commit `feat: menu jeda dan vignette Kelaparan`.

### Task 7: Layar akhir dan input nama

**Files:**
- Create: `Scripts/Game/Ui/EndScreen.cs`
- Modify: `Scripts/Game/Rooms/FloorDirector.cs` (hapus `OnGUI` dan prompt Restart di layar; tombol Restart tetap untuk debug), `Scripts/Game/Ui/HudView.cs` (membangun EndScreen)
- Test: `Tests/EditMode/EndScreenPlayModeTests.cs`

**Interfaces:**
- Consumes: `RunSession.Ended`, `NameEntry`, `Leaderboard`, `RunScore`, `SceneFlow.LoadTitle()`.
- Produces: `EndScreen` — muncul ±1 dtk setelah `Ended` (dunia berhenti setelahnya). Judul VICTORY / FALLEN, baris statistik (DEPTH, TIME mm:ss, FOES, RELICS, SEED, SCORE), 3 slot huruf dengan kursor berkedip, petunjuk tombol sesuai perangkat. Nama awal dari `PlayerPrefs "lastName"`. Konfirmasi: tambah ke `Leaderboard` di `Application.persistentDataPath/leaderboard.json`, simpan, `PlayerPrefs` nama, isi `RunResult.Last/HighlightRank`, `SceneFlow.LoadTitle()`. `internal string LeaderboardPath` agar test memakai folder sementara.

- [ ] Test: `PlayerDies_ShowsFallen`, `BossDefeated_ShowsVictory`, `TypingNameAndConfirm_SavesEntryAndSetsHighlight`, `Confirm_LoadsTitleFlowCalled` (SceneFlow diganti delegasi di test), `NoOnGuiPromptRemains`.
- [ ] RED, implementasi, GREEN.
- [ ] Commit `feat: layar akhir dengan nama 3 huruf dan leaderboard`.

### Task 8: Scene judul dan tampilan leaderboard

**Files:**
- Create: `Scripts/Game/Ui/TitleMenu.cs`, `Scripts/Game/Ui/LeaderboardView.cs`, `Editor/M5aTitleBuilder.cs` (menu `Runecrypt/M5a/Build Title Scene`: buat `Scenes/Judul.unity` dengan kamera, latar makam gelap, logo, Light2D berkedip, TitleMenu; set Build Settings: `Judul` index 0, `M4_Lantai` index 1)
- Modify: `Editor/M1ActorBuilder.cs` (Build All memanggil builder judul), `ArtSource/scripts/` (logo RUNECRYPT piksel `title_logo.png` dan latar `title_bg.png`, script baru `make_title.py`)
- Test: `Tests/EditMode/TitlePlayModeTests.cs`

**Interfaces — Produces:**
- `TitleMenu`: item START, LEADERBOARD, SETTINGS (nonaktif), QUIT. START → `SceneFlow.LoadFloor()` (memanggil `Run.BeginNext()` lewat alur lantai yang ada). LEADERBOARD → tampil `LeaderboardView`; Back kembali. QUIT → `Application.Quit()` (Editor: `EditorApplication.isPlaying = false` lewat `#if UNITY_EDITOR`). Bila `RunResult.Last` ada saat scene dimuat: langsung tampil leaderboard dengan baris `HighlightRank` berkedip, lalu `RunResult.Last = null`.
- `LeaderboardView.Show(Leaderboard board, int highlight)`: 10 baris RANK NAME SCORE DEPTH TIME; kosong → "NO RECORDS YET".

- [ ] Test: `Title_SettingsSkippedByCursor`, `Title_StartCallsLoadFloor`, `Title_AfterRun_ShowsLeaderboardWithHighlight`, `LeaderboardView_EmptyShowsNoRecords`, `BuildSettings_TitleFirstFloorSecond`.
- [ ] RED, implementasi, jalankan `make_title.py` dan `Build All`, GREEN.
- [ ] Cek visual: screenshot judul dan leaderboard, satu run singkat lewat menu debug sampai layar akhir.
- [ ] Commit `feat: layar judul dan leaderboard`.

### Task 9: Verifikasi dan dokumen

- [ ] Jalankan seluruh suite EditMode via MCP (±18 menit, poll `get_test_job`). Expected: 0 gagal. `read_console` tanpa error.
- [ ] GDD: §6.3 angka Sang Pemadam (tandai keputusan Claude), §4 skor dengan batas 1500 dtk, §8.2 layar judul/jeda/akhir/leaderboard sesuai yang dibangun, §8.1a nama baru, §14 riwayat versi 1.14. Roadmap: baris M5 dipecah M5a ✅ / M5b / M5c / M5d.
- [ ] Commit `docs: GDD dan roadmap M5a`.

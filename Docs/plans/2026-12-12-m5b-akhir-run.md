# Rencana M5b: Akhir Run

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Run berakhir dengan peti boss, Gerbang Segel ke Ruang Terdalam, cutscene penyatuan, pertarungan sang guru (THE FALLEN KEEPER), cutscene penutup, lalu VICTORY dengan skor dan leaderboard baru.

**Architecture:** Semua terjadi di scene `M4_Lantai`. FloorDirector tidak lagi mengakhiri run saat Sang Pemadam kalah. Ia memunculkan peti dan gerbang, lalu membangun Ruang Terdalam sebagai ruangan tambahan jauh dari grid. Cutscene berupa aset data berisi langkah, dijalankan `CutscenePlayer` dengan waktu nyata. Sang guru dirakit dari `MiniBoss` dan komponen serangan yang sudah ada, ditambah `GuruBrain`.

**Tech Stack:** Unity 6000.3, URP 2D (Light2D), Input System, uGUI, Unity Test Framework (EditMode, test play mode lewat `EnterPlayMode`), Python 3.12 + Pillow untuk sprite.

**Spec:** `Docs/specs/2026-12-11-m5b-akhir-run-design.md`

## Global Constraints

- Tidak ada paket baru. Tidak memakai Unity Timeline.
- Sprite hanya dari script Python di `ArtSource/scripts/`; PNG hasil generate tidak diedit tangan.
- Konten (definisi boss, cutscene, kutukan, tabel peti, prefab) dibuat oleh builder Editor di menu `Runecrypt/M5b/...`, dipanggil dari `M1ActorBuilder.BuildAll`.
- Teks layar berbahasa Inggris dengan font Batu/Lilin; Batu tidak punya glyph `> < ( +`. Dialog cutscene berbahasa Indonesia.
- Nama baru dicatat di `reports/Daftar nama Inggris.md`: THE FALLEN KEEPER, THE DEEPEST, SEALED CHEST, DESCEND, Kutukan Redup = DIMMING CURSE.
- Tabel peti: Hadiah 70 / Mimik 15 / Kutukan 15, tanpa pengaman. Kelangkaan relic Biasa 3 : Langka 1.
- Peredup cahaya: Kutukan ×0,8, Sang Pemadam fase 2 ×0,7, sang guru fase 2 ×0,8, pintu boss ×0,9; hasil kali, batas bawah 0,5.
- Skor: 100 per ruang musuh bersih (maks 10), +500 Sang Pemadam kalah, +1000 sang guru kalah, 10 per musuh (panggilan tidak dihitung), bonus waktu `max(0, 1500 − detik)` hanya saat menang.
- Skip cutscene: tahan Confirm/Interact 1 detik; input diabaikan 0,5 detik pertama; Esc/Start membuka jeda dan cutscene berhenti.
- Jam run berhenti selama cutscene dan berhenti permanen saat sang guru kalah.
- Commit tanpa atribusi Claude. Jangan push. Jangan commit `Art/Enemies/*.png.meta`, `M1_Prototype.unity`, `VersionControlSettings.asset`, dan file untracked sesi lain.
- Test dijalankan lewat MCP `run_tests` + `get_test_job` (wait ≤ 280). Jangan edit script saat suite berjalan.
- Branch: `feature/m5b-akhir-run` dari `feature/m5a-boss-run`.

## Review Focus

1. Pemain tumbang saat fade Gerbang Segel atau saat cutscene penyatuan → satu layar FALLEN, cutscene berhenti, kontrol dan letterbox tidak tertinggal, jam tidak macet.
2. QUIT TO TITLE dari jeda di tengah cutscene → judul berjalan normal; flag cutscene, jeda jam, dan peredup cahaya kembali bersih di run berikutnya.
3. Kutukan Redup + Sang Pemadam fase 2 + sang guru fase 2 → hasil kali dengan batas 0,5; kematian boss mencabut hanya kuncinya sendiri.
4. Mimik dari peti masih hidup saat pemain masuk gerbang → Mimik dan musuh tersisa di arena boss dihapus, tidak mengejar ke Ruang Terdalam, kill tidak dihitung.
5. Tombol Confirm sudah ditahan sejak sebelum cutscene → tidak langsung skip; skip di tengah LightTween/ShowLine meninggalkan keadaan akhir yang benar (cahaya terang, boss aktif, kontrol kembali).

Setiap baris punya test di task pemiliknya (ditandai **[RF n]**).

---

### Task 1: Peredup cahaya pemain

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/LightDimmers.cs`
- Modify: `Assets/Runecrypt/Scripts/Game/PlayerController.cs` (properti `LightRadiusScale`, baris ~24–32)
- Modify: `Assets/Runecrypt/Scripts/Game/Bosses/PemadamBrain.cs` (baris ~106 dan ~138)
- Modify: `Assets/Runecrypt/Scripts/Game/SceneFlow.cs` (`ResetState`)
- Test: `Assets/Runecrypt/Tests/EditMode/LightDimmersTests.cs`, `PemadamPlayModeTests.cs`

**Interfaces:**
- Produces: `Runecrypt.Core.LightDimmers` (kelas biasa): `void Set(string key, float factor)`, `void Remove(string key)`, `float Scale { get; }` (hasil kali, min `LightDimmers.Floor = 0.5f`), `void Clear()`.
- Produces: `PlayerController.Dimmers` (`LightDimmers`) dan `PlayerController.SetDimmer(string key, float factor)` / `RemoveDimmer(string key)` yang memanggil `Recalculate()`. `LightRadiusScale` menjadi getter saja (= `Dimmers.Scale`).
- Produces: kunci konstan di `LightDimmers`: `Curse = "curse"`, `Pemadam = "pemadam"`, `Guru = "guru"`, `BossDoor = "bossdoor"`.

- [ ] **Step 1: Tulis test gagal**

```csharp
[Test] public void Empty_IsOne() => Assert.AreEqual(1f, new LightDimmers().Scale, 1e-4f);
[Test] public void Product_OfSources()
{ var d = new LightDimmers(); d.Set("curse", 0.8f); d.Set("pemadam", 0.7f); Assert.AreEqual(0.56f, d.Scale, 1e-4f); }
[Test] public void Floor_IsHalf() // [RF 3]
{ var d = new LightDimmers(); d.Set("curse", 0.8f); d.Set("pemadam", 0.7f); d.Set("guru", 0.8f); Assert.AreEqual(0.5f, d.Scale, 1e-4f); }
[Test] public void Remove_OnlyOwnKey()
{ var d = new LightDimmers(); d.Set("curse", 0.8f); d.Set("guru", 0.8f); d.Remove("guru"); Assert.AreEqual(0.8f, d.Scale, 1e-4f); }
[Test] public void Set_SameKeyReplaces()
{ var d = new LightDimmers(); d.Set("curse", 0.8f); d.Set("curse", 0.9f); Assert.AreEqual(0.9f, d.Scale, 1e-4f); }
```
Di `PemadamPlayModeTests` tambah `Death_KeepsCurseDimmer`: pemain dengan `SetDimmer(LightDimmers.Curse, 0.8f)`, boss masuk fase 2 lalu mati → `player.LightRadiusScale == 0.8f`.

- [ ] **Step 2: Jalankan, pastikan gagal** — `run_tests` `Runecrypt.Tests.LightDimmersTests` dan test baru. Expected: kompilasi gagal / FAIL.
- [ ] **Step 3: Implementasi** — `LightDimmers` dengan `Dictionary<string,float>`. PemadamBrain fase 2: `SetDimmer(LightDimmers.Pemadam, 0.7f)`; `End()`: `RemoveDimmer(LightDimmers.Pemadam)`. Ganti setter `LightRadiusScale` di test lama yang memakainya dengan `SetDimmer`.
- [ ] **Step 4: Jalankan** `LightDimmersTests`, `PemadamPlayModeTests`, `PlayerControllerPlayModeTests` (atau kelas yang memakai `LightRadiusScale`, cari dengan grep). Expected: PASS.
- [ ] **Step 5: Commit** `feat: peredup cahaya pemain bertumpuk`

### Task 2: Skor, hasil run, dan leaderboard v2

**Files:**
- Modify: `Scripts/Core/Run/RunScore.cs`, `Scripts/Core/Run/Leaderboard.cs`, `Scripts/Game/RunSession.cs`, `Scripts/Game/UI/EndScreen.cs:87,127`, `Scripts/Game/UI/LeaderboardView.cs:12,53`
- Create: `Scripts/Core/Run/RunOutcome.cs`
- Test: `Tests/EditMode/RunScoreTests.cs` (ada atau buat), `LeaderboardTests.cs`, `RunSessionPlayModeTests.cs`, `EndScreenPlayModeTests.cs`

**Interfaces:**
- Produces: `RunScore.Compute(int roomsCleared, bool pemadamDown, int kills, float seconds, bool won) -> int`.
- Produces: `RunOutcome.Text(bool won, bool reachedBoss, int roomsCleared) -> string`: `won` → `"CLEAR"`; `reachedBoss` → `"BOSS"`; selain itu `"ROOM " + Mathf.Min(roomsCleared + 1, 10)`.
- Produces: `RunResultData` kehilangan `depth`, mendapat `roomsCleared`, `pemadamDown`, `result` (string).
- Produces: `RunSession.RoomsCleared` (set oleh FloorDirector), `RunSession.ReachedBoss`, `RunSession.PemadamDown` (properti `{get; set;}`), `RunSession.ClockHeld` (`bool {get; set;}`, jam tidak berjalan saat true). Field `Depth` dihapus.
- Produces: `LeaderboardEntry.result` (string) menggantikan `depth`; `Leaderboard.Data.version` (int), `Leaderboard.Version = 2`.

- [ ] **Step 1: Test gagal**

```csharp
[Test] public void Score_Lost_RoomsAndKills() => Assert.AreEqual(4 * 100 + 7 * 10, RunScore.Compute(4, false, 7, 900f, false));
[Test] public void Score_PemadamDownLost() => Assert.AreEqual(1000 + 500 + 0, RunScore.Compute(10, true, 0, 2000f, false));
[Test] public void Score_Won() => Assert.AreEqual(1000 + 500 + 1000 + 300 + 50, RunScore.Compute(10, true, 5, 1200.4f, true));
[Test] public void Score_RoomsCapped() => Assert.AreEqual(1000, RunScore.Compute(12, false, 0, 0f, false));
[Test] public void Outcome_Texts()
{ Assert.AreEqual("CLEAR", RunOutcome.Text(true, true, 10)); Assert.AreEqual("BOSS", RunOutcome.Text(false, true, 10));
  Assert.AreEqual("ROOM 4", RunOutcome.Text(false, false, 3)); Assert.AreEqual("ROOM 10", RunOutcome.Text(false, false, 10)); }
[Test] public void Load_OldSchema_MovesToBak() // file M5a: {"entries":[{"name":"ABC","score":5,"depth":1}]}
{ /* tulis file tanpa version → Load → Entries.Count == 0, File.Exists(path + ".bak") */ }
[Test] public void SaveLoad_KeepsVersionAndResult() { /* Add entry result "CLEAR" → Save → Load → result == "CLEAR" */ }
```
`RunSessionPlayModeTests.Clock_HeldDoesNotAdvance`: `ClockHeld = true`, tunggu 0,3 dtk nyata → `Seconds < 0.05f`.
`EndScreenPlayModeTests.Stats_ShowResultNotDepth`: teks statistik memuat `"RESULT "` dan tidak memuat `"DEPTH"`.

- [ ] **Step 2: Jalankan** test di atas. Expected: FAIL / kompilasi gagal.
- [ ] **Step 3: Implementasi.** `Leaderboard.Load` memindah file ke `.bak` bila `version != Version` (selain file rusak). `RunSession.Finish` mengisi `roomsCleared`, `pemadamDown`, `result = RunOutcome.Text(won, ReachedBoss, RoomsCleared)`, `score = RunScore.Compute(...)`. EndScreen baris `RESULT {result.result}`; LeaderboardView kolom `RESULT`. Perbaiki semua pemakai `Depth`/`depth` (grep), termasuk FloorDirector `session.Depth = depth`.
- [ ] **Step 4: Jalankan** `RunScoreTests`, `LeaderboardTests`, `RunSessionPlayModeTests`, `EndScreenPlayModeTests`, `TitlePlayModeTests`. Expected: PASS.
- [ ] **Step 5: Commit** `feat: skor dan leaderboard tanpa kedalaman`

### Task 3: Pemutar cutscene

**Files:**
- Create: `Scripts/Game/Cutscenes/CutsceneDefinition.cs`, `CutsceneStep.cs` (dasar + semua jenis langkah dalam satu file), `CutscenePlayer.cs`, `CutsceneContext.cs`, `SkipPrompt.cs`
- Modify: `Scripts/Game/SceneFlow.cs` (`ResetState` memanggil `CutscenePlayer.ResetStatics()`), `Scripts/Game/PlayerController.cs` (diam saat `CutscenePlayer.IsPlaying`)
- Test: `Tests/EditMode/CutscenePlayModeTests.cs`

**Interfaces:**
- Produces: `CutsceneDefinition : ScriptableObject` dengan `string id`, `[SerializeReference] List<CutsceneStep> steps`, `[SerializeReference] List<CutsceneStep> shortSteps` (boleh kosong).
- Produces: `abstract class CutsceneStep { public abstract IEnumerator Play(CutsceneContext c); public abstract void Complete(CutsceneContext c); }`.
- Produces: jenis langkah: `LetterboxStep(bool show, float seconds)`, `FadeStep(float toAlpha, float seconds)`, `FlashStep(float seconds)`, `ShakeStep(float trauma)`, `CameraPanStep(string anchor, float seconds)` (dibulatkan ke 1/16 unit), `CameraReturnStep(float seconds)`, `MoveActorStep(string actor, string anchor, float seconds)`, `SpriteSwapStep(string actor, Sprite sprite)`, `ActorActiveStep(string actor, bool active)`, `LightTweenStep(string light /* "global" atau nama */, float intensity, Color color, float seconds)`, `ParticlesStep(string prefabKey, string from, string to, float seconds)`, `ShowLineStep(string speaker, string text, float holdSeconds)`, `ShowTitleStep(string title)`, `SfxStep(AudioClip clip)`, `WaitStep(float seconds)`, `InvokeStep(string eventKey)`.
- Produces: `CutsceneContext` berisi `Dictionary<string, Transform> Anchors`, `Dictionary<string, GameObject> Actors`, `Dictionary<string, Light2D> Lights`, `Dictionary<string, GameObject> Prefabs`, `event Action<string> Invoked`, kamera, kanvas.
- Produces: `CutscenePlayer : MonoBehaviour`: `static bool IsPlaying`, `static bool Watched(string id)`, `static void ResetStatics()`, `IEnumerator Run(CutsceneDefinition def, CutsceneContext ctx)` (pakai `shortSteps` bila `Watched(def.id)` dan `shortSteps.Count > 0`), `bool SkipRequested` (internal, untuk test), `const float HoldToSkip = 1f, SkipGuard = 0.5f`. Selama berjalan: `RunSession.Current.ClockHeld = true`, input pemain dikunci; selesai atau skip: kontrol kembali, `ClockHeld = false`.
- Skip: semua langkah tersisa (termasuk yang sedang berjalan) dipanggil `Complete()` berurutan.
- Jeda: saat `PauseMenu.IsOpen`, pemutar menunggu (tidak maju, tidak bisa skip). Confirm/Interact saat jeda tidak dihitung.
- Pemain mati (`PlayerController.Instance` mati / `RunSession.IsOver`): pemutar berhenti, letterbox dan kunci input dilepas, langkah sisa tidak dijalankan.

- [ ] **Step 1: Test gagal** (definisi dirakit di test dengan langkah uji `RecordStep` milik test)

```csharp
[UnityTest] public IEnumerator Runs_StepsInOrder()          // urutan Play tercatat A,B,C
[UnityTest] public IEnumerator Skip_CompletesRemaining()     // tahan skip 1,1 dtk setelah guard → Complete dipanggil untuk B dan C, IsPlaying false
[UnityTest] public IEnumerator Skip_IgnoredDuringGuard()     // [RF 5] SkipRequested ditekan sejak awal 0,4 dtk lalu dilepas → tidak skip
[UnityTest] public IEnumerator Pause_HoldsPlayback()         // PauseMenu dibuka → langkah Wait 0,3 dtk belum selesai setelah 0,6 dtk
[UnityTest] public IEnumerator Watched_PlaysShortSteps()     // jalankan dua kali → kedua kalinya hanya shortSteps
[UnityTest] public IEnumerator Clock_HeldWhilePlaying()      // RunSession.ClockHeld true selama main, false sesudahnya
[UnityTest] public IEnumerator PlayerDeath_StopsAndReleases()// [RF 1] Finish(false) di tengah → IsPlaying false, letterbox tersembunyi
[UnityTest] public IEnumerator LightTween_SkipLeavesFinalValue() // [RF 5] skip saat LightTweenStep → intensitas = target
[Test] public void ResetStatics_ClearsWatched()              // [RF 2]
```
Simulasi tahan-skip lewat properti internal `SkipHeldOverride` (bool?) supaya test tidak butuh input nyata.

- [ ] **Step 2: Jalankan** `CutscenePlayModeTests`. Expected: kompilasi gagal.
- [ ] **Step 3: Implementasi.** Semua waktu `Time.unscaledDeltaTime`. Letterbox dan kotak dialog: kanvas order 25 (di atas HUD, di bawah menu jeda 30 dan layar akhir 40). `ShowLineStep`: kotak semi-gelap bawah layar, font Lilin, 35 karakter/dtk, maksimal 2 baris; tekan Confirm sekali menampilkan seluruh baris. `SkipPrompt`: lingkaran progres pojok kanan bawah dengan teks `HOLD TO SKIP`, muncul setelah guard.
- [ ] **Step 4: Jalankan** `CutscenePlayModeTests`, `PausePlayModeTests`. Expected: PASS.
- [ ] **Step 5: Commit** `feat: pemutar cutscene berbasis data`

### Task 4: Peti boss dan Kutukan Redup

**Files:**
- Create: `Scripts/Core/BossChestRoll.cs`, `Scripts/Core/CurseDefinition.cs`, `Scripts/Game/BossChest.cs`, `Scripts/Game/CurseState.cs`
- Modify: `Scripts/Game/UI/HudView.cs` (ikon kutukan di bawah hati)
- Create: `Editor/M5bContentBuilder.cs` (menu `Runecrypt/M5b/Build Peti dan Kutukan`), `ArtSource/scripts/make_m5b_props.py` (peti boss tertutup/terbuka, ikon kutukan, gerbang segel, tungku mati/menyala)
- Test: `Tests/EditMode/BossChestTests.cs`, `BossChestPlayModeTests.cs`

**Interfaces:**
- Produces: `enum ChestOutcome { Reward, Mimic, Curse }`; `BossChestRoll.Roll(System.Random rng, int reward = 70, int mimic = 15, int curse = 15) -> ChestOutcome`.
- Produces: `CurseDefinition : ScriptableObject` (`displayName`, `Sprite icon`, `float lightFactor`). Aset `Data/Curses/KutukanRedup.asset`: `DIMMING CURSE`, `lightFactor 0.8`.
- Produces: `CurseState` (static): `Active` (`CurseDefinition`), `Apply(CurseDefinition, PlayerController)` → `SetDimmer(LightDimmers.Curse, def.lightFactor)`, `Clear(PlayerController)`, `event Action Changed`, `ResetStatics()` (dari `SceneFlow.ResetState`).
- Produces: `BossChest : Interactable`: `Init(ChestOutcome outcome, IReadOnlyList<RelicDefinition> pool, RelicPickup pickupPrefab, Enemy mimicPrefab, CurseDefinition curse)`; `Card` = `SEALED CHEST` / `Reward or ruin.`; `Interact` sekali: Reward → relic belum dimiliki lewat `RelicPicker.PickUnownedWeighted` (kosong → `player.Health` pulih penuh); Mimic → Mimik aktif di posisi peti dengan `ChestReward`; Curse → `CurseState.Apply`. Lalu sprite terbuka, `CanInteract = false`.
- Isi diundi saat peti muncul dari `Run.Random.Stream("bosschest")`.

- [ ] **Step 1: Test gagal**

```csharp
[Test] public void Roll_Distribution() // 10.000 undian seed 1 → Reward 0,67–0,73; Mimic 0,13–0,17; Curse 0,13–0,17
[Test] public void Roll_ZeroWeights() => Assert.AreEqual(ChestOutcome.Mimic, BossChestRoll.Roll(new System.Random(1), 0, 1, 0));
[UnityTest] public IEnumerator Reward_GivesUnownedRelic()
[UnityTest] public IEnumerator Reward_EmptyPool_HealsFull()
[UnityTest] public IEnumerator Mimic_SpawnsMimicOnInteract()   // tidak bangun saat pemain berdiri di sebelahnya 1 dtk
[UnityTest] public IEnumerator Curse_DimsAndShowsIcon()        // LightRadiusScale 0.8, HUD ikon aktif
[UnityTest] public IEnumerator Interact_OnlyOnce()
```
- [ ] **Step 2: Jalankan.** Expected: FAIL.
- [ ] **Step 3: Implementasi** sesuai Interfaces. Builder membuat aset kutukan dan prefab `BossChest` (sprite, Light2D redup, collider pemicu interaksi seperti pickup).
- [ ] **Step 4: Jalankan** `BossChestTests`, `BossChestPlayModeTests`, `HudPlayModeTests`. Expected: PASS.
- [ ] **Step 5: Commit** `feat: peti boss dan Kutukan Redup`

### Task 5: Sang Guru

**Files:**
- Create: `ArtSource/scripts/make_guru.py` → `Art/Bosses/guru_*.png` (64×64): `guru_dark_0` (siluet cutscene), `guru_0..3` (idle menyala), `guru_eyes_0..3`, `guru_free_0..1` (manusia berlutut), `guru_death_0..3`, ditambah `keeper_orb_0..1` (8×8).
- Create: `Scripts/Game/Bosses/GuruBrain.cs`, `Editor/M5bBossBuilder.cs` (`partial` dari `M4cMiniBossBuilder`, menu `Runecrypt/M5b/Build Sang Guru`)
- Test: `Tests/EditMode/GuruPlayModeTests.cs`, `GuruContentTests.cs`

**Interfaces:**
- Consumes: `PlayerController.SetDimmer/RemoveDimmer`, `LightDimmers.Guru` (Task 1).
- Produces: `GuruBrain : MonoBehaviour, IEnemyBrain` (wajib `MiniBoss`): field serangan `[SerializeField] ArcSwing swing; ChargeAttack charge; LightSnuffer snuffer; RadialBurst darkRing; LobStrike slam;`, `float snuffDimmer = 0.8f`. Fase 0 *Tulang*: swing dan charge bergantian. Fase 1 *Sumbu*: snuffer + swing, `SetDimmer(LightDimmers.Guru, 0.8f)`. Fase 2 *Kelam*: darkRing dan slam, cooldown ×0,65, dimmer guru dicabut. Pergantian fase: flash putih dan shake singkat lewat `FeedbackProfile` yang ada. `End()` pada Dying/OnDestroy: `RemoveDimmer(LightDimmers.Guru)`.
- Produces: `Data/Enemies/SangGuru.asset` (HP 480, speed 1.4, contactDamage 2, controlCooldown 5), `Data/MiniBosses/SangGuru.asset` (`displayName` `THE FALLEN KEEPER`, thresholds {0.66, 0.33}, intro 0), prefab `Prefabs/SangGuru` dengan `StunIgnoresControlCooldown` seperti Sang Pemadam. Angka awal, disetel saat playtest.
- Tidak memanggil musuh, tidak menjatuhkan hati.

- [ ] **Step 1: Uji ukuran sprite dulu.** Jalankan `make_guru.py` hanya `guru_0`, impor, taruh prefab sementara di ruang boss lewat menu debug, screenshot `manage_camera` dengan pemain di sebelahnya. Kriteria: siluet terbaca dari mata dan tepi menyala, tidak menutupi lebih dari 4×4 petak. Catat hasil di ledger; ubah ukuran bila gagal.
- [ ] **Step 2: Test gagal**

```csharp
[UnityTest] public IEnumerator Phase1_DimsPlayer()            // HP turun di bawah 0,66 → LightRadiusScale 0,8
[UnityTest] public IEnumerator Phase2_RemovesGuruDimmer()      // di bawah 0,33 → 1,0
[UnityTest] public IEnumerator Death_RemovesOnlyGuruDimmer()   // [RF 3] kutukan 0,8 + guru → mati → 0,8
[UnityTest] public IEnumerator Phase2_FasterCooldowns()        // slam.Cooldown == awal × 0,65
[Test] public void Content_MatchesSpec()                        // displayName, thresholds, HP 480, prefab punya GuruBrain dan 5 serangan
```
- [ ] **Step 3: Jalankan.** Expected: FAIL.
- [ ] **Step 4: Implementasi** sprite lengkap, `GuruBrain`, builder. Serangan meminjam aset data yang ada (proyektil tulang Ossuarium, DarkOrb, DarkMark).
- [ ] **Step 5: Jalankan** `GuruPlayModeTests`, `GuruContentTests`, `PemadamPlayModeTests`. Expected: PASS.
- [ ] **Step 6: Commit** `feat: Sang Guru tiga fase`

### Task 6: Akhir arena boss, Gerbang Segel, dan Ruang Terdalam

**Files:**
- Modify: `Scripts/Core/Rooms/FloorLayout.cs` (`RoomKind.Deepest`), `Scripts/Core/Rooms/RoomLayoutDefinition.cs` (`khusus_terdalam` → `Deepest`)
- Create: `Data/Rooms/Maps/khusus_terdalam.txt` (4 anglo di sudut, tungku terakhir di atas tengah, titik masuk bawah, aturan celah 3 petak), `Scripts/Game/Rooms/SealedGate.cs`, `Scripts/Game/Rooms/Furnace.cs`, `Scripts/Game/Rooms/FinaleDirector.cs`
- Modify: `Scripts/Game/Rooms/FloorDirector.cs` (`ClearCurrentRoom` cabang Boss, `BuildFloor`, `OnEnemyDied`, masuk ruang boss), `Editor/M4aFloorBuilder.cs` (referensi baru), `Editor/RoomDebugMenu.cs` (menu `Ke Ruang Terdalam`)
- Test: `Tests/EditMode/FinalePlayModeTests.cs`, `RoomClearanceTests` (otomatis mencakup peta baru), `FloorDirectorPlayModeTests.BossRoom_SpawnsFinalBoss_AndClearCompletesFloor` diubah

**Interfaces:**
- Consumes: `BossChest`, `BossChestRoll` (Task 4); `CutscenePlayer.Run`, `CutsceneContext` (Task 3); prefab `SangGuru` (Task 5); `RunSession.RoomsCleared/ReachedBoss/PemadamDown/ClockHeld` (Task 2).
- Produces: `SealedGate : Interactable` (`Card` `DESCEND` / `The heart of the crypt.`, `event Action Entered`, Light2D rune).
- Produces: `Furnace : MonoBehaviour`: `bool Lit`, `void Light(bool instant)` (sprite menyala + Light2D naik 1 dtk waktu nyata).
- Produces: `FinaleDirector : MonoBehaviour` di bawah FloorDirector: `[SerializeField] CutsceneDefinition fusion, ending; MiniBoss guruPrefab; BossChest chestPrefab; SealedGate gatePrefab;` `void BeginAfterPemadam(RoomInstance bossRoom)`, `IEnumerator EnterDeepest()`, `event Action GuruDefeated`, `internal RoomInstance Deepest`, `internal MiniBoss Guru`, `internal bool Finished`.
- FloorDirector: ruang boss bersih → `session.PemadamDown = true`, **tidak** `Finish`; `FloorCompleted` dipindah ke saat guru kalah. `session.RoomsCleared = Progress.Cleared` setiap ruang musuh bersih. Masuk ruang boss → `session.ReachedBoss = true`. Ruang Terdalam di-stamp di `BuildFloor` pada origin jauh dari grid (mis. `(-200, -200)` dalam petak), tidak masuk peta/minimap, kartu `THE DEEPEST`.
- Urutan `BeginAfterPemadam`: tungku arena boss `Light(false)`, peti di sel tengah-bawah arena, gerbang di sel tengah-atas.
- Urutan `EnterDeepest`: `ScreenFade.FadeOutIn` → di titik tengah: hapus semua `Enemy` tersisa di arena boss (tanpa memanggil `Enemy.AnyDied`, jadi tidak dihitung kill) **[RF 4]**, pindahkan pemain ke anchor masuk, kamera ke Ruang Terdalam → jalankan `fusion` → aktifkan `Guru` (tampilkan bar boss HUD) → saat `Defeated`: `ClockHeld = true` permanen, jalankan `ending` → `session.Finish(true)` → `FloorCompleted`.
- Pemain tumbang kapan saja → `Finish(false)` seperti biasa; cutscene berhenti (Task 3).

- [ ] **Step 1: Test gagal**

```csharp
[UnityTest] public IEnumerator PemadamDown_DoesNotEndRun_SpawnsChestAndGate()  // IsOver false, satu BossChest dan satu SealedGate, tungku arena Lit
[UnityTest] public IEnumerator Gate_MovesPlayerToDeepest_AndPlaysFusion()       // pemain di dalam Deepest.WorldRect, CutscenePlayer.IsPlaying lalu Guru aktif
[UnityTest] public IEnumerator Gate_RemovesLeftoverEnemies_WithoutKills()       // [RF 4] Mimik hidup → setelah masuk: tidak ada Enemy di arena, Kills tidak berubah
[UnityTest] public IEnumerator GuruDefeated_PlaysEnding_ThenWins()               // skip ending → IsOver, Result.won, result "CLEAR", tungku terakhir Lit
[UnityTest] public IEnumerator DeathDuringFusion_SingleFallen()                  // [RF 1] Ended dipanggil sekali, won false, result "BOSS"
[UnityTest] public IEnumerator Clock_StopsAfterGuruDefeated()
[Test] public void DeepestLayout_ParsesAsDeepest_WithFourBraziers()
```
- [ ] **Step 2: Jalankan.** Expected: FAIL.
- [ ] **Step 3: Implementasi** sesuai Interfaces; perbarui `M4aFloorBuilder` dan build ulang scene lewat `Runecrypt/M4a/...` dan `Runecrypt/M5b/...`.
- [ ] **Step 4: Jalankan** `FinalePlayModeTests`, `FloorDirectorPlayModeTests`, `RoomClearanceTests`, `FloorGeneratorTests`. Expected: PASS.
- [ ] **Step 5: Commit** `feat: Gerbang Segel dan Ruang Terdalam`

### Task 7: Isi cutscene penyatuan dan penutup

**Files:**
- Create: `Editor/M5bCutsceneBuilder.cs` (menu `Runecrypt/M5b/Build Cutscene`) → `Data/Cutscenes/Penyatuan.asset`, `Data/Cutscenes/Penutup.asset`; prefab partikel `Prefabs/Fx/BoneAbsorb`, `WickAbsorb`, `DarkBurst`, `EmberHandover` (sprite dari `make_m5b_props.py`)
- Test: `Tests/EditMode/CutsceneContentTests.cs`, `FinalePlayModeTests` (tambah)

**Interfaces:**
- Consumes: semua jenis langkah Task 3, anchor dan aktor yang didaftarkan `FinaleDirector` (Task 6): anchor `entry`, `guru`, `furnace`, `left`, `right`; aktor `guru_dark`, `pemadam_smoke`, `guru_free`, `player`; lampu `global`, `furnace`, `player`; event `spawn_guru`, `free_guru`, `light_furnace`.

**Isi (durasi target; dialog boleh disetel, maks 2 baris):**
- *Penyatuan ±25 dtk:* Letterbox masuk 0,4 → CameraPan `guru` 1,5 → Wait 1 → aktor `pemadam_smoke` MoveActor ke `guru` 2 → ShowLine Guru: "…Muridku? Jangan mendekat. Lari!" 3 → Particles `BoneAbsorb` `left`→`guru` 2 dan `WickAbsorb` `right`→`guru` 2 → Shake 0,6 + Flash 0,15 → SpriteSwap `guru_dark` siluet mata merah → Wait 1 → LightTween `guru` naik 1 → Invoke `spawn_guru` → ShowTitle `THE FALLEN KEEPER` → CameraReturn 0,8 → Letterbox keluar 0,4. *shortSteps ±5 dtk:* Letterbox, Flash, Invoke `spawn_guru`, ShowTitle, Letterbox keluar.
- *Penutup ±32 dtk:* Letterbox → Flash + Particles `DarkBurst` dari `guru` → Invoke `free_guru` (aktor `guru_free` berlutut) → Wait 1,5 → ShowLine Guru: "Kau datang sejauh ini… Api ini milikmu sekarang." 3,5 → ShowLine Guru: "Jaga ia. Bukan untuk membakar, tapi untuk menjaga." 3,5 → Particles `EmberHandover` `guru`→`player` 2 → LightTween `player` membesar sebentar → MoveActor `player` ke `furnace` 2 → Invoke `light_furnace` → LightTween `global` ke terang hangat 4 → Wait 2 → Fade ke hitam 1.

- [ ] **Step 1: Test gagal**

```csharp
[Test] public void Fusion_HasSpawnGuruAndShortVersion()      // ada InvokeStep "spawn_guru" di steps dan shortSteps
[Test] public void Ending_LightsFurnaceAndGlobal()
[Test] public void Durations_WithinBudget()                   // jumlah durasi: penyatuan 20–30 dtk, short ≤ 6, penutup 25–40
[UnityTest] public IEnumerator FullFinale_Watched_EndsInVictory() // tanpa skip, dengan anchor nyata → VICTORY, tungku Lit, cahaya global naik
```
- [ ] **Step 2: Jalankan.** Expected: FAIL.
- [ ] **Step 3: Implementasi** builder; pastikan teks Lilin memuat semua glyph dialog (cek tanda `…`; ganti dengan `...` bila tidak ada).
- [ ] **Step 4: Jalankan** `CutsceneContentTests`, `FinalePlayModeTests`. Expected: PASS. Lalu cek visual: menu debug `Ke Ruang Terdalam`, screenshot tiga momen penyatuan dan dua momen penutup.
- [ ] **Step 5: Commit** `feat: cutscene penyatuan dan penutup`

### Task 8: Pintu ruang harta dan pintu boss

**Files:**
- Modify: `Scripts/Game/Rooms/RoomStamper.cs` (`BuildGate`: bingkai per jenis ruang tujuan), `Scripts/Core/MiniBossDefinition.cs` (`GameObject doorPrefab`)
- Create: `Scripts/Game/Rooms/BossDoorAura.cs`; sprite bingkai emas dan tirai jubah di `make_m5b_props.py`
- Modify: `Editor/M5aBossBuilder.cs` (Sang Pemadam: `doorPrefab` tirai)
- Test: `Tests/EditMode/DoorDressingPlayModeTests.cs`

**Interfaces:**
- Consumes: `PlayerController.SetDimmer/RemoveDimmer`, `LightDimmers.BossDoor` (Task 1).
- Produces: `BossDoorAura : MonoBehaviour`: `[SerializeField] float radius = 3f, dimFactor = 0.9f; WallTorch[] torches;` saat pemain dalam radius: obor padam (`WallTorch.SetLit(false)` atau API yang ada) dan `SetDimmer(BossDoor, 0.9f)`; keluar radius atau pintu boss terbuka dan pemain masuk: obor menyala, dimmer dicabut; `OnDestroy` mencabut dimmer.

- [ ] **Step 1: Test gagal**

```csharp
[UnityTest] public IEnumerator TreasureDoor_HasGoldFrame()
[UnityTest] public IEnumerator BossDoor_UsesDefinitionPrefab()
[UnityTest] public IEnumerator BossDoor_Near_SnuffsTorchesAndDims()   // 0,9
[UnityTest] public IEnumerator BossDoor_Leave_Restores()
```
- [ ] **Step 2: Jalankan.** Expected: FAIL.
- [ ] **Step 3: Implementasi** sesuai Interfaces; build ulang scene.
- [ ] **Step 4: Jalankan** `DoorDressingPlayModeTests`, `FloorDirectorPlayModeTests`, `M4aSceneTests`. Expected: PASS.
- [ ] **Step 5: Commit** `feat: pintu ruang harta dan pintu boss`

### Task 9: Dokumen dan verifikasi akhir

**Files:**
- Modify: `Docs/GDD.md` (§2.2 cerita dan tabel lantai, §3.3 flowchart tanpa "Turun lebih dalam?", §4 skor, §6 boss akhir dan peti, §8 layar akhir RESULT, §8.1a nama baru, riwayat versi 1.15), `Docs/plans/2026-11-17-roadmap.md` (M5b = Akhir run ✅), `Docs/specs/2026-11-18-peti-pintu-cerita-design.md` (catatan di §4, §5, §9 bahwa bagian itu diganti spec M5b), `reports/Daftar nama Inggris.md`

- [ ] **Step 1:** Perbarui dokumen di atas.
- [ ] **Step 2:** Jalankan seluruh suite EditMode lewat MCP. Expected: 0 gagal. `read_console` tanpa error.
- [ ] **Step 3:** Run debug dari ruang awal sampai VICTORY lewat Ruang Terdalam (menu debug untuk mempercepat ruang musuh), screenshot kedua cutscene dan layar akhir dengan `RESULT CLEAR`. Hapus screenshot sementara.
- [ ] **Step 4: Commit** `docs: GDD dan roadmap M5b`

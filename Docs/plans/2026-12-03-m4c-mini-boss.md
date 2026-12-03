# M4c Mini boss Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Ruang musuh bersih ke-5 dan ke-10 memunculkan mini boss sungguhan (Ossuarium Hidup, Pemungut Sumbu) menggantikan gelombang ×1,5.

**Architecture:** Pendekatan C dari spec. Mini boss tetap `Enemy` biasa, ditambah: pelacak fase dan pemilih titik muncul di `Runecrypt.Core` (EditMode TDD), komponen serangan kecil yang bisa dipakai ulang di `Scripts/Game/Bosses/`, komponen `MiniBoss` yang mengurus fase, kebal, intro, panggilan, dan hadiah, serta otak tipis per boss. `FloorDirector` memakai daftar mini boss untuk slot ke-5/ke-10 dan tetap jatuh ke gelombang ×1,5 bila kosong.

**Tech Stack:** Unity 6000.3.26f1, URP 2D (Light2D), Unity Test Framework (EditMode, termasuk test yang masuk Play Mode), codeart2d untuk sprite, Python sintesis SFX, MCP for Unity.

**Spec:** `Docs/specs/2026-12-03-m4c-mini-boss-design.md` (disetujui user 3 Des 2026). Riset `reports/Referensi wujud mini boss.md`, konsep `ArtSource/prototype/m4c_konsep_halus.png`.

## Global Constraints

- Tanpa paket atau dependensi baru. Tanpa asset pack pihak ketiga.
- Damage setiap serangan dan sentuhan mini boss: **1 HP**. Mini boss tidak terkena knockback. Stun membatalkan serangan yang sedang ditelegraph; buta = berjalan acak dan tidak menyerang.
- Kebal **1 dtk** saat melewati batas fase dan selama intro (±1,5 dtk).
- Ossuarium: HP **120**, batas fase **0,67 dan 0,33**, seruduk telegraph **0,8 dtk**, batas gelinding **1,5 dtk**, pusing **1 dtk**, jeda **±3 dtk** (fase 3: **±2 dtk**, kecepatan **+25%**), rontok memanggil **2 Tulang Penjaga**, Hujan Serpih telegraph **0,5 dtk**, **8** serpih.
- Pemungut: HP **144**, batas fase **0,5**, jarak jaga **2–4 tile**, Ayunan telegraph **0,6 dtk**, radius **1,8 tile**, sudut **120°**, memungut tiap **±10 dtk** dengan telegraph **0,5 dtk**, Nyala Dingin telegraph **0,8 dtk** radius **1,5 tile**, panggil **2 Pelita Sesat** sekali saat masuk fase 2, **3** lentera, nyala bebas radius **2 tile**, terhuyung **1 dtk**.
- Lentera pecah oleh **2 tembakan bola api dasar** (damage bola api = 3, jadi HP lentera 6) atau satu hit dengan damage ≥ 4 (hit skill), terlepas dari bonus Tersingkap.
- Ruangan bersih saat mini boss mati; musuh panggilan ikut runtuh dan tidak dihitung. Mini boss menjatuhkan **1 hati penuh (+2 HP)**.
- Sprite 48x48 (tubuh terlihat ±40 px) lewat codeart2d `--strict-qc`; telegraph dan mata di sorting order ≥ 9.
- Logika inti di `Runecrypt.Core` dengan EditMode test lebih dulu (superpowers:test-driven-development).
- Test yang masuk Play Mode: `EnterPlayMode` di tingkat teratas method, scene test kosong, `WaitForSeconds` tidak menunggu (pakai `FloorDirectorPlayModeTests.Until`), cek charger sebelum test waktu (`(Get-CimInstance Win32_Battery).BatteryStatus` = 2).
- Commit tanpa atribusi Claude. Jangan commit churn `M1_Prototype.unity`, `*.png.meta` importer lama, `ProjectSettings/VersionControlSettings.asset`. `M4_Lantai.unity` hanya bila memuat wiring baru (Task 9).
- Operasi Unity lewat skill `unity-mcp-skill`; setelah menulis script tunggu `is_compiling == false`, lalu `read_console`.

## Review Focus

1. **Mini boss tewas oleh satu pukulan besar yang melewati dua batas fase** (mis. Bintang Runtuh di 70% → 30%): kedua efek fase tetap terjadi tepat sekali (rontok dua kali memanggil 2+2 Tulang), tanpa error. Test di Task 1 dan Task 7.
2. **Pemain mati saat pertarungan mini boss** atau **mini boss mati saat intro/kebal**: tidak ada event ganda, ruangan tidak bersih dua kali, layar "Tumbang" tetap muncul. Test di Task 6.
3. **Batas 12 musuh hidup:** rontok atau panggilan saat sudah ada banyak musuh memanggil sebanyak yang muat saja, tanpa melebihi 12. Test di Task 5.
4. **Seruduk di peta sempit / dekat pilar:** tidak pernah macet terus-menerus; batas gelinding 1,5 dtk selalu mengakhiri seruduk dan titik muncul punya ruang bebas. Test di Task 2 dan Task 3.
5. **Memungut saat tidak ada cahaya** atau **sasarannya padam di tengah jalan** (pemain menyalakan lagi, Bara habis): langkah dilewati tanpa error dan Pemungut kembali ke pola biasa. Test di Task 4 dan Task 8.

---

### Task 1: Pelacak fase mini boss (Core)

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/MiniBossPhases.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/MiniBossPhasesTests.cs`

**Interfaces:**
- Produces: `public class MiniBossPhases { public MiniBossPhases(float[] thresholds); public int Phase { get; } public int Count { get; } public List<int> Advance(float hpRatio); }` — `thresholds` menurun (mis. `{0.67f, 0.33f}`), `Phase` mulai 0, `Count = thresholds.Length + 1`, `Advance` mengembalikan fase-fase yang **baru** dimasuki secara berurutan.

- [ ] **Step 1: Write the failing tests**

```csharp
[Test] public void Starts_AtPhaseZero() { var p = new MiniBossPhases(new[] { 0.67f, 0.33f }); Assert.AreEqual(0, p.Phase); Assert.AreEqual(3, p.Count); }
[Test] public void CrossingOneThreshold_EntersNextPhaseOnce() {
    var p = new MiniBossPhases(new[] { 0.67f, 0.33f });
    CollectionAssert.AreEqual(new[] { 1 }, p.Advance(0.66f));
    CollectionAssert.IsEmpty(p.Advance(0.5f));
    Assert.AreEqual(1, p.Phase); }
[Test] public void BigHit_CrossesTwoThresholds_InOrder() {
    var p = new MiniBossPhases(new[] { 0.67f, 0.33f });
    CollectionAssert.AreEqual(new[] { 1, 2 }, p.Advance(0.2f)); }
[Test] public void ExactThreshold_CountsAsCrossed() { var p = new MiniBossPhases(new[] { 0.5f }); CollectionAssert.AreEqual(new[] { 1 }, p.Advance(0.5f)); }
[Test] public void Death_EntersRemainingPhases_ThenNothing() {
    var p = new MiniBossPhases(new[] { 0.67f, 0.33f });
    CollectionAssert.AreEqual(new[] { 1, 2 }, p.Advance(0f));
    CollectionAssert.IsEmpty(p.Advance(0f)); }
[Test] public void HealingNeverGoesBack() { var p = new MiniBossPhases(new[] { 0.5f }); p.Advance(0.4f); CollectionAssert.IsEmpty(p.Advance(0.9f)); Assert.AreEqual(1, p.Phase); }
```

- [ ] **Step 2: Run** `run_tests` EditMode filter `MiniBossPhasesTests` → FAIL (type tidak ada).
- [ ] **Step 3: Implement `MiniBossPhases`** (rasio ≤ batas berarti sudah lewat).
- [ ] **Step 4: Run** → PASS.
- [ ] **Step 5: Commit** `feat: pelacak fase mini boss`

### Task 2: Titik muncul mini boss yang lapang (Core)

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/Rooms/MiniBossSpawn.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/MiniBossSpawnTests.cs`

**Interfaces:**
- Consumes: `RoomMap` (`Spawns`, `IsWalkable`, `Mirror`), `RoomLayoutDefinition.Map`.
- Produces: `public static class MiniBossSpawn { public static Vector2Int Pick(RoomMap map, Vector2 playerCell, int clearance = 1); }` — titik spawn peta terjauh dari pemain yang semua sel dalam kotak `(2·clearance+1)²` di sekitarnya bisa dilalui; kalau tidak ada yang lapang, titik spawn terjauh.

- [ ] **Step 1: Write the failing tests**
  - `Pick_ReturnsFarthestClearSpawn` pada peta kecil buatan test (string 30×17 dengan dua `S`, satu menempel pilar): hasil = spawn yang lapang walau lebih dekat.
  - `Pick_FallsBackToFarthest_WhenNoneClear`.
  - `AllArchetypes_AllMirrors_HaveClearSpawn`: untuk setiap `.txt` ruang musuh di `Assets/Runecrypt/Data/Rooms/Maps/` × 4 cermin, dan pemain di tiap sel pintu, `Pick` mengembalikan spawn yang lapang (`clearance = 1`). Kalau sebuah peta gagal, perbaiki petanya (geser `S`), bukan aturannya.
- [ ] **Step 2: Run** filter `MiniBossSpawnTests` → FAIL.
- [ ] **Step 3: Implement `MiniBossSpawn.Pick`.**
- [ ] **Step 4: Run** → PASS (perbaiki peta bila perlu, jalankan juga `RoomMapTests`/test peta M4a yang ada).
- [ ] **Step 5: Commit** `feat: titik muncul mini boss yang lapang di semua peta`

### Task 3: Kebutuhan umum di Enemy dan Anglo

**Files:**
- Modify: `Assets/Runecrypt/Scripts/Core/EnemyDefinition.cs` (field `ignoresKnockback`)
- Modify: `Assets/Runecrypt/Scripts/Game/Enemy.cs`
- Modify: `Assets/Runecrypt/Scripts/Game/Brazier.cs`, `Assets/Runecrypt/Scripts/Game/Skills/EmberPatch.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/MiniBossEnemyPlayModeTests.cs`

**Interfaces:**
- Produces:
  - `EnemyDefinition.ignoresKnockback : bool` (default false).
  - `Enemy.HpRatio : float` (`Current / Max`), `Enemy.IsInvulnerable : bool`, `Enemy.SetInvulnerable(float until)`, `internal void Collapse()` (mati lewat jalur `Die` biasa, dipakai untuk meruntuhkan musuh panggilan), `public event Action<Enemy> Damaged` (setelah damage diterapkan).
  - `Brazier.Extinguish()` — `state.Reset()` dan cahaya mati; bisa dinyalakan lagi oleh api.
  - `EmberPatch.Snuff()` — Bara padam dan hilang sekarang.

- [ ] **Step 1: Write the failing tests** (pola `ProjectilePlayModeTests.MakeEnemy`):
  - `Invulnerable_IgnoresDamage_ButFlashes`: `SetInvulnerable(now+1)`, `TakeHit(3)` → `CurrentHp` tetap.
  - `IgnoresKnockback_VelocityUnchanged` dengan definisi `ignoresKnockback = true`.
  - `HpRatio_And_Damaged_Event`.
  - `Collapse_RaisesAnyDiedOnce`.
  - `Brazier_Extinguish_TurnsOffLightAndCanRelight`.
  - `EmberPatch_Snuff_RemovesLightSource`.
- [ ] **Step 2: Run** filter `MiniBossEnemyPlayModeTests` → FAIL.
- [ ] **Step 3: Implement** (knockback: lewati impuls bila `ignoresKnockback`; kebal: `TakeHit` hanya kedipan redup tanpa angka/damage).
- [ ] **Step 4: Run** test baru + seluruh suite EditMode → PASS (460 + baru).
- [ ] **Step 5: Commit** `feat: kebal sementara, tanpa knockback, dan pemadam Anglo/Bara untuk mini boss`

### Task 4: Komponen serangan yang bisa dipakai ulang

**Files:**
- Create di `Assets/Runecrypt/Scripts/Game/Bosses/`: `BossAttack.cs` (basis), `ChargeAttack.cs`, `RadialBurst.cs`, `ArcSwing.cs`, `LobStrike.cs`, `LightSnuffer.cs`, `BreakablePart.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/BossAttackPlayModeTests.cs`

**Interfaces:**
- Consumes: `Enemy.IsStunnedOrBlind`, `EnemyShot.Launch`, `PlayerController.Instance.TakeHit(HitInfo)`, `Brazier.Extinguish`, `EmberPatch.Snuff`, `LightSourceBehaviour`.
- Produces (semua `[RequireComponent(typeof(Enemy))]`, angka `[SerializeField]` dengan default = Global Constraints):
  - `abstract class BossAttack : MonoBehaviour { public bool Busy { get; } public bool Ready(float now); public void Begin(float now); protected abstract IEnumerator Run(); public void Cancel(); public event Action Finished; }` — `Ready` memeriksa cooldown, `Cancel` dipanggil saat stun/buta (menyembunyikan telegraph), coroutine berhenti bila `enemy.IsStunnedOrBlind`.
  - `ChargeAttack : BossAttack` + `bool TrySteer(out Vector2 dir)` (dipakai otak saat Busy) dan `public bool Dazed { get; }`. Telegraph garis (sprite `bolt_telegraph`), arah dikunci, berhenti saat kontak dengan collider statis/penghalang atau setelah `maxRoll`; lalu pusing.
  - `RadialBurst : BossAttack` (`count`, `telegraph`, `EnemyShot shotPrefab`).
  - `ArcSwing : BossAttack` (`radius`, `angle`, `telegraph`).
  - `LobStrike : BossAttack` (`radius`, `telegraph`, prefab lingkaran telegraph dan ledakan).
  - `LightSnuffer : BossAttack` + `public bool HasTarget(out Vector2 at)` — Anglo yang menyala atau Bara di ruangan saat ini; padamkan setelah `telegraph` bila masih menyala.
  - `BreakablePart : MonoBehaviour, IDamageable { public bool Broken { get; } public event Action<BreakablePart> Broke; }` — `hp = 6`, hit dengan damage ≥ 4 langsung pecah; saat pecah memunculkan `freeFlamePrefab` di posisinya (Light2D + `LightSourceBehaviour` radius 2).
- [ ] **Step 1: Write the failing tests**: `Charge_StopsAtWall_ThenDazed`, `Charge_EndsAfterMaxRoll_InOpenSpace`, `Charge_CancelledByStun_HidesTelegraph`, `RadialBurst_Fires8Shots`, `ArcSwing_HitsPlayerInsideArc_NotBehind`, `LobStrike_HitsOnlyInsideRadius_AfterTelegraph`, `Snuffer_NoTarget_SkipsWithoutError`, `Snuffer_TargetRelitMidway_StillEndsCleanly`, `Breakable_TwoFireballs_Breaks_AndLeavesLightSource`, `Breakable_SkillHit_BreaksAtOnce`, `Breakable_Hit_DoesNotDamageOwner`.
- [ ] **Step 2: Run** filter `BossAttackPlayModeTests` → FAIL.
- [ ] **Step 3: Implement** komponen satu per satu sampai test hijau.
- [ ] **Step 4: Run** filter + suite penuh → PASS.
- [ ] **Step 5: Commit** `feat: komponen serangan boss (seruduk, tembakan melingkar, ayunan, lemparan, pemadam, bagian pecah)`

### Task 5: Komponen MiniBoss dan data mini boss

**Files:**
- Create: `Assets/Runecrypt/Scripts/Core/MiniBossDefinition.cs` (ScriptableObject)
- Create: `Assets/Runecrypt/Scripts/Game/Bosses/MiniBoss.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/MiniBossPlayModeTests.cs`

**Interfaces:**
- Consumes: Task 1 `MiniBossPhases`, Task 3 `Enemy` API, `HeartPickup.Launch(origin, offset)`.
- Produces:
  - `[CreateAssetMenu(menuName = "Runecrypt/Mini Boss")] class MiniBossDefinition : ScriptableObject { string displayName; float[] phaseThresholds; float phaseInvulnerable = 1f; float introSeconds = 1.5f; }`
  - `class MiniBoss : MonoBehaviour` dengan `[SerializeField] MiniBossDefinition definition; [SerializeField] HeartPickup heartPrefab;` dan: `public MiniBossDefinition Definition`, `public Enemy Enemy`, `public int Phase`, `public bool InIntro`, `public event Action<int> PhaseEntered`, `public event Action<MiniBoss> Defeated`, `public void BeginIntro(float now)`, `public int Summon(Enemy prefab, int count, float radius = 1.5f)` (mengembalikan jumlah yang benar-benar muncul, dibatasi agar `Enemy.Active.Count` ≤ 12), `public IReadOnlyList<Enemy> Summoned`, `public void CollapseSummoned()`, `public readonly List<Vector2> ExtraEmbers` (titik tambahan asal bara roh, diisi otak boss sebelum `Defeated`).
  - Perilaku: kebal selama intro dan `phaseInvulnerable` setelah tiap fase baru; `PhaseEntered` sekali per fase (berurutan bila dua batas sekaligus); saat mati: `CollapseSummoned`, luncurkan satu hati penuh, `Defeated`.
- [ ] **Step 1: Write the failing tests**: `Intro_IsInvulnerable_ThenVulnerable`, `PhaseEntered_FiresOncePerThreshold_WithInvulnerability`, `BigHit_FiresBothPhases`, `Summon_RespectsTwelveAliveCap`, `Death_CollapsesSummoned_DropsOneFullHeart_RaisesDefeatedOnce`, `DeathDuringIntro_NotPossible` (kebal).
- [ ] **Step 2: Run** → FAIL. **Step 3: Implement.** **Step 4: Run** → PASS.
- [ ] **Step 5: Commit** `feat: komponen mini boss (fase, kebal, panggilan, hadiah)`

### Task 6: Slot mini boss di FloorDirector

**Files:**
- Modify: `Assets/Runecrypt/Scripts/Game/Rooms/FloorDirector.cs`
- Modify: `Assets/Runecrypt/Tests/EditMode/FloorDirectorPlayModeTests.cs`

**Interfaces:**
- Consumes: Task 2 `MiniBossSpawn.Pick`, Task 5 `MiniBoss`.
- Produces: `[SerializeField] List<MiniBoss> miniBosses` (indeks 0 = slot ke-5, 1 = slot ke-10); `internal void ConfigureMiniBosses(List<MiniBoss> list)`; `public MiniBoss ActiveMiniBoss { get; }`; `public event Action<MiniBoss> MiniBossStarted`. Indeks slot = `Progress.Cleared / 5` saat `plan.MiniBossSlot`.
- Perilaku: slot dengan entri → tanpa gelombang; setelah `firstWaveDelay` mini boss muncul di `MiniBossSpawn.Pick` (sel pemain), `BeginIntro`, `MiniBossStarted`. `Defeated` → posisi mini boss dan `MiniBoss.ExtraEmbers` masuk `fallen`, lalu `RoomCleared()`. Musuh panggilan tidak masuk `spawned`. Entri kosong → gelombang ×1,5 seperti sekarang.
- [ ] **Step 1: Write the failing tests**: `MiniBossSlot_SpawnsBoss_NoWaves`, `MiniBossDefeated_ClearsRoom_LightsTorches_ShowsLineForClearCount`, `EmptyMiniBossList_FallsBackToHeavyWaves` (test lama `Plan_MiniBossSlotIsHeavier` tetap), `PlayerDiesDuringMiniBoss_NoClear_ShowsDeathText`, `SummonedAdds_DoNotBlockClear`.
- [ ] **Step 2: Run** filter `FloorDirectorPlayModeTests` → FAIL pada test baru.
- [ ] **Step 3: Implement.** **Step 4: Run** filter + suite penuh → PASS.
- [ ] **Step 5: Commit** `feat: slot mini boss memunculkan mini boss di lantai`

### Task 7: Bar HP boss dan banner nama di HUD

**Files:**
- Modify: `Assets/Runecrypt/Scripts/Game/UI/HudView.cs`, builder yang sekarang membuat HUD (cari pemanggil `HudView` di `Assets/Runecrypt/Editor/`) untuk elemen UI, `ArtSource/scripts/make_hud.py` (bingkai bar bila perlu)
- Test: `Assets/Runecrypt/Tests/EditMode/HudPlayModeTests.cs`

**Interfaces:**
- Consumes: Task 6 `FloorDirector.MiniBossStarted`, `MiniBoss.Enemy.HpRatio`, `MiniBoss.Defeated`.
- Produces: `HudView.ShowBoss(string name)`, `HudView.SetBossRatio(float r)`, `HudView.HideBoss()`, `internal float BossFill`, `internal bool BossShown`. Banner nama memakai banner tengah atas ±1,5 dtk (huruf kapital), bar di bawahnya sampai mati.
- [ ] **Step 1: Write the failing tests**: `MiniBossStarted_ShowsNameBannerAndBar`, `BarFollowsHpRatio`, `Defeated_HidesBar`, `RoomCounterStaysVisible`.
- [ ] **Step 2–4:** FAIL → implement → PASS.
- [ ] **Step 5: Commit** `feat: bar HP mini boss di HUD`

### Task 8: Ossuarium Hidup (sprite, SFX, prefab, otak)

**Files:**
- Create: `ArtSource/scripts/codeart_m4c.py` (sprite final dari `codeart_m4c_refine.py`: `ossuarium_idle_0..1`, `ossuarium_cracked_0..1`, `ossuarium_core_0..1`, `ossuarium_daze_0`, `ossuarium_death_0..2`, `bone_shard_0`), daftarkan di `export_codeart.py` → `Assets/Runecrypt/Art/Bosses/`
- Create: `ArtSource/scripts/make_sfx_miniboss.py` (gemuruh seruduk, derak rontok, desing serpih, aksen banner) → `Assets/Runecrypt/Audio/`
- Create: `Assets/Runecrypt/Scripts/Game/Bosses/OssuariumBrain.cs`
- Create: `Assets/Runecrypt/Editor/M4cMiniBossBuilder.cs` (menu `Runecrypt/M4c/Build Mini Boss`, pola `M3bContentBuilder`: `EnemyDefinition` HP 120, `ignoresKnockback`, prefab `Ossuarium.prefab` dengan `Enemy`, `MiniBoss`, `ChargeAttack`, `RadialBurst`, collider lingkaran ±1,1 tile, mata unlit order 10, inti dengan `LightSourceBehaviour` mati sampai fase 3)
- Test: `Assets/Runecrypt/Tests/EditMode/OssuariumPlayModeTests.cs`

**Interfaces:**
- Consumes: Task 4 `ChargeAttack`, `RadialBurst`; Task 5 `MiniBoss.PhaseEntered`, `Summon`.
- Produces: `OssuariumBrain : MonoBehaviour, IEnemyBrain` — fase 0: kejar + seruduk; fase 1: + Hujan Serpih di antara seruduk; fase 2: inti menyala (cahaya aturan aktif), kecepatan ×1,25, jeda seruduk 2 dtk. Tiap `PhaseEntered` (1 dan 2): ganti sprite lapisan, `Summon(TulangPenjaga, 2)`, guncangan sedang. Intro: serpih tulang (partikel sprite `bone_shard`) berkumpul ke titik muncul selama `introSeconds`. Mati: `remains` memakai tumpukan abu-tulang Tulang Penjaga yang diperbesar, inti padam terakhir.
- [ ] **Step 1: Write the failing tests**: `Phase1_Charges_StopsAtPillar_Dazed`, `CrossingThreshold_Summons2Tulang_AndSwapsSprite`, `BigHit_TwoThresholds_Summons4`, `Phase3_CoreLit_IsAlwaysLit`, `Prefab_ValuesMatchSpec` (HP 120, batas {0.67, 0.33}, telegraph 0.8, maxRoll 1.5, daze 1, 8 serpih).
- [ ] **Step 2: Run** → FAIL.
- [ ] **Step 3: Sprite dan SFX:** jalankan script, `export_codeart.py` lulus strict QC; lihat preview di ukuran game.
- [ ] **Step 4: Implement otak dan builder**, jalankan menu build, `read_console` bersih.
- [ ] **Step 5: Run** filter + suite penuh → PASS.
- [ ] **Step 6: Commit** `feat: mini boss Ossuarium Hidup`

### Task 9: Pemungut Sumbu (sprite, SFX, prefab, otak) dan wiring lantai

**Files:**
- Modify: `ArtSource/scripts/codeart_m4c.py` (`pemungut_idle_0..1`, `pemungut_swing_0..1`, `pemungut_death_0..2`, `lantern_0..1`, `free_flame_0..1`, `cold_flame_0..2`), `export_codeart.py`, `make_sfx_miniboss.py` (ayunan, kaca pecah, desis padam, dentum nyala dingin)
- Create: `Assets/Runecrypt/Scripts/Game/Bosses/PemungutBrain.cs`
- Modify: `Assets/Runecrypt/Editor/M4cMiniBossBuilder.cs` (prefab `Pemungut.prefab`: HP 144, `ArcSwing`, `LobStrike`, `LightSnuffer`, 3 anak `BreakablePart` di galah), `Assets/Runecrypt/Editor/M4aFloorBuilder.cs` (isi `miniBosses` = [Ossuarium, Pemungut]), `Assets/Runecrypt/Scenes/M4_Lantai.unity`
- Modify: `Assets/Runecrypt/Editor/RoomDebugMenu.cs` (menu `Ke Ruang Mini Boss 5` dan `Ke Ruang Mini Boss 10`: set hitungan bersih ke 4/9 lalu masuk ruang musuh terdekat yang belum bersih)
- Test: `Assets/Runecrypt/Tests/EditMode/PemungutPlayModeTests.cs`

**Interfaces:**
- Consumes: Task 4 `ArcSwing`, `LobStrike`, `LightSnuffer`, `BreakablePart`; Task 5 `MiniBoss`; Task 6 `ConfigureMiniBosses`.
- Produces: `PemungutBrain : MonoBehaviour, IEnemyBrain` — menjaga jarak 2–4 tile (`RangeKeeper`), ayunan bila pemain dalam 1,8 tile, memungut tiap 10 dtk bila `LightSnuffer.HasTarget`, fase 1 (≥ batas 0,5): + `LobStrike` dan `Summon(PelitaSesat, 2)` sekali. Lentera `Broke` → terhuyung 1 dtk. Saat mati: lentera tersisa pecah, lalu posisi semua lentera dan nyala bebas ditambahkan ke `MiniBoss.ExtraEmbers` sebelum `Defeated`. Intro: ketiga lentera menyala bergiliran selama `introSeconds`.
- [ ] **Step 1: Write the failing tests**: `LanternBreak_LeavesFreeFlame_AndStaggers`, `ThreeLanternsBroken_BossLitNearFlames`, `Snuffs_LitBrazier_WithinTenSeconds`, `NoLitTarget_KeepsSwinging`, `Phase2_SummonsTwoPelitaOnce`, `Death_BreaksRemainingLanterns_FlamesFlyToTorches`, `Prefab_ValuesMatchSpec`.
- [ ] **Step 2: Run** → FAIL.
- [ ] **Step 3: Sprite dan SFX** (strict QC lulus).
- [ ] **Step 4: Implement otak, builder, wiring lantai, menu debug**; jalankan `Runecrypt/M4c/Build Mini Boss` lalu `Runecrypt/M4a/Build Lantai`; `read_console` bersih.
- [ ] **Step 5: Run** suite penuh → PASS.
- [ ] **Step 6: Commit** `feat: mini boss Pemungut Sumbu dan wiring lantai` (sertakan `M4_Lantai.unity` karena memuat wiring baru)

### Task 10: Verifikasi di Unity, dokumen, dan serah uji ke user

**Files:**
- Modify: `Docs/GDD.md` (§6 bagian baru "Mini boss", §8.2 bar HP boss, §9.1 baris mini boss tanpa "sampai itu gelombang ×1,5", §14 baris versi), `Docs/plans/2026-11-17-roadmap.md` (baris M4c), `CLAUDE.md` bagian MVP bila perlu menyebut mini boss.

- [ ] **Step 1:** Skill `superpowers:verification-before-completion`. Charger tercolok. Suite EditMode penuh PASS, console bersih.
- [ ] **Step 2:** Play `M4_Lantai`, menu debug ke ruang mini boss 5 dan 10. Screenshot: intro, telegraph seruduk, rontok, inti terbuka, lentera pecah dan nyala bebas, memungut Anglo, bar HP, ruangan terang setelah menang. Ukur FPS dengan Kobaran di tengah mini boss + panggilan.
- [ ] **Step 3:** Perbarui GDD dan roadmap; commit `docs: mini boss M4c di GDD dan roadmap`.
- [ ] **Step 4:** Minta user mencoba kedua mini boss; catat kesan di GDD §13 (bahan CPMK 4). Angka disetel setelahnya.

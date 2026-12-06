# M3s2 Efek Skill: Rencana Implementasi

> **Untuk agen pelaksana:** WAJIB memakai sub-skill superpowers:executing-plans (Native) atau superpowers:subagent-driven-development untuk mengerjakan rencana ini task demi task. Setiap langkah memakai checkbox (`- [ ]`).

**Tujuan:** Pool skill menjadi Cakram Bara, Sabit Bara, Busur Arang, Bintang Runtuh, dan Naga Timur, dengan efek "tanda → aksi → kena → sisa". Kobaran juga mendapat efek baru.

**Arsitektur:**
- Logika murni (jendela Tembakan Sempurna, pemilihan sasaran Naga, penjepitan titik sasaran) ada di Core dan diuji di EditMode.
- Setiap skill adalah turunan `SkillEffect` di prefab yang dibangun `M3sSkillBuilder`. Bentuk tetap memakai sprite codeart2d; partikel memakai `ParticleSystem` dari builder.
- Bara (`EmberPatch`) dan pose pemain (`PlayerPose`) adalah komponen bersama.
- `PlayerController` diubah sekali (Target, Hold, pose), dan skill baru tidak mengubahnya lagi.

**Teknologi:** Unity 6000.3.26f1, URP 17.3 2D (`Light2D`), Input System, Unity Test Framework (EditMode dan `EnterPlayMode`), codeart2d, Python + numpy untuk SFX.

**Spec:** `Docs/specs/2026-11-27-efek-skill-design.md` (disetujui user 27 Nov 2026). Mockup acuan bentuk dan urutan fase: `.superpowers/brainstorm/769-1795786400/content/efek-detail.html`, `cakram-naga.html`, `naga-v2.html` (git-ignored; buka di browser kalau perlu melihat gerakannya).

## Batasan Global
- **Branch `feature/m3s2-efek-skill`** (sudah ada, berisi spec). UnityMCP harus tersambung (Window → MCP for Unity → Start) sebelum Task 1.
- **Tanpa paket atau asset pack baru.**
  - Sprite hanya lewat codeart2d: PixelSpec di `ArtSource/codeart/`, diekspor `python ArtSource/scripts/export_codeart.py`; tambahkan nama baru ke `DEST`.
  - Kalau hook `forge-free-guard` memblokir, berhenti dan lapor.
  - PNG tidak boleh diedit tangan.
- **Palet api (spec §5.1):** `#FFFFFF #FFF3B0 #FFD060 #FF9A3C #FF5A1F #B8301A #5A1612`, asap `#4A4048 → #2A2428`, es `#9FD3E6`.
- **Satuan:** 1 tile = 1 unit = 16 px. Angka di bawah memakai tile/unit.
- **Semua hit skill:** `HitInfo(damage, Element.Fire, true, origin, cast.BurnDuration, cast.BurnDamagePerTick)` ke setiap `IDamageable` selain `PlayerController`, maksimal sekali per lintasan. Pengecualiannya Naga, yang hanya menggigit musuh sasarannya.
- **Cahaya aturan (`LightSourceBehaviour`) hanya ada pada:** `EmberPatch`, anak panah Busur (1,5), cahaya Kobaran, dan `burnLight` musuh. Kilatan memakai `FlareFade` atau `Light2D` tanpa LSB.
- **Keterbacaan (spec §5.2):**
  - kilatan ≤ 0,2 dtk, tanpa bayangan, tanpa LSB;
  - partikel aksi `startLifetime` ≤ 0,4 dengan order ≤ 5;
  - partikel atau renderer yang hidup lebih dari 0,4 dtk adalah **sisa**, jadi order ≤ 1;
  - semua renderer skill order ≤ 5; mata musuh 10 dan serpih es 9 tetap di atas.
- **Test PlayMode:**
  - `EnterPlayMode` di tingkat teratas; scene test kosong;
  - **file test baru memakai x ≥ 1500**;
  - tunggu dengan `SkillPlayModeTests.WaitGameSeconds`, bukan `WaitForSeconds`;
  - test tidak boleh menulis ulang scene yang di-commit.
- **Menjalankan test:** UnityMCP `run_tests` (mode `EditMode`, filter `test_names` atau nama class), lalu `get_test_job` sampai selesai. Suite penuh: `run_tests` tanpa filter (±260 test, ±5 menit).
- **Builder:** setelah mengubah builder, jalankan menu `Runecrypt/M1/Build All` lewat `execute_menu_item`, lalu `read_console` harus bersih dari error. `LoadOrCreate` mempertahankan nilai lama, jadi set nilai secara eksplisit setelah dipanggil.
- **Commit:**
  - tanpa baris `Co-Authored-By` atau atribusi Claude lain;
  - jangan commit churn `rid` ShadowCaster, CRLF, `VersionControlSettings.asset`, atau perubahan prefab yang sudah ada sebelum task dimulai (`Uap.asset`, `AshPile`, `EmberBurst`, `RelicPickup`, `SteamCloud`, `SteamRing`);
  - commit hanya file task itu.

## Review Focus
1. **Sasaran di balik dinding.** Bintang yang dibidik ke balik dinding harus jatuh di sisi dekat dinding, bukan di ruangan sebelah. Test ada di Task 3.
2. **Sasaran Naga mati di tengah kejaran** (musuh dinonaktifkan). Naga harus pindah sasaran tanpa `NullReferenceException`. Test ada di Task 10.
3. **Tidak ada musuh sama sekali.**
   - Naga terbang lurus dan tetap di dalam ruangan.
   - Cakram kembali ke tangan.
   - Bintang tidak error.

   Test ada di Task 4 (Cakram) dan Task 10 (Naga).
4. **Pemain mati saat skill tertunda.**
   - Meteor yang sudah ditandai tetap jatuh tanpa error.
   - Busur yang ditahan dibatalkan, seperti yang sudah ada.

   Test ada di Task 3.
5. **Banyak hit dalam satu frame** (Bintang mengenai 5 musuh). Hit-stop memakai nilai maksimum, bukan dijumlahkan, jadi game tidak membeku lebih dari 0,08 dtk. Test ada di Task 3.

---

### Task 1: Logika murni (Core)

**Files:**
- Modify: `Assets/Runecrypt/Scripts/Core/ChargeShot.cs`
- Modify: `Assets/Runecrypt/Scripts/Core/AimSelector.cs` (`AimResult`)
- Create: `Assets/Runecrypt/Scripts/Core/DragonTargeting.cs`
- Create: `Assets/Runecrypt/Scripts/Core/TargetPoint.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/SkillMathTests.cs` (baru)

**Interfaces:**
- Produces:
  - `ChargeShot.Damage(float held, float min, float max, float full, float perfectWindow, float perfectMultiplier) -> float`, yang mengembalikan `max * perfectMultiplier` kalau `full <= held <= full + perfectWindow`. Overload lama tetap ada (jendela 0).
  - `ChargeShot.IsPerfect(float held, float full, float perfectWindow) -> bool`.
  - `AimResult.FromMouse` (bool, true hanya kalau arah diambil dari mouse).
  - `DragonTargeting.Pick(Vector2 from, IReadOnlyList<Vector2> points, IReadOnlyList<bool> lit, IReadOnlyList<bool> resting, float litRange) -> int` (−1 kalau tidak ada).
  - `TargetPoint.Clamp(Vector2 origin, Vector2 target, Vector2 fallbackDir, float min, float max) -> Vector2`.

- [ ] **Step 1: Tulis test yang gagal** di `SkillMathTests`:
  ```csharp
  [TestCase(1.00f, 18f)] [TestCase(1.15f, 18f)] [TestCase(1.16f, 12f)] [TestCase(0.5f, 8f)] [TestCase(3f, 12f)]
  public void ChargeShot_PerfectWindow(float held, float expected) =>
      Assert.AreEqual(expected, ChargeShot.Damage(held, 4f, 12f, 1f, 0.15f, 1.5f), 1e-4f);
  [Test] public void ChargeShot_IsPerfect() { Assert.IsTrue(ChargeShot.IsPerfect(1.1f, 1f, .15f)); Assert.IsFalse(ChargeShot.IsPerfect(.99f, 1f, .15f)); Assert.IsFalse(ChargeShot.IsPerfect(1.2f, 1f, .15f)); }
  [Test] public void AimSelector_FromMouse_OnlyWhenMouseUsed() // stik aktif -> false; panah aktif -> false; keduanya nol -> true
  [Test] public void Dragon_LitBeatsNearerDark()   // dari (0,0): gelap di (1,0), terang di (5,0), litRange 7 -> indeks terang
  [Test] public void Dragon_SkipsResting()          // terang terdekat resting -> terang berikutnya
  [Test] public void Dragon_NoLit_PicksNearestDark()// semua gelap -> terdekat, tanpa batas jarak
  [Test] public void Dragon_LitOutOfRange_FallsBackToDark() // terang di 9 tile, litRange 7, gelap di 3 -> gelap
  [Test] public void Dragon_Empty_ReturnsMinusOne()
  [Test] public void TargetPoint_ClampsToMinAndMax() // jarak 0,5 -> 1,5; jarak 10 -> 7; jarak 4 -> tetap; target == origin -> origin + fallbackDir*1,5
  ```
- [ ] **Step 2: Jalankan test, harus gagal.**
  Run: `run_tests EditMode` dengan filter `Runecrypt.Tests.SkillMathTests`.
  Expected: error kompilasi atau FAIL karena tipe/metode belum ada.
- [ ] **Step 3: Implementasikan** tanda tangan di atas. `AimSelector.Select` mengisi `FromMouse` di cabang mouse. `DragonTargeting`:
  1. musuh terang dan tidak `resting` terdekat dalam `litRange`;
  2. kalau tidak ada, musuh tidak `resting` terdekat tanpa batas jarak.
- [ ] **Step 4: Jalankan lagi.** Expected: semua test `SkillMathTests` PASS, dan test `AimSelector` lama tetap PASS.
- [ ] **Step 5: Commit**
  ```bash
  git add Assets/Runecrypt/Scripts/Core/{ChargeShot,AimSelector,DragonTargeting,TargetPoint}.cs* Assets/Runecrypt/Tests/EditMode/SkillMathTests.cs*
  git commit -m "feat(core): jendela tembakan sempurna, sasaran naga, dan penjepit titik sasaran"
  ```

### Task 2: Infrastruktur skill (Target, Hold, PlayerPose, EmberPatch, ikon terbakar, aturan keterbacaan)

**Files:**
- Modify: `Scripts/Game/Skills/SkillEffect.cs` (`SkillCast.Target`, `Hold`, `CastDelay`)
- Modify: `Scripts/Game/PlayerController.cs`
- Create: `Scripts/Game/PlayerPose.cs`, `Scripts/Game/Skills/EmberPatch.cs`
- Modify: `Editor/M1ActorBuilder.cs` (Body child pemain, Hand, PlayerPose; ikon terbakar musuh)
- Modify: `Editor/M3aContentBuilder.cs` (ikon terbakar musuh M3a)
- Modify: `Editor/M3sSkillBuilder.cs` (prefab `EmberPatch`)
- Art: `ArtSource/codeart/burn_icon.pixelspec.json` (5×6, 3 frame), `ember_patch.pixelspec.json` (5×3, 2 frame), `hand_glow.pixelspec.json` (2×2, 1 frame), plus `DEST` di `export_codeart.py`
- Test: `Tests/EditMode/SkillInfraPlayModeTests.cs` (baru, x ≥ 1500), `Tests/EditMode/SkillAssetTests.cs`

**Interfaces:**
- Consumes: `AimResult.FromMouse` (Task 1).
- Produces:
  - `SkillCast.Target` (Vector2): `FromMouse ? mouseWorld : Origin + Aim * 4.5f`. Disimpan di field `aimPoint` setiap `Update`; di test tanpa Update nilainya `Origin + Aim * 4.5f`.
  - `public virtual void SkillEffect.Hold(in SkillCast c) {}`: dipanggil `PlayerController.Update` setiap frame untuk setiap efek `held[slot]` dengan `Cast(now - heldSince[slot])`.
  - `public virtual float SkillEffect.CastDelay => 0f;`: hanya deklarasi; tiap efek menunda damage sendiri.
  - `PlayerPose` (di root pemain):
    - `Kick(Vector2 offsetPx, float squash, float returnSeconds)`: menggeser child `Body` sejauh offset/16 unit dan mengatur skala Body ke `(1 + squash*0.12, 1 − squash*0.12)`, lalu kembali ke netral secara linear dalam `returnSeconds`;
    - `SetHand(HandPose pose, float glow)` dengan `enum HandPose { Hidden, Front, Raised }`: `Front` berada di sisi arah bidik (±0,35, −0,1), `Raised` di (0,2, 0,7); glow 0–1 mengatur alpha dan radius `Light2D` tangan (tanpa LSB);
    - `PlayerController.Pose` (properti publik).
  - `EmberPatch.Init(float lifeSeconds)`: LSB radius tetap 1,5 selama hidup, intensitas `Light2D` turun dari 1 ke 0 di 30% umur terakhir, lalu `Destroy`. Prefab `Assets/Runecrypt/Prefabs/EmberPatch.prefab` (order sprite 1, partikel bara naik order 1).
  - `M3sSkillBuilder.EmberPatchPrefab` (static, dipakai Task 3 dan 5).

- [ ] **Step 1: Tulis test yang gagal** di `SkillInfraPlayModeTests`:
  ```csharp
  [UnityTest] public IEnumerator Hold_CalledEachFrameWithGrowingHeldSeconds() // TestSkillEffect held: setelah 0,3 dtk, HoldCount >= 5 dan Last.HeldSeconds > 0,2
  [UnityTest] public IEnumerator Cast_TargetDefaultsToAimTimes4_5()            // tanpa mouse: Last.Target == Origin + Aim*4,5 (toleransi 1e-3)
  [UnityTest] public IEnumerator EmberPatch_LightsNearbyPointThenExpires()     // Init(0,5): IsLit((x+1, y)) true, IsLit((x+2, y)) false; setelah 0,7 dtk objek hilang dan IsLit false
  [UnityTest] public IEnumerator PlayerPose_KickReturnsToNeutral()             // Kick((2,0), 1, 0,1): Body.localPosition.x == 2/16 segera; setelah 0,2 dtk == 0 dan skala == 1
  [UnityTest] public IEnumerator PlayerPose_RaisedHandAboveHead()              // SetHand(Raised, 1): Hand.localPosition.y > 0,5 dan aktif; SetHand(Hidden, 0): tidak aktif
  ```
  Tambahkan `HoldCount` dan pencatatan `Hold` ke `TestSkillEffect`. Di `SkillAssetTests`, ubah `SkillEffects_ReadabilityRules` mengikuti Batasan Global (sisa > 0,4 dtk harus order ≤ 1; LSB hanya di daftar yang diizinkan). Tambahkan juga:
  ```csharp
  [Test] public void Enemies_HaveBurnIconUnderBurnLight() // setiap prefab musuh: burnLight punya anak SpriteFlipbook 3 frame, order <= 9
  [Test] public void Player_BodyIsChildWithPose()          // Player.prefab: child "Body" punya SpriteRenderer dan bodySprite menunjuknya; root punya PlayerPose
  ```
- [ ] **Step 2: Jalankan test, harus gagal.** Expected: error kompilasi (`Target`, `Hold`, `PlayerPose`, `EmberPatch` belum ada).
- [ ] **Step 3: Implementasikan.**
  - Pindahkan `SpriteRenderer` dan `SpriteFlipbook` pemain ke child `Body`, dan `AddHitFlash(body)`.
  - Child `Hand`: sprite `hand_glow`, order 3, dan `Light2D` kecil tanpa LSB.
  - Ikon terbakar adalah anak `BurnLight` di `M1ActorBuilder` dan `M3aContentBuilder`, jadi ia menyala bersama `burnLight` tanpa kode baru.
  - Ekspor art, lalu jalankan `Build All`.
- [ ] **Step 4: Jalankan test.** Expected: `SkillInfraPlayModeTests` dan `SkillAssetTests` PASS. Lalu jalankan suite penuh. Expected: semua PASS. Test yang mencari `SpriteRenderer` di root pemain diperbaiki dengan mencari di `Body`.
- [ ] **Step 5: Commit**
  ```bash
  git commit -m "feat: target bidik, hold, pose pemain, bara bersama, dan ikon terbakar"
  ```
  Hanya file task ini (script, builder, test, spec dan PNG art, prefab yang dibuat ulang builder untuk Player, musuh, dan EmberPatch).

### Task 3: Bintang Runtuh

**Files:**
- Create: `Scripts/Game/Skills/FallingStar.cs`
- Modify: `Editor/M3sSkillBuilder.cs` (def `BintangRuntuh`, prefab `Skill_BintangRuntuh`, profil `StarImpact`)
- Art: `skill_star` (ikon 16×16), `star_mark` (rune tanda 40×22, 4 frame), `meteor` (10×10, 2 frame), `crater` (26×16, 1 frame)
- Test: `Tests/EditMode/StarPlayModeTests.cs` (baru, x ≥ 1500)

**Interfaces:**
- Consumes: `SkillCast.Target`, `PlayerPose` (`SetHand(Raised, 1)` selama 0,15 dtk), `EmberPatch` (`Init(2.5f)`), `TargetPoint.Clamp`.
- Produces: `FallingStar : SkillEffect`.
  - Field: `minRange 1.5`, `maxRange 7`, `markSeconds 0.6`, `raiseSeconds 0.15`, `radius 2`, `damage 14`, `craterSeconds 3`, `moltenSeconds 2`, `baraSeconds 2.5`, `impactProfile`.
  - `CastDelay => raiseSeconds + markSeconds` (0,75).
  - Def: Rare, cooldown 7, ikon `skill_star_0`.

- [ ] **Step 1: Tulis test yang gagal:**
  ```csharp
  [UnityTest] public IEnumerator Star_HitsInsideRadiusAfterDelay()      // musuh di Target: HP utuh pada 0,6 dtk, turun 14 setelah 0,85 dtk; musuh 2,5 tile dari Target utuh
  [UnityTest] public IEnumerator Star_LeavesEmberPatchAtCenter()         // setelah 0,85 dtk ada EmberPatch dalam 0,2 tile dari Target
  [UnityTest] public IEnumerator Star_TargetBehindWall_LandsBeforeWall() // collider layer Walls di antara Origin dan Target: titik hantam berjarak < jarak dinding dari Origin
  [UnityTest] public IEnumerator Star_NeverHurtsPlayerAndLightsBrazier() // pemain di Target: HP pemain utuh; Brazier di radius menyala
  [UnityTest] public IEnumerator Star_PlayerDiesDuringMark_StillLands()   // bunuh pemain pada 0,3 dtk: musuh tetap -14, tanpa error di log
  [UnityTest] public IEnumerator Star_FiveHits_HitStopNotStacked()        // 5 musuh di radius: total jeda Time.timeScale < 0,15 dtk (HitStop memakai maksimum)
  ```
- [ ] **Step 2: Jalankan, harus gagal** (`FallingStar` belum ada).
- [ ] **Step 3: Implementasikan.**
  - Titik hantam = `TargetPoint.Clamp(...)`, lalu `Physics2D.Linecast` dari Origin ke titik itu dengan mask `Walls`. Kalau kena dinding, titik hantam = `hit.point − arah*0.5`.
  - Fase dan visual mengikuti spec §5.4 Bintang Runtuh dan mockup:
    - tanda dengan 4 panah menyempit;
    - meteor datang dari (−90, −150) px relatif, dengan jarak k²;
    - hantaman berisi flare ≤ 0,2, gelombang kejut, batu, percikan, dan debu;
    - sisa berupa kawah dan lahar di order ≤ 1.
  - Damage memakai filter `IDamageable` semua kecuali pemain, lewat `OverlapCircleAll(radius)`.
  - Kalau `HitStop` ternyata menjumlahkan, perbaiki di `HitStop` agar memakai maksimum (Review Focus 5).
- [ ] **Step 4: Jalankan test.** Expected: `StarPlayModeTests` PASS dan `SkillAssetTests` PASS (keterbacaan prefab baru). Screenshot Play mode dengan `manage_camera screenshot` saat tanda dan saat kawah.
- [ ] **Step 5: Commit** dengan pesan `feat: skill Bintang Runtuh`.

### Task 4: Cakram Bara

**Files:**
- Create: `Scripts/Game/Skills/CinderDisc.cs`
- Modify: `Editor/M3sSkillBuilder.cs` (def `CakramBara`, prefab `Skill_CakramBara`, profil `DiscHit`, `DiscCatch`)
- Art: `skill_disc` (ikon), `cinder_disc` (9×9, 4 frame putaran)
- Test: `Tests/EditMode/DiscPlayModeTests.cs` (baru, x ≥ 1500)

**Interfaces:**
- Consumes: `PlayerPose.Kick((-2,0), 0, 0.1)` saat lempar, `Kick((1.5,0), 0, 0.1)` saat tangkap, dan `SetHand(Front, ...)`.
- Produces: `CinderDisc : SkillEffect`.
  - Field: `castDelay 0.1`, `range 6`, `outSeconds 0.45`, `sideOffset 0.25`, `holdSeconds 0.12`, `returnMaxSpeed 20`, `returnAccel 56`, `catchRadius 0.3`, `maxLife 2.5`, `damage 4`, `hitRadius 0.45`, `hitProfile`, `catchProfile`.
  - Def: Common, cooldown 3, ikon `skill_disc_0`.

- [ ] **Step 1: Tulis test yang gagal:**
  ```csharp
  [UnityTest] public IEnumerator Disc_HitsSameEnemyOutAndBack()   // musuh 3 tile di arah bidik: HP -8 dalam 1,5 dtk, lalu cakram hancur dekat pemain
  [UnityTest] public IEnumerator Disc_StopsAtWallThenReturns()    // dinding 2 tile di depan, musuh 4 tile: musuh utuh; cakram kembali
  [UnityTest] public IEnumerator Disc_NoEnemies_ReturnsToHand()   // tanpa musuh: cakram hancur dalam 1,5 dtk, tanpa error
  [UnityTest] public IEnumerator Disc_PlayerFarAway_DiesAtMaxLife() // pemain dipindah 30 tile setelah lempar: cakram hancur <= 2,6 dtk
  [UnityTest] public IEnumerator Disc_BreaksUrn()                 // AshUrn di lintasan: pecah
  ```
- [ ] **Step 2: Jalankan, harus gagal.**
- [ ] **Step 3: Implementasikan** sesuai spec §5.4 Cakram Bara:
  - tahap `Out → Hold → Back` dengan *ease-out*;
  - saat pergi, `CircleCast` ke `Walls`; kena dinding langsung pindah ke `Hold`;
  - saat kembali, dinding diabaikan;
  - `HashSet<IDamageable>` per lintasan, dikosongkan saat mulai `Back`;
  - visual: sprite berputar, partikel percikan dari ujung pisau, trail bara, dan cahaya visual tanpa LSB.
- [ ] **Step 4: Jalankan test.** Expected: PASS ditambah `SkillAssetTests` PASS, lalu screenshot.
- [ ] **Step 5: Commit** dengan pesan `feat: skill Cakram Bara`.

### Task 5: Busur Arang (tahan, Tembakan Sempurna, panah menancap)

**Files:**
- Modify: `Scripts/Game/Skills/CharcoalBow.cs`, `Scripts/Game/Fireball.cs`
- Modify: `Editor/M3sSkillBuilder.cs` (child `Bow` dan `Pips` di `Skill_BusurArang`, prefab `ArrowStuck`, field `wallImpact` di `CharcoalArrow`, profil `BowFull`, `BowRelease`)
- Art: `ember_bow` (16×16, 3 frame tahap), `charge_pips` (13×4, 5 frame: 0–3 terisi dan 1 frame putih), `arrow_stuck` (10×3, 1 frame)
- Test: `Tests/EditMode/SkillPlayModeTests.cs` (test Busur yang ada) dan `Tests/EditMode/BowPlayModeTests.cs` (baru, x ≥ 1500)

**Interfaces:**
- Consumes: `ChargeShot.Damage(...6 argumen)`, `ChargeShot.IsPerfect`, `SkillEffect.Hold`, `PlayerPose.Kick((-3,0), 0, 0.12)` saat lepas, `EmberPatch`.
- Produces:
  - `CharcoalBow` field baru `perfectWindow 0.15`, `perfectMultiplier 1.5`.
  - `Hold(in SkillCast)` memutar child `Bow` ke `c.Aim` dan memilih frame `Pips` dari `HeldSeconds`.
  - Saat penuh, `bowFull` diputar sekali (flash dan "ting").
  - `Fireball` field opsional `[SerializeField] GameObject wallImpact`. Kalau ada dan bola dihancurkan dinding, objek itu dibuat di `hit.centroid` dengan rotasi arah gerak.
  - `ArrowStuck.prefab` berisi sprite panah tertancap selama 2 dtk dan anak `EmberPatch` dengan `Init(2)`.

- [ ] **Step 1: Tulis test yang gagal:**
  ```csharp
  [UnityTest] public IEnumerator Bow_ReleaseInPerfectWindow_Deals18() // lepas pada HeldSeconds 1,05 -> musuh -18
  [UnityTest] public IEnumerator Bow_ReleaseLate_Deals12()            // lepas pada 1,3 -> -12
  [UnityTest] public IEnumerator Bow_HoldRotatesBowToAim()            // Hold dengan Aim (0,1): Bow.right ~ (0,1)
  [UnityTest] public IEnumerator Arrow_HitsWall_SpawnsEmberPatch()    // dinding 3 tile di depan: ada EmberPatch < 0,5 tile dari dinding
  [UnityTest] public IEnumerator Arrow_RangeEnd_NoEmberPatch()        // tanpa dinding: tidak ada EmberPatch setelah jarak habis
  ```
  Test `Bow_ReleaseAfterOneSecondDeals12AndPierces` yang lama diubah menjadi lepas pada 1,3 dtk, supaya tetap 12.
- [ ] **Step 2: Jalankan, harus gagal.**
- [ ] **Step 3: Implementasikan** sesuai spec §5.4 Busur Arang:
  - bara tersedot ke panah dan bara menetes dari ujung busur, sebagai partikel order ≤ 5 dengan umur ≤ 0,4;
  - ekor anak panah untuk Tembakan Sempurna lebih putih (warna trail dari `IsPerfect`).
- [ ] **Step 4: Jalankan test.** Expected: `BowPlayModeTests`, `SkillPlayModeTests`, `ProjectilePlayModeTests`, dan `SkillAssetTests` PASS (memastikan `Fireball` lama tidak berubah). Lalu screenshot saat tahan dan saat panah menancap.
- [ ] **Step 5: Commit** dengan pesan `feat: Busur Arang menahan busur bara, tembakan sempurna, dan panah menancap`.

### Task 6: Sabit Bara (ancang-ancang, sapuan, tangkis)

**Files:**
- Modify: `Scripts/Game/Skills/EmberScythe.cs`, `Scripts/Game/EnemyShot.cs` (efek pecah)
- Modify: `Editor/M3sSkillBuilder.cs` (`Skill_SabitBara`: child `Sweep` flipbook 5 frame, `Slash`; `EnemyShot` mendapat `shatterPrefab`)
- Art: `scythe_sweep` (48×48, 5 frame: sapuan −100° → +100° berlapis, ekor menipis), `slash_x` (14×14, 3 frame), `ice_tink` (11×11, 2 frame); hapus `scythe_arc` dari `DEST` dan Art
- Test: `Tests/EditMode/SkillPlayModeTests.cs`

**Interfaces:**
- Consumes: `PlayerPose.Kick((-1,0), 0.6, 0.12)`.
- Produces:
  - `EmberScythe` field `castDelay 0.08`, `CastDelay => castDelay`; `SkillHits.Strike` dipanggil setelah jeda.
  - Setiap musuh yang kena mendapat `Slash` di posisinya.
  - `EnemyShot.Shatter()` membuat `shatterPrefab`: tink, 10 kepingan es, dan `HitStop` 0,03.

- [ ] **Step 1: Ubah dan tambah test:**
  ```csharp
  [UnityTest] public IEnumerator EmberScythe_DamageAfterWindup() // HP utuh tepat setelah Begin, -7 setelah 0,15 dtk
  ```
  `EmberScythe_DestroysShardsInArcOnly` yang lama diberi tunggu 0,15 dtk sebelum assert.
- [ ] **Step 2: Jalankan, harus gagal.** Expected: `EmberScythe_DamageAfterWindup` FAIL karena damage sekarang langsung.
- [ ] **Step 3: Implementasikan** jeda, flipbook sapuan 0,13 dtk lalu memudar 0,14 dtk, X slash 0,18 dtk, dan profil hit-stop 0,07. Tangkis memakai `EnemyShot.shatterPrefab`.
- [ ] **Step 4: Jalankan test.** Expected: semua test Sabit, `EnemyShot`, dan `SkillAssetTests` PASS. Lalu screenshot.
- [ ] **Step 5: Commit** dengan pesan `feat: Sabit Bara dengan ancang-ancang, sapuan berlapis, dan tangkis es`.

### Task 7: Kobaran (efek baru tanpa jeda)

**Files:**
- Modify: `Editor/M2ContentBuilder.cs` (`BuildBlaze`), `Editor/M1JuiceBuilder.cs` (`BuildBlazeSparks` menjadi 44 percikan)
- Art: `blaze_tongues` (96×96, 3 frame: 52 lidah api menghadap keluar), `blaze_shock` (96×96, 1 frame: cincin putus-putus putih), `blaze_scorch` (96×96, 1 frame: lingkar hangus gelap); `blaze_ring` lama tetap sebagai lapisan dalam atau dihapus, keputusan builder
- Test: `Tests/EditMode/SkillAssetTests.cs`, ditambah test Kobaran yang sudah ada

**Interfaces:**
- Consumes: `PlayerPose.Kick((0,0), 1.5, 0.15)` dari `PlayerController` saat Kobaran dipakai. Ini satu-satunya perubahan kode di task ini.
- Produces:
  - prefab `BlazeRing` dengan child `Tongues` (`ExpandFade` 0,16 dtk *ease-out*, lalu pudar sampai 0,45);
  - `Shock` (0,22 dtk);
  - `Scorch` (order 1, pudar 1,6 dtk);
  - asap sisa order 1.

- [ ] **Step 1: Tulis test yang gagal:**
  ```csharp
  [Test] public void Blaze_HasTonguesShockAndScorch() // prefab BlazeRing: child Tongues, Shock, Scorch ada; Scorch order <= 1
  ```
  Test BlazeRing yang ada (damage di frame `Init`) harus tetap lulus tanpa diubah.
- [ ] **Step 2: Jalankan, harus gagal.**
- [ ] **Step 3: Implementasikan** di builder, lalu jalankan `Build All`.
- [ ] **Step 4: Jalankan test.** Expected: semua test BlazeRing dan `SkillAssetTests` PASS. Lalu screenshot.
- [ ] **Step 5: Commit** dengan pesan `feat: efek Kobaran baru (gelombang kejut, lidah api, lingkar hangus)`.

### Task 8: Hapus Semburan Api dan Lentera Terbang, pool menjadi 4

**Files:**
- Delete:
  - `Scripts/Game/Skills/FlameSpray.cs`, `Scripts/Game/Skills/FloatingLantern.cs`;
  - `Data/Skills/SemburanApi.asset`, `Data/Skills/LenteraTerbang.asset`;
  - `Prefabs/Skill_SemburanApi.prefab`, `Prefabs/Skill_LenteraTerbang.prefab`;
  - art dan spec `skill_spray`, `skill_lantern`, `lantern_orb`, beserta `.meta`-nya.
- Modify:
  - `Editor/M3sSkillBuilder.cs` (hapus `BuildSpray` dan `BuildLantern`; daftar skill: Cakram, Sabit, Busur, Bintang);
  - `ArtSource/scripts/export_codeart.py` (`DEST`);
  - `Tests/EditMode/SkillPlayModeTests.cs` (hapus test FlameSpray dan Lantern; test `Skills_HitEachTargetOnceAndNeverPlayer` diganti memakai `CinderDisc`);
  - `Tests/EditMode/SkillAssetTests.cs`.

- [ ] **Step 1: Ubah test:**
  - `SkillDefinitions_MatchSpec` mengecek `CakramBara` (Common, 3, `CinderDisc`), `SabitBara` (Common, 4), `BusurArang` (Rare, 5), dan `BintangRuntuh` (Rare, 7, `FallingStar`);
  - `Arena_HasSkillPoolAndPickup` mengharapkan **4**;
  - test baru `Pool_HasNoRemovedSkills` memastikan tidak ada aset di `Data/Skills/` bernama `SemburanApi` atau `LenteraTerbang`.
- [ ] **Step 2: Jalankan, harus gagal** (pool masih berisi skill lama).
- [ ] **Step 3: Hapus file** dengan `git rm` dan `manage_asset delete` untuk aset Unity. Ubah builder, lalu jalankan `Build All` dan `refresh_unity`.
- [ ] **Step 4: Jalankan suite penuh.** Expected: semua PASS, dan console tanpa error "missing script".
- [ ] **Step 5: Commit** dengan pesan `refactor: hapus Semburan Api dan Lentera Terbang dari pool`.

### Task 9: SFX skill

**Files:**
- Create: `ArtSource/scripts/make_sfx_skills.py` (numpy, sintesis, tanpa unduhan; boleh mencampur WAV yang sudah ada di `Assets/Runecrypt/Audio`)
- Create: `Assets/Runecrypt/Audio/sfx_disc_throw.wav`, `sfx_disc_catch.wav`, `sfx_scythe.wav`, `sfx_bow_draw.wav`, `sfx_bow_full.wav`, `sfx_bow_release.wav`, `sfx_star_fall.wav`, `sfx_star_impact.wav`, `sfx_dragon_summon.wav`, `sfx_dragon_bite.wav`, `sfx_blaze.wav`
- Modify: `Editor/M3sSkillBuilder.cs`, `Editor/M2ContentBuilder.cs` (`clips` profil)
- Test: `Tests/EditMode/SkillAssetTests.cs`

**Interfaces:**
- Produces: WAV 44,1 kHz mono 16-bit dengan puncak −6 dBFS (pola `make_sfx_cc0.py`). Setiap profil skill memakai `clips` dari file di atas.

- [ ] **Step 1: Tulis test yang gagal:**
  ```csharp
  [Test] public void SkillProfiles_HaveOwnClips() // profil cast/hit/impact setiap skill di pool dan BlazeBurst: clips tidak kosong dan nama klip diawali "sfx_disc|sfx_scythe|sfx_bow|sfx_star|sfx_dragon|sfx_blaze"
  ```
- [ ] **Step 2: Jalankan, harus gagal.**
- [ ] **Step 3: Implementasikan.** Tulis script, lalu `python ArtSource/scripts/make_sfx_skills.py Assets/Runecrypt/Audio`. Setiap bunyi ≤ 0,8 dtk, kecuali desing jatuh meteor (0,75 dtk, sesuai durasi tanda). Pasang di builder, lalu jalankan `Build All`. Kalau hasil sebuah bunyi kurang, pakai ulang SFX lama dan catat sebagai minor.
- [ ] **Step 4: Jalankan test.** Expected: PASS. Dengarkan sekali di Play mode.
- [ ] **Step 5: Commit** dengan pesan `feat: SFX khas tiap skill dan Kobaran`.

### Task 10: Naga Timur (Epic, paling akhir)

**Files:**
- Create: `Scripts/Game/Skills/EmberDragon.cs`
- Modify: `Editor/M3sSkillBuilder.cs` (def `NagaTimur`, prefab `Skill_NagaTimur`; pool menjadi 5)
- Art: `skill_dragon` (ikon), `dragon_head` (12×9, 2 frame rahang), `dragon_seg` (7×7, 4 ukuran: 3/2,5/2/1,5 px radius), `dragon_leg` (5×5, 2 frame), `dragon_tail` (7×7, 3 frame), `target_mark` (18×20, 2 frame)
- Test: `Tests/EditMode/DragonPlayModeTests.cs` (baru, x ≥ 1500), `Tests/EditMode/SkillAssetTests.cs`

**Interfaces:**
- Consumes: `DragonTargeting.Pick`, `Enemy.Active`, `LightFieldHost.Field.IsLit(point)` (naga tanpa LSB), `PlayerPose.SetHand(Raised, 1)`.
- Produces: `EmberDragon : SkillEffect`.
  - Field: `castDelay 0.25`, `life 3.2`, `speed 6.5`, `turnRate 6.5`, `litRange 7`, `biteRadius 0.55`, `damage 3`, `restSeconds 0.55`, `segments 14`, `segmentSpacing 0.22`, `biteProfile`, `summonProfile`.
  - Batas ruangan dari `CameraBounds` atau collider `Walls` di sekitar; naga menembus dinding dan prop.
  - Def: **Epic**, cooldown 10, ikon `skill_dragon_0`.

- [ ] **Step 1: Tulis test yang gagal:**
  ```csharp
  [UnityTest] public IEnumerator Dragon_PrefersBurningEnemyOverNearerDark() // musuh A gelap 2 tile, musuh B terbakar (burnLight) 5 tile: gigitan pertama ke B
  [UnityTest] public IEnumerator Dragon_NoLit_BitesNearestDark()           // hanya musuh gelap: HP turun 3 dalam 2 dtk
  [UnityTest] public IEnumerator Dragon_TargetDies_RetargetsWithoutError() // sasaran dinonaktifkan di tengah: menggigit musuh lain, log tanpa error
  [UnityTest] public IEnumerator Dragon_NoEnemies_StaysInRoomAndDies()     // tanpa musuh: posisi tetap dalam batas ruangan, hancur setelah 3,2 + 0,4 dtk
  [UnityTest] public IEnumerator Dragon_DoesNotHitProps()                  // Brazier di jalur: tidak menyala karena naga
  ```
  `SkillAssetTests`: `SkillDefinitions_MatchSpec` ditambah `NagaTimur` (Epic, 10, `EmberDragon`), dan `Arena_HasSkillPoolAndPickup` mengharapkan **5**.
- [ ] **Step 2: Jalankan, harus gagal.**
- [ ] **Step 3: Implementasikan** sesuai spec §5.4 Naga Timur dan `naga-v2.html` versi A:
  - riwayat posisi kepala, dengan ruas diambil berdasarkan jarak sepanjang jalur;
  - kepala diputar dengan `flipY` saat bergerak ke kiri;
  - kaki di ruas 3 dan 8, duri, kumis berupa 2 `LineRenderer` 1 px atau sprite, keputusan builder;
  - surai berupa partikel order ≤ 5 dengan umur ≤ 0,4;
  - bidikan sasaran memakai `target_mark`;
  - akhir: ruas hancur dari ekor dalam 0,3 dtk, lalu kepala meledak.
- [ ] **Step 4: Jalankan test.** Expected: `DragonPlayModeTests` dan `SkillAssetTests` PASS. Ambil screenshot Play mode dengan 3 musuh dan Anglo, lalu tunjukkan ke user: **apakah terbaca sebagai naga?** Kalau user menyatakan gagal, keluarkan `NagaTimur` dari daftar pool di builder (data saja), lalu catat.
- [ ] **Step 5: Commit** dengan pesan `feat: skill Epic Naga Timur`.

### Task 11: GDD, roadmap, dan suite akhir

**Files:**
- Modify: `Docs/GDD.md`:
  - §5.5: Bara dan pengecualian Naga untuk aturan 2;
  - §5.6: tabel 5 skill beserta fasenya;
  - §8.2: keterbacaan, tabel spec §5.2;
  - §11;
  - §13: baris playtest M3s2;
  - §14: versi, dan kredit SFX kalau ada bahan CC0.
- Modify: `Docs/plans/` roadmap (baris **M3s2 Efek Skill** setelah M3s; M3b digeser).

- [ ] **Step 1:** Perbarui dokumen. Tidak ada lagi sebutan Semburan Api atau Lentera Terbang sebagai skill aktif. Cek dengan `grep -n "Semburan\|Lentera" Docs/GDD.md`; yang tersisa hanya catatan sejarah.
- [ ] **Step 2:** Jalankan suite penuh. Expected: semua PASS, dan `read_console` tanpa error.
- [ ] **Step 3: Commit** dengan pesan `docs: GDD dan roadmap untuk M3s2 Efek Skill`.

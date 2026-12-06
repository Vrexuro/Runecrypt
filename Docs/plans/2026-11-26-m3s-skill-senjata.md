# M3s Skill Senjata: Rencana Implementasi

> **Untuk agen pelaksana:** WAJIB memakai sub-skill superpowers:executing-plans (Native, seperti M2–M3a) untuk mengerjakan rencana ini task demi task. Setiap langkah memakai checkbox (`- [ ]`).

**Tujuan:** Dua slot skill senjata berelemen api (Q/LT, E/LB) dengan empat skill (Semburan Api, Sabit Bara, Lentera Terbang, Busur Arang) yang dipungut di arena, berdampingan dengan bola api dan Kobaran.

**Arsitektur:**
- Data skill (`SkillDefinition`) dan slot (`SkillLoadout`) adalah logika murni di Core.
- Perilaku tiap skill ada di prefab efek turunan `SkillEffect`.
- `PlayerController` hanya membaca dua tombol dan memanggil efek, jadi skill baru tidak mengubah kode pemain.
- Anak panah Busur memakai ulang `Fireball`.

**Teknologi:** Unity 6000.3.26f1, URP 17.3 2D, Input System (wrapper `RunecryptControls.cs` dibuat ulang otomatis), Unity Test Framework (EditMode dan `EnterPlayMode`), codeart2d untuk sprite.

**Spec:** `Docs/specs/2026-11-26-skill-senjata-design.md` (disetujui user 26 Nov 2026).

## Batasan Global
- **Tanpa paket atau asset pack baru.** Sprite hanya lewat codeart2d (PixelSpec di `ArtSource/codeart/`, diekspor `ArtSource/scripts/export_codeart.py`). Art selalu gratis; kalau hook `forge-free-guard` memblokir, berhenti dan lapor.
- **Semua hit skill berelemen Api** dengan stat Terbakar pemain (`Stats.Shot(fireball.Defaults).BurnDuration/BurnDamagePerTick`). Skill tidak memakai stat bola api lain, termasuk `Stat.Damage`.
- **Angka spec dipakai persis (field data):**

  | Skill | Kelangkaan | Cooldown | Angka |
  |---|---|---|---|
  | Semburan Api | Umum | 3 | kerucut 60°, jarak 3, damage 5 |
  | Sabit Bara | Umum | 4 | 180°, radius 1,8, damage 7, menghancurkan serpih es |
  | Lentera Terbang | Langka | 8 | kecepatan 2,5, jarak 6, 2 damage per 0,5 dtk, cahaya aturan radius 3,5 |
  | Busur Arang | Langka | 5 | isi maks. 1 dtk, damage 4–12, kecepatan 14, jarak 12, menembus semua, cahaya 1,5, gerak 50% saat mengisi |
- **Cooldown mengikuti skill, bukan slot.** Skill yang belum pernah dipakai dimulai siap.
- **Cahaya skill tidak menyingkap sasarannya sendiri** (pola `Fireball`: matikan `LightSourceBehaviour` sendiri sebelum `TakeHit`).
- **Keterbacaan (spec M2.6 §5.4):**
  - efek visual ≤ 0,4 dtk (kecuali objek Lentera);
  - sorting order efek ≤ 5;
  - kilatan `FlareFade` ≤ 0,2 dtk, tanpa bayangan, tanpa `LightSourceBehaviour`.
- **Keacakan isi run lewat `Run.Random.Stream("skill")`** (aturan seed GDD).
- **Test PlayMode:**
  - `EnterPlayMode` di tingkat teratas;
  - scene test kosong, jadi objek dibuat sendiri di x ≥ 100 (x ≥ 700 untuk file test baru supaya tidak bertabrakan dengan test lain);
  - menunggu memakai helper waktu nyata, bukan `WaitForSeconds`.
- **Test tidak boleh menulis ulang scene yang di-commit.**
- **Commit tanpa atribusi Claude.** Jangan commit churn `rid`, CRLF, atau `VersionControlSettings.asset`.
- **Sebelum merge ke main:** `git fetch`, lalu integrasikan `origin/main` (rekan tim ikut mengirim ke main).
- **Komentar dan teks UI dalam bahasa Indonesia.**

## Review Focus
1. **Q/E ditekan saat berdiri di atas pickup di tengah pertarungan dengan kedua slot penuh.** Tombol menukar alih-alih memakai skill, dan tombol yang baru menukar baru memakai skill lagi setelah dilepas. Pickup lama hilang saat ruangan berikutnya dimulai (Task 3).
2. **Skill yang ditahan terputus.** Busur sedang diisi lalu ditukar, pemain mati, atau tombol tidak pernah dilepas karena objek hilang: cooldown tetap berjalan benar dan gerak pemain tidak tertahan 50% selamanya (Task 2, Task 5).
3. **Sasaran dengan beberapa collider atau benda yang bukan musuh.** Semburan dan Sabit memukul tiap `IDamageable` sekali, bisa menyalakan Anglo dan memecah Guci, dan tidak pernah mengenai pemain (Task 4).
4. **Pool skill habis.** Keempat skill sedang dibawa atau tergeletak, lalu ruangan ganjil selesai: hadiah jatuh ke relic, bukan pickup kosong atau error (Task 3).
5. **Cahaya sendiri.** Tick Lentera dan anak panah Busur yang mengenai musuh yang hanya diterangi dirinya sendiri memberi damage dasar, bukan +25% (Task 5).

---

### Task 0: Persiapan
- [ ] Pastikan berada di `feature/m3s-skill-senjata` (sudah dibuat dari `main` b61854d, berisi spec di 8363c86).
- [ ] Jalankan seluruh EditMode test. Expected: **224/224 lulus**.

### Task 1: Data skill dan slot (Core)

**File:**
- Buat: `Assets/Runecrypt/Scripts/Core/SkillDefinition.cs`, `SkillLoadout.cs`, `ChargeShot.cs`, `RoomReward.cs`
- Ubah: `Assets/Runecrypt/Scripts/Core/RelicPicker.cs` (jadikan generik; pemanggil lama tetap jalan)
- Test: `Assets/Runecrypt/Tests/EditMode/SkillLogicTests.cs`

**Antarmuka (Produces):**
```csharp
public enum Rarity { Common, Rare, Epic }
[CreateAssetMenu(menuName = "Runecrypt/Skill")]
public class SkillDefinition : ScriptableObject
{ public string displayName; [TextArea] public string description; public Sprite icon; public Rarity rarity; public float cooldown; public GameObject effectPrefab; }

public class SkillLoadout
{
    public const int Slots = 2;
    public SkillDefinition Get(int slot);
    public bool IsFull { get; }
    public bool Has(SkillDefinition s);
    public bool TryAdd(SkillDefinition s);                 // slot kosong pertama; false kalau penuh, null, atau sudah dibawa
    public SkillDefinition Swap(int slot, SkillDefinition s); // mengembalikan skill lama
    public bool IsReady(int slot, float now);              // slot kosong = false
    public float Remaining(int slot, float now);
    public void StartCooldown(int slot, float now);        // readyAt disimpan per SkillDefinition, bukan per slot
}
public static class ChargeShot { public static float Damage(float held, float min = 4f, float max = 12f, float full = 1f); } // lerp, clamp 0..full
public enum RewardKind { Skill, Relic }
public static class RoomReward { public static RewardKind ForRoom(int room); } // ganjil = Skill, genap = Relic
public static class RelicPicker { public static T PickUnowned<T>(IReadOnlyList<T> pool, IReadOnlyCollection<T> owned, System.Random rng) where T : class; }
```

- [ ] **Test dulu (`SkillLogicTests`):**
  - `Loadout_AddFillsFirstEmptyThenSecond`;
  - `Loadout_AddFailsWhenFullOrAlreadyCarried`;
  - `Loadout_SwapReturnsOld`;
  - `Loadout_NewSkillStartsReady`;
  - `Loadout_CooldownFollowsSkillAcrossSwap`: `StartCooldown(0, 0)` pada skill cooldown 5, tukar keluar lalu masuk lagi di `now = 1` → `IsReady(…,1) == false`, `Remaining == 4`;
  - `ChargeShot_FourToTwelve`: 0 → 4, 0,5 → 8, 1 → 12, 2 → 12, −1 → 4;
  - `RoomReward_OddSkillEvenRelic`: 1, 3, 5 → Skill; 2, 4 → Relic;
  - `PickUnowned_SkipsOwned` (dengan `SkillDefinition`).
- [ ] Jalankan, pastikan gagal (tipe belum ada). Implementasi. Jalankan sampai lulus, lalu seluruh suite.
- [ ] Commit `feat(core): SkillDefinition, SkillLoadout, ChargeShot, dan hadiah ruangan`.

### Task 2: Tombol skill dan `PlayerController`

**File:**
- Ubah: `Assets/Runecrypt/Input/RunecryptControls.inputactions`. Tambah aksi Button `Skill1` (`<Keyboard>/q` grup KeyboardMouse, `<Gamepad>/leftTrigger` grup Gamepad) dan `Skill2` (`<Keyboard>/e`, `<Gamepad>/leftShoulder`). Biarkan Unity membuat ulang `RunecryptControls.cs`.
- Buat: `Assets/Runecrypt/Scripts/Game/Skills/SkillEffect.cs`
- Ubah: `Assets/Runecrypt/Scripts/Game/PlayerController.cs`
- Test: `Assets/Runecrypt/Tests/EditMode/SkillPlayModeTests.cs`

**Antarmuka (Produces):**
```csharp
public struct SkillCast { public PlayerController Caster; public Vector2 Origin, Aim; public float BurnDuration, BurnDamagePerTick, HeldSeconds; }
public abstract class SkillEffect : MonoBehaviour
{
    public virtual bool IsHeld => false;
    public virtual float MoveMultiplier => 1f;   // dibaca selama efek ditahan
    public abstract void Begin(in SkillCast c);
    public virtual void Release(in SkillCast c) { }
    public virtual void Cancel() { Destroy(gameObject); }
}
// PlayerController:
public SkillLoadout Skills { get; }
public SkillPickup SkillUnderfoot { get; internal set; }   // diisi SkillPickup (Task 3)
internal bool PressSkill(int slot, float now);    // pakai, atau tukar kalau SkillUnderfoot != null && Skills.IsFull
internal void ReleaseSkill(int slot, float now);  // melepas skill yang ditahan, mulai cooldown, buka kunci tukar
```
- Input: `Update` memanggil `PressSkill` saat `WasPressedThisFrame` dan `ReleaseSkill` saat `WasReleasedThisFrame`.
- Gerak dikalikan `MoveMultiplier` efek yang sedang ditahan.
- Saat menukar atau mati, efek yang ditahan di-`Cancel()`. Cooldown-nya tetap dimulai supaya tidak bisa diakali.

**Test** (efek uji = class `TestSkillEffect : SkillEffect` di folder test, ditempel ke GameObject templat nonaktif):
- [ ] `PressSkill_UsesSkillAndStartsCooldown`: efek dibuat, `Begin` dipanggil dengan arah bidik, slot tidak siap sampai cooldown lewat.
- [ ] `PressSkill_EmptySlotDoesNothing`.
- [ ] `HeldSkill_SlowsMoveUntilRelease_CooldownStartsOnRelease` (efek uji `IsHeld = true`, `MoveMultiplier = 0.5`).
- [ ] `HeldSkill_CancelledOnSwap_RestoresMoveAndStartsCooldown` (Review Focus 2).
- [ ] `InputActions_HaveSkillBindings`: `new RunecryptControls().Gameplay.Skill1/Skill2` punya binding Q/LT dan E/LB.
- [ ] Jalankan sampai gagal, implementasi, ulangi sampai lulus. Jalankan seluruh suite.
- [ ] Commit `feat: dua slot skill di Q/LT dan E/LB`.

### Task 3: Pickup skill dan hadiah ruangan

**File:**
- Buat: `Assets/Runecrypt/Scripts/Game/Skills/SkillPickup.cs`
- Ubah: `ArenaDirector.cs` (field `List<SkillDefinition> skillPool`, `SkillPickup skillPickupPrefab`, `float skillRewardDelay = 8f`; hadiah per ruangan memakai `RoomReward.ForRoom(schedule.Room)`)
- Test: `SkillPlayModeTests.cs`

**Perilaku:**
- `SkillPickup`:
  - `Init(SkillDefinition)` dan `public SkillDefinition Skill`;
  - `static IReadOnlyList<SkillPickup> OnFloor` (pola `Enemy.Active`);
  - saat disentuh pemain: `TryAdd` lalu hilang; kalau slot penuh, isi `player.SkillUnderfoot`, dan kosongkan lagi saat pemain keluar;
  - saat ditukar, pickup berganti isi menjadi skill lama (jadi skill lama "jatuh" di tempat);
  - hilang pada `RoomEvents.Started` berikutnya.
- `ArenaDirector`:
  - ruangan ganjil memberi pickup skill di `pickupPoint`, dipilih lewat `RelicPicker.PickUnowned(skillPool, dibawa ∪ OnFloor, Run.Random.Stream("skill"))`;
  - kalau pool habis, ruangan itu memberi relic (Review Focus 4);
  - setelah hadiah skill, ruangan berikutnya dimulai setelah `skillRewardDelay` (8 dtk), bukan `waveDelay`. Alasannya: pickup hilang saat ruangan berikutnya dimulai, jadi pemain perlu waktu untuk memungutnya *(keputusan Claude)*.

**Test:**
- [ ] `SkillPickup_AutoTakesIntoEmptySlot`.
- [ ] `SkillPickup_FullSlots_SetsUnderfootAndSwapDropsOld` (Review Focus 1: `PressSkill` saat underfoot menukar, tidak memakai; tombol terkunci sampai `ReleaseSkill`).
- [ ] `SkillPickup_VanishesOnRoomStarted`.
- [ ] `ArenaDirector_OddRoomGivesSkill_PoolExhaustedFallsBackToRelic` (pola `MakeDirector`, `skillPool` berisi 1 skill yang sudah dibawa pemain → pickup relic).
- [ ] Jalankan sampai gagal, implementasi, ulangi sampai lulus. Jalankan seluruh suite (termasuk `SeedPlayModeTests` rekan tim).
- [ ] Commit `feat: pickup skill dan hadiah ruangan bergantian skill dan relic`.

### Task 4: Semburan Api dan Sabit Bara

**File:**
- Buat: `Assets/Runecrypt/Scripts/Game/Skills/FlameSpray.cs`, `EmberScythe.cs`
- Ubah: `EnemyShot.cs`, tambah `public void Shatter()` (memakai `Spend()`).
- Test: `SkillPlayModeTests.cs`

**Perilaku:**
- **`FlameSpray`** (fields `range = 3`, `angle = 60`, `damage = 5`): `OverlapCircleAll(Origin, range)`, sasaran dalam ±30° dari `Aim`, satu kali per `IDamageable`, bukan `PlayerController`. Kilatan `FlareFade` 0,2 dtk dan partikel ≤ 0,4 dtk, lalu objek hancur.
- **`EmberScythe`** (`radius = 1.8`, `arc = 180`, `damage = 7`): sama dengan pola itu di setengah lingkaran depan. `EnemyShot` di dalam busur dihancurkan lewat `Shatter()`. Knockback memakai knockback standar `Enemy`.

**Test:**
- [ ] `FlameSpray_HitsInsideConeOnly`: musuh di 2 tile depan kena 5; musuh di 2 tile belakang dan di 4 tile depan utuh.
- [ ] `FlameSpray_FireTriggersSteamOnFrostPuddle` (prefab `FrostPuddle` di depan → 1 `SteamCloud`).
- [ ] `EmberScythe_DestroysShardsInArcOnly`: serpih di depan hancur, serpih di belakang tetap.
- [ ] `Skills_HitEachTargetOnceAndNeverPlayer` (Review Focus 3: sasaran dengan 2 collider kena sekali; Anglo di depan menyala; HP pemain utuh).
- [ ] Jalankan sampai gagal, implementasi, ulangi sampai lulus. Jalankan seluruh suite.
- [ ] Commit `feat: skill Semburan Api dan Sabit Bara`.

### Task 5: Lentera Terbang dan Busur Arang

**File:**
- Buat: `Assets/Runecrypt/Scripts/Game/Skills/FloatingLantern.cs`, `CharcoalBow.cs`
- Test: `SkillPlayModeTests.cs`

**Perilaku:**
- **`FloatingLantern`**:
  - bergerak lurus dengan kecepatan 2,5 sejauh 6 tile, lalu hancur; hancur juga saat cast mengenai Walls atau Props;
  - anak `LightSourceBehaviour` radius 3,5;
  - setiap 0,5 dtk memberi 2 damage Api ke `IDamageable` dalam radius 0,6; cahaya sendiri dimatikan sebelum `TakeHit` lalu dinyalakan lagi.
- **`CharcoalBow`**:
  - `IsHeld = true`, `MoveMultiplier = 0.5`;
  - `Release` menghitung `ChargeShot.Damage(HeldSeconds)` lalu membuat prefab anak panah (komponen `Fireball`) lewat `Launch(Aim, ShotStats{ Damage, Speed = 14, Range = 12, Pierce = 999, Size = 1, LightScale = 1, BurnDuration, BurnDamagePerTick })`;
  - `Cancel()` tidak menembak.

**Test:**
- [ ] `Lantern_LightRevealsEnemyNearby`: setelah 0,5 dtk, `LightFieldHost.Field.IsLit` di posisi musuh 2 tile dari lentera bernilai true.
- [ ] `Lantern_TickIgnoresOwnLight` (Review Focus 5): musuh yang hanya diterangi lentera kehilangan 2 per tick, bukan 2,5.
- [ ] `Bow_ReleaseAfterOneSecondDeals12AndPierces`: dua musuh berbaris, masing-masing kehilangan 12 (gelap selain anak panah sendiri).
- [ ] `Bow_CancelDoesNotFire` (Review Focus 2).
- [ ] Jalankan sampai gagal, implementasi, ulangi sampai lulus. Jalankan seluruh suite.
- [ ] Commit `feat: skill Lentera Terbang dan Busur Arang`.

### Task 6: Sprite lewat codeart2d

**File:**
- Buat PixelSpec di `ArtSource/codeart/` (tujuan `Assets/Runecrypt/Art/Skills/`):
  - ikon 16x16 `skill_spray`, `skill_scythe`, `skill_lantern`, `skill_bow` (palet api `#FF8A3D`, `#FFCC66`, `#FFE296` dengan garis `#1A1420`);
  - `lantern_orb` (16x16, 2 frame berdenyut);
  - `charcoal_arrow` (16x16, mengarah ke kanan);
  - `scythe_arc` (32x32, busur setengah lingkaran, 3 frame memudar);
  - `pickup_glow` (16x16 cincin; warnanya dari `SpriteRenderer.color` per kelangkaan: Umum `#D9D1BD`, Langka `#9FD3E6`, Epik `#FF8A3D`).
- Ubah: tabel `DEST` di `ArtSource/scripts/export_codeart.py`.

**Langkah:**
- [ ] Jalankan `python ArtSource/scripts/export_codeart.py`. Expected: semua spec `qa: pass`, exit 0.
- [ ] Buat lembar preview dan kirim ke user (SendUserFile) sebelum dipakai di Unity.
- [ ] Refresh Unity (PNG terimpor 16 PPU), lalu commit `art: ikon dan efek skill senjata lewat codeart2d`.

### Task 7: Builder, wiring arena, dan HUD

**File:**
- Buat: `Assets/Runecrypt/Editor/M3sSkillBuilder.cs`, dipanggil dari `M1ActorBuilder.BuildActors` setelah M3a. Isinya:
  - aset `Data/Skills/SemburanApi`, `SabitBara`, `LenteraTerbang`, `BusurArang` (angka Batasan Global; nilai diset ulang setiap build);
  - prefab `Skill_*` (efek, sorting ≤ 5, kilatan `M1JuiceBuilder.AddFlare`). Suara memakai ulang profil yang sudah ada: `Shot` untuk Semburan, Busur, dan Lentera, `BrazierIgnite` untuk Sabit. Tidak ada aset suara baru (spec §5.6). Efek memanggil `FeedbackPlayer.Play(profile, Origin)` saat `Begin` atau `Release`;
  - prefab anak panah (layer `Projectiles`, `Fireball` dengan cahaya 1,5);
  - prefab `SkillPickup` (ikon, `pickup_glow`, trigger collider);
  - wiring `skillPool` dan `skillPickupPrefab` di `ArenaDirector`.
- Ubah: `ArenaDirector.OnGUI`. Tambah baris `Q/LT: <nama> (siap | x,x dtk)` dan `E/LB: …`, ditambah `Tukar dengan <nama>: tekan Q atau E` saat `SkillUnderfoot` terisi dan slot penuh.
- Test: `Assets/Runecrypt/Tests/EditMode/SkillAssetTests.cs`

**Test:**
- [ ] `SkillDefinitions_MatchSpec`: 4 aset dengan cooldown 3/4/8/5 dan kelangkaan Umum/Umum/Langka/Langka.
- [ ] `SkillEffects_ReadabilityRules` (pola `ScaleTests.EffectPrefabs_*`: partikel dan `ExpandFade` ≤ 0,4, `FlareFade` ≤ 0,2 tanpa bayangan dan tanpa `LightSourceBehaviour`, sorting ≤ 5).
- [ ] `Arena_HasSkillPoolAndPickup` (scene dibuka additive dan ditutup di TearDown).
- [ ] Build All, console bersih, seluruh suite. Hash scene sama sebelum dan sesudah suite.
- [ ] Screenshot Play mode dengan dua skill di slot dan satu skill dipakai di tengah musuh, mata merah tetap terbaca. Ukur frame time dengan charger.
- [ ] Commit `feat: builder skill senjata, wiring arena, dan HUD slot`.

### Task 8: Dokumen dan serah ke user
- [ ] GDD:
  - §4.1 (slot skill dan tombol);
  - §4.3 (skill sebagai hadiah);
  - §5.6 baru: Skill Senjata (tabel spec §5.3 dan aturan cahaya sendiri);
  - §8.1 kontrol (Q/E, LT/LB);
  - §8.2 HUD;
  - §11 scope;
  - §13 baris uji "M3s" menunggu;
  - §14 versi 1.0 dan kredit sprite codeart2d.
- [ ] Roadmap: sisipkan **M3s Skill Senjata** ✅ sebelum M3b, lalu geser M3b dan M4.
- [ ] Review akhir seluruh branch oleh reviewer terpisah (Opus).
- [ ] `git fetch`; kalau `origin/main` maju, integrasikan di branch dan jalankan seluruh suite sebelum serah.
- [ ] Commit `docs: GDD dan roadmap untuk M3s Skill Senjata`.

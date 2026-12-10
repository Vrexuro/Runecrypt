# M4b-2a Upgrade, Relic, Kelangkaan, dan Nisan — Rencana Kerja

> **Untuk agen:** pakai superpowers:executing-plans. Langkah memakai checkbox (`- [ ]`).

**Tujuan:** 4 upgrade baru, relic 13–15 (Sayap Jelaga, Rantai Nyala, Tengkorak Pijar) lewat prefab perilaku, kelangkaan relic 3 : 1, dan nisan yang ditembus tembakan.

**Arsitektur:** Upgrade dan relic tetap `ModifierDefinition` (stat + heal). Relic berperilaku membawa prefab `behaviour` yang dipasang sebagai anak pemain; komponennya mendengarkan event (`PlayerController.Dashed`, `Enemy.AnyDied`). Nisan pindah ke layer `LowCover` yang menahan tubuh tetapi tidak ada di mask proyektil dan cahaya.

**Tech:** Unity 6000.3, URP 2D, Unity Test Framework (EditMode + EnterPlayMode di assembly EditMode), Python 3.12 + Pillow untuk sprite.

**Spec:** `Docs/specs/2026-12-10-m4b2a-relic-upgrade-design.md`

## Batasan global
- Stat baru hanya di ujung enum `Stat`: `SteamDamage, LightBurstDamage` setelah `ExposedDamage`.
- Konten dibuat builder Editor (`Assets/Runecrypt/Editor/M4bProgressBuilder.cs`), bukan tangan. Sprite lewat `ArtSource/scripts/`, PNG hasil generate tidak diedit tangan.
- Nama layar bahasa Inggris: Boiling Steam, Solar Flash, Light Step, Living Flame, Soot Wings, Flame Chain, Ember Skull.
- Test dijalankan lewat MCP `run_tests` (EditMode). Play mode test: scene kosong, `WaitForSeconds` tidak menunggu (pakai loop `yield return null` dengan batas waktu, seperti test yang ada).
- Commit tanpa atribusi Claude. Jangan commit `Assets/Runecrypt/Art/Enemies/*.png.meta`, `Scenes/M1_Prototype.unity`, `ProjectSettings/VersionControlSettings.asset`, file untracked sesi lain.

## Fokus review
1. Musuh yang mati karena tick Terbakar terakhir (burn sudah habis di frame yang sama) → Rantai Nyala tetap menularkan. Test di Task 4.
2. Rantai Nyala tanpa musuh terang lain → tidak error, tidak menular. Test di Task 4.
3. Pool relic berisi hanya Rare yang belum dimiliki → tetap terpilih (bobot tidak menjadi 0). Test di Task 2.
4. Dash ke dinding (jarak dash pendek) → petak api tetap 3 di antara titik awal dan akhir, tidak di dalam tembok. Test di Task 6.
5. Nyala Hidup saat HP penuh → tetap bisa diambil, HP tidak melebihi max. Test di Task 1.

---

### Task 1: Stat Uap/Ledakan dan 4 upgrade

**File:**
- Ubah: `Scripts/Core/Stats.cs` (enum `Stat`), `Scripts/Game/SteamCloud.cs:52`, `Scripts/Game/LightBurst.cs:34`, `Scripts/Game/PlayerController.cs` (`TakeUpgrade`, `AddRelic`), `Editor/M4bProgressBuilder.cs`
- Test: `Tests/EditMode/StatTests.cs`, `Tests/EditMode/UpgradeContentTests.cs`, `Tests/EditMode/ProgressionPlayModeTests.cs`

**Antarmuka:**
- Menghasilkan: `Stat.SteamDamage`, `Stat.LightBurstDamage`; `PlayerController.ApplyHeal(ModifierDefinition m)` (private, dipakai `AddRelic` dan `TakeUpgrade`).

- [ ] Test gagal: `UpgradeContentTests.BuildsTenUpgrades` — `M4bProgressBuilder.BuildUpgrades()` berisi 10 aset; `BoilingSteam` mod `SteamDamage Percent 0.5`, `maxTier 3`; `SolarFlash` `LightBurstDamage Percent 0.5`, `maxTier 3`; `LightStep` `MoveSpeed Percent 0.1`, `maxTier 1`; `LivingFlame` tanpa mod, `heal 2`, `maxTier 1`.
- [ ] Test gagal (play mode): `ProgressionPlayModeTests.LivingFlameHealsTwo` — pemain HP 2 dari 6, 1 poin, `TakeUpgrade(livingFlame)` → HP 4. `LivingFlameAtFullHpStaysAtMax` — HP penuh → tetap max, upgrade terambil (return true).
- [ ] Test gagal (play mode): `SteamDamageScalesTick` — pemain dengan mod `SteamDamage +50%`, awan Uap damagePerTick 2 → musuh menerima 3 per tick (pola test Mahkota Asap yang ada). Sama untuk `LightBurstDamageScales` (10 → 15).
- [ ] Jalankan, pastikan gagal.
- [ ] Implementasi: tambah stat; `SteamCloud`/`LightBurst` memakai `stats != null ? stats.Get(Stat.SteamDamage, def.damagePerTick) : def.damagePerTick` (simpan saat Init seperti `Radius`); pindahkan logika heal `AddRelic` ke `ApplyHeal`, panggil juga di `TakeUpgrade`; builder: `Up(...)` mendapat parameter `maxTier` dan `heal` (default 3 dan 0), file aset `UapMendidih`, `KilatMentari`, `LangkahRingan`, `NyalaHidup`.
- [ ] Jalankan `Runecrypt/M4b/Build Upgrades` lewat MCP, lalu test → hijau.
- [ ] Commit `feat: upgrade Uap Mendidih, Kilat Mentari, Langkah Ringan, Nyala Hidup`.

### Task 2: Kelangkaan relic

**File:**
- Buat: `Scripts/Core/RelicRarity.cs` (enum) atau di `RelicDefinition.cs`
- Ubah: `Scripts/Core/RelicDefinition.cs`, `Scripts/Core/RelicPicker.cs`, `Scripts/Game/ArenaDirector.cs:186`, `Scripts/Game/Rooms/FloorDirector.cs:412`, `Scripts/Game/ChestReward.cs:20`, `Scripts/Game/Pickups/PickupCard.cs` (label RARE), `Editor/M2ContentBuilder.cs` (isi `rarity`)
- Test: `Tests/EditMode/RelicPickerTests.cs` (buat kalau belum ada)

**Antarmuka:**
- Menghasilkan: `enum RelicRarity { Common, Rare }`; `RelicDefinition.rarity`; `RelicPicker.PickUnownedWeighted(IReadOnlyList<RelicDefinition> pool, IReadOnlyCollection<RelicDefinition> owned, System.Random rng)` dengan `CommonWeight = 3`, `RareWeight = 1`.

- [ ] Test gagal: `WeightedPickIsThreeToOne` — pool 1 Common + 1 Rare, 4000 undian seed tetap → Common 70–80%. `OnlyRareLeftStillPicked` — Common sudah dimiliki → Rare terpilih. `AllOwnedReturnsNull`. `SameSeedSameSequence`.
- [ ] Jalankan, gagal.
- [ ] Implementasi: undian bobot kumulatif satu `rng.Next(total)`; ganti 3 pemanggil relic (skill tetap `PickUnowned`). Builder M2 mengisi Rare untuk BaraKembar, CerminRetak, MataNgengat, JantungTungku. `PickupCard` menampilkan "RARE" berwarna emas `#E8C15A` di atas nama untuk relic Rare.
- [ ] Jalankan `Build All`/builder M2, test seluruh `RelicPickerTests` + `InteractionPlayModeTests` → hijau.
- [ ] Commit `feat: kelangkaan relic Biasa dan Langka 3:1`.

### Task 3: Kait perilaku relic dan event dash

**File:**
- Ubah: `Scripts/Core/RelicDefinition.cs`, `Scripts/Game/PlayerController.cs` (`AddRelic`, blok dash ±baris 217)
- Test: `Tests/EditMode/RelicBehaviourPlayModeTests.cs` (baru)

**Antarmuka:**
- Menghasilkan: `RelicDefinition.behaviour : GameObject`; `PlayerController.event Action<Vector2, Vector2> Dashed` (posisi awal, posisi akhir); dipanggil saat dash selesai (`now >= dashUntil` pertama kali), sehingga posisi akhir sudah memperhitungkan dinding.

- [ ] Test gagal: `AddRelicSpawnsBehaviourAsChild` — relic dengan prefab berisi komponen penanda → setelah `AddRelic` pemain punya 1 anak berkomponen itu. `RelicWithoutBehaviourSpawnsNothing`. `DashRaisesDashedWithStartAndEnd` — dash ke kanan di scene kosong → event sekali, `end.x > start.x`.
- [ ] Jalankan, gagal. Implementasi. Jalankan, hijau.
- [ ] Commit `feat: relic dapat membawa prefab perilaku; event Dashed`.

### Task 4: Rantai Nyala

**File:**
- Buat: `Scripts/Game/Relics/BurnChain.cs`
- Ubah: `Scripts/Game/Enemy.cs` (baca status Terbakar), `Scripts/Core/BurnStatus.cs` bila perlu
- Test: `Tests/EditMode/RelicBehaviourPlayModeTests.cs`

**Antarmuka:**
- Menghasilkan: `Enemy.BurnAtDeath` → `(float duration, float perTick)` atau `bool WasBurningAtDeath` + nilai, direkam sebelum `AnyDied` (sehingga tick terakhir yang membunuh tetap dihitung terbakar); `BurnChain : MonoBehaviour` dengan `[SerializeField] float radius = 4f`, `minDuration`, `minPerTick` (nilai dasar Terbakar dari `fireballPrefab.Defaults`).
- Tular memakai `TakeHit(new HitInfo(0f, Element.None, false, pos, dur, perTick))` hanya bila `HitInfo.AppliesBurn` benar dengan elemen None; kalau tidak, tambah metode `Enemy.ApplyBurn(float duration, float perTick)`. Damage 0 dan elemen None supaya tidak memicu reaksi.

- [ ] Test gagal: `BurningEnemyDeathSpreadsToNearestLit` — dua musuh terang 2 tile, satu terbakar lalu dibunuh → yang lain terbakar. `UnlitEnemyNotChosen` — sasaran di gelap tidak terbakar. `NoOtherEnemyDoesNothing`. `KilledByLastBurnTickStillSpreads`. `CollapsedEnemyDoesNotSpread`. `OutOfRangeNotChosen` (5 tile).
- [ ] Jalankan, gagal. Implementasi (sasaran via `TargetSelector.Nearest` + `LightFieldHost.Field.IsLit`, garis api `LineRenderer` 0,15 detik). Jalankan, hijau.
- [ ] Commit `feat: relic Rantai Nyala`.

### Task 5: Tengkorak Pijar

**File:**
- Buat: `Scripts/Core/Orbit.cs` (posisi orbit murni), `Scripts/Game/Relics/OrbitSkull.cs`
- Test: `Tests/EditMode/OrbitTests.cs`, `RelicBehaviourPlayModeTests.cs`

**Antarmuka:**
- `static Vector2 Orbit.Offset(float time, float radius, float period)` → `radius * (cos, sin)(2π·time/period)`.
- `OrbitSkull`: `radius 1.5`, `period 2`, `damage 3`, `hitCooldown 0.5` per musuh (Dictionary<IDamageable,float>), anak `LightSourceBehaviour` radius 1, trigger `CircleCollider2D`, hit `HitInfo(3, Element.Fire, false, pos)` tanpa Terbakar. Layer `Projectiles`.

- [ ] Test gagal: `OffsetAtZeroIsRight`, `OffsetQuarterPeriodIsUp`, `OffsetKeepsRadius`. Play mode: `SkullHitsEnemyOncePerCooldown` — musuh diam di jalur orbit selama 1,1 detik simulasi → 3 hit (0; 0,5; 1,0), bukan tiap frame.
- [ ] Jalankan, gagal. Implementasi. Jalankan, hijau.
- [ ] Commit `feat: relic Tengkorak Pijar`.

### Task 6: Sayap Jelaga

**File:**
- Buat: `Scripts/Core/TrailPoints.cs`, `Scripts/Game/Relics/DashTrail.cs`, `Scripts/Game/Relics/FirePatch.cs`
- Test: `Tests/EditMode/TrailPointsTests.cs`, `RelicBehaviourPlayModeTests.cs`

**Antarmuka:**
- `static Vector2[] TrailPoints.Along(Vector2 start, Vector2 end, int count)` → titik pada 1/(count+1)…count/(count+1) (tidak di ujung, jadi tidak di dalam tembok); jarak nol → semua di `start`.
- `DashTrail` mendengarkan `PlayerController.Dashed`, menaruh 3 `FirePatch`. `FirePatch`: hidup 2 detik, tiap 0,5 detik `HitInfo(2, Element.Fire, true, pos, burnDuration, burnPerTick)` ke musuh dalam radius 0,5 (OverlapCircle layer Enemies), cahaya radius 0,75, tidak melukai pemain.
- Pengurangan cooldown −30% lewat mod `DashCooldown Percent -0.3` di aset (Task 7).

- [ ] Test gagal: `ThreePointsBetweenEnds` (0,0)→(4,0) → x = 1, 2, 3. `ZeroLengthAllAtStart`. Play mode: `PatchDamagesEnemyEveryHalfSecond` — musuh di petak, 2 detik → 4 hit lalu petak hilang. `PatchIgnoresPlayer`.
- [ ] Jalankan, gagal. Implementasi. Jalankan, hijau.
- [ ] Commit `feat: relic Sayap Jelaga`.

### Task 7: Sprite dan aset relic 13–15

**File:**
- Buat/ubah: `ArtSource/scripts/` (script sprite baru `make_relic_m4b2.py` mengikuti pola script yang ada) → `fire_patch_0..3.png`, `ember_skull_0..1.png`, ikon relic
- Ubah: `Editor/M4bProgressBuilder.cs` (menu `Runecrypt/M4b/Build Relics`: prefab `DashTrail`, `BurnChain`, `OrbitSkull`; aset `SayapJelaga` (Common, `DashCooldown -0.3`), `RantaiNyala` (Rare), `TengkorakPijar` (Rare); tambahkan ke `relicPool` arena/FloorDirector seperti `M3bContentBuilder:161`)
- Test: `Tests/EditMode/UpgradeContentTests.cs` (atau `RelicContentTests.cs`)

- [ ] Test gagal: `FifteenRelicsInPool` — `relicPool` FloorDirector di scene `M4_Lantai` memuat 15 relic unik; tepat 6 Rare (nama sesuai spec §6); ketiga relic baru punya `behaviour` dengan komponen yang benar.
- [ ] Jalankan script sprite (`python ArtSource/scripts/make_relic_m4b2.py`), lalu builder lewat MCP, simpan scene. Test → hijau. Screenshot Game view dengan ketiga relic aktif lewat menu debug (`PickupDebugMenu`) untuk cek visual.
- [ ] Commit `feat: aset dan sprite relic Sayap Jelaga, Rantai Nyala, Tengkorak Pijar`.

### Task 8: Nisan setengah tinggi

**File:**
- Ubah: `ProjectSettings/TagManager.asset` (layer 15 = `LowCover`), `Editor/M25CryptBuilder.cs:258` (`BuildCover` menerima layer; Tombstone → `LowCover`), mask gerak: `EnemyNav.cs:55`, `Brains/BlinkBrain.cs:33`, `Bosses/ChargeAttack.cs:51`, `Bosses/MiniBoss.cs:91`, `Pickups/HeartPickup.cs:35`, `AshUrn.cs:80` → tambah `"LowCover"`
- Tidak diubah: `Fireball`, `EnemyShot`, `LightningBolt`, `CinderDisc`, `FallingStar`, `LightFieldHost.wallMask`
- Test: `Tests/EditMode/ProjectilePlayModeTests.cs`

- [ ] Test gagal: `FireballPassesTombstone` — prefab Tombstone di antara pemain dan musuh → musuh kena. `EnemyShotPassesTombstone`. `PlayerBlockedByTombstone` — pemain bergerak ke nisan 1 detik → tidak melewatinya. `TombstoneOnLowCoverLayer`.
- [ ] Jalankan, gagal. Implementasi, rebuild prefab kit makam, test → hijau.
- [ ] Commit `feat: nisan setengah tinggi ditembus tembakan`.

### Task 9: Dokumen dan verifikasi akhir

- [ ] Jalankan seluruh suite EditMode lewat MCP `run_tests` → 0 gagal; `read_console` tanpa error.
- [ ] Main singkat di `M4_Lantai` (Play lewat MCP + screenshot): ambil ketiga relic lewat menu debug, dash, bunuh musuh terbakar, tembak lewat nisan.
- [ ] Perbarui GDD §5.2 (kolom kelangkaan, angka relic 13–15), §5.3 (4 upgrade dan tingkatnya), §9.1/§7 (nisan setengah tinggi), §14 riwayat; roadmap baris M4b-2 dipecah menjadi M4b-2a ✅ dan M4b-2b (pintu, kesulitan per lantai).
- [ ] Commit `docs: GDD dan roadmap M4b-2a`.

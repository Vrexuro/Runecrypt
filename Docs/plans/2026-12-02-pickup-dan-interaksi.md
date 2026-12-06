# Pickup dan Interaksi: Rencana Implementasi

> **Untuk agen pelaksana:** WAJIB memakai sub-skill superpowers:executing-plans (Native). Setiap langkah memakai checkbox (`- [ ]`).

**Tujuan:** Hati kecil dari guci dengan peluang ala Nuclear Throne, kartu info + tombol F untuk skill dan relic, panel pilih slot Q/E, efek ambil bertingkat, pickup skill lebih kecil, dan lima ikon skill baru.

**Arsitektur:** Pendekatan A (spec §4): komponen yang ada diperluas. Logika peluang di Core (diuji EditMode). Satu layanan interaksi generik (`Interactable` + `InteractionService`) yang dipakai relic dan skill; pickup baru cukup mewarisi `Interactable`. Efek lewat `FeedbackProfile` ditambah banner di `HudView`.

**Teknologi:** Unity 6000.3.26f1, URP 2D, Input System (aksi baru `Interact`), uGUI, Python + Pillow untuk sprite.

**Spec:** `Docs/specs/2026-12-02-pickup-dan-interaksi-design.md` (disetujui user 2 Des 2026). Riset: `reports/Pickup dan popup item 2D.md`.

## Batasan Global
- Tanpa paket baru. Sprite lewat script di `ArtSource/scripts/`, palet GDD §7.1, #E0474C tidak dipakai sebagai titik.
- Angka spec: peluang 20% + 50% × (hilang ÷ maks), jaminan setelah 3 gagal saat terluka; hati 8×8 px, lontaran 0,8–1,2 tile selama 0,35 dtk, bisa diambil 0,25 dtk setelah mendarat, magnet 1,5 tile, +1 HP; kartu muncul 1,25 tile, hilang 1,6 tile; pickup skill 60% ukuran; efek tabel spec §5.5 (hit-stop skill 60 ms, pose relic 0,7 dtk lewati setelah 0,3 dtk, banner skill 1,2 dtk, relic 2 dtk, pop hati 1,4× ±100 ms).
- Acak dari stream `loot`. Animasi UI memakai waktu tak berskala.
- Test `EnterPlayMode` di tingkat teratas, objek di x ≥ 100, charger tercolok.
- Komentar Indonesia, nama kode Inggris, commit satu kalimat tanpa atribusi Claude.

## Review Focus
1. **Hati di HP penuh lalu pemain terluka di dekatnya:** hati yang menunggu harus langsung bisa ditarik/diambil tanpa pemain mundur dulu (Task 2: `Heart_FullHpThenHurt_PickedWhileStanding`).
2. **Panel slot terbuka saat musuh masih ada** (skill lama yang dijatuhkan di ruang tempur): waktu benar-benar berhenti dan hit-stop tidak mengembalikan timeScale sebelum panel tertutup (Task 4: `Chooser_HitStopDoesNotUnpause`).
3. **F ditekan saat dua item berdekatan:** yang diambil selalu item yang kartunya tampil (Task 3: `Interact_TakesTheCardItem`).
4. **Pemain mati atau pindah ruangan saat kartu/panel/pose aktif:** semuanya tertutup dan waktu kembali normal (Task 4 dan 5).
5. **Q/E di dekat pickup skill:** mengeluarkan skill, tidak menukar (Task 4: `SkillKeysNearPickup_CastNotSwap`).

---

### Task 0: Persiapan
- [ ] Buat branch `feature/pickup-interaksi` dari `feature/m4a-lantai`. Jalankan grup test pickup lama (`CryptKitPlayModeTests`, `SkillInfraPlayModeTests`, `FloorDirectorPlayModeTests`) sebagai baseline.

### Task 1: Peluang hati (Core)
**Files:** Create `Assets/Runecrypt/Scripts/Core/HeartDrop.cs`; Test `Tests/EditMode/HeartDropTests.cs`.
**Produces:** `static float HeartDrop.Chance(float hp, float max)` → `0.2 + 0.5 * (max - hp) / max`, dibatasi 0..1. `class HeartDropper { const int PityAfter = 3; bool Roll(float hp, float max, float roll01); int Failures }` — terluka dan gagal menambah `Failures`; `Failures >= 3` saat terluka → pasti jatuh; jatuh mereset ke 0; gagal saat HP penuh tidak dihitung.
- [ ] Test: `Chance_FullHp_Is20`, `Chance_HalfHp_Is45`, `Chance_NearDeath_Near70`, `Pity_GuaranteedAfterThreeInjuredFails`, `Pity_FullHpFailsDoNotCount`, `Pity_ResetsAfterDrop`.
- [ ] Jalankan (RED: tipe belum ada), implementasi, jalankan (GREEN), commit `feat: peluang hati dari guci dengan jaminan`.

### Task 2: Pickup hati
**Files:** Create `Scripts/Game/HeartPickup.cs`; Modify `Scripts/Game/AshUrn.cs`, `Editor/M25CryptBuilder.cs` (prefab `HeartPickup` menggantikan `HealingEmber` di guci), `ArtSource/scripts/make_hud.py` (sprite `pickup_heart` 8×8 + 2 frame denyut, ke `Assets/Runecrypt/Art/UI/`); Test `Tests/EditMode/HeartPickupPlayModeTests.cs`.
**Produces:** `HeartPickup.Launch(Vector2 from, Vector2 dir)`; properti `bool Landed`, `bool Collectable`. `AshUrn` memakai satu `HeartDropper` per run (dibuat ulang saat `Run.Random` berganti) dan arah lontaran menjauhi pusat guci, dipilih acak dari stream `loot`, diperpendek bila ray mengenai layer Walls/Props.
- [ ] Test: `Heart_LandsAwayFromUrn` (jarak 0,8–1,2 tile setelah 0,35 dtk), `Heart_NotCollectableUntilSettled` (0,25 dtk), `Heart_InjuredPlayerHealsOne`, `Heart_FullHpStaysAndIsNotPulled`, `Heart_FullHpThenHurt_PickedWhileStanding`, `Heart_DoesNotExpire` (tetap ada setelah 15 dtk), `Urn_UsesHeartDropper` (undian 0,19 di HP penuh → jatuh; 0,21 → tidak).
- [ ] HP penuh saat disentuh: dorongan kecil, teks kecil "HP penuh" (pakai `DamageNumbers` atau label melayang yang ada), bunyi pelan.
- [ ] RED → implementasi → GREEN; Build All; commit `feat: pickup hati kecil dari guci menggantikan Bara Pemulih`.

### Task 3: Layanan interaksi, kartu info, dan relic
**Files:** Create `Scripts/Game/Pickups/Interactable.cs`, `InteractionService.cs`, `PickupCard.cs`; Modify `Assets/Runecrypt/Input/RunecryptControls.inputactions` (aksi `Interact`: `<Keyboard>/f`, `<Gamepad>/buttonWest`) lalu regenerasi `RunecryptControls.cs`; Modify `RelicPickup.cs` (mewarisi `Interactable`, tanpa ambil saat sentuh); Modify test relic lama yang mengandalkan sentuhan; Test `Tests/EditMode/InteractionPlayModeTests.cs`.
**Produces:** `abstract class Interactable : MonoBehaviour { abstract PickupCardData Card { get; } abstract void Interact(PlayerController p); static IReadOnlyList<Interactable> All }`; `struct PickupCardData { string Title; Color TitleColor; string Kind; string Body; }`; `InteractionService` (satu di scene, dibuat `FloorDirector`/builder): `Interactable Focused`, radius masuk 1,25, keluar 1,6, fokus = terdekat; kartu world-space di atas item, teks "[F] Ambil" / glyph gamepad.
- [ ] Test: `Card_ShowsWithinRadius_HidesOutside` (1,2 tampil; 1,5 tetap; 1,7 hilang), `Interact_TakesRelic` (F → relic dimiliki, pickup hilang), `Relic_TouchDoesNotTake`, `Interact_TakesTheCardItem` (dua relic berdekatan, F mengambil yang fokus).
- [ ] RED → implementasi → GREEN (termasuk test relic lama), commit `feat: kartu info dan tombol ambil untuk relic`.

### Task 4: Skill: kartu, panel pilih slot, pickup lebih kecil
**Files:** Modify `Scripts/Game/Skills/SkillPickup.cs` (mewarisi `Interactable`), `PlayerController.cs` (hapus jalur `SkillUnderfoot` di `PressSkill`; abaikan input skill saat `SlotChooser.IsOpen`), Create `Scripts/Game/UI/SlotChooser.cs` (panel HUD), Modify `HudView.cs` (hapus petunjuk tukar lama), `Editor/M3sSkillBuilder.cs` (skala pickup 0,6); Test `Tests/EditMode/SlotChooserPlayModeTests.cs`.
**Produces:** `SlotChooser.Open(SkillPickup p)`, `static bool IsOpen`, `Close()`; saat terbuka: `GamePause.IsPaused = true`, `timeScale = 0`, Skill1/Skill2 memilih slot 0/1, Interact atau Esc membatalkan. Pilihan → `PlayerController.SwapSkill(slot, skill)`; slot berisi → pickup berisi skill lama (`TakeSwap`), slot kosong → pickup dihancurkan.
- [ ] Test: `Chooser_OpensOnInteract_PausesTime`, `Chooser_Q_PutsSkillInSlot0_DropsOld`, `Chooser_E_IntoEmptySlot_RemovesPickup`, `Chooser_Cancel_RestoresState`, `Chooser_HitStopDoesNotUnpause`, `SkillKeysNearPickup_CastNotSwap`, `Chooser_ClosesOnPlayerDeath`, `SkillPickup_IsSixtyPercentScale`.
- [ ] RED → implementasi → GREEN, Build All, commit `feat: panel pilih slot skill dan pickup skill lebih kecil`.

### Task 5: Efek ambil bertingkat
**Files:** Create `Scripts/Game/Pickups/PickupFx.cs` (ikon terbang, pose relic, pelebaran cahaya visual); Modify `HudView.cs` (`ShowItemBanner(string title, string body, Color color, float seconds)`, `PulseHeart(int index)`, teks "+1"); `HeartPickup`, `SkillPickup`, `RelicPickup` memanggilnya; `Editor/M1JuiceBuilder.cs` atau builder terkait: profil `HeartPickup`, `SkillTake` (hitStop 0,06), `RelicTake` + klip SFX (dari script SFX yang ada atau bahan CC0 terunduh); Test `Tests/EditMode/PickupFxPlayModeTests.cs`.
**Produces:** angka spec §5.5. Pose relic: input pemain dimatikan 0,7 dtk (bisa dilewati dengan tombol apa pun setelah 0,3 dtk); pelebaran cahaya hanya Light2D pemain, `LightSourceBehaviour.Radius` tidak berubah.
- [ ] Test: `Heart_TakePulsesHudAndShowsPlusOne`, `Skill_TakeShowsBannerAndHitStop`, `Relic_PoseBlocksInputThenReleases`, `Relic_PoseSkippableAfter300ms`, `Relic_LightWidenKeepsRuleRadius`, `Fx_ClearedOnRoomChange`.
- [ ] RED → implementasi → GREEN, commit `feat: efek ambil hati, skill, dan relic`.

### Task 6: Lima ikon skill baru
**Files:** Create `ArtSource/scripts/make_skill_icons.py` (grid 16×16 dari konsep `ArtSource/concepts/skill_icons/`: cakram_B, sabit_A, busur_B, bintang_A, naga_H; dirapikan sebagai satu set: outline 1 px, cahaya kiri atas, gradasi api sama) yang menimpa `Assets/Runecrypt/Art/Skills/skill_{disc,scythe,bow,star,dragon}_0.png` (nama tetap supaya referensi aset tidak berubah); Test tambah di `SkillAssetTests`.
- [ ] Test: `SkillIcons_AreSixteenAndOutlined` (5 ikon 16×16, piksel tepi luar tiap bentuk = warna garis #1A1420, tidak ada piksel #E0474C terisolasi).
- [ ] RED → script → jalankan → GREEN; screenshot slot HUD dan kartu untuk user; commit `art: lima ikon skill baru`.

### Task 7: Dokumen dan verifikasi
- [ ] GDD: §4.3 hati dari guci (rumus, HP penuh), §5.6 pickup skill/relic lewat kartu dan F, §8.1 tombol Interact, §8.2 kartu/panel/banner, kredit SFX bila ada bahan baru, baris versi.
- [ ] Build All, seluruh suite EditMode dengan charger, review akhir branch (opus), perbaikan Important dengan test merah-hijau, laporan ke user.

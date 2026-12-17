using System;
using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    // Pyromancer (GDD §4.1): gerak, bidik 360°, Bola Api, dash dengan i-frame.
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour, IDamageable
    {
        [SerializeField] float maxHp = 6f;
        [SerializeField] float moveSpeed = 5f;
        [SerializeField] float shotsPerSecond = 3f;
        [SerializeField] float dashDistance = 3f;
        [SerializeField] float dashCooldown = 0.8f;
        [SerializeField] float dashDuration = 0.15f;
        [SerializeField] float dashInvulnerability = 0.2f;
        [SerializeField] float hitInvulnerability = 0.8f;
        [SerializeField] float muzzleOffset = 0.5f;
        [SerializeField] Fireball fireballPrefab;
        [SerializeField] LightSourceBehaviour lightSource;
        [SerializeField] float baseLightRadius = 3f;
        // Peredup cahaya bertumpuk (spec M5b §8a): kutukan, fase boss, pintu boss; stat cahaya tetap dihitung seperti biasa.
        public LightDimmers Dimmers { get; } = new LightDimmers();
        public float LightRadiusScale => Dimmers.Scale;
        // Cahaya pemain, bukan kilau kecil di tangannya (PlayerPose).
        internal Light2D Lamp => lightSource != null ? lightSource.GetComponent<Light2D>() : null;
        public void SetDimmer(string key, float factor) { Dimmers.Set(key, factor); Recalculate(); }
        public void RemoveDimmer(string key) { Dimmers.Remove(key); Recalculate(); }

        [Header("Kobaran (GDD §4.1)")]
        [SerializeField] BlazeRing blazePrefab;
        [SerializeField] float blazeCooldown = 6f;
        [SerializeField] float blazeRadius = 2.5f;
        [SerializeField] float blazeDamage = 6f;

        [Header("Umpan balik (M1.5)")]
        [SerializeField] FeedbackProfile shotProfile;
        [SerializeField] FeedbackProfile hurtProfile;
        [SerializeField] FeedbackProfile dashProfile, deathProfile; // M5c-1
        [SerializeField] HitFlash hitFlash;
        [SerializeField] LightPulse lightPulse;
        [SerializeField] SpriteRenderer bodySprite;

        const float SpreadDegrees = 10f, ShotPulse = 1.3f, ShotPulseTime = 0.05f, BlinkInterval = 0.08f, BlinkAlpha = 0.4f;

        public static PlayerController Instance { get; private set; }
        public Health Health { get; private set; }
        public event Action Died;
        public PlayerStats Stats { get; } = new PlayerStats();
        public IReadOnlyList<RelicDefinition> Relics => relics;
        // M3s: dua slot skill senjata (Q/LT, E/LB). Skill baru cukup data + prefab SkillEffect.
        public SkillLoadout Skills { get; } = new SkillLoadout();
        // M3s2: pose casting (null pada pemain uji tanpa komponen ini).
        public PlayerPose Pose { get; private set; }

        // M4b-1: XP dari musuh, poin upgrade, dan dek upgrade api/cahaya. Ikut pemain, jadi reset tiap run.
        public PlayerProgress Progress { get; } = new PlayerProgress();
        public UpgradeDeck Upgrades { get; private set; }
        public event Action<int> LeveledUp; // argumen: level baru
        public event Action<Vector2, Vector2> Dashed; // M4b-2a: posisi awal dan akhir, saat dash selesai
        [SerializeField] List<UpgradeDefinition> upgradePool = new List<UpgradeDefinition>();
        [SerializeField] FeedbackProfile levelUpProfile, upgradeProfile; // spec M4b-1 §5.9
        internal float BlazeCooldownSeconds => blaze.Seconds;
        bool fireLock;

        readonly List<RelicDefinition> relics = new List<RelicDefinition>();
        float speed;

        RunecryptControls controls;
        Rigidbody2D body;
        Camera cam;
        Cooldown fire, dash, blaze;
        Vector2 aim = Vector2.right;
        Vector2 dashVelocity;
        float dashUntil, invulnerableUntil, blinkUntil;
        Vector2 dashStart;
        bool dashing; // Dashed dikirim sekali saat dash selesai
        readonly SkillEffect[] held = new SkillEffect[SkillLoadout.Slots];
        readonly float[] heldSince = new float[SkillLoadout.Slots];
        readonly bool[] swapLock = new bool[SkillLoadout.Slots];
        // Titik bidik di dunia: kursor bila arah dari mouse, selain itu sejauh AimReach di depan (spec Efek Skill §5.3).
        const float AimReach = 4.5f;
        Vector2 mouseAimPoint;
        bool aimFromMouse;
        // Pose mengangkat relic (spec Pickup §5.5): input mati, bisa dilewati setelah jeda singkat.
        float poseUntil, poseSkippableAt, invulnerableBeforePose;
        Coroutine widen;

        void Awake()
        {
            Instance = this;
            body = GetComponent<Rigidbody2D>();
            Pose = GetComponent<PlayerPose>();
            cam = Camera.main;
            controls = new RunecryptControls();
            fire = new Cooldown(1f / shotsPerSecond);
            dash = new Cooldown(dashCooldown);
            blaze = new Cooldown(blazeCooldown);
            Health = new Health(maxHp);
            Health.Died += OnDied;
            Upgrades = new UpgradeDeck(upgradePool);
            Recalculate();
        }

        internal void SetUpgradePoolForTests(List<UpgradeDefinition> pool) => Upgrades = new UpgradeDeck(pool);

        // Upgrade masuk lewat stat yang sama dengan relic (spec M4b-1 §5.4).
        public bool TakeUpgrade(UpgradeDefinition u)
        {
            if (u == null || Health.IsDead || Progress.Points <= 0 || !Upgrades.Take(u)) return false;
            Progress.SpendPoint();
            Stats.Add(u.mods);
            Recalculate();
            ApplyHeal(u);
            FeedbackPlayer.Play(upgradeProfile, body.position);
            return true;
        }

        void OnEnemyDied(Enemy e)
        {
            if (e == null || e.Collapsed || Health.IsDead || e.Definition == null) return;
            int before = Progress.Level;
            int gained = Progress.AddXp(e.Definition.xp);
            if (gained == 0) return;
            for (int i = 1; i <= gained; i++) LeveledUp?.Invoke(before + i);
            // Tanpa jeda dan tanpa popup otomatis: kilatan di HUD, teks, dan lonceng (spec §5.9).
            FloatingLabel.Show("LEVEL UP", body.position + Vector2.up, new Color32(0xFF, 0xCC, 0x66, 255));
            FeedbackPlayer.Play(levelUpProfile, body.position);
        }

        // Relic bertumpuk lewat stat (GDD §5.2). Kode pemain tidak berubah untuk relic baru.
        public void AddRelic(RelicDefinition r)
        {
            if (r == null || Health.IsDead) return;
            relics.Add(r);
            Stats.Add(r.mods);
            Recalculate();
            ApplyHeal(r);
            // Relic berperilaku (spec M4b-2a §5): kode pemain tidak berubah untuk relic baru.
            if (r.behaviour != null)
            {
                var b = Instantiate(r.behaviour, transform);
                b.transform.localPosition = Vector3.zero;
                b.SetActive(true);
                relicBehaviours.Add(b);
            }
        }

        readonly List<GameObject> relicBehaviours = new List<GameObject>(); // dimatikan saat pemain mati

        void ApplyHeal(ModifierDefinition m)
        {
            if (m.healFull) Health.Heal(Health.Max);
            else if (m.heal > 0f) Health.Heal(m.heal);
        }

        void Recalculate()
        {
            fire.Seconds = 1f / Mathf.Max(0.5f, Stats.Get(Stat.FireRate, shotsPerSecond));
            dash.Seconds = Stats.Get(Stat.DashCooldown, dashCooldown);
            blaze.Seconds = Mathf.Max(blazeCooldown * 0.5f, Stats.Get(Stat.BlazeCooldown, blazeCooldown)); // batas bawah 50% (spec M4b-1 §7)
            speed = Stats.Get(Stat.MoveSpeed, moveSpeed);
            Health.SetMax(Stats.Get(Stat.MaxHp, maxHp));
            if (lightSource != null) lightSource.Radius = Stats.Get(Stat.LightRadius, baseLightRadius) * LightRadiusScale;
        }

        void OnEnable()
        {
            controls.Enable();
            Enemy.AnyDied += OnEnemyDied;
        }

        void OnDisable()
        {
            controls.Disable();
            Enemy.AnyDied -= OnEnemyDied;
        }

        void OnDestroy()
        {
            controls.Dispose();
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (SlotChooser.IsOpen || PauseMenu.IsOpen || CutscenePlayer.IsPlaying) return; // waktu berhenti / cutscene; Q/E milik panel pilih slot (spec Pickup §5.4)
            var g = controls.Gameplay;
            if (poseUntil > 0f && !InPose) EndPose(); // pose selesai dengan sendirinya: tangan turun
            if (InPose)
            {
                if (AnyButtonPressed(g)) TrySkipPose();
                if (InPose) return;
            }
            float now = Time.time;

            // M3s2: skill yang ditahan mengikuti bidikan dan lama tahan terbaru (spec Efek Skill §5.3).
            for (int i = 0; i < SkillLoadout.Slots; i++)
                if (held[i] != null) held[i].Hold(Cast(now - heldSince[i]));

            Vector2 mouseWorld = cam.ScreenToWorldPoint(g.AimPoint.ReadValue<Vector2>());
            var aimResult = AimSelector.Select(g.AimStick.ReadValue<Vector2>(), g.AimKeys.ReadValue<Vector2>(), mouseWorld, body.position, aim);
            aim = aimResult.Direction;
            aimFromMouse = aimResult.FromMouse;
            mouseAimPoint = mouseWorld;

            if (bodySprite != null)
            {
                bool dim = now < blinkUntil && (int)((blinkUntil - now) / BlinkInterval) % 2 == 0;
                SetBodyAlpha(dim ? BlinkAlpha : 1f);
            }

            // Popup upgrade terbuka (spec M4b-1 §5.6): hanya bergerak. Klik yang memilih kartu tidak ikut
            // menembak: Fire tetap terkunci sampai tombolnya dilepas setelah popup tertutup.
            // Klik RESUME pada menu jeda juga tidak ikut menembak.
            if (UpgradePanel.IsOpen || Time.frameCount == UpgradePanel.ClosedFrame || Time.frameCount == PauseMenu.ClosedFrame) fireLock = true;
            else if (!g.Fire.IsPressed()) fireLock = false;
            // Frame penutupan juga diblokir: A yang memilih kartu terakhir tidak ikut Dash.
            if (UpgradePanel.IsOpen || Time.frameCount == UpgradePanel.ClosedFrame) return;

            // WasPressedThisFrame: klik singkat yang turun-naik di antara dua frame tetap menembak.
            bool wantFire = !fireLock && (aimResult.AutoFire || g.Fire.IsPressed() || g.Fire.WasPressedThisFrame());
            if (wantFire && fire.IsReady(now))
            {
                fire.Start(now);
                Shoot(aim);
            }

            if (g.Blaze.WasPressedThisFrame() && blaze.IsReady(now) && blazePrefab != null)
            {
                blaze.Start(now);
                if (Pose != null) Pose.Kick(Vector2.zero, 1.5f, 0.15f); // M3s2: memampat, tanpa jeda input
                var shot = Stats.Shot(fireballPrefab.Defaults);
                Instantiate(blazePrefab, body.position, Quaternion.identity)
                    .Init(Stats.Get(Stat.BlazeDamage, blazeDamage), blazeRadius, shot.BurnDuration, shot.BurnDamagePerTick);
            }

            ReadSkill(0, g.Skill1, now);
            ReadSkill(1, g.Skill2, now);

            if (g.Dash.WasPressedThisFrame() && dash.IsReady(now))
            {
                var move = g.Move.ReadValue<Vector2>();
                StartDash(move.sqrMagnitude > 0.01f ? move.normalized : aim);
            }
        }

        internal void StartDash(Vector2 dir)
        {
            float now = Time.time;
            dashVelocity = dir * (dashDistance / dashDuration);
            dashUntil = now + dashDuration;
            invulnerableUntil = now + dashInvulnerability;
            dash.Start(now);
            dashStart = body.position;
            dashing = true;
            FeedbackPlayer.Play(dashProfile, body.position);
        }

        // Satu tembakan: Bara Kembar menambah bola api yang menyebar 10° (GDD §5.2).
        internal void Shoot(Vector2 direction)
        {
            var shot = Stats.Shot(fireballPrefab.Defaults);
            if (bodySprite != null) bodySprite.flipX = Facing.FlipForAttack(direction, bodySprite.flipX);
            Vector2 muzzle = body.position + direction * muzzleOffset;
            foreach (var dir in SpreadPattern.Directions(direction, shot.Count, SpreadDegrees))
                Instantiate(fireballPrefab, muzzle, Quaternion.identity).Launch(dir, shot);
            FeedbackPlayer.Play(shotProfile, muzzle);
            if (lightPulse != null) lightPulse.Pulse(ShotPulse, ShotPulseTime);
            FeedbackPlayer.Kick(-direction, 1); // sentakan 1 piksel, bukan guncangan (anti-tujuan spec §2)
        }

        void FixedUpdate()
        {
            // Posisi akhir sudah memperhitungkan dinding, jadi jejak relic tidak jatuh di dalam tembok.
            if (dashing && Time.time >= dashUntil)
            {
                dashing = false;
                // Dipindah lewat pintu di tengah dash: jalurnya melintasi dua ruangan, jadi tidak dikirim.
                if ((body.position - dashStart).magnitude <= dashDistance + 0.1f) Dashed?.Invoke(dashStart, body.position);
            }
            body.linearVelocity = InPose || CutscenePlayer.IsPlaying ? Vector2.zero : Time.time < dashUntil
                ? dashVelocity
                : Vector2.ClampMagnitude(controls.Gameplay.Move.ReadValue<Vector2>(), 1f) * speed * MoveMultiplier;
        }

        public void TakeHit(HitInfo hit)
        {
            // Terkunci cutscene berarti kebal: tembakan yang masih terbang tidak mengubah VICTORY menjadi FALLEN.
            if (Health.IsDead || Time.time < invulnerableUntil || CutscenePlayer.IsPlaying) return;
            Health.TakeDamage(hit.Damage);
            // Kebal sesaat setelah kena, supaya dikerubungi tidak berarti mati dalam 2 detik.
            invulnerableUntil = Time.time + hitInvulnerability;
            blinkUntil = invulnerableUntil;
            FeedbackPlayer.Play(hurtProfile, body.position, hitFlash);
        }

        // ---------- M3s: skill senjata ----------
        void ReadSkill(int slot, UnityEngine.InputSystem.InputAction action, float now)
        {
            if (action.WasPressedThisFrame()) PressSkill(slot, now);
            if (action.WasReleasedThisFrame()) ReleaseSkill(slot, now);
        }

        // Gerak dikalikan efek yang sedang ditahan (Busur Arang: 50% saat mengisi).
        internal float MoveMultiplier
        {
            get
            {
                float m = 1f;
                foreach (var fx in held) if (fx != null) m = Mathf.Min(m, fx.MoveMultiplier);
                return m;
            }
        }

        internal bool PressSkill(int slot, float now)
        {
            if (Health.IsDead || swapLock[slot] || SlotChooser.IsOpen) return false;
            if (held[slot] != null || !Skills.IsReady(slot, now)) return false;
            var prefab = Skills.Get(slot).effectPrefab;
            if (prefab == null) return false;
            var go = Instantiate(prefab, body.position, Quaternion.identity);
            go.SetActive(true);
            var fx = go.GetComponent<SkillEffect>();
            if (fx == null) { Destroy(go); return false; }
            bool isHeld = fx.IsHeld;
            fx.Begin(Cast(0f));
            if (isHeld) { held[slot] = fx; heldSince[slot] = now; }
            else Skills.StartCooldown(slot, now);
            return true;
        }

        internal void ReleaseSkill(int slot, float now)
        {
            swapLock[slot] = false;
            var fx = held[slot];
            held[slot] = null;
            if (fx == null) return;
            fx.Release(Cast(now - heldSince[slot]));
            Skills.StartCooldown(slot, now);
        }

        // Memasang skill di slot (panel pilih slot). Efek yang sedang ditahan dibatalkan tetapi cooldown-nya tetap
        // berjalan, dan tombol slot itu baru memakai skill lagi setelah dilepas (spec Skill Senjata §5.2).
        internal SkillDefinition SwapSkill(int slot, SkillDefinition s, float now)
        {
            CancelHeld(slot, now);
            swapLock[slot] = true;
            return Skills.Swap(slot, s);
        }

        // Panel slot dan pose relic mematikan input, jadi lepas tombol tidak tercatat: skill yang ditahan dibatalkan.
        internal void CancelHeldSkills()
        {
            for (int i = 0; i < SkillLoadout.Slots; i++) CancelHeld(i, Time.time);
        }

        void CancelHeld(int slot, float now)
        {
            var fx = held[slot];
            held[slot] = null;
            if (fx == null) return;
            fx.Cancel();
            Skills.StartCooldown(slot, now);
        }

        SkillCast Cast(float heldSeconds)
        {
            // Skill hanya memakai stat Terbakar dari stat bola api (spec §5.3).
            var burn = fireballPrefab != null ? Stats.Shot(fireballPrefab.Defaults) : default;
            return new SkillCast
            {
                Caster = this, Origin = body.position, Aim = aim, HeldSeconds = heldSeconds,
                Target = aimFromMouse ? mouseAimPoint : (Vector2)body.position + aim * AimReach,
                BurnDuration = fireballPrefab != null ? burn.BurnDuration : 2f,
                BurnDamagePerTick = fireballPrefab != null ? burn.BurnDamagePerTick : 1f,
            };
        }

        // ---------- efek ambil (spec Pickup §5.5) ----------
        internal bool InPose => Time.time < poseUntil;

        public void BeginPose(float seconds, float skippableAfter)
        {
            CancelHeldSkills(); // lepas tombol selama pose tidak tercatat
            poseUntil = Time.time + seconds;
            poseSkippableAt = Time.time + skippableAfter;
            invulnerableBeforePose = invulnerableUntil;
            invulnerableUntil = Mathf.Max(invulnerableUntil, poseUntil); // tidak dihukum karena input dimatikan
            if (Pose != null) Pose.SetHand(HandPose.Raised, 1f);
        }

        internal void TrySkipPose()
        {
            if (InPose && Time.time >= poseSkippableAt) EndPose();
        }

        internal void EndPose()
        {
            bool was = poseUntil > 0f;
            if (Time.time < poseUntil) invulnerableUntil = invulnerableBeforePose; // dilewati: kebal pose ikut berakhir
            poseUntil = 0f;
            if (widen != null) { StopCoroutine(widen); widen = null; }
            RestoreLight();
            if (was && Pose != null && Array.TrueForAll(held, h => h == null)) Pose.SetHand(HandPose.Hidden, 0f);
        }

        static bool AnyButtonPressed(RunecryptControls.GameplayActions g) =>
            (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) || g.Fire.WasPressedThisFrame()
            || g.Dash.WasPressedThisFrame() || g.Interact.WasPressedThisFrame() || g.Skill1.WasPressedThisFrame()
            || g.Skill2.WasPressedThisFrame() || g.Blaze.WasPressedThisFrame();

        // Hanya Light2D yang melebar; radius aturan cahaya (LightSourceBehaviour.Radius) tidak berubah.
        public void WidenLight(float factor, float seconds)
        {
            if (lightSource == null || lightSource.GetComponent<Light2D>() == null) return;
            if (widen != null) StopCoroutine(widen);
            widen = StartCoroutine(Widen(lightSource.GetComponent<Light2D>(), factor, seconds));
        }

        System.Collections.IEnumerator Widen(Light2D light, float factor, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                light.pointLightOuterRadius = lightSource.Radius * (1f + (factor - 1f) * Mathf.Sin(Mathf.PI * t / seconds));
                yield return null;
            }
            widen = null;
            RestoreLight();
        }

        void RestoreLight()
        {
            var light = lightSource != null ? lightSource.GetComponent<Light2D>() : null;
            if (light != null) light.pointLightOuterRadius = lightSource.Radius;
        }

        void SetBodyAlpha(float a)
        {
            var c = bodySprite.color;
            if (c.a != a) bodySprite.color = new Color(c.r, c.g, c.b, a);
        }

        void OnDied()
        {
            for (int i = 0; i < SkillLoadout.Slots; i++) CancelHeld(i, Time.time);
            if (bodySprite != null) SetBodyAlpha(1f); // Update berhenti setelah ini; jangan tertinggal transparan
            body.linearVelocity = Vector2.zero;
            foreach (var b in relicBehaviours) if (b != null) b.SetActive(false); // tengkorak tidak bertarung untuk mayat
            enabled = false;
            FeedbackPlayer.Play(deathProfile, body.position);
            Died?.Invoke();
        }
    }
}

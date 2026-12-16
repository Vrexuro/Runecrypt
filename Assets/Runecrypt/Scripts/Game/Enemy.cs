using System;
using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Musuh berbasis data. Aturan cahaya GDD §5.5: terang = damage +25%, gelap = kecepatan +20%.
    [RequireComponent(typeof(Rigidbody2D))]
    public class Enemy : MonoBehaviour, IDamageable
    {
        [SerializeField] EnemyDefinition definition;
        [SerializeField] LightRules lightRules;
        [SerializeField] GameObject burnLight;
        [SerializeField] HitFlash hitFlash;
        [SerializeField] GameObject homingMarker;
        [SerializeField] GameObject blindIcon;
        [SerializeField] GameObject stunIcon;
        [SerializeField] float knockbackSpeed = 4f;
        [SerializeField] float knockbackDamping = 12f;
        [Tooltip("Reaksi yang bisa dipicu musuh berelemen saat terkena api (M3a).")]
        [SerializeField] List<ReactionDefinition> reactionBook = new List<ReactionDefinition>();

        const float KillFlashTime = 0.06f;
        const float EmptyChargeAlpha = 0.6f; // keputusan Claude: tubuh memudar selama muatan kosong

        public static event Action<Enemy> AnyDied;
        static readonly List<Enemy> active = new List<Enemy>();
        // Musuh hidup yang bisa dikejar homing. Musuh yang mati dinonaktifkan, jadi otomatis keluar.
        public static IReadOnlyList<Enemy> Active => active;
        public EnemyDefinition Definition => definition;
        // Kecepatan terbesar yang mungkin (di gelap +20%): batas jujur untuk telegraph jarak tempuh.
        public float TopSpeed => definition.moveSpeed * lightRules.SpeedMultiplier(false);
        public float CurrentHp => health.Current;
        // Masih benar di dalam AnyDied untuk tick Terbakar yang membunuh (dipakai Rantai Nyala, spec M4b-2a §5).
        public bool IsBurning => burnTicking || burn.IsActive(Time.time);
        bool burnTicking; // tick terakhir bisa diproses sedikit setelah durasi habis, dan tick itu bisa membunuh
        public float BurnDuration => burn.Duration;
        public float BurnDamagePerTick => burn.DamagePerTick;
        public void ApplyBurn(float duration, float damagePerTick)
        {
            if (!health.IsDead) burn.Apply(Time.time, duration, damagePerTick);
        }
        public float HpRatio => health.Current / health.Max;
        // Kebal sementara (intro dan pergantian fase mini boss, spec M4c §5.2).
        public bool IsInvulnerable => Time.time < invulnerableUntil;
        public float DamageTakenScale { get; set; } = 1f;
        public bool IsStunned => Time.time < stunUntil;
        // Setelah damage diterapkan, termasuk tick bakar (dipakai pelacak fase mini boss).
        public event Action<Enemy> Damaged;
        internal bool Collapsed { get; private set; }

        Rigidbody2D body;
        Health health;
        IEnemyBrain brain;
        Cooldown charge;
        SpriteRenderer bodySprite;
        readonly BurnStatus burn = new BurnStatus();
        float blindUntil, stunUntil, nextWanderChange, nextContact, markedUntil, invulnerableUntil;
        Vector2 wanderDir, knock, lastHitPoint;
        float bodyRadius = 0.4f;

        bool IsLitNow => LightFieldHost.Field.IsLit(body.position);
        // Otak yang menyerang dari jauh menahan serangannya selama ini (GDD §5.4).
        internal bool IsStunnedOrBlind => Time.time < stunUntil || Time.time < blindUntil;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            brain = GetComponent<IEnemyBrain>();
            bodySprite = GetComponent<SpriteRenderer>();
            charge = new Cooldown(definition.chargeCooldown);
            var circle = GetComponent<CircleCollider2D>();
            if (circle != null) bodyRadius = circle.radius * Mathf.Abs(transform.lossyScale.x);
            health = new Health(definition.maxHp);
            health.Died += Die;
            if (burnLight != null) burnLight.SetActive(false);
        }

        void OnEnable() => active.Add(this);
        void OnDisable() => active.Remove(this);

        // Penanda bara pada musuh yang sedang dikejar homing (GDD §5.5 aturan 2).
        public void MarkTargeted(float now) => markedUntil = now + 0.1f;

        void Update()
        {
            float now = Time.time;
            SetShown(homingMarker, now < markedUntil);
            SetShown(blindIcon, now < blindUntil);
            SetShown(stunIcon, now < stunUntil);
            float burnDamage = burn.Tick(now);
            if (burnDamage > 0f && !IsInvulnerable)
            {
                float applied = lightRules.ApplyDamage(burnDamage, IsLitNow) * DamageTakenScale;
                DamageNumbers.Show(applied, HitKind.Burn, body.position);
                burnTicking = true;
                ApplyDamage(applied);
                burnTicking = false;
            }
            if (bodySprite != null && definition.element != Element.None)
            {
                float a = charge.IsReady(now) ? 1f : EmptyChargeAlpha;
                if (!Mathf.Approximately(bodySprite.color.a, a)) bodySprite.color = new Color(1f, 1f, 1f, a);
            }
            bool burning = burn.IsActive(now) && !health.IsDead;
            if (burnLight != null && burnLight.activeSelf != burning) burnLight.SetActive(burning);
        }

        void FixedUpdate()
        {
            float now = Time.time;
            Vector2 dir;
            if (now < stunUntil) dir = Vector2.zero;
            else if (now < blindUntil)
            {
                if (now >= nextWanderChange)
                {
                    // Sengaja tidak ikut seed: gerak per frame bergantung pada fisika, seed hanya mengatur isi run.
                    wanderDir = UnityEngine.Random.insideUnitCircle.normalized;
                    nextWanderChange = now + 0.5f;
                }
                dir = wanderDir;
            }
            else
            {
                var player = PlayerController.Instance;
                bool alive = player != null && !player.Health.IsDead;
                Vector2 toPlayer = alive ? (Vector2)player.transform.position - body.position : Vector2.zero;
                // Arah kejar yang memutari penghalang (EnemyNav); otak memakainya atau mengabaikannya (tukikan Pelita lurus).
                Vector2 chaseDir = alive ? EnemyNav.Direction(body.position, player.transform.position, bodyRadius) : Vector2.zero;
                // Prefab tanpa otak tetap mengejar seperti sebelum M3a.
                dir = brain != null
                    ? brain.Steer(new EnemyContext { Position = body.position, ToPlayer = toPlayer, ChaseDir = chaseDir, PlayerAlive = alive, Now = now, Lit = IsLitNow })
                    : chaseDir;
            }
            Vector2 chase = dir * definition.moveSpeed * lightRules.SpeedMultiplier(IsLitNow);
            body.linearVelocity = Knockback.Combine(chase, knock, knockbackSpeed);
            knock *= Mathf.Exp(-knockbackDamping * Time.fixedDeltaTime);
        }

        public void TakeHit(HitInfo hit)
        {
            if (health.IsDead) return;
            if (IsInvulnerable)
            {
                if (hitFlash != null) hitFlash.Flash(Color.white, 0.35f, 0.08f); // kedipan redup tanpa angka
                return;
            }
            bool lit = IsLitNow;
            var p = PlayerController.Instance;
            // Pengali boss (fase Kelaparan, stun) setelah bonus Tersingkap, untuk semua sumber (spec M5a §4).
            float applied = lightRules.ApplyDamage(hit.Damage, lit, p != null ? p.Stats.Get(Stat.ExposedDamage, 0f) : 0f) * DamageTakenScale;
            Vector2 pos = body.position;
            lastHitPoint = hit.Point;
            if (hit.Element == Element.Fire)
            {
                TryReact(hit.Element, pos);
                FeedbackPlayer.Play(lit ? definition.hitLit : definition.hitDark, pos, hitFlash);
                DamageNumbers.Show(applied, lit ? HitKind.Lit : HitKind.Dark, pos);
                if (!definition.ignoresKnockback)
                {
                    Vector2 impulse = (pos - hit.Point).normalized * knockbackSpeed;
                    knock += impulse;
                    body.linearVelocity += impulse; // untuk langkah fisika sebelum FixedUpdate berikutnya (dan test Physics2D.Simulate)
                }
            }
            else
            {
                // Tick Uap: kedipan redup dan angka kecil, tanpa knockback (spec §5).
                if (hitFlash != null) hitFlash.Flash(Color.white, 0.35f, 0.08f);
                DamageNumbers.Show(applied, HitKind.Steam, pos);
            }
            ApplyDamage(applied);
            if (hit.AppliesBurn && !health.IsDead) burn.Apply(Time.time, hit.BurnDuration, hit.BurnDamagePerTick);
        }

        // Muatan elemen (GDD §5.1): musuh berelemen memicu reaksi di posisinya, lalu kosong selama chargeCooldown.
        // Dipanggil sebelum damage, jadi pukulan yang membunuh tetap memicu reaksi.
        void TryReact(Element incoming, Vector2 pos)
        {
            float now = Time.time;
            if (definition.element == Element.None || !charge.IsReady(now)) return;
            var def = ReactionResolver.Find(incoming, definition.element, reactionBook);
            if (def == null || def.effectPrefab == null) return;
            charge.Start(now); // sebelum spawn: tembakan lain di frame yang sama tidak memicu dua kali
            ReactionSpawner.Spawn(def, pos);
        }

        void ApplyDamage(float amount)
        {
            health.TakeDamage(amount);
            Damaged?.Invoke(this);
        }

        public void SetInvulnerable(float until) => invulnerableUntil = Mathf.Max(invulnerableUntil, until);

        // Runtuh paksa lewat jalur mati biasa (musuh panggilan saat mini boss tumbang). Aman dipanggil dua kali.
        internal void Collapse()
        {
            if (health.IsDead) return;
            Collapsed = true; // runtuh bersama mini boss: tidak memberi XP (spec M4b-1 §7)
            health.TakeDamage(health.Current);
        }

        static void SetShown(GameObject go, bool shown)
        {
            if (go != null && go.activeSelf != shown) go.SetActive(shown);
        }

        public void Blind(float until) { if (TakeControl()) blindUntil = Mathf.Max(blindUntil, until); }
        // Stun (GDD §5.4): diam sesaat dan tidak menyerang. Knockback tetap berlaku. Dipakai Ledakan Cahaya (M3).
        public void Stun(float until) { if (StunIgnoresControlCooldown || TakeControl()) stunUntil = Mathf.Max(stunUntil, until); }
        // Sang Pemadam: stun Ledakan Cahaya selalu masuk, buta tetap dibatasi controlCooldown (spec M5a §4).
        public bool StunIgnoresControlCooldown { get; set; }
        // Musuh panggilan boss: tidak dihitung di skor run.
        public bool IsSummon { get; internal set; }

        float controlReadyAt;
        // Mini boss: stun/buta hanya kena sekali tiap controlCooldown detik; panggilan berulang selama efek berjalan ditolak.
        bool TakeControl()
        {
            if (definition.controlCooldown <= 0f) return true;
            if (Time.time < controlReadyAt) return false;
            controlReadyAt = Time.time + definition.controlCooldown;
            return true;
        }

        internal void DelayContact(float seconds) => nextContact = Time.time + seconds;

        void OnCollisionStay2D(Collision2D c)
        {
            // Musuh yang buta oleh Uap tidak menyerang (GDD §5.4).
            if (Time.time < nextContact || Time.time < blindUntil || Time.time < stunUntil) return;
            var player = c.collider.GetComponent<PlayerController>();
            if (player == null) return;
            player.TakeHit(new HitInfo(definition.contactDamage, definition.element, false, body.position));
            nextContact = Time.time + definition.contactInterval;
        }

        void Die()
        {
            Vector2 pos = body.position;
            FeedbackPlayer.Play(definition.deathProfile, pos, hitFlash);
            if (definition.deathEffect != null)
            {
                var fx = Instantiate(definition.deathEffect, pos, Quaternion.identity);
                var death = fx.GetComponent<DeathEffect>();
                if (death != null) death.Init(pos - lastHitPoint);
            }
            if (definition.remains != null) RemainsRegistry.Add(Instantiate(definition.remains, pos, Quaternion.identity));
            // Setelah reaksi pukulan terakhir (TryReact dipanggil sebelum damage), jadi benda ini tidak ikut bereaksi.
            if (definition.dropOnDeath != null) Instantiate(definition.dropOnDeath, pos, Quaternion.identity, transform.parent);
            AnyDied?.Invoke(this);

            // Tubuh bertahan sesaat supaya kedipan pukulan terakhir terlihat (spec §5.1 langkah 1), tapi sudah
            // tidak bisa disentuh atau ditembak. Waktu berskala, jadi ikut tertahan selama hit-stop.
            enabled = false;
            body.simulated = false;
            foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
            float linger = KillFlashTime;
            if (definition.deathProfile != null) linger = Mathf.Max(linger, definition.deathProfile.flashDuration);
            Destroy(gameObject, linger);
        }
    }
}

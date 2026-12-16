using System;
using System.Collections;
using UnityEngine;

namespace Runecrypt.Game
{
    // Basis serangan mini boss (spec M4c §5.5): telegraph lalu serangan, satu per satu, dengan jeda setelah selesai.
    // Stun, buta, atau mati membatalkan serangan yang sedang berjalan dan menyembunyikan telegraph-nya (§5.2).
    [RequireComponent(typeof(Enemy))]
    public abstract class BossAttack : MonoBehaviour
    {
        [SerializeField] protected float telegraph = 0.5f;
        [Tooltip("Jeda setelah serangan selesai sebelum Ready lagi.")]
        [SerializeField] protected float cooldown = 3f;
        [SerializeField] protected float damage = 1f;

        [Tooltip("Bunyi peringatan saat telegraph mulai (kosong bila otak atau RadialBurst sudah memutarnya).")]
        [SerializeField] Core.FeedbackProfile warnProfile;

        protected Enemy enemy;
        protected Rigidbody2D body;
        Coroutine running;
        bool busy; // terpisah dari handle: Run yang langsung selesai mengakhiri serangan di dalam StartCoroutine
        float readyAt;

        public bool Busy => busy;
        public float Cooldown { get => cooldown; set => cooldown = value; } // Ossuarium fase 3: jeda 2 dtk
        public event Action Finished;

        protected virtual void Awake()
        {
            enemy = GetComponent<Enemy>();
            body = GetComponent<Rigidbody2D>();
        }

        public bool Ready(float now) => !Busy && now >= readyAt;

        public void Begin(float now)
        {
            if (Busy || !enemy.enabled) return;
            busy = true;
            Warn();
            var c = StartCoroutine(Wrap());
            if (busy) running = c;
        }

        public void Cancel()
        {
            if (!Busy) return;
            if (running != null) StopCoroutine(running);
            End();
        }

        protected virtual void Update()
        {
            if (Busy && (enemy.IsStunnedOrBlind || !enemy.enabled)) Cancel();
        }

        void OnDisable() => Cancel();

        IEnumerator Wrap()
        {
            yield return Run();
            End();
        }

        void End()
        {
            running = null;
            busy = false;
            readyAt = Time.time + cooldown;
            Cleanup();
            Finished?.Invoke();
        }

        protected abstract IEnumerator Run();

        // Sembunyikan telegraph dan sisa keadaan; dipanggil saat selesai maupun dibatalkan.
        protected virtual void Cleanup() { }

        // Menunggu waktu game (WaitForSeconds tidak menunggu di test Play Mode).
        protected static IEnumerator Wait(float seconds)
        {
            float end = Time.time + seconds;
            while (Time.time < end) yield return null;
        }

        protected void Warn() => FeedbackPlayer.Play(warnProfile, transform.position);

        protected static PlayerController LivePlayer()
        {
            var p = PlayerController.Instance;
            return p != null && !p.Health.IsDead ? p : null;
        }

        protected void HitPlayer(PlayerController p) =>
            p.TakeHit(new Core.HitInfo(damage, enemy.Definition.element, false, body.position));
    }
}

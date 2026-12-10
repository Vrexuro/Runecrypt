using System;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Guci Abu (spec Isi Makam §5.3): pecah oleh pukulan, kadang melempar hati kecil (spec Pickup §5.1–5.2), utuh lagi
    // saat ruangan dimulai ulang. Musuh tidak memukul guci, jadi hadiahnya milik pemain.
    public class AshUrn : MonoBehaviour, IDamageable
    {
        [SerializeField] float maxHp = 3f;
        [SerializeField] HeartPickup heartPrefab;
        [SerializeField] float minThrow = 0.8f, maxThrow = 1.2f, wallGap = 0.3f;
        [SerializeField] SpriteRenderer body;
        [SerializeField] Sprite wholeSprite;
        [SerializeField] Sprite brokenSprite;
        [SerializeField] BoxCollider2D solid;
        [SerializeField] HitFlash hitFlash;
        [SerializeField] FeedbackProfile breakProfile;

        const int WholeOrder = 0, BrokenOrder = -8; // pecahan di bawah karakter, di atas lantai
        const float FlashTime = 0.08f;

        // Undian ke-n run ini dari stream "loot" (mengikuti seed). Bisa diganti test.
        internal Func<float> random = () => (float)Run.Random.Stream("loot").NextDouble();

        // Satu penghitung jaminan per run (spec §5.1); dibuat ulang saat Run.Random berganti.
        static HeartDropper dropper;
        static RunRandom dropperRun;

        BreakableState state;
        bool restorePending;
        int playerMask;

        public bool IsBroken => state.IsBroken;

        void Awake()
        {
            state = new BreakableState(maxHp);
            playerMask = LayerMask.GetMask("Player");
        }

        void OnEnable() => RoomEvents.Started += OnRoomStarted;
        void OnDisable() => RoomEvents.Started -= OnRoomStarted;

        void Update()
        {
            if (restorePending) TryRestore();
        }

        public void TakeHit(HitInfo hit)
        {
            if (state.IsBroken) return;
            if (!state.Hit(hit.Damage))
            {
                if (hitFlash != null) hitFlash.Flash(Color.white, 1f, FlashTime);
                return;
            }
            Vector2 pos = transform.position;
            body.sprite = brokenSprite;
            body.sortingOrder = BrokenOrder;
            solid.enabled = false;
            FeedbackPlayer.Play(breakProfile, pos);
            if (heartPrefab != null && RollHeart()) ThrowHeart(pos);
        }

        bool RollHeart()
        {
            if (dropperRun != Run.Random) { dropper = new HeartDropper(); dropperRun = Run.Random; }
            var hp = PlayerController.Instance != null ? PlayerController.Instance.Health : null;
            return hp == null ? Loot.Roll(HeartDrop.Chance(1f, 1f), random()) : dropper.Roll(hp.Current, hp.Max, random());
        }

        // Arah acak menjauhi pusat guci, diperpendek bila mengenai dinding atau penghalang (spec §5.2).
        void ThrowHeart(Vector2 pos)
        {
            float angle = random() * Mathf.PI * 2f;
            float dist = Mathf.Lerp(minThrow, maxThrow, random());
            var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            var hit = Physics2D.Raycast(pos, dir, dist + wallGap, LayerMask.GetMask("Walls", "Props", "LowCover"));
            if (hit.collider != null) dist = Mathf.Max(0f, hit.distance - wallGap);
            // Anak dari induk guci (ruangan), supaya ikut nonaktif dan tetap ada saat pemain kembali (spec §5.8).
            Instantiate(heartPrefab, pos, Quaternion.identity, transform.parent).Launch(pos, dir * dist);
        }

        void OnRoomStarted()
        {
            if (!state.IsBroken) return;
            restorePending = true;
            TryRestore();
        }

        // Guci tidak muncul di atas pemain (Review Focus 1); ditunda sampai area kosong.
        void TryRestore()
        {
            // Collider sedang nonaktif, jadi bounds-nya kosong; area dihitung dari offset dan ukuran kotak.
            Vector2 center = transform.TransformPoint(solid.offset);
            Vector2 size = Vector2.Scale(solid.size, transform.lossyScale);
            if (Physics2D.OverlapBox(center, size, 0f, playerMask) != null) return;
            restorePending = false;
            state.Reset();
            body.sprite = wholeSprite;
            body.sortingOrder = WholeOrder;
            solid.enabled = true;
        }
    }
}

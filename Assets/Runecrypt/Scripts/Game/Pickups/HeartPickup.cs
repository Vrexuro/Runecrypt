using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Hati kecil dari Guci Abu (spec Pickup §5.2): terlempar keluar, memantul sekali, lalu diambil otomatis saat
    // pemain terluka (magnet 1,5 tile, tidak menembus dinding). HP penuh: tetap di lantai tanpa batas waktu.
    // Memeriksa jarak ke pemain setiap frame (bukan trigger), jadi hati yang sedang diinjak langsung terambil
    // begitu pemain terluka (Review Focus 1).
    public class HeartPickup : MonoBehaviour
    {
        [SerializeField] float heal = 1f;
        [SerializeField] float flightSeconds = 0.35f, settleSeconds = 0.25f;
        [SerializeField] float arcHeight = 0.5f, bounceHeight = 0.12f;
        [SerializeField] float magnetRadius = 1.5f, takeRadius = 0.4f, pullSpeed = 7f;
        [SerializeField] float fullTouchRadius = 0.5f, fullNudge = 0.35f, fullCooldown = 0.6f;
        [SerializeField] Transform visual; // sprite anak yang naik-turun; akar tetap di lantai
        [SerializeField] FeedbackProfile pickupProfile;
        [SerializeField] FeedbackProfile fullProfile;

        const float PopSeconds = 0.1f, WallGap = 0.3f;
        static readonly Color FullTextColor = new Color32(0xD9, 0xD1, 0xBD, 255);

        Vector2 from, to;
        float launchedAt = float.NegativeInfinity, nextFullTouch;
        int wallMask, blockMask;
        bool taken;

        public bool Landed => Time.time >= launchedAt + flightSeconds;
        public bool Collectable => Time.time >= launchedAt + flightSeconds + settleSeconds;

        void Awake()
        {
            wallMask = LayerMask.GetMask("Walls");
            blockMask = LayerMask.GetMask("Walls", "Props", "LowCover");
        }

        // offset: arah lontaran dikali jaraknya (dipilih dan dipendekkan dari dinding oleh pelempar).
        public void Launch(Vector2 origin, Vector2 offset)
        {
            from = origin;
            to = origin + offset;
            launchedAt = Time.time;
            transform.position = from;
        }

        void Update()
        {
            float age = Time.time - launchedAt;
            if (age < flightSeconds)
            {
                float t = age / flightSeconds;
                transform.position = Vector2.Lerp(from, to, t);
                SetHeight(Mathf.Sin(t * Mathf.PI) * arcHeight);
                return;
            }
            if (age < flightSeconds + settleSeconds)
            {
                transform.position = to;
                SetHeight(Mathf.Sin((age - flightSeconds) / settleSeconds * Mathf.PI) * bounceHeight); // pantulan
                return;
            }
            SetHeight(0f);
            if (!taken) TryCollect();
        }

        // Ruangan ditinggal di tengah pop: hati yang sudah diambil tidak boleh tertinggal (coroutine Pop ikut mati).
        void OnDisable()
        {
            if (taken) Destroy(gameObject);
        }

        void TryCollect()
        {
            var player = PlayerController.Instance;
            if (player == null || player.Health.IsDead) return;
            Vector2 me = transform.position, target = player.transform.position;
            float d = Vector2.Distance(me, target);
            if (player.Health.Current >= player.Health.Max)
            {
                if (d <= fullTouchRadius && Time.time >= nextFullTouch) TouchWhileFull(me, target);
                return;
            }
            if (d <= takeRadius) { Take(player); return; }
            if (d <= magnetRadius && !Physics2D.Linecast(me, target, wallMask))
                transform.position = Vector2.MoveTowards(me, target, pullSpeed * Time.deltaTime);
        }

        // HP penuh: dorongan kecil, bunyi pelan, teks "HP penuh" (spec §5.2).
        void TouchWhileFull(Vector2 me, Vector2 player)
        {
            nextFullTouch = Time.time + fullCooldown;
            Vector2 away = me - player;
            if (away.sqrMagnitude < 1e-4f) away = Vector2.up;
            // Dipendekkan sebelum dinding atau penghalang, supaya hati tidak terdorong ke tempat yang tak terjangkau.
            var hit = Physics2D.Raycast(me, away.normalized, fullNudge + WallGap, blockMask);
            float push = hit.collider != null ? Mathf.Max(0f, hit.distance - WallGap) : fullNudge;
            transform.position = me + away.normalized * push;
            FeedbackPlayer.Play(fullProfile, me);
            FloatingLabel.Show("HP penuh", me + Vector2.up * 0.5f, FullTextColor, 8);
        }

        void Take(PlayerController player)
        {
            taken = true;
            player.Health.Heal(heal);
            PickupFx.Heart(player, transform.position, pickupProfile);
            StartCoroutine(Pop());
        }

        // Pop 1,4× ±100 ms lalu hilang; percikan hangat dari partikel profil (spec §5.5).
        System.Collections.IEnumerator Pop()
        {
            for (float t = 0f; t < PopSeconds && visual != null; t += Time.deltaTime)
            {
                visual.localScale = Vector3.one * Mathf.Lerp(1f, 1.4f, t / PopSeconds);
                yield return null;
            }
            Destroy(gameObject);
        }

        void SetHeight(float h)
        {
            if (visual != null) visual.localPosition = new Vector3(0f, h, 0f);
        }
    }
}

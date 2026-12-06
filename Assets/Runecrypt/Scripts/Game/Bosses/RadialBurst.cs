using System.Collections;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Pola tembakan mini boss berbasis data (spec M4c §5.3 Hujan Serpih, diperluas spike 3 Des 2026):
    // telegraph getar, lalu `waves` gelombang EnemyShot. Lingkaran (fanAngle 360), kipas (fanAngle < 360),
    // spiral (spin per gelombang). Bisa dibidik ke pemain dan ditembakkan dari beberapa titik (lentera Pemungut).
    public class RadialBurst : BossAttack
    {
        [SerializeField] int count = 8;
        [SerializeField] EnemyShot shotPrefab;
        [Tooltip("Getar tubuh selama telegraph (opsional).")]
        [SerializeField] Transform shakeVisual;
        [SerializeField] float shakeAmount = 0.06f;
        [Tooltip("Satu tembakan tepat ke arah pemain (bukan sudut acak).")]
        [SerializeField] bool aimAtPlayer;
        [Tooltip("Jumlah gelombang berturut-turut.")]
        [SerializeField] int waves = 1;
        [SerializeField] float waveGap = 0.35f;
        [Tooltip("360 = lingkaran penuh; kurang dari itu = kipas berpusat pada arah bidik.")]
        [SerializeField] float fanAngle = 360f;
        [Tooltip("Putaran tiap gelombang (derajat) untuk spiral; 0 = lingkaran bergeser setengah langkah.")]
        [SerializeField] float spin;
        [Tooltip("Titik tembak (kosong = tubuh). Titik dengan BreakablePart yang sudah pecah tidak menembak.")]
        [SerializeField] Transform[] origins = new Transform[0];
        [Header("Kemeriahan (spike 3 Des 2026)")]
        [Tooltip("Saat telegraph mulai: suara mengisi tenaga.")]
        [SerializeField] FeedbackProfile chargeProfile;
        [Tooltip("Tiap gelombang di tiap titik tembak: kepulan, getar kecil, suara.")]
        [SerializeField] FeedbackProfile fireProfile;
        [Tooltip("Sekali di gelombang pertama, di tubuh: gelombang kejut.")]
        [SerializeField] FeedbackProfile openProfile;
        [Tooltip("Cahaya yang membesar dan berkedip selama telegraph (inti, lentera).")]
        [SerializeField] SpriteRenderer[] chargeGlows = new SpriteRenderer[0];
        [Tooltip("Lingkaran rune di lantai yang berputar selama tembakan.")]
        [SerializeField] SpriteRenderer floorRune;
        [SerializeField] float runeSpin = 120f;

        Vector3 restPos;
        bool shaking;
        Vector3[] glowScale;

        protected override void Awake()
        {
            base.Awake();
            glowScale = new Vector3[chargeGlows.Length];
            for (int i = 0; i < chargeGlows.Length; i++)
                if (chargeGlows[i] != null) { glowScale[i] = chargeGlows[i].transform.localScale; chargeGlows[i].enabled = false; }
            if (floorRune != null) floorRune.enabled = false;
        }

        protected override void Update()
        {
            base.Update();
            if (floorRune != null && floorRune.enabled) floorRune.transform.Rotate(0f, 0f, runeSpin * Time.deltaTime);
        }

        protected override IEnumerator Run()
        {
            if (shakeVisual != null) { restPos = shakeVisual.localPosition; shaking = true; }
            FeedbackPlayer.Play(chargeProfile, body.position);
            if (floorRune != null) floorRune.enabled = true;
            float start = Time.time;
            while (Time.time < start + telegraph)
            {
                if (shakeVisual != null) shakeVisual.localPosition = restPos + (Vector3)(Random.insideUnitCircle * shakeAmount);
                Glow((Time.time - start) / Mathf.Max(0.01f, telegraph));
                yield return null;
            }
            StopTelegraph();
            if (shotPrefab == null) yield break;
            int n = Mathf.Max(1, count);
            bool ring = fanAngle >= 360f;
            float step = ring ? 360f / n : (n > 1 ? fanAngle / (n - 1) : 0f);
            float random = Random.Range(0f, 360f);
            for (int w = 0; w < Mathf.Max(1, waves); w++)
            {
                if (w > 0) yield return Wait(waveGap);
                else FeedbackPlayer.Play(openProfile, body.position);
                float turn = spin != 0f ? spin * w : (ring ? w * step * 0.5f : 0f);
                if (origins.Length == 0) Fire(body.position, step, ring, random, turn);
                else foreach (var o in origins)
                {
                    if (o == null) continue;
                    var part = o.GetComponent<BreakablePart>();
                    if (part != null && part.Broken) continue;
                    Fire(o.position, step, ring, random, turn);
                }
            }
        }

        // Arah dasar: ke pemain (dibidik) atau acak per serangan, lalu diputar `turn` (spiral/geser gelombang).
        void Fire(Vector2 from, float step, bool ring, float random, float turn)
        {
            FeedbackPlayer.Play(fireProfile, from);
            var player = LivePlayer();
            float aim = aimAtPlayer && player != null
                ? Mathf.Atan2(player.transform.position.y - from.y, player.transform.position.x - from.x) * Mathf.Rad2Deg
                : random;
            aim += turn;
            int n = Mathf.Max(1, count);
            float start = ring ? aim : aim - fanAngle * 0.5f;
            if (!ring && n == 1) start = aim;
            for (int i = 0; i < n; i++)
            {
                float a = (start + step * i) * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var shot = Instantiate(shotPrefab, from + dir * 0.5f, Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg));
                shot.gameObject.SetActive(true);
                shot.Launch(dir);
            }
        }

        // Cahaya mengisi: membesar dan makin terang, berkedip makin cepat menjelang tembakan.
        void Glow(float t)
        {
            float flicker = 0.75f + 0.25f * Mathf.Sin(Time.time * Mathf.Lerp(10f, 40f, t));
            for (int i = 0; i < chargeGlows.Length; i++)
            {
                var g = chargeGlows[i];
                if (g == null) continue;
                g.enabled = true;
                g.transform.localScale = glowScale[i] * Mathf.Lerp(0.4f, 1.4f, t);
                var c = g.color;
                g.color = new Color(c.r, c.g, c.b, Mathf.Lerp(0.2f, 1f, t) * flicker);
            }
        }

        void StopTelegraph()
        {
            if (shaking) shakeVisual.localPosition = restPos;
            shaking = false;
            foreach (var g in chargeGlows) if (g != null) g.enabled = false;
        }

        protected override void Cleanup()
        {
            StopTelegraph();
            if (floorRune != null) floorRune.enabled = false;
        }
    }
}

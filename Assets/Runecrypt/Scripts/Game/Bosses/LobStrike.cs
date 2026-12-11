using System.Collections;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Nyala Dingin (spec M4c §5.4): lingkaran telegraph di posisi pemain saat mulai, lalu ledakan radius.
    public class LobStrike : BossAttack
    {
        [SerializeField] float radius = 1.5f;
        [Tooltip("Lingkaran di sekitar boss sendiri, bukan di posisi pemain (Hantaman Besar).")]
        [SerializeField] bool aroundSelf;
        [SerializeField] GameObject telegraphPrefab;
        [SerializeField] GameObject blastPrefab;
        [Tooltip("Saat meledak: getar dan kilat (suara sudah ada di blastPrefab).")]
        [SerializeField] FeedbackProfile blastProfile;

        GameObject marker;

        protected override IEnumerator Run()
        {
            var player = LivePlayer();
            if (player == null) yield break;
            Vector2 target = aroundSelf ? (Vector2)transform.position : (Vector2)player.transform.position;
            if (telegraphPrefab != null)
            {
                marker = Instantiate(telegraphPrefab, target, Quaternion.identity);
                marker.SetActive(true);
            }
            // Penanda berdenyut makin cepat menjelang ledakan.
            Vector3 baseScale = marker != null ? marker.transform.localScale : Vector3.one;
            float start = Time.time;
            while (Time.time < start + telegraph)
            {
                float t = (Time.time - start) / Mathf.Max(0.01f, telegraph);
                if (marker != null) marker.transform.localScale = baseScale * (1f + 0.15f * Mathf.Sin(Time.time * Mathf.Lerp(8f, 30f, t)));
                yield return null;
            }
            Cleanup();
            FeedbackPlayer.Play(blastProfile, target);
            if (blastPrefab != null)
            {
                var fx = Instantiate(blastPrefab, target, Quaternion.identity);
                fx.SetActive(true);
                Destroy(fx, 1f);
            }
            player = LivePlayer();
            if (player != null && Vector2.Distance(player.transform.position, target) <= radius) HitPlayer(player);
        }

        protected override void Cleanup()
        {
            if (marker != null) Destroy(marker);
            marker = null;
        }
    }
}

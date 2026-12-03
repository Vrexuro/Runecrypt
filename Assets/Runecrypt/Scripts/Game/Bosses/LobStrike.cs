using System.Collections;
using UnityEngine;

namespace Runecrypt.Game
{
    // Nyala Dingin (spec M4c §5.4): lingkaran telegraph di posisi pemain saat mulai, lalu ledakan radius.
    public class LobStrike : BossAttack
    {
        [SerializeField] float radius = 1.5f;
        [SerializeField] GameObject telegraphPrefab;
        [SerializeField] GameObject blastPrefab;

        GameObject marker;

        protected override IEnumerator Run()
        {
            var player = LivePlayer();
            if (player == null) yield break;
            Vector2 target = player.transform.position;
            if (telegraphPrefab != null)
            {
                marker = Instantiate(telegraphPrefab, target, Quaternion.identity);
                marker.SetActive(true);
            }
            yield return Wait(telegraph);
            Cleanup();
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

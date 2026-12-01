using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // shortcut: peti tidur sementara di arena supaya Mimik bisa dicoba sebelum peti boss (M5, GDD §6.4).
    // Bangun kalau pemain mendekat dalam wakeRadius atau terkena api, lalu digantikan Mimik di posisinya.
    public class MimicSleeper : MonoBehaviour, IDamageable
    {
        [SerializeField] Enemy mimicPrefab;
        [Tooltip("Jarak pemain yang membangunkan Mimik (keputusan Claude).")]
        [SerializeField] float wakeRadius = 1.5f;

        bool woken;

        void Update()
        {
            var player = PlayerController.Instance;
            if (player == null) return;
            if (Vector2.Distance(player.transform.position, transform.position) <= wakeRadius) Wake();
        }

        public void TakeHit(HitInfo hit)
        {
            if (hit.Element == Element.Fire) Wake();
        }

        void Wake()
        {
            if (woken) return;
            woken = true;
            if (mimicPrefab != null)
            {
                var mimic = Instantiate(mimicPrefab, transform.position, Quaternion.identity);
                mimic.gameObject.SetActive(true);
            }
            Destroy(gameObject);
        }
    }
}

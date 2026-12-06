using System.Collections;
using UnityEngine;

namespace Runecrypt.Game
{
    // Memungut (spec M4c §5.4): Anglo menyala atau Bara terdekat, telegraph, lalu dipadamkan bila masih menyala.
    // Ruangan lain dinonaktifkan (RoomInstance.SetLive), jadi pencarian objek aktif = ruangan saat ini.
    // Otak yang mendekatkan Pemungut ke sasaran sebelum Begin.
    public class LightSnuffer : BossAttack
    {
        [Tooltip("Efek nyala tersedot di sasaran selama telegraph (opsional).")]
        [SerializeField] GameObject telegraphPrefab;

        GameObject marker;

        public bool HasTarget(out Vector2 at)
        {
            var t = FindTarget();
            at = t != null ? (Vector2)t.transform.position : default;
            return t != null;
        }

        Component FindTarget()
        {
            Component best = null;
            float bestD = float.MaxValue;
            Vector2 from = transform.position;
            foreach (var b in FindObjectsByType<Brazier>(FindObjectsSortMode.None))
                if (b.IsLit) Consider(b, from, ref best, ref bestD);
            foreach (var e in FindObjectsByType<EmberPatch>(FindObjectsSortMode.None))
                Consider(e, from, ref best, ref bestD);
            return best;
        }

        static void Consider(Component c, Vector2 from, ref Component best, ref float bestD)
        {
            float d = Vector2.Distance(from, c.transform.position);
            if (d < bestD) { bestD = d; best = c; }
        }

        protected override IEnumerator Run()
        {
            var target = FindTarget();
            if (target == null) yield break;
            if (telegraphPrefab != null)
            {
                marker = Instantiate(telegraphPrefab, target.transform.position, Quaternion.identity);
                marker.SetActive(true);
            }
            yield return Wait(telegraph);
            // Sasaran bisa hilang (Bara habis) atau padam lalu dinyalakan lagi di tengah jalan.
            if (target is Brazier b && b != null && b.IsLit) b.Extinguish();
            else if (target is EmberPatch e && e != null) e.Snuff();
        }

        protected override void Cleanup()
        {
            if (marker != null) Destroy(marker);
            marker = null;
        }
    }
}

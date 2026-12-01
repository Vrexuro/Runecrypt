using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Kilatan garis lurus Jubah Guntur (GDD §6.1). Telegraph dan kilatan berhenti di dinding dan props.
    // Hanya melukai pemain; musuh lain di jalurnya diabaikan. Angka keputusan Claude, disetel saat playtest.
    public class LightningBolt : MonoBehaviour
    {
        [SerializeField] float length = 8f, width = 0.5f, damage = 1f;
        [Tooltip("Garis tipis selama telegraph. Unlit, sorting order 9 (keterbacaan M2.6).")]
        [SerializeField] SpriteRenderer telegraphLine;
        [Tooltip("Garis kilatan selama fase Strike.")]
        [SerializeField] SpriteRenderer boltLine;
        [SerializeField] float telegraphThickness = 0.12f;

        int blockMask;

        internal bool TelegraphShown => telegraphLine != null && telegraphLine.enabled;

        void Awake()
        {
            blockMask = LayerMask.GetMask("Walls", "Props");
            // Garis lepas dari badan Jubah supaya tidak ikut terbalik saat sprite berbalik arah.
            Detach(telegraphLine);
            Detach(boltLine);
            Hide();
        }

        void OnDestroy()
        {
            if (telegraphLine != null) Destroy(telegraphLine.gameObject);
            if (boltLine != null) Destroy(boltLine.gameObject);
        }

        public void ShowTelegraph(Vector2 from, Vector2 dir)
        {
            Place(telegraphLine, from, dir, Reach(from, dir), telegraphThickness);
            if (boltLine != null) boltLine.enabled = false;
        }

        public void Fire(Vector2 from, Vector2 dir)
        {
            float reach = Reach(from, dir);
            if (telegraphLine != null) telegraphLine.enabled = false;
            Place(boltLine, from, dir, reach, width);
            foreach (var hit in Physics2D.CircleCastAll(from, width * 0.5f, dir, reach))
            {
                var player = hit.collider.GetComponentInParent<PlayerController>();
                if (player == null) continue;
                player.TakeHit(new HitInfo(damage, Element.Lightning, false, from));
                break;
            }
        }

        public void Hide()
        {
            if (telegraphLine != null) telegraphLine.enabled = false;
            if (boltLine != null) boltLine.enabled = false;
        }

        float Reach(Vector2 from, Vector2 dir)
        {
            var hit = Physics2D.Raycast(from, dir, length, blockMask);
            return hit.collider != null ? hit.distance : length;
        }

        static void Detach(SpriteRenderer r)
        {
            if (r != null) r.transform.SetParent(null, true);
        }

        static void Place(SpriteRenderer r, Vector2 from, Vector2 dir, float reach, float thickness)
        {
            if (r == null) return;
            var t = r.transform;
            t.position = from + dir * (reach * 0.5f);
            t.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
            t.localScale = new Vector3(reach, thickness, 1f); // sprite garis 1x1 unit
            r.enabled = true;
        }
    }
}

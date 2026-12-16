using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Mimik (GDD §6.1): tanda pendaratan, lompat ke tanda 3 kali, lalu diam 1,2 dtk. Stun, buta, atau mati:
    // siklus mulai dari awal dan tanda disembunyikan. Angka selain 3 lompatan dan 1,2 dtk keputusan Claude.
    [RequireComponent(typeof(Enemy))]
    public class HopBrain : MonoBehaviour, IEnemyBrain
    {
        [SerializeField] float mark = 0.4f, jump = 0.35f, rest = 1.2f, maxDistance = 3f;
        [SerializeField] int hops = 3;
        [Tooltip("Tanda pendaratan. Unlit, sorting order 9 (keterbacaan M2.6). Dilepas dari badan saat Awake.")]
        [SerializeField] SpriteRenderer marker;
        [SerializeField] FeedbackProfile markProfile, landProfile; // M5c-1

        Enemy enemy;
        HopCycle cycle;
        HopPhase heard = HopPhase.Rest;
        const float WakeGrace = 1f;
        bool slept;

        internal HopPhase Phase => cycle.Phase;
        internal bool MarkerShown => marker != null && marker.enabled;

        void Awake()
        {
            enemy = GetComponent<Enemy>();
            cycle = new HopCycle(mark, jump, rest, hops, maxDistance);
            cycle.Reset(Time.time);
            if (marker != null)
            {
                marker.transform.SetParent(null, true);
                marker.enabled = false;
            }
        }

        // Ruangan tidur dan bangun lewat SetActive: serangan mulai lagi dari tandanya, dan pemain yang baru masuk
        // (mungkin tepat di atas Mimik, layar masih memudar) tidak langsung terluka.
        void OnDisable()
        {
            SetMarker(false);
            slept = true;
        }

        void OnEnable()
        {
            if (!slept) return;
            slept = false;
            cycle.Reset(Time.time);
            heard = HopPhase.Rest;
            enemy.DelayContact(WakeGrace);
        }

        void OnDestroy()
        {
            if (marker != null) Destroy(marker.gameObject);
        }

        void Update()
        {
            if (!enemy.enabled || enemy.IsStunnedOrBlind)
            {
                cycle.Reset(Time.time);
                SetMarker(false);
                heard = HopPhase.Rest; // lompatan yang terputus tidak berbunyi mendarat
                return;
            }
            if (cycle.HasTarget && cycle.Phase != heard)
            {
                if (heard == HopPhase.Jump) FeedbackPlayer.Play(landProfile, transform.position);
                heard = cycle.Phase;
                if (heard == HopPhase.Mark) FeedbackPlayer.Play(markProfile, cycle.LockedTarget);
            }
            bool show = cycle.Phase != HopPhase.Rest && cycle.HasTarget;
            if (show && marker != null) marker.transform.position = cycle.LockedTarget;
            SetMarker(show);
        }

        public Vector2 Steer(in EnemyContext c)
        {
            if (!c.PlayerAlive) return Vector2.zero;
            return cycle.Tick(c.Now, c.Position, c.Position + c.ToPlayer, enemy.Definition.moveSpeed);
        }

        void SetMarker(bool shown)
        {
            if (marker != null && marker.enabled != shown) marker.enabled = shown;
        }
    }
}

using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Petak api jejak dash Sayap Jelaga (spec M4b-2a §5): 2 detik, 2 damage api per 0,5 detik ke musuh dalam
    // radius 0,5 tile, dan memberi Terbakar mengikuti stat pemain. Tidak melukai pemain.
    public class FirePatch : MonoBehaviour
    {
        [SerializeField] float lifetime = 2f, interval = 0.5f, damage = 2f, radius = 0.5f;
        const float BaseBurnDuration = 2f, BaseBurnPerTick = 1f; // sama dengan Fireball.Defaults

        internal int Hits { get; private set; }
        // Salinan Enemy.Active: satu pukulan (reaksi, mini boss runtuh) bisa menghapus beberapa musuh sekaligus.
        static readonly List<Enemy> snapshot = new List<Enemy>();
        float endTime, nextTick;

        void OnEnable()
        {
            endTime = Time.time + lifetime;
            nextTick = Time.time;
        }

        void Update()
        {
            float now = Time.time;
            while (nextTick <= now && nextTick < endTime)
            {
                Tick();
                nextTick += interval;
            }
            if (now >= endTime) Destroy(gameObject);
        }

        void Tick()
        {
            Vector2 pos = transform.position;
            var stats = PlayerController.Instance != null ? PlayerController.Instance.Stats : null;
            float burnDuration = stats != null ? stats.Get(Stat.BurnDuration, BaseBurnDuration) : BaseBurnDuration;
            float burnPerTick = stats != null ? stats.Get(Stat.BurnDamage, BaseBurnPerTick) : BaseBurnPerTick;
            // Musuh dianggap berjari-jari 0,4 tile, seperti Tengkorak Pijar.
            float reachSq = (radius + 0.4f) * (radius + 0.4f);
            snapshot.Clear();
            snapshot.AddRange(Enemy.Active);
            foreach (var e in snapshot)
            {
                if (e == null || e.CurrentHp <= 0f || ((Vector2)e.transform.position - pos).sqrMagnitude > reachSq) continue;
                Hits++;
                e.TakeHit(new HitInfo(damage, Element.Fire, true, pos, burnDuration, burnPerTick));
            }
        }
    }
}

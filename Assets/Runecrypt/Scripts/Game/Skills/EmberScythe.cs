using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Sabit Bara (spec §5.3): tebasan setengah lingkaran radius 1,8, damage 7, menghancurkan serpih es musuh
    // di dalam tebasan. Knockback memakai knockback standar Enemy. Angka keputusan Claude.
    public class EmberScythe : SkillEffect
    {
        [SerializeField] float radius = 1.8f, arc = 180f, damage = 7f;
        [SerializeField] float lifetime = 0.4f;
        [SerializeField] FeedbackProfile castProfile;

        public override void Begin(in SkillCast c)
        {
            transform.position = c.Origin;
            transform.right = c.Aim;
            FeedbackPlayer.Play(castProfile, c.Origin);
            foreach (var col in SkillHits.Strike(c, radius, arc, damage))
            {
                var shard = col.GetComponent<EnemyShot>();
                if (shard != null) shard.Shatter();
            }
            Destroy(gameObject, lifetime);
        }
    }
}

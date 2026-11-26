using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Semburan Api (spec §5.3): kerucut 60 derajat sejauh 3 tile, damage 5 ke setiap sasaran. Angka keputusan Claude.
    public class FlameSpray : SkillEffect
    {
        [SerializeField] float range = 3f, angle = 60f, damage = 5f;
        [SerializeField] float lifetime = 0.4f; // efek visual <= 0,4 dtk (spec M2.6 §5.4)
        [SerializeField] FeedbackProfile castProfile;

        public override void Begin(in SkillCast c)
        {
            transform.position = c.Origin;
            transform.right = c.Aim; // visual kerucut menghadap bidikan
            FeedbackPlayer.Play(castProfile, c.Origin);
            SkillHits.Strike(c, range, angle, damage);
            Destroy(gameObject, lifetime);
        }
    }
}

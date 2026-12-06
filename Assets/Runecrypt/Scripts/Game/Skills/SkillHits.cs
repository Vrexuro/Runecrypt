using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Pukulan area berbentuk busur untuk skill (pola BlazeRing): setiap IDamageable sekali, pemain tidak pernah.
    public static class SkillHits
    {
        static readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();

        public static bool InArc(Vector2 origin, Vector2 aim, Vector2 point, float arcDegrees)
        {
            Vector2 to = point - origin;
            return to.sqrMagnitude < 1e-6f || Vector2.Angle(aim, to) <= arcDegrees * 0.5f;
        }

        // Mengembalikan semua collider di dalam busur, supaya skill bisa menangani hal lain (serpih es).
        public static List<Collider2D> Strike(in SkillCast c, float radius, float arcDegrees, float damage)
        {
            var inArc = new List<Collider2D>();
            struck.Clear();
            foreach (var col in Physics2D.OverlapCircleAll(c.Origin, radius))
            {
                if (!InArc(c.Origin, c.Aim, col.bounds.center, arcDegrees)) continue;
                inArc.Add(col);
                var target = col.GetComponentInParent<IDamageable>();
                if (target == null || target is PlayerController || !struck.Add(target)) continue;
                target.TakeHit(new HitInfo(damage, Element.Fire, true, c.Origin, c.BurnDuration, c.BurnDamagePerTick));
            }
            return inArc;
        }
    }
}

using UnityEngine;

namespace Runecrypt.Core
{
    // Bintang Runtuh (spec Efek Skill §5.4): titik sasaran dijepit ke jarak [min, max] dari origin.
    // Target tepat di origin memakai fallbackDir (arah bidik).
    public static class TargetPoint
    {
        public static Vector2 Clamp(Vector2 origin, Vector2 target, Vector2 fallbackDir, float min, float max)
        {
            Vector2 to = target - origin;
            float d = to.magnitude;
            Vector2 dir = d > 1e-5f ? to / d : (fallbackDir.sqrMagnitude > 0f ? fallbackDir.normalized : Vector2.right);
            return origin + dir * Mathf.Clamp(d, min, max);
        }
    }
}

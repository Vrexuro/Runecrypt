using UnityEngine;

namespace Runecrypt.Core
{
    // GDD §5.5: Tersingkap (+damage di terang) dan gelap menguatkan musuh (+kecepatan).
    [CreateAssetMenu(menuName = "Runecrypt/Light Rules")]
    public class LightRules : ScriptableObject
    {
        public float exposedDamageBonus = 0.25f;
        public float darkSpeedBonus = 0.2f;

        // extraBonus: tambahan dari upgrade Exposing Light (Stat.ExposedDamage pemain, spec M4b-1 §5.5).
        public float ApplyDamage(float baseDamage, bool lit, float extraBonus = 0f) =>
            lit ? baseDamage * (1f + exposedDamageBonus + extraBonus) : baseDamage;
        public float SpeedMultiplier(bool lit) => lit ? 1f : 1f + darkSpeedBonus;
    }
}

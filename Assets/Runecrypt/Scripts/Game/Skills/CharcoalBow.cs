using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Busur Arang (spec §5.3): ditahan maks. 1 dtk (gerak 50%), dilepas menembakkan anak panah yang menembus
    // semua musuh: damage 4 sampai 12, kecepatan 14, jarak 12. Anak panah memakai Fireball (cahaya 1,5 di prefab),
    // yang sudah memadamkan cahayanya sendiri sebelum mengenai sasaran. Angka keputusan Claude.
    public class CharcoalBow : SkillEffect
    {
        [SerializeField] Fireball arrowPrefab;
        [SerializeField] float fullCharge = 1f, minDamage = 4f, maxDamage = 12f;
        [SerializeField] float speed = 14f, range = 12f, moveWhileCharging = 0.5f;
        [SerializeField] FeedbackProfile releaseProfile;

        public override bool IsHeld => true;
        public override float MoveMultiplier => moveWhileCharging;

        public override void Begin(in SkillCast c) => transform.position = c.Origin;

        public override void Release(in SkillCast c)
        {
            if (arrowPrefab != null)
            {
                Vector2 dir = c.Aim.sqrMagnitude > 0f ? c.Aim.normalized : Vector2.right;
                var arrow = Instantiate(arrowPrefab, c.Origin + dir * 0.5f, Quaternion.FromToRotation(Vector3.right, dir));
                arrow.gameObject.SetActive(true);
                arrow.Launch(dir, new ShotStats
                {
                    Damage = ChargeShot.Damage(c.HeldSeconds, minDamage, maxDamage, fullCharge),
                    Speed = speed, Range = range, Size = 1f, LightScale = 1f, Count = 1, Pierce = 999,
                    BurnDuration = c.BurnDuration, BurnDamagePerTick = c.BurnDamagePerTick,
                });
                FeedbackPlayer.Play(releaseProfile, c.Origin);
            }
            Destroy(gameObject);
        }
    }
}

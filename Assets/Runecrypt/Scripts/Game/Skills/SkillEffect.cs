using UnityEngine;

namespace Runecrypt.Game
{
    // Data satu pemakaian skill (spec Skill Senjata §6). M3s2: Target = titik bidik di dunia (spec Efek Skill §5.3).
    public struct SkillCast
    {
        public PlayerController Caster;
        public Vector2 Origin, Aim, Target;
        public float BurnDuration, BurnDamagePerTick, HeldSeconds;
    }

    // Perilaku satu skill senjata, dipasang di prefab efek. Skill baru = turunan baru + data, tanpa mengubah pemain.
    public abstract class SkillEffect : MonoBehaviour
    {
        public virtual bool IsHeld => false;
        public virtual float MoveMultiplier => 1f; // dibaca selama efek ditahan
        // Jeda dari tombol ditekan sampai damage pertama; tiap efek menunda sendiri (spec Efek Skill §5.3).
        public virtual float CastDelay => 0f;
        public abstract void Begin(in SkillCast c);
        // Dipanggil tiap frame selama skill IsHeld ditahan, dengan Aim dan HeldSeconds terbaru.
        public virtual void Hold(in SkillCast c) { }
        public virtual void Release(in SkillCast c) { }
        public virtual void Cancel() { Destroy(gameObject); }

        // Pemain uji tidak punya PlayerPose; efek tetap jalan tanpa pose.
        protected static PlayerPose PoseOf(in SkillCast c) => c.Caster != null ? c.Caster.Pose : null;
    }
}

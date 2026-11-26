using UnityEngine;

namespace Runecrypt.Game
{
    // Data satu pemakaian skill (spec Skill Senjata §6).
    public struct SkillCast
    {
        public PlayerController Caster;
        public Vector2 Origin, Aim;
        public float BurnDuration, BurnDamagePerTick, HeldSeconds;
    }

    // Perilaku satu skill senjata, dipasang di prefab efek. Skill baru = turunan baru + data, tanpa mengubah pemain.
    public abstract class SkillEffect : MonoBehaviour
    {
        public virtual bool IsHeld => false;
        public virtual float MoveMultiplier => 1f; // dibaca selama efek ditahan
        public abstract void Begin(in SkillCast c);
        public virtual void Release(in SkillCast c) { }
        public virtual void Cancel() { Destroy(gameObject); }
    }
}

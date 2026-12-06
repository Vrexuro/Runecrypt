using UnityEngine;

namespace Runecrypt.Core
{
    public enum Rarity { Common, Rare, Epic }

    // Skill senjata (M3s, spec 2026-11-26-skill-senjata §5): data saja; perilakunya di prefab efek (SkillEffect).
    [CreateAssetMenu(menuName = "Runecrypt/Skill")]
    public class SkillDefinition : ScriptableObject
    {
        public string displayName;
        [TextArea] public string description;
        public Sprite icon;
        public Rarity rarity;
        public float cooldown = 5f;
        [Tooltip("Prefab dengan komponen SkillEffect.")]
        public GameObject effectPrefab;
    }
}

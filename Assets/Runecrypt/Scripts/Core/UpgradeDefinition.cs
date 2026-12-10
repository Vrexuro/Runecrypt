using UnityEngine;

namespace Runecrypt.Core
{
    public enum UpgradePath { Fire, Light }

    // Upgrade level-up bertingkat (spec M4b-1 §5.5): mods ditambahkan sekali setiap tingkat diambil.
    [CreateAssetMenu(menuName = "Runecrypt/Upgrade")]
    public class UpgradeDefinition : ModifierDefinition
    {
        public UpgradePath path;
        public int maxTier = 3;
    }
}

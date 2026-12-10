using UnityEngine;

namespace Runecrypt.Core
{
    public enum RelicRarity { Common, Rare }

    [CreateAssetMenu(menuName = "Runecrypt/Relic")]
    public class RelicDefinition : ModifierDefinition
    {
        public RelicRarity rarity; // M4b-2a: bobot undian Biasa : Langka = 3 : 1
        public GameObject behaviour; // M4b-2a: prefab perilaku, dipasang sebagai anak pemain saat relic diambil
    }
}

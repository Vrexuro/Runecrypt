using UnityEngine;

namespace Runecrypt.Core
{
    // Kutukan sebagai data (spec M5b §5). MVP: Kutukan Redup, cahaya pemain ×0,8 sampai akhir run.
    [CreateAssetMenu(menuName = "Runecrypt/Curse")]
    public class CurseDefinition : ScriptableObject
    {
        public string displayName;
        public Sprite icon;
        public float lightFactor = 0.8f;
    }
}

using UnityEngine;

namespace Runecrypt.Core
{
    // Satu layout ruangan sebagai data (spec M4a §5 pendekatan B): peta teks, tingkat, dan jenis ruangan.
    // Menambah ruangan baru = file teks baru + aset ini, tanpa kode baru.
    [CreateAssetMenu(menuName = "Runecrypt/Room Layout")]
    public class RoomLayoutDefinition : ScriptableObject
    {
        public TextAsset map;
        public RoomTier tier;
        public RoomKind kind = RoomKind.Enemy;
        public string displayName;

        RoomMap parsed;
        public RoomMap Map => parsed ??= RoomMap.Parse(map.text);
    }
}

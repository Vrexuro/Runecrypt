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
        public string displayName;   // kunci internal (nama file), juga dipakai test dan log
        public string title;         // nama tampil bahasa Inggris, mis. "Gallery of Graves" (spec HUD Inggris §9)

        // Jenis dari nama file peta: khusus_awal/harta/boss, arena_* (ruang mini boss), selebihnya ruang musuh.
        public static RoomKind KindFromName(string name) =>
            name == "khusus_awal" ? RoomKind.Start : name == "khusus_harta" ? RoomKind.Treasure
            : name == "khusus_boss" ? RoomKind.Boss : name == "khusus_terdalam" ? RoomKind.Deepest : name.StartsWith("arena_") ? RoomKind.Arena : RoomKind.Enemy;

        RoomMap parsed;
        public RoomMap Map => parsed ??= RoomMap.Parse(map.text);
    }
}

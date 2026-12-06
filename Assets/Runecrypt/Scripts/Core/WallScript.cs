using UnityEngine;

namespace Runecrypt.Core
{
    // Naskah tulisan dinding sang guru untuk satu lantai (spec Ruangan Terang §5.6). Ruang musuh bersih ke-n
    // memperlihatkan baris ke-n; mengganti atau menambah baris cukup mengubah aset ini.
    [CreateAssetMenu(menuName = "Runecrypt/Wall Script")]
    public class WallScript : ScriptableObject
    {
        [TextArea] public string[] lines = new string[0];

        public string Line(int clearedCount) =>
            lines != null && clearedCount >= 1 && clearedCount <= lines.Length ? lines[clearedCount - 1] : null;
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Runecrypt.Core
{
    // Obor dinding ruang musuh (spec Ruangan Terang §5.2): maksimal 4 di tembok atas, hanya di atas lantai,
    // menjauhi celah pintu atas. Tembok yang menjorok menggeser obor ke sel layak terdekat (kiri dulu bila seri).
    public static class TorchSlots
    {
        static readonly int[] Preferred = { 4, 9, 20, 25 };
        const int MaxShift = 3, DoorGapMin = 13, DoorGapMax = 16;

        public static IReadOnlyList<Vector2Int> Pick(RoomMap map)
        {
            int top = RoomMap.Height - 1;
            var picked = new List<Vector2Int>();
            foreach (int want in Preferred)
                for (int d = 0; d <= MaxShift; d++)
                {
                    int x = Usable(map, want - d, top, picked) ? want - d : Usable(map, want + d, top, picked) ? want + d : -1;
                    if (x < 0) continue;
                    picked.Add(new Vector2Int(x, top));
                    break;
                }
            return picked;
        }

        static bool Usable(RoomMap map, int x, int top, List<Vector2Int> picked)
        {
            if (x < 1 || x > RoomMap.Width - 2 || (x >= DoorGapMin && x <= DoorGapMax)) return false;
            if (picked.Contains(new Vector2Int(x, top)) || map[x, top] != RoomCell.Wall) return false;
            var below = map[x, top - 1];
            return below != RoomCell.Wall && below != RoomCell.Pillar;
        }
    }
}

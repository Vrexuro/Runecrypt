using UnityEngine;

namespace Runecrypt.Core
{
    // Titik muncul mini boss (spec M4c §5.1): titik spawn terjauh dari pemain yang sekitarnya lapang,
    // supaya tubuh besar dan serudukannya tidak tersangkut pilar. Tanpa yang lapang: titik spawn terjauh.
    public static class MiniBossSpawn
    {
        public static Vector2Int Pick(RoomMap map, Vector2 playerCell, int clearance = 1)
        {
            Vector2Int best = default, bestClear = default;
            float far = -1f, farClear = -1f;
            foreach (var s in map.Spawns)
            {
                float d = Vector2.Distance(s, playerCell);
                if (d > far) { far = d; best = s; }
                if (d > farClear && IsClear(map, s, clearance)) { farClear = d; bestClear = s; }
            }
            return farClear >= 0f ? bestClear : best;
        }

        // Peti mini boss (spec 2026-12-16): titik lapang yang paling jauh dari pemain dan dari tempat mini boss tumbang,
        // karena hati penuh jatuh di sana dan peti padat akan menutupinya.
        public static Vector2Int PickChest(RoomMap map, Vector2 playerCell, Vector2 bossCell)
        {
            Vector2Int best = default;
            float far = -1f;
            foreach (var s in map.Spawns)
            {
                float d = Mathf.Min(Vector2.Distance(s, playerCell), Vector2.Distance(s, bossCell));
                if (d > far && IsClear(map, s, 1)) { far = d; best = s; }
            }
            return far >= 0f ? best : Pick(map, playerCell);
        }

        public static bool IsClear(RoomMap map, Vector2Int cell, int clearance)
        {
            for (int dy = -clearance; dy <= clearance; dy++)
                for (int dx = -clearance; dx <= clearance; dx++)
                {
                    int x = cell.x + dx, y = cell.y + dy;
                    if (!RoomMap.InBounds(x, y) || !map.IsWalkable(x, y)) return false;
                }
            return true;
        }
    }
}

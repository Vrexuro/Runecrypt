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

        // Peti mini boss (spec 2026-12-16): petak lapang terdekat dari pemain supaya terlihat di layar, tetapi minimal
        // 3 petak dari pemain dan dari tempat mini boss tumbang (hati penuh jatuh di sana), dan 4 petak dari pintu.
        public static Vector2Int PickChest(RoomMap map, Vector2 playerCell, Vector2 bossCell)
        {
            var doors = new System.Collections.Generic.List<Vector2Int>();
            foreach (DoorSide side in System.Enum.GetValues(typeof(DoorSide))) doors.AddRange(map.DoorCells(side));
            Vector2Int best = default;
            float near = float.MaxValue;
            for (int y = 3; y < RoomMap.Height - 1; y++) // hadiah jatuh 1,3 petak di depan peti, jadi baris 1-2 terlalu dekat tembok
                for (int x = 1; x < RoomMap.Width - 1; x++)
                {
                    var c = new Vector2Int(x, y);
                    Vector2 off = c - playerCell;
                    float d = new Vector2(off.x, off.y * 1.8f).magnitude; // layar 16:9: jarak tegak lebih cepat keluar layar
                    if (off.magnitude < 3f || d >= near || Vector2.Distance(c, bossCell) < 3f || !IsClear(map, c, 1)) continue;
                    if (doors.Exists(door => Vector2.Distance(c, door) < 4f)) continue;
                    near = d;
                    best = c;
                }
            return near < float.MaxValue ? best : Pick(map, playerCell);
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

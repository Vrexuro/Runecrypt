using UnityEngine;

namespace Runecrypt.Core
{
    public static class MapMath
    {
        // Posisi titik pemain di dalam kotak peta (dari pojok kiri bawah kotak, di dalam bingkai 1 px), piksel utuh.
        public static Vector2Int InCell(Vector2 world, Rect room, Vector2Int cell, Vector2Int dot)
        {
            float tx = Mathf.Clamp01((world.x - room.xMin) / room.width);
            float ty = Mathf.Clamp01((world.y - room.yMin) / room.height);
            return new Vector2Int(1 + Mathf.RoundToInt(tx * (cell.x - 2 - dot.x)), 1 + Mathf.RoundToInt(ty * (cell.y - 2 - dot.y)));
        }
    }
}

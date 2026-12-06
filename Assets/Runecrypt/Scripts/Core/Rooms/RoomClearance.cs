using System.Collections.Generic;
using UnityEngine;

namespace Runecrypt.Core
{
    // Celah antar objek (spec arena mini boss 2026-12-06): penghalang yang bersentuhan 8 arah satu gugus,
    // tembok dan pintu satu cincin; celah = jarak Chebyshev antar sel dua gugus dikurangi 1.
    public static class RoomClearance
    {
        public const int Required = 3;

        static bool Blocks(RoomCell c) => c != RoomCell.Floor && c != RoomCell.Spawn && c != RoomCell.FrostPuddle;

        public static int MinGap(RoomMap map)
        {
            var group = new int[RoomMap.Width, RoomMap.Height];
            var cells = new List<(Vector2Int p, int g)>();
            int groups = 0;
            for (int y = 0; y < RoomMap.Height; y++)
                for (int x = 0; x < RoomMap.Width; x++)
                {
                    if (!Blocks(map[x, y]) || group[x, y] != 0) continue;
                    groups++;
                    var stack = new Stack<Vector2Int>();
                    stack.Push(new Vector2Int(x, y));
                    group[x, y] = groups;
                    while (stack.Count > 0)
                    {
                        var c = stack.Pop();
                        cells.Add((c, groups));
                        for (int dy = -1; dy <= 1; dy++)
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int nx = c.x + dx, ny = c.y + dy;
                                if (RoomMap.InBounds(nx, ny) && group[nx, ny] == 0 && Blocks(map[nx, ny]))
                                {
                                    group[nx, ny] = groups;
                                    stack.Push(new Vector2Int(nx, ny));
                                }
                            }
                    }
                }

            int best = int.MaxValue;
            for (int i = 0; i < cells.Count; i++)
                for (int j = i + 1; j < cells.Count; j++)
                {
                    if (cells[i].g == cells[j].g) continue;
                    var d = cells[i].p - cells[j].p;
                    best = Mathf.Min(best, Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y)) - 1);
                }
            return best;
        }
    }
}

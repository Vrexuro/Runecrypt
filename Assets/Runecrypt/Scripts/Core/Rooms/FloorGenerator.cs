using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Runecrypt.Core
{
    // Generator lantai ala Isaac (spec M4a §6.2; laporan riset bagian Generator): tumbuh melebar dari ruang awal,
    // tetangga dilewati kalau sudah punya > 1 tetangga terisi (hasilnya pohon dengan banyak ujung buntu),
    // lalu validasi dan ulangi. Semua undian dari rng yang diberikan (stream seed `floor`).
    public static class FloorGenerator
    {
        static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        public static FloorLayout Generate(System.Random rng, FloorSpec spec)
        {
            for (int attempt = 0; attempt < spec.maxAttempts; attempt++)
            {
                int treasures = rng.NextDouble() < spec.secondTreasureChance ? 2 : 1;
                int target = 1 + spec.enemyRooms + treasures + 1;
                var cells = Grow(rng, spec.gridSize, target);
                if (cells == null) continue;
                var layout = Assign(cells, treasures, spec.minBossDistance, rng, false);
                if (layout != null) return layout;
            }
            return Fallback();
        }

        static List<Vector2Int> Grow(System.Random rng, int size, int target)
        {
            var start = new Vector2Int(size / 2, size / 2);
            var filled = new HashSet<Vector2Int> { start };
            var order = new List<Vector2Int> { start };
            var q = new Queue<Vector2Int>();
            q.Enqueue(start);
            while (q.Count > 0 && order.Count < target)
            {
                var c = q.Dequeue();
                foreach (var d in Dirs.OrderBy(_ => rng.Next()))
                {
                    var n = c + d;
                    if (order.Count >= target) break;
                    if (n.x < 0 || n.y < 0 || n.x >= size || n.y >= size || filled.Contains(n)) continue;
                    if (Dirs.Count(e => filled.Contains(n + e)) > 1) continue;
                    if (rng.NextDouble() < 0.5) continue;
                    filled.Add(n);
                    order.Add(n);
                    q.Enqueue(n);
                }
            }
            return order.Count == target ? order : null;
        }

        // cells[0] = ruang awal. Mengembalikan null kalau ujung buntu kurang atau boss terlalu dekat.
        static FloorLayout Assign(List<Vector2Int> cells, int treasures, int minBossDistance, System.Random rng, bool fallback)
        {
            var rooms = cells.Select((c, i) => new FloorRoom(c, i == 0 ? RoomKind.Start : RoomKind.Enemy)).ToList();
            var layout = new FloorLayout(rooms, fallback);
            var deadEnds = rooms.Skip(1).Where(r => layout.Exits(r).Count() == 1).OrderBy(r => r.Distance).ToList();
            if (deadEnds.Count < 1 + treasures) return null;
            int far = deadEnds.Max(r => r.Distance);
            if (far < minBossDistance) return null;
            var boss = deadEnds.First(r => r.Distance == far);
            boss.Kind = RoomKind.Boss;
            var rest = deadEnds.Where(r => r != boss).ToList();
            for (int i = 0; i < treasures; i++)
            {
                int k = rng.Next(rest.Count);
                rest[k].Kind = RoomKind.Treasure;
                rest.RemoveAt(k);
            }
            return layout;
        }

        // Lantai cadangan buatan tangan (grid 7x7): salib dengan empat lengan sepanjang 3, 13 ruangan.
        static FloorLayout Fallback()
        {
            var cells = new List<Vector2Int> { new Vector2Int(3, 3) };
            foreach (var d in Dirs)
                for (int i = 1; i <= 3; i++) cells.Add(new Vector2Int(3, 3) + d * i);
            return Assign(cells, 1, 3, new System.Random(0), true);
        }
    }
}

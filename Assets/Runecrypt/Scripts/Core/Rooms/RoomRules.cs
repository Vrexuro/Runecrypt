using System.Collections.Generic;
using UnityEngine;

namespace Runecrypt.Core
{
    // Aturan tata letak yang bisa diperiksa otomatis (spec M4a §6.3; laporan riset aturan 1–5 dan 8).
    // Angka awal, disetel saat playtest.
    public static class RoomRules
    {
        public const float DoorZoneRadius = 3.5f;
        public const float SpawnFromDoor = 6f;
        public const int MinSpawns = 6, MaxSpawns = 10;
        public const float MinBlocked = 0.08f, MaxBlocked = 0.15f;
        const int PlayArea = (RoomMap.Width - 2) * (RoomMap.Height - 2);

        static readonly DoorSide[] Sides = { DoorSide.Up, DoorSide.Down, DoorSide.Left, DoorSide.Right };

        public static List<string> Validate(RoomMap map, bool requireSpawns)
        {
            var errors = new List<string>();
            CheckBorder(map, errors);
            var shape = ShapeWalls(map);
            CheckDoorZones(map, shape, errors);
            CheckReachable(map, errors);
            if (requireSpawns) CheckSpawnsAndCover(map, shape, errors);
            return errors;
        }

        static bool IsBorder(int x, int y) => x == 0 || y == 0 || x == RoomMap.Width - 1 || y == RoomMap.Height - 1;

        static bool IsSlot(int x, int y)
        {
            foreach (var s in Sides)
                foreach (var c in RoomMap.SlotCells(s))
                    if (c.x == x && c.y == y) return true;
            return false;
        }

        static void CheckBorder(RoomMap map, List<string> errors)
        {
            for (int y = 0; y < RoomMap.Height; y++)
                for (int x = 0; x < RoomMap.Width; x++)
                {
                    if (IsSlot(x, y))
                    {
                        if (map[x, y] != RoomCell.Door) errors.Add($"slot pintu ({x},{y}) harus D");
                    }
                    else if (IsBorder(x, y) && map[x, y] != RoomCell.Wall) errors.Add($"tepi ({x},{y}) harus tembok");
                    else if (!IsBorder(x, y) && map[x, y] == RoomCell.Door) errors.Add($"D di luar slot pintu ({x},{y})");
                }
        }

        // Tembok dalam yang tersambung ke tembok tepi adalah bentuk ruangan (pengisi sudut), bukan penghalang.
        public static bool[,] ShapeWalls(RoomMap map)
        {
            var shape = new bool[RoomMap.Width, RoomMap.Height];
            var q = new Queue<Vector2Int>();
            for (int y = 0; y < RoomMap.Height; y++)
                for (int x = 0; x < RoomMap.Width; x++)
                    if (IsBorder(x, y) && map[x, y] == RoomCell.Wall) { shape[x, y] = true; q.Enqueue(new Vector2Int(x, y)); }
            while (q.Count > 0)
            {
                var p = q.Dequeue();
                foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    var n = p + d;
                    if (!RoomMap.InBounds(n.x, n.y) || shape[n.x, n.y] || map[n.x, n.y] != RoomCell.Wall) continue;
                    shape[n.x, n.y] = true;
                    q.Enqueue(n);
                }
            }
            return shape;
        }

        static void CheckDoorZones(RoomMap map, bool[,] shape, List<string> errors)
        {
            foreach (var side in Sides)
            {
                var door = RoomMap.DoorCenter(side);
                for (int y = 1; y < RoomMap.Height - 1; y++)
                    for (int x = 1; x < RoomMap.Width - 1; x++)
                    {
                        var c = map[x, y];
                        if (c == RoomCell.Floor || Vector2.Distance(door, new Vector2(x, y)) >= DoorZoneRadius) continue;
                        errors.Add($"zona pintu {side} terhalang {c} di ({x},{y})");
                    }
            }
        }

        static void CheckReachable(RoomMap map, List<string> errors)
        {
            var seen = new bool[RoomMap.Width, RoomMap.Height];
            var q = new Queue<Vector2Int>();
            foreach (var side in Sides)
                foreach (var c in map.DoorCells(side)) { seen[c.x, c.y] = true; q.Enqueue(c); }
            while (q.Count > 0)
            {
                var p = q.Dequeue();
                foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    var n = p + d;
                    if (!RoomMap.InBounds(n.x, n.y) || seen[n.x, n.y] || !map.IsWalkable(n.x, n.y)) continue;
                    seen[n.x, n.y] = true;
                    q.Enqueue(n);
                }
            }
            for (int y = 0; y < RoomMap.Height; y++)
                for (int x = 0; x < RoomMap.Width; x++)
                    if (map.IsWalkable(x, y) && !seen[x, y])
                        errors.Add(map[x, y] == RoomCell.Spawn ? $"spawn ({x},{y}) tidak terjangkau" : $"lantai ({x},{y}) tidak terjangkau");
        }

        static void CheckSpawnsAndCover(RoomMap map, bool[,] shape, List<string> errors)
        {
            int n = map.Spawns.Count;
            if (n < MinSpawns || n > MaxSpawns) errors.Add($"jumlah spawn {n}, harus {MinSpawns}–{MaxSpawns}");
            foreach (var s in map.Spawns)
                foreach (var side in Sides)
                    if (Vector2.Distance(RoomMap.DoorCenter(side), s) < SpawnFromDoor)
                        errors.Add($"spawn ({s.x},{s.y}) kurang dari {SpawnFromDoor} tile dari pintu {side}");

            int blocked = 0;
            for (int y = 1; y < RoomMap.Height - 1; y++)
                for (int x = 1; x < RoomMap.Width - 1; x++)
                {
                    var c = map[x, y];
                    bool cover = c == RoomCell.Pillar || c == RoomCell.Tombstone || c == RoomCell.Sarcophagus
                                 || c == RoomCell.SarcophagusRight || (c == RoomCell.Wall && !shape[x, y]);
                    if (cover) blocked++;
                }
            float ratio = blocked / (float)PlayArea;
            if (ratio < MinBlocked || ratio > MaxBlocked)
                errors.Add($"penghalang {blocked} tile ({ratio:P0}), harus {MinBlocked:P0}–{MaxBlocked:P0}");
        }
    }
}

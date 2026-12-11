using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runecrypt.Core
{
    public enum RoomKind { Start, Enemy, Treasure, Boss, Arena, Deepest } // Arena: hanya layout pengganti ruang slot mini boss; Deepest: Ruang Terdalam di luar grid (M5b), keduanya bukan ruang lantai

    [Serializable]
    public class FloorSpec
    {
        public int gridSize = 7;
        public int enemyRooms = 10;
        public float secondTreasureChance = 0.1f;
        public int minBossDistance = 3;
        public int maxAttempts = 200;
    }

    public class FloorRoom
    {
        public Vector2Int Cell { get; }
        public RoomKind Kind { get; internal set; }
        public int Distance { get; internal set; }
        public FloorRoom(Vector2Int cell, RoomKind kind) { Cell = cell; Kind = kind; }
    }

    // Susunan satu lantai. Ruangan bertetangga di grid selalu tersambung pintu; generator menjamin bentuknya
    // pohon (tanpa loop), jadi tetangga grid = sambungan.
    public class FloorLayout
    {
        readonly List<FloorRoom> rooms;
        readonly Dictionary<Vector2Int, FloorRoom> byCell = new Dictionary<Vector2Int, FloorRoom>();

        public IReadOnlyList<FloorRoom> Rooms => rooms;
        public FloorRoom Start { get; }
        public FloorRoom Boss => rooms.Find(r => r.Kind == RoomKind.Boss);
        public bool IsFallback { get; }

        public FloorLayout(List<FloorRoom> rooms, bool isFallback)
        {
            this.rooms = rooms;
            IsFallback = isFallback;
            foreach (var r in rooms) byCell[r.Cell] = r;
            Start = rooms.Find(r => r.Kind == RoomKind.Start);
            // Jarak langkah dari ruang awal (BFS).
            foreach (var r in rooms) r.Distance = -1;
            Start.Distance = 0;
            var q = new Queue<FloorRoom>();
            q.Enqueue(Start);
            while (q.Count > 0)
            {
                var r = q.Dequeue();
                foreach (var (_, o) in Exits(r))
                    if (o.Distance < 0) { o.Distance = r.Distance + 1; q.Enqueue(o); }
            }
        }

        public static Vector2Int Step(DoorSide side) =>
            side == DoorSide.Up ? Vector2Int.up : side == DoorSide.Down ? Vector2Int.down
            : side == DoorSide.Left ? Vector2Int.left : Vector2Int.right;

        public static DoorSide Opposite(DoorSide side) =>
            side == DoorSide.Up ? DoorSide.Down : side == DoorSide.Down ? DoorSide.Up
            : side == DoorSide.Left ? DoorSide.Right : DoorSide.Left;

        static readonly DoorSide[] Sides = { DoorSide.Up, DoorSide.Down, DoorSide.Left, DoorSide.Right };

        public IEnumerable<(DoorSide side, FloorRoom other)> Exits(FloorRoom r)
        {
            foreach (var s in Sides)
                if (byCell.TryGetValue(r.Cell + Step(s), out var o)) yield return (s, o);
        }

        public bool AreNeighbors(FloorRoom a, FloorRoom b) => (a.Cell - b.Cell).sqrMagnitude == 1;

        public FloorRoom At(Vector2Int cell) => byCell.TryGetValue(cell, out var r) ? r : null;
    }
}

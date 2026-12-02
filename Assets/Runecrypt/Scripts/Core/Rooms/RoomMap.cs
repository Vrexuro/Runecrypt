using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runecrypt.Core
{
    public enum RoomCell { Wall, Floor, Door, Pillar, Tombstone, Sarcophagus, SarcophagusRight, Brazier, Urn, FrostPuddle, IceCrystal, LightningPillar, Spawn }

    public enum DoorSide { Up, Down, Left, Right }

    // Peta ruangan 30x17 dari teks (spec M4a §6.3). Baris teks 0 = atas (y 16), kolom 0 = kiri (x 0).
    // Legenda: # tembok, . lantai, D pintu, P pilar, n nisan, X sarkofagus (sel kiri, sel kanan x), A Anglo,
    // u Guci Abu, ~ Genangan Beku, K Kristal Es, T Tiang Petir, S titik spawn.
    public class RoomMap
    {
        public const int Width = 30, Height = 17;

        readonly RoomCell[,] cells;
        readonly List<Vector2Int> spawns = new List<Vector2Int>();

        RoomMap(RoomCell[,] cells)
        {
            this.cells = cells;
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    if (cells[x, y] == RoomCell.Spawn) spawns.Add(new Vector2Int(x, y));
        }

        public RoomCell this[int x, int y] => cells[x, y];
        public IReadOnlyList<Vector2Int> Spawns => spawns;

        static readonly Dictionary<char, RoomCell> Legend = new Dictionary<char, RoomCell>
        {
            ['#'] = RoomCell.Wall, ['.'] = RoomCell.Floor, ['D'] = RoomCell.Door, ['P'] = RoomCell.Pillar,
            ['n'] = RoomCell.Tombstone, ['X'] = RoomCell.Sarcophagus, ['x'] = RoomCell.SarcophagusRight,
            ['A'] = RoomCell.Brazier, ['u'] = RoomCell.Urn, ['~'] = RoomCell.FrostPuddle,
            ['K'] = RoomCell.IceCrystal, ['T'] = RoomCell.LightningPillar, ['S'] = RoomCell.Spawn,
        };

        public static RoomMap Parse(string text)
        {
            var lines = new List<string>(text.Replace("\r", "").Split('\n'));
            while (lines.Count > 0 && lines[lines.Count - 1].Length == 0) lines.RemoveAt(lines.Count - 1);
            if (lines.Count != Height) throw new FormatException($"peta harus {Height} baris, ada {lines.Count}");
            var cells = new RoomCell[Width, Height];
            for (int row = 0; row < Height; row++)
            {
                if (lines[row].Length != Width) throw new FormatException($"baris {row}: harus {Width} kolom, ada {lines[row].Length}");
                for (int x = 0; x < Width; x++)
                {
                    if (!Legend.TryGetValue(lines[row][x], out var c))
                        throw new FormatException($"baris {row} kolom {x}: karakter '{lines[row][x]}' tidak dikenal");
                    cells[x, Height - 1 - row] = c;
                }
            }
            return new RoomMap(cells);
        }

        public RoomMap Mirror(bool flipX, bool flipY)
        {
            var m = new RoomCell[Width, Height];
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                {
                    var c = cells[x, y];
                    if (flipX && c == RoomCell.Sarcophagus) c = RoomCell.SarcophagusRight; // sel kiri tetap di kiri
                    else if (flipX && c == RoomCell.SarcophagusRight) c = RoomCell.Sarcophagus;
                    m[flipX ? Width - 1 - x : x, flipY ? Height - 1 - y : y] = c;
                }
            return new RoomMap(m);
        }

        // Slot pintu selalu di tengah dinding: atas/bawah x 14–15, kiri/kanan y 7–9.
        public static IReadOnlyList<Vector2Int> SlotCells(DoorSide side)
        {
            switch (side)
            {
                case DoorSide.Up: return new[] { new Vector2Int(14, Height - 1), new Vector2Int(15, Height - 1) };
                case DoorSide.Down: return new[] { new Vector2Int(14, 0), new Vector2Int(15, 0) };
                case DoorSide.Left: return new[] { new Vector2Int(0, 7), new Vector2Int(0, 8), new Vector2Int(0, 9) };
                default: return new[] { new Vector2Int(Width - 1, 7), new Vector2Int(Width - 1, 8), new Vector2Int(Width - 1, 9) };
            }
        }

        public static Vector2 DoorCenter(DoorSide side)
        {
            var s = SlotCells(side);
            Vector2 sum = Vector2.zero;
            foreach (var c in s) sum += c;
            return sum / s.Count;
        }

        public IReadOnlyList<Vector2Int> DoorCells(DoorSide side)
        {
            var result = new List<Vector2Int>();
            foreach (var c in SlotCells(side)) if (cells[c.x, c.y] == RoomCell.Door) result.Add(c);
            return result;
        }

        public bool IsWalkable(int x, int y)
        {
            var c = cells[x, y];
            return c == RoomCell.Floor || c == RoomCell.Door || c == RoomCell.Spawn || c == RoomCell.FrostPuddle;
        }

        public static bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
    }
}

using System.Collections.Generic;

namespace Runecrypt.Core
{
    public enum MapCellState { Hidden, Seen, Visited, Cleared }
    public enum MapIcon { None, Treasure, SealDim, Seal, SealOpen, MiniBoss }

    // Peta Lentera (spec 2026-12-08 §5): ruang dikunjungi, tetangganya terlihat, ruang bersih menyala;
    // segel boss digambar redup sejak awal, mini boss baru bertanda setelah arenanya dimasuki.
    public class MinimapModel
    {
        readonly FloorLayout layout;
        readonly HashSet<FloorRoom> visited = new HashSet<FloorRoom>();
        readonly HashSet<FloorRoom> cleared = new HashSet<FloorRoom>();
        readonly HashSet<FloorRoom> miniBosses = new HashSet<FloorRoom>();

        public MinimapModel(FloorLayout layout) { this.layout = layout; }

        public FloorRoom Current { get; private set; }

        public void Enter(FloorRoom room)
        {
            Current = room;
            visited.Add(room);
            if (room.Kind == RoomKind.Start || room.Kind == RoomKind.Treasure) cleared.Add(room); // tanpa musuh, sudah terang
        }

        public void MarkCleared(FloorRoom room) => cleared.Add(room);
        public void MarkMiniBoss(FloorRoom room) => miniBosses.Add(room);

        public MapCellState StateOf(FloorRoom r)
        {
            if (cleared.Contains(r)) return MapCellState.Cleared;
            if (visited.Contains(r)) return MapCellState.Visited;
            foreach (var (_, n) in layout.Exits(r))
                if (visited.Contains(n)) return MapCellState.Seen;
            return MapCellState.Hidden;
        }

        public bool IsCurrent(FloorRoom r) => r == Current;
        public bool IsDrawn(FloorRoom r) => r.Kind == RoomKind.Boss || StateOf(r) != MapCellState.Hidden;

        public MapIcon IconOf(FloorRoom r, bool bossUnlocked)
        {
            if (miniBosses.Contains(r)) return MapIcon.MiniBoss;
            if (r.Kind == RoomKind.Treasure) return IsDrawn(r) ? MapIcon.Treasure : MapIcon.None;
            if (r.Kind != RoomKind.Boss) return MapIcon.None;
            if (bossUnlocked) return MapIcon.SealOpen;
            return StateOf(r) == MapCellState.Hidden ? MapIcon.SealDim : MapIcon.Seal;
        }

        public bool ShowLink(FloorRoom a, FloorRoom b) =>
            StateOf(a) != MapCellState.Hidden && StateOf(b) != MapCellState.Hidden && (visited.Contains(a) || visited.Contains(b));

        public bool LinkLit(FloorRoom a, FloorRoom b) => cleared.Contains(a) && cleared.Contains(b);
    }

    public enum HeartState { Empty, Half, Full }

    // 1 hati = 2 HP; pukulan musuh 1 HP = setengah hati (GDD §9.3).
    public static class HeartMath
    {
        public static int Count(float maxHp) => (int)System.Math.Ceiling(maxHp / 2f);

        public static HeartState State(float hp, int index) =>
            hp >= 2 * index + 2 ? HeartState.Full : hp >= 2 * index + 1 ? HeartState.Half : HeartState.Empty;
    }
}

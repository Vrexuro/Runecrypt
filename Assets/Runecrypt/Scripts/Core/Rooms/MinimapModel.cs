using System.Collections.Generic;

namespace Runecrypt.Core
{
    public enum MapCellState { Hidden, Seen, Visited, Current }

    // Minimap ala Isaac (spec M4a §6.7): ruangan yang dikunjungi, tetangganya terlihat samar, sisanya tersembunyi.
    public class MinimapModel
    {
        readonly FloorLayout layout;
        readonly HashSet<FloorRoom> visited = new HashSet<FloorRoom>();
        FloorRoom current;

        public MinimapModel(FloorLayout layout) { this.layout = layout; }

        public void Enter(FloorRoom room)
        {
            current = room;
            visited.Add(room);
        }

        public MapCellState StateOf(FloorRoom r)
        {
            if (r == current) return MapCellState.Current;
            if (visited.Contains(r)) return MapCellState.Visited;
            foreach (var (_, n) in layout.Exits(r))
                if (visited.Contains(n)) return MapCellState.Seen;
            return MapCellState.Hidden;
        }

        public bool ShowKind(FloorRoom r) => StateOf(r) != MapCellState.Hidden;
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

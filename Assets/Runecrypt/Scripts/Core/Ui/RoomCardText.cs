namespace Runecrypt.Core
{
    // Isi kartu masuk ruangan (spec HUD Inggris §7.1). Null = tidak ada kartu (arena mini boss memakai banner boss).
    public static class RoomCardText
    {
        public static (string title, string subtitle)? For(RoomKind kind, int roomNumber, string layoutTitle, bool arena)
        {
            if (arena) return null;
            switch (kind)
            {
                case RoomKind.Start: return ("THE THRESHOLD", null);
                case RoomKind.Treasure: return ("TREASURY", null);
                case RoomKind.Boss: return ("SEALED SANCTUM", null);
                case RoomKind.Deepest: return ("THE DEEPEST", null);
                case RoomKind.Enemy:
                    return ("ROOM " + Roman.Of(roomNumber), string.IsNullOrEmpty(layoutTitle) ? null : layoutTitle.ToUpperInvariant());
                default: return null;
            }
        }
    }
}

using System;

namespace Runecrypt.Core
{
    public enum RoomTier { Easy, Medium, Hard }

    // Rencana satu ruang musuh: jumlah gelombang dan ukuran tiap gelombang.
    public class RoomPlan
    {
        readonly Func<int, int> size;
        public int Waves { get; }
        public bool MiniBossSlot { get; }
        public RoomPlan(int waves, bool miniBossSlot, Func<int, int> size) { Waves = waves; MiniBossSlot = miniBossSlot; this.size = size; }
        public int WaveSize(int waveInRoom) => size(waveInRoom);
    }

    // Jadwal kesulitan satu lantai (spec M4a §6.1, §6.5): dihitung dari jumlah ruang musuh yang sudah dibersihkan,
    // ke arah mana pun pemain pergi. Slot mini boss di ruang bersih ke-5 dan ke-10.
    public class FloorProgress
    {
        readonly int enemyRooms, maxPerWave;
        readonly float growth, miniBossMultiplier;

        public int Cleared { get; private set; }
        public int EnemyRooms => enemyRooms;
        public bool BossUnlocked => Cleared >= enemyRooms;
        public int RoomNumber => Math.Min(Cleared + 1, enemyRooms);

        public FloorProgress(int enemyRooms = 10, float growth = 0.15f, float miniBossMultiplier = 1.5f, int maxPerWave = 8)
        {
            this.enemyRooms = enemyRooms;
            this.growth = growth;
            this.miniBossMultiplier = miniBossMultiplier;
            this.maxPerWave = maxPerWave;
        }

        public RoomPlan PlanNext()
        {
            int room = Cleared + 1;
            bool slot = room % 5 == 0;
            int cleared = Cleared;
            return new RoomPlan(room <= 3 ? 2 : 3, slot, w =>
                Math.Min(maxPerWave, (int)Math.Round((2 + w) * Math.Pow(1 + growth, cleared) * (slot ? miniBossMultiplier : 1f))));
        }

        public void MarkCleared() => Cleared++;
    }
}

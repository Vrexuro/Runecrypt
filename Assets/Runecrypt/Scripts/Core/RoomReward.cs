namespace Runecrypt.Core
{
    public enum RewardKind { Skill, Relic }

    // Hadiah ruangan di arena prototipe (spec §5.5): ganjil skill, genap relic. Shortcut sampai peti di M4.
    public static class RoomReward
    {
        public static RewardKind ForRoom(int room) => room % 2 == 1 ? RewardKind.Skill : RewardKind.Relic;
    }
}

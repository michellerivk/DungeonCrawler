namespace DungeonCrawler;

public sealed class TreasureRoom : Room
{
    private readonly Reward _reward;

    public override RoomKind Kind => RoomKind.Treasure;

    public TreasureRoom(Random random)
    {
        _reward = random.Next(0, 2) == 0
            ? new Reward(RewardType.Shield, random.Next(1, 6))
            : new Reward(RewardType.Experience, random.Next(100, 301));
    }

    protected override Reward? GetReward() => _reward;
}

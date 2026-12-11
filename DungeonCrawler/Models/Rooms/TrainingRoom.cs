namespace DungeonCrawler;

public sealed class TrainingRoom : Room
{
    private readonly Reward _reward;

    public override RoomKind Kind => RoomKind.Training;

    public TrainingRoom(Random random)
    {
        _reward = new Reward(RewardType.Power, random.Next(5, 16));
    }

    protected override Reward? GetReward() => _reward;
}

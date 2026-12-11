namespace DungeonCrawler;

public sealed class LootSystem(Random random)
{
    private const int DropChancePercent = 40;
    private static readonly RewardType[] DropTypes =
        [RewardType.Shield, RewardType.Power, RewardType.Heal, RewardType.MaxHealth, RewardType.Key];

    public event Action<Reward>? LootGranted;

    public void TryGenerateLoot()
    {
        if (random.Next(0, 100) >= DropChancePercent)
            return;

        RewardType type = DropTypes[random.Next(0, DropTypes.Length)];
        int amount = type switch
        {
            RewardType.Shield => random.Next(1, 4),
            RewardType.Power => random.Next(1, 6),
            RewardType.Heal => random.Next(15, 36),
            RewardType.MaxHealth => random.Next(5, 16),
            RewardType.Key => 1,
            _ => throw new InvalidOperationException("Unsupported loot type.")
        };

        LootGranted?.Invoke(new Reward(type, amount));
    }
}

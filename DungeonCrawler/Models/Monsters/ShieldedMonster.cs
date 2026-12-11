namespace DungeonCrawler;

public sealed class ShieldedMonster : Monster
{
    public override string Name => "Shielded Monster";

    public ShieldedMonster(int powerMagnitude, Random random) : base(powerMagnitude, random, random.Next(1, 6))
    {
    }
}

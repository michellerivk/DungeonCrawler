namespace DungeonCrawler;

public sealed class RageMonster : Monster
{
    private readonly int _powerIncrease;

    public override string Name => "Rage Monster";

    public RageMonster(int powerMagnitude, Random random) : base(powerMagnitude, random)
    {
        _powerIncrease = random.Next(1, 6);
    }

    protected override int PowerGainAfterHit() => _powerIncrease;
}

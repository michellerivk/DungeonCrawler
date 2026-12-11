namespace DungeonCrawler;

public sealed class EliteMonster : Monster
{
    private readonly int _initialResurrections;

    public override string Name => "Elite Monster";
    public int ResurrectionsLeft { get; private set; }

    public EliteMonster(int powerMagnitude, Random random) : base(powerMagnitude, random)
    {
        ResurrectionsLeft = _initialResurrections = random.Next(1, 6);
    }

    protected override bool TryResurrect()
    {
        if (ResurrectionsLeft == 0)
            return false;

        ResurrectionsLeft--;
        return true;
    }

    protected override void ResetSpecialState() => ResurrectionsLeft = _initialResurrections;
}

namespace DungeonCrawler;

public class Monster
{
    private const int FullHealth = 100;
    private readonly int _initialPower;
    private readonly int _initialShields;

    public virtual string Name => "Regular Monster";
    public int Hp { get; private set; } = FullHealth;
    public int Power { get; private set; }
    public int Shields { get; private set; }
    public int XpReward { get; }
    public bool IsDead => Hp == 0;

    public Monster(int powerMagnitude, Random random) : this(powerMagnitude, random, 0)
    {
    }

    protected Monster(int powerMagnitude, Random random, int shields)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(powerMagnitude);
        Power = _initialPower = random.Next(5, 16) + powerMagnitude;
        XpReward = random.Next(10, 16) * Power;
        Shields = _initialShields = shields;
    }

    public Strike Attack(Player player)
    {
        if (IsDead || player.IsDead)
            return default;

        Strike hit = player.TakeHit(Power);
        if (hit.Damage > 0)
            Power += PowerGainAfterHit();

        return hit;
    }

    public Strike TakeHit(int power)
    {
        if (IsDead || power <= 0)
            return default;

        if (Shields > 0)
        {
            Shields--;
            return new Strike(0, ShieldBlocked: true);
        }

        int damage = Math.Min(Hp, power);
        Hp -= damage;
        if (IsDead && TryResurrect())
            Hp = FullHealth;

        return new Strike(damage);
    }

    internal void ResetEncounter()
    {
        if (IsDead)
            return;

        Hp = FullHealth;
        Power = _initialPower;
        Shields = _initialShields;
        ResetSpecialState();
    }

    protected virtual int PowerGainAfterHit() => 0;

    protected virtual bool TryResurrect() => false;

    protected virtual void ResetSpecialState() { }
}

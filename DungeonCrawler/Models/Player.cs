namespace DungeonCrawler;

public sealed class Player
{
    public const int XpPerLevel = 100;
    private const int VictoryPowerBonus = 3;
    private const int VictoryHealthBonus = 4;

    public int Hp { get; private set; } = 100;
    public int MaxHp { get; private set; } = 100;
    public int Power { get; private set; } = 10;
    public int Level { get; private set; }
    public int CurrentXp { get; private set; }
    public int Shields { get; private set; }
    public bool HasKey { get; private set; }
    public bool IsDead => Hp == 0;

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
        return new Strike(damage);
    }

    public void RestoreHealth() => Hp = MaxHp;

    public void BoostAfterVictory()
    {
        Power += VictoryPowerBonus;
        MaxHp += VictoryHealthBonus;
        Heal(VictoryHealthBonus);
    }

    public void ApplyReward(Reward reward)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(reward.Amount);

        switch (reward.Type)
        {
            case RewardType.Shield:
                Shields += reward.Amount;
                break;
            case RewardType.Power:
                Power += reward.Amount;
                break;
            case RewardType.Heal:
                Heal(reward.Amount);
                break;
            case RewardType.MaxHealth:
                MaxHp += reward.Amount;
                RestoreHealth();
                break;
            case RewardType.Key:
                HasKey = true;
                break;
            case RewardType.Experience:
                int total = CurrentXp + reward.Amount;
                Level += total / XpPerLevel;
                CurrentXp = total % XpPerLevel;
                break;
        }
    }

    private void Heal(int amount) => Hp += Math.Min(amount, MaxHp - Hp);
}

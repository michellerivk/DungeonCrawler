namespace DungeonCrawler;

public static class CombatSystem
{
    public static CombatRound ResolveRound(Player player, Monster monster)
    {
        if (player.IsDead || monster.IsDead)
            return default;

        int previousHp = monster.Hp;
        Strike playerStrike = monster.TakeHit(player.Power);
        bool resurrected = playerStrike.Damage == previousHp && !monster.IsDead;
        if (monster.IsDead)
            return new CombatRound(playerStrike, null, false, 0);

        int previousPower = monster.Power;
        Strike counterattack = monster.Attack(player);
        return new CombatRound(playerStrike, counterattack, resurrected, monster.Power - previousPower);
    }
}

namespace DungeonCrawler;

public sealed class MonsterView
{
    public void ShowEncounter(Monster monster)
    {
        string special = monster is EliteMonster elite ? $" | Resurrections {elite.ResurrectionsLeft}" : "";
        ConsoleView.WriteLine($"{monster.Name} | HP {monster.Hp} | Power {monster.Power} | Shields {monster.Shields}{special}", ConsoleColor.Cyan);
    }

    public void ShowRound(int round, CombatRound result, Monster monster, Player player)
    {
        Console.Write($"Round {round}  ");
        if (result.PlayerStrike.ShieldBlocked)
            Console.WriteLine($"Your attack breaks an enemy shield ({monster.Shields} left).");
        else
            Console.WriteLine($"You deal {result.PlayerStrike.Damage} damage. Enemy HP {(result.Resurrected ? 0 : monster.Hp)}.");

        if (result.Resurrected && monster is EliteMonster elite)
            ConsoleView.WriteLine($"         The elite resurrects at {elite.Hp} HP ({elite.ResurrectionsLeft} left).", ConsoleColor.Yellow);

        if (result.MonsterStrike is Strike counterattack)
        {
            string response = counterattack.ShieldBlocked
                ? $"Your shield blocks the attack ({player.Shields} left)."
                : $"You take {counterattack.Damage} damage. HP {player.Hp}/{player.MaxHp}.";
            ConsoleView.WriteLine($"         {response}", counterattack.ShieldBlocked ? ConsoleColor.Cyan : ConsoleColor.Red);
        }

        if (result.RageIncrease > 0)
            ConsoleView.WriteLine($"         Rage increases enemy power by {result.RageIncrease} (now {monster.Power}).", ConsoleColor.Yellow);
    }
}

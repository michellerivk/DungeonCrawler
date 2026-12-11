namespace DungeonCrawler;

public sealed class DungeonView
{
    public void ShowRoom(Position position, Room room)
    {
        string name = room.Kind switch
        {
            RoomKind.Combat => "Combat room",
            RoomKind.Training => "Training room",
            RoomKind.Treasure => "Treasure room",
            RoomKind.Door => "Door room",
            _ => "Room"
        };

        Console.WriteLine();
        string status = room.IsCleared ? " (cleared)" : "";
        ConsoleView.WriteLine($"{name} [{position.Row + 1},{position.Column + 1}]{status}", ConsoleColor.Cyan);
    }

    public void ShowStatus(Player player, int attempts)
    {
        const int width = 10;
        int filled = player.Hp * width / player.MaxHp;
        string health = new string('=', filled) + new string('.', width - filled);
        string key = player.HasKey ? "yes" : "no";
        Console.WriteLine($"HP [{health}] {player.Hp}/{player.MaxHp} | Power {player.Power} | Shields {player.Shields}");
        Console.WriteLine($"Level {player.Level} | XP {player.CurrentXp}/{Player.XpPerLevel} | Key {key} | Attempts {attempts}");
    }

    public void ShowMap(Dungeon dungeon, Player player)
    {
        ConsoleView.WriteLine($"Dungeon map  ({dungeon.RoomsLeft} uncleared)", ConsoleColor.Cyan);
        for (int row = 0; row < dungeon.Rows; row++)
        {
            var symbols = new string[dungeon.Columns];
            for (int column = 0; column < dungeon.Columns; column++)
                symbols[column] = $"[{GetSymbol(dungeon, player, new Position(row, column))}]";

            Console.WriteLine(string.Join(" ", symbols));
        }

        Console.WriteLine("P Player  S Start  E Exit  M Combat  T Training  $ Treasure  # Locked  + Door  . Cleared");
    }

    public void ShowMoves(IEnumerable<(Direction Direction, bool IsLocked)> moves)
    {
        IEnumerable<string> labels = moves.Select(move => move.IsLocked ? $"{move.Direction} (locked)" : move.Direction.ToString());
        ConsoleView.WriteLine($"Moves: {string.Join(" / ", labels)}", ConsoleColor.Cyan);
    }

    public string? ReadMove()
    {
        Console.Write("Move [W/A/S/D, help, quit]> ");
        return ConsoleView.ReadCommand();
    }

    public void ShowInvalidDirection() => Console.WriteLine("That move is unavailable. Choose a listed direction.");

    public void ShowNoMoves() => Console.WriteLine("No open passage remains. This run has ended.");

    public void ShowDefeat(bool canRetry, int attempts)
    {
        string message = canRetry
            ? $"You fell. Back to the entrance with {attempts} attempts left."
            : "Defeat. You have no attempts left.";
        ConsoleView.WriteLine(message, ConsoleColor.Red);
    }

    public void ShowRoomCleared(RoomKind kind, Reward? reward)
    {
        if (reward is Reward earned)
        {
            string action = kind switch
            {
                RoomKind.Combat => "Monster defeated (+3 power, +4 max HP)",
                RoomKind.Training => "Training complete",
                RoomKind.Treasure => "Treasure",
                _ => "Room cleared"
            };
            ConsoleView.WriteLine($"{action}. {DescribeReward(earned)}", kind == RoomKind.Treasure ? ConsoleColor.Yellow : ConsoleColor.Green);
        }
        else if (kind == RoomKind.Door)
        {
            ConsoleView.WriteLine("Your key opens the passage.", ConsoleColor.Cyan);
        }
    }

    public void ShowLevelUp(int level) => ConsoleView.WriteLine($"Reached level {level}.", ConsoleColor.Green);

    public void ShowLoot(Reward reward) =>
        ConsoleView.WriteLine($"Loot: {DescribeReward(reward)}", reward.Type == RewardType.Heal ? ConsoleColor.Green : ConsoleColor.Yellow);

    private static string DescribeReward(Reward reward) => reward.Type switch
    {
        RewardType.Shield => $"+{reward.Amount} {(reward.Amount == 1 ? "shield" : "shields")}",
        RewardType.Power => $"+{reward.Amount} power",
        RewardType.Heal => $"Recover up to {reward.Amount} HP",
        RewardType.MaxHealth => $"+{reward.Amount} max HP and full healing",
        RewardType.Key => "Master key. All doors are open.",
        RewardType.Experience => $"+{reward.Amount} XP",
        _ => throw new ArgumentOutOfRangeException(nameof(reward))
    };

    private static char GetSymbol(Dungeon dungeon, Player player, Position position)
    {
        if (position == dungeon.Position)
            return 'P';
        if (position == dungeon.Exit)
            return 'E';
        if (position == Dungeon.Start)
            return 'S';

        Room room = dungeon.GetRoom(position);
        if (room.IsCleared)
            return '.';

        return room.Kind switch
        {
            RoomKind.Training => 'T',
            RoomKind.Treasure => '$',
            RoomKind.Door => room.CanEnter(player) ? '+' : '#',
            _ => 'M'
        };
    }
}

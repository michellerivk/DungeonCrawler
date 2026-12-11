namespace DungeonCrawler;

public sealed class GameView
{
    public string? ReadMenu()
    {
        ConsoleView.WriteLine("=== DUNGEON CRAWLER ===", ConsoleColor.Cyan);
        Console.WriteLine("[1] Start game   [2] How to play   [3] Exit");
        Console.Write("> ");
        return ConsoleView.ReadCommand();
    }

    public void ShowInstructions()
    {
        Console.WriteLine("Reach and clear the exit. Combat plays out automatically, one turn at a time.");
        Console.WriteLine("Training raises power, treasure grants shields or XP, and one key opens every door.");
        Console.WriteLine($"You have {Dungeon.StartingAttempts} attempts. On a retry you keep your earned rewards and cleared rooms.");
        ShowControls();
    }

    public static void ShowControls() =>
        Console.WriteLine("Move with W/A/S/D or up/left/down/right. Type help for controls or quit to exit.");

    public static void ShowUsage() => Console.Error.WriteLine("Usage: DungeonCrawler [--seed INTEGER]");

    public void ShowInvalidChoice() => Console.WriteLine("Choose 1, 2, or 3.");

    public void ShowVictory() =>
        ConsoleView.WriteLine("Victory! You cleared the exit and escaped the dungeon.", ConsoleColor.Green);

    public bool AskToPlayAgain()
    {
        while (true)
        {
            Console.Write("Play again? [y/n] ");
            switch (ConsoleView.ReadCommand())
            {
                case "y" or "yes":
                    return true;
                case null or "n" or "no" or "quit" or "q":
                    return false;
                default:
                    Console.WriteLine("Enter y or n.");
                    break;
            }
        }
    }
}

namespace DungeonCrawler;

internal static class ConsoleView
{
    public static string? ReadCommand() => Console.ReadLine()?.Trim().ToLowerInvariant();

    public static void WriteLine(string text, ConsoleColor color)
    {
        if (Console.IsOutputRedirected)
        {
            Console.WriteLine(text);
            return;
        }

        ConsoleColor previous = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
        }
        finally
        {
            if (Enum.IsDefined(previous))
                Console.ForegroundColor = previous;
            else
                Console.ResetColor();
        }
    }
}

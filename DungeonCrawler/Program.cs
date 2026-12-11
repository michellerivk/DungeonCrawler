namespace DungeonCrawler;

internal static class Program
{
    private static int Main(string[] args)
    {
        Random random = new();
        if (args.Length == 2 && args[0] == "--seed" && int.TryParse(args[1], out int seed))
            random = new Random(seed);
        else if (args.Length != 0)
        {
            GameView.ShowUsage();
            return 1;
        }

        var dungeonController = new DungeonController(new DungeonView(), new MonsterView());
        var gameController = new GameController(new GameView(), dungeonController);
        gameController.StartEventLoop(random);
        return 0;
    }
}

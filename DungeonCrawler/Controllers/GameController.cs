namespace DungeonCrawler;

public sealed class GameController(GameView view, DungeonController dungeonController)
{
    public void StartEventLoop(Random random)
    {
        while (true)
        {
            switch (view.ReadMenu())
            {
                case "1" or "start":
                    Play(random);
                    return;
                case "2" or "help":
                    view.ShowInstructions();
                    break;
                case null or "3" or "exit" or "quit" or "q":
                    return;
                default:
                    view.ShowInvalidChoice();
                    break;
            }
        }
    }

    private void Play(Random random)
    {
        do
        {
            var loot = new LootSystem(random);
            var player = new Player();
            Dungeon dungeon = DungeonGenerator.Generate(random);
            RunOutcome outcome = dungeonController.PlayRun(dungeon, player, loot);
            if (outcome == RunOutcome.Quit)
                return;

            if (outcome == RunOutcome.Victory)
                view.ShowVictory();
        }
        while (view.AskToPlayAgain());
    }
}

namespace DungeonCrawler.Tests;

[TestClass]
public sealed class RunTests
{
    [TestMethod]
    public void FinalEliteDefeatPaysOnceAndCompletedRunsReleaseTheirLootHandlers()
    {
        var controller = new DungeonController(new DungeonView(), new MonsterView());
        var firstPlayer = new Player();
        var secondPlayer = new Player();
        firstPlayer.ApplyReward(new Reward(RewardType.Power, 90));
        secondPlayer.ApplyReward(new Reward(RewardType.Power, 90));
        var loot = new LootSystem(new ScriptedRandom(0, 1, 5, 0, 1, 5, 0, 1, 5));

        string log = CaptureConsole("", () =>
        {
            Assert.AreEqual(RunOutcome.Victory, controller.PlayRun(CreateEliteDungeon(), firstPlayer, loot));
            Assert.AreEqual(RunOutcome.Victory, controller.PlayRun(CreateEliteDungeon(), secondPlayer, loot));
            loot.TryGenerateLoot();
        });

        Assert.AreEqual(108, firstPlayer.Power);
        Assert.AreEqual(108, secondPlayer.Power);
        Assert.AreEqual(50, firstPlayer.CurrentXp);
        Assert.AreEqual(50, secondPlayer.CurrentXp);
        Assert.AreEqual(2, log.Split("Loot: +5 power").Length - 1);
        Assert.AreEqual(4, log.Split("The elite resurrects").Length - 1);
    }

    [TestMethod]
    public void DefeatUsesTenAttemptsWithoutPayingRewardsOrReportingVictory()
    {
        var player = new Player();
        var dungeon = new Dungeon(new Room[,] { { new Room(new Monster(100, new ScriptedRandom(5, 10))) } });
        var loot = new LootSystem(new ScriptedRandom(0, 1, 5));
        var controller = new DungeonController(new DungeonView(), new MonsterView());

        string log = CaptureConsole("", () =>
        {
            Assert.AreEqual(RunOutcome.Defeat, controller.PlayRun(dungeon, player, loot));
            loot.TryGenerateLoot();
        });

        Assert.AreEqual(0, dungeon.AttemptsRemaining);
        Assert.AreEqual(0, player.CurrentXp);
        Assert.AreEqual(10, player.Power);
        Assert.AreEqual(Dungeon.StartingAttempts - 1, log.Split("Back to the entrance").Length - 1);
        StringAssert.Contains(log, "Defeat. You have no attempts left.");
        Assert.IsFalse(log.Contains("Victory", StringComparison.Ordinal));
        Assert.IsFalse(log.Contains("Loot:", StringComparison.Ordinal));
    }

    [TestMethod]
    [DataRow("north\nhelp\nquit\n")]
    [DataRow("")]
    public void QuitAndEndOfInputCleanUpTheActiveRun(string input)
    {
        var player = new Player();
        var dungeon = new Dungeon(new Room[,] { { new TrainingRoom(new ScriptedRandom(5)), new TrainingRoom(new ScriptedRandom(5)) } });
        var loot = new LootSystem(new ScriptedRandom(0, 1, 5));
        var controller = new DungeonController(new DungeonView(), new MonsterView());

        string log = CaptureConsole(input, () =>
        {
            Assert.AreEqual(RunOutcome.Quit, controller.PlayRun(dungeon, player, loot));
            loot.TryGenerateLoot();
        });

        Assert.AreEqual(15, player.Power);
        Assert.AreEqual(Dungeon.Start, dungeon.Position);
        Assert.IsFalse(log.Contains("Loot:", StringComparison.Ordinal));
        if (input.Length > 0)
        {
            StringAssert.Contains(log, "That move is unavailable.");
            StringAssert.Contains(log, "Type help for controls or quit to exit.");
        }
    }

    [TestMethod]
    public void ARunWithNoValidMovesEndsWithoutPrompting()
    {
        var dungeon = new Dungeon(new Room[,] { { new TrainingRoom(new ScriptedRandom(5)), new DoorRoom() } });
        var controller = new DungeonController(new DungeonView(), new MonsterView());

        string log = CaptureConsole("", () =>
            Assert.AreEqual(RunOutcome.Quit, controller.PlayRun(dungeon, new Player(), new LootSystem(new ScriptedRandom()))));

        StringAssert.Contains(log, "No open passage remains.");
        Assert.IsFalse(log.Contains("Move [", StringComparison.Ordinal));
    }

    private static Dungeon CreateEliteDungeon() =>
        new(new Room[,] { { new Room(new EliteMonster(0, new ScriptedRandom(5, 10, 2))) } });

    private static string CaptureConsole(string commands, Action play)
    {
        TextReader previousInput = Console.In;
        TextWriter previousOutput = Console.Out;
        using var input = new StringReader(commands);
        using var output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);
            play();
            return output.ToString();
        }
        finally
        {
            Console.SetIn(previousInput);
            Console.SetOut(previousOutput);
        }
    }
}

namespace DungeonCrawler.Tests;

[TestClass]
public sealed class DungeonTests
{
    [TestMethod]
    public void NavigationRespectsClearsBoundsAndMasterKeyLoot()
    {
        var start = new TrainingRoom(new ScriptedRandom(5));
        var firstDoor = new DoorRoom();
        var secondDoor = new DoorRoom();
        var dungeon = new Dungeon(new Room[,] { { start, firstDoor, secondDoor } });
        var player = new Player();

        Assert.IsFalse(dungeon.TryMove(Direction.Right, player));
        Assert.IsTrue(start.TryClear(player, out _));
        Assert.IsFalse(dungeon.TryMove(Direction.Up, player));
        Assert.IsFalse(dungeon.TryMove(Direction.Left, player));
        Assert.IsFalse(dungeon.TryMove(Direction.Right, player));
        Assert.IsFalse(firstDoor.TryClear(player, out _));

        var loot = new LootSystem(new ScriptedRandom(0, 4));
        loot.LootGranted += player.ApplyReward;
        loot.TryGenerateLoot();

        Assert.IsTrue(player.HasKey);
        Assert.IsTrue(dungeon.TryMove(Direction.Right, player));
        Assert.IsTrue(firstDoor.TryClear(player, out _));
        Assert.IsTrue(dungeon.TryMove(Direction.Right, player));
        Assert.IsTrue(secondDoor.TryClear(player, out _));
        Assert.AreEqual(dungeon.Exit, dungeon.Position);
        Assert.AreEqual(0, dungeon.RoomsLeft);
    }

    [TestMethod]
    public void TrainingAndTreasureOnlyPayOnceEvenOnReentry()
    {
        var training = new TrainingRoom(new ScriptedRandom(8));
        var treasure = new TreasureRoom(new ScriptedRandom(0, 4));
        var dungeon = new Dungeon(new Room[,] { { training, treasure, new DoorRoom() } });
        var player = new Player();

        Assert.IsTrue(training.TryClear(player, out _));
        Assert.IsTrue(dungeon.TryMove(Direction.Right, player));
        Assert.IsTrue(treasure.TryClear(player, out _));
        Assert.IsTrue(dungeon.TryMove(Direction.Left, player));
        Assert.IsFalse(training.TryClear(player, out _));
        Assert.IsTrue(dungeon.TryMove(Direction.Right, player));
        Assert.IsFalse(treasure.TryClear(player, out _));

        Assert.AreEqual(18, player.Power);
        Assert.AreEqual(4, player.Shields);
        Assert.AreEqual(1, dungeon.RoomsLeft);
    }

    [TestMethod]
    public void RetryKeepsProgressButResetsTheFailedEncounterOnce()
    {
        var start = new TrainingRoom(new ScriptedRandom(5));
        var defeated = new Monster(0, new ScriptedRandom(5, 10));
        var elite = new EliteMonster(0, new ScriptedRandom(5, 10, 1));
        var dungeon = new Dungeon(new Room[,] { { start, new Room(defeated), new Room(elite), new DoorRoom() } });
        var player = new Player();
        player.ApplyReward(new Reward(RewardType.Power, 90));
        player.ApplyReward(new Reward(RewardType.Key, 1));

        start.TryClear(player, out _);
        dungeon.TryMove(Direction.Right, player);
        CombatSystem.ResolveRound(player, defeated);
        dungeon.CurrentRoom.TryClear(player, out _);
        dungeon.TryMove(Direction.Right, player);
        player.TakeHit(player.Hp - 5);
        Assert.IsTrue(CombatSystem.ResolveRound(player, elite).Resurrected);
        Assert.IsTrue(player.IsDead);
        Assert.AreEqual(0, elite.ResurrectionsLeft);
        Assert.IsFalse(dungeon.CurrentRoom.TryClear(player, out _));

        Assert.IsTrue(dungeon.RetryAfterDefeat(player));
        Assert.IsFalse(dungeon.RetryAfterDefeat(player));

        Assert.AreEqual(Dungeon.Start, dungeon.Position);
        Assert.AreEqual(Dungeon.StartingAttempts - 1, dungeon.AttemptsRemaining);
        Assert.AreEqual(player.MaxHp, player.Hp);
        Assert.AreEqual(50, player.CurrentXp);
        Assert.AreEqual(108, player.Power);
        Assert.IsTrue(player.HasKey);
        Assert.IsTrue(start.IsCleared);
        Assert.IsTrue(defeated.IsDead);
        Assert.AreEqual(2, dungeon.RoomsLeft);
        Assert.AreEqual(100, elite.Hp);
        Assert.AreEqual(1, elite.ResurrectionsLeft);
    }
}

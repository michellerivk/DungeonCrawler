namespace DungeonCrawler.Tests;

[TestClass]
public sealed class DungeonGenerationTests
{
    [TestMethod]
    public void GeneratedDungeonsHaveAnOpenRouteAndValidDimensionsAcross256Seeds()
    {
        for (int seed = 0; seed < 256; seed++)
        {
            Dungeon dungeon = DungeonGenerator.Generate(new Random(seed));
            Assert.IsTrue(dungeon.Rows is >= 1 and <= 10, $"Seed {seed}");
            Assert.IsTrue(dungeon.Columns is >= 1 and <= 10, $"Seed {seed}");
            Assert.IsTrue(dungeon.CurrentRoom.CanEnter(new Player()), $"Seed {seed}");
            Assert.IsTrue(HasRouteWithoutKey(dungeon), $"Seed {seed}");
        }
    }

    [TestMethod]
    public void DimensionsSupportOneRoomAndRejectEmptyGrids()
    {
        Dungeon dungeon = DungeonGenerator.Generate(new Random(12), 1, 1);

        Assert.AreEqual(Dungeon.Start, dungeon.Exit);
        Assert.IsTrue(dungeon.CurrentRoom.TryClear(new Player(), out _));
        Assert.AreEqual(0, dungeon.RoomsLeft);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => DungeonGenerator.Generate(new Random(12), 0, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => DungeonGenerator.Generate(new Random(12), 1, 0));
    }

    [TestMethod]
    public void AFullLengthRouteWithStrongRegularMonstersIsBeatableWithoutLoot()
    {
        int[] rolls =
        [
            5,
            .. Enumerable.Range(0, 9).SelectMany(_ => new[] { 0, 1, 15, 15 }),
            .. Enumerable.Range(0, 9).SelectMany(_ => new[] { 1, 15, 15 }),
            .. Enumerable.Repeat(6, 81)
        ];
        Dungeon dungeon = DungeonGenerator.Generate(new ScriptedRandom(rolls), 10, 10);
        var player = new Player();

        dungeon.CurrentRoom.TryClear(player, out _);
        while (dungeon.Position != dungeon.Exit)
        {
            Direction direction = dungeon.Position.Row < dungeon.Exit.Row ? Direction.Down : Direction.Right;
            Assert.IsTrue(dungeon.TryMove(direction, player));
            Monster monster = dungeon.CurrentRoom.Monster!;
            while (!player.IsDead && !monster.IsDead)
                CombatSystem.ResolveRound(player, monster);

            Assert.IsFalse(player.IsDead);
            Assert.IsTrue(dungeon.CurrentRoom.TryClear(player, out _));
        }

        Assert.AreEqual(81, dungeon.RoomsLeft);
        Assert.IsFalse(player.HasKey);
    }

    private static bool HasRouteWithoutKey(Dungeon dungeon)
    {
        var player = new Player();
        var visited = new HashSet<Position> { Dungeon.Start };
        var frontier = new Queue<Position>([Dungeon.Start]);
        while (frontier.TryDequeue(out Position room))
        {
            if (room == dungeon.Exit)
                return true;

            foreach (Direction direction in Enum.GetValues<Direction>())
            {
                Position next = room.Step(direction);
                if (next.Row < 0 || next.Row >= dungeon.Rows || next.Column < 0 || next.Column >= dungeon.Columns)
                    continue;

                if (dungeon.GetRoom(next).CanEnter(player) && visited.Add(next))
                    frontier.Enqueue(next);
            }
        }

        return false;
    }
}

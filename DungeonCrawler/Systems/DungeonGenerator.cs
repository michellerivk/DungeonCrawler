namespace DungeonCrawler;

public static class DungeonGenerator
{
    private const int MaxSize = 10;

    public static Dungeon Generate(Random random) =>
        Generate(random, random.Next(1, MaxSize + 1), random.Next(1, MaxSize + 1));

    public static Dungeon Generate(Random random, int rows, int columns)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rows, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rows, MaxSize);
        ArgumentOutOfRangeException.ThrowIfLessThan(columns, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(columns, MaxSize);

        var rooms = new Room[rows, columns];
        PopulateRoute(random, rooms);

        for (int row = 0; row < rows; row++)
            for (int column = 0; column < columns; column++)
                rooms[row, column] ??= CreateSideRoom(random, (row + column) / 2);

        return new Dungeon(rooms);
    }

    private static void PopulateRoute(Random random, Room[,] rooms)
    {
        var exit = new Position(rooms.GetLength(0) - 1, rooms.GetLength(1) - 1);
        Position position = Dungeon.Start;
        rooms[position.Row, position.Column] = new TrainingRoom(random);
        int routeFights = 0;

        // Route fights scale with the victories available before them.
        while (position != exit)
        {
            bool goDown = position.Row < exit.Row && (position.Column == exit.Column || random.Next(0, 2) == 0);
            position = position.Step(goDown ? Direction.Down : Direction.Right);
            rooms[position.Row, position.Column] = random.Next(1, 6) switch
            {
                4 => new TrainingRoom(random),
                5 => new TreasureRoom(random),
                _ => new Room(new Monster(routeFights++, random))
            };
        }
    }

    private static Room CreateSideRoom(Random random, int difficulty) => random.Next(1, 7) switch
    {
        4 => new TrainingRoom(random),
        5 => new TreasureRoom(random),
        6 => new DoorRoom(),
        _ => new Room(CreateMonster(random, difficulty))
    };

    private static Monster CreateMonster(Random random, int difficulty) => random.Next(0, 5) switch
    {
        0 => new EliteMonster(difficulty, random),
        1 => new RageMonster(difficulty, random),
        2 => new ShieldedMonster(difficulty, random),
        _ => new Monster(difficulty, random)
    };
}

namespace DungeonCrawler;

public sealed class Dungeon
{
    public const int StartingAttempts = 10;
    public static Position Start => new(0, 0);

    private readonly Room[,] _rooms;

    public int Rows => _rooms.GetLength(0);
    public int Columns => _rooms.GetLength(1);
    public int RoomsLeft => _rooms.Cast<Room>().Count(room => !room.IsCleared);
    public int AttemptsRemaining { get; private set; } = StartingAttempts;
    public Position Position { get; private set; } = Start;
    public Position Exit => new(Rows - 1, Columns - 1);
    public Room CurrentRoom => GetRoom(Position);

    public Dungeon(Room[,] rooms)
    {
        if (rooms.Length == 0 || rooms.Cast<Room?>().Any(room => room is null))
            throw new ArgumentException("The dungeon must be a populated grid.", nameof(rooms));

        _rooms = (Room[,])rooms.Clone();
    }

    public Room GetRoom(Position position) => _rooms[position.Row, position.Column];

    public Position? GetNeighbor(Direction direction)
    {
        Position next = Position.Step(direction);
        return next.Row >= 0 && next.Row < Rows && next.Column >= 0 && next.Column < Columns ? next : null;
    }

    public IEnumerable<(Direction Direction, bool IsLocked)> GetMoves(Player player)
    {
        foreach (Direction direction in Enum.GetValues<Direction>())
            if (GetNeighbor(direction) is Position target)
                yield return (direction, !GetRoom(target).CanEnter(player));
    }

    public bool TryMove(Direction direction, Player player)
    {
        if (player.IsDead || !CurrentRoom.IsCleared || GetNeighbor(direction) is not Position next ||
            !GetRoom(next).CanEnter(player))
            return false;

        Position = next;
        player.RestoreHealth();
        return true;
    }

    public bool RetryAfterDefeat(Player player)
    {
        if (!player.IsDead || AttemptsRemaining == 0)
            return false;

        AttemptsRemaining--;
        if (AttemptsRemaining == 0)
            return false;

        CurrentRoom.Monster?.ResetEncounter();
        Position = Start;
        player.RestoreHealth();
        return true;
    }
}

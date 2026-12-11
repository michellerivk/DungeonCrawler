namespace DungeonCrawler;

public sealed class DoorRoom : Room
{
    public override RoomKind Kind => RoomKind.Door;

    public override bool CanEnter(Player player) => player.HasKey;
}

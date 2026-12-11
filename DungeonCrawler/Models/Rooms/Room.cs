namespace DungeonCrawler;

public class Room
{
    public virtual RoomKind Kind => RoomKind.Combat;
    public Monster? Monster { get; }
    public bool IsCleared { get; private set; }

    public Room(Monster monster)
    {
        Monster = monster;
    }

    protected Room() { }

    public virtual bool CanEnter(Player player) => true;

    public bool TryClear(Player player, out Reward? reward)
    {
        reward = null;
        if (IsCleared || player.IsDead || !CanEnter(player) || Monster is { IsDead: false })
            return false;

        reward = GetReward();
        if (reward is Reward earned)
            player.ApplyReward(earned);

        if (Monster is not null)
            player.BoostAfterVictory();

        IsCleared = true;
        return true;
    }

    protected virtual Reward? GetReward() =>
        Monster is null ? null : new Reward(RewardType.Experience, Monster.XpReward);
}

namespace DungeonCrawler;

public sealed class DungeonController(DungeonView view, MonsterView monsterView)
{
    public RunOutcome PlayRun(Dungeon dungeon, Player player, LootSystem loot)
    {
        loot.LootGranted += player.ApplyReward;
        loot.LootGranted += view.ShowLoot;

        try
        {
            return Explore(dungeon, player, loot);
        }
        finally
        {
            loot.LootGranted -= player.ApplyReward;
            loot.LootGranted -= view.ShowLoot;
        }
    }

    private RunOutcome Explore(Dungeon dungeon, Player player, LootSystem loot)
    {
        while (true)
        {
            Room room = dungeon.CurrentRoom;
            view.ShowRoom(dungeon.Position, room);
            view.ShowStatus(player, dungeon.AttemptsRemaining);

            if (room.Monster is { IsDead: false } monster)
                Fight(player, monster);

            if (player.IsDead)
            {
                bool canRetry = dungeon.RetryAfterDefeat(player);
                view.ShowDefeat(canRetry, dungeon.AttemptsRemaining);
                if (!canRetry)
                    return RunOutcome.Defeat;

                continue;
            }

            CompleteRoom(room, player, loot);
            if (dungeon.Position == dungeon.Exit)
                return RunOutcome.Victory;

            if (!Move(dungeon, player))
                return RunOutcome.Quit;
        }
    }

    private void Fight(Player player, Monster monster)
    {
        monsterView.ShowEncounter(monster);
        int round = 1;
        while (!player.IsDead && !monster.IsDead)
        {
            CombatRound result = CombatSystem.ResolveRound(player, monster);
            monsterView.ShowRound(round++, result, monster, player);
        }
    }

    private void CompleteRoom(Room room, Player player, LootSystem loot)
    {
        int lastLevel = player.Level;
        if (!room.TryClear(player, out Reward? reward))
            return;

        view.ShowRoomCleared(room.Kind, reward);
        if (player.Level > lastLevel)
            view.ShowLevelUp(player.Level);

        if (room.Monster is not null)
            loot.TryGenerateLoot();
    }

    private static Direction? ParseDirection(string command) => command switch
    {
        "up" or "w" => Direction.Up,
        "down" or "s" => Direction.Down,
        "left" or "a" => Direction.Left,
        "right" or "d" => Direction.Right,
        _ => null
    };

    private bool Move(Dungeon dungeon, Player player)
    {
        view.ShowMap(dungeon, player);
        var moves = dungeon.GetMoves(player).ToArray();
        if (moves.All(move => move.IsLocked))
        {
            view.ShowNoMoves();
            return false;
        }

        view.ShowMoves(moves);
        while (true)
        {
            string? command = view.ReadMove();
            if (command is null or "quit" or "q")
                return false;

            if (ParseDirection(command) is Direction direction && dungeon.TryMove(direction, player))
                return true;

            if (command == "help")
            {
                GameView.ShowControls();
                view.ShowMoves(moves);
            }
            else
            {
                view.ShowInvalidDirection();
            }
        }
    }
}

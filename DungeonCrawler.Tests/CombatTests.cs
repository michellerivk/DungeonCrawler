namespace DungeonCrawler.Tests;

[TestClass]
public sealed class CombatTests
{
    [TestMethod]
    public void PlayerStrikesFirstAndADeadMonsterCannotCounterattackOrBeRevivedByDamage()
    {
        var monster = new Monster(0, new ScriptedRandom(5, 10));
        var player = new Player();
        player.ApplyReward(new Reward(RewardType.Power, 500));

        CombatRound result = CombatSystem.ResolveRound(player, monster);

        Assert.AreEqual(100, result.PlayerStrike.Damage);
        Assert.IsNull(result.MonsterStrike);
        Assert.AreEqual(0, monster.Hp);
        Assert.IsTrue(monster.IsDead);
        Assert.AreEqual(0, monster.Attack(player).Damage);
        Assert.AreEqual(0, monster.TakeHit(100).Damage);
        Assert.AreEqual(100, player.Hp);
    }

    [TestMethod]
    public void AShieldOnEachSideBlocksOneHitBeforeHealthTakesDamage()
    {
        var monster = new ShieldedMonster(0, new ScriptedRandom(1, 5, 10));
        var player = new Player();
        player.ApplyReward(new Reward(RewardType.Shield, 1));

        CombatRound blocked = CombatSystem.ResolveRound(player, monster);
        Assert.IsTrue(blocked.PlayerStrike.ShieldBlocked);
        Assert.IsTrue(blocked.MonsterStrike!.Value.ShieldBlocked);
        Assert.AreEqual(0, monster.Shields);
        Assert.AreEqual(0, player.Shields);
        Assert.AreEqual(100, monster.Hp);
        Assert.AreEqual(100, player.Hp);

        CombatRound landed = CombatSystem.ResolveRound(player, monster);
        Assert.AreEqual(10, landed.PlayerStrike.Damage);
        Assert.AreEqual(5, landed.MonsterStrike!.Value.Damage);
        Assert.AreEqual(90, monster.Hp);
        Assert.AreEqual(95, player.Hp);
    }

    [TestMethod]
    public void RageIncreasesPowerOnlyAfterAnUnblockedAttack()
    {
        var monster = new RageMonster(0, new ScriptedRandom(5, 10, 3));
        var player = new Player();
        player.ApplyReward(new Reward(RewardType.Shield, 1));

        Assert.AreEqual(0, CombatSystem.ResolveRound(player, monster).RageIncrease);
        Assert.AreEqual(3, CombatSystem.ResolveRound(player, monster).RageIncrease);
        Assert.AreEqual(8, monster.Power);
        Assert.AreEqual(8, CombatSystem.ResolveRound(player, monster).MonsterStrike!.Value.Damage);
    }

    [TestMethod]
    public void EliteResurrectsAndCountersUntilItsFinalDefeat()
    {
        var elite = new EliteMonster(0, new ScriptedRandom(5, 10, 2));
        var room = new Room(elite);
        var player = new Player();
        player.ApplyReward(new Reward(RewardType.Power, 90));

        for (int remaining = 1; remaining >= 0; remaining--)
        {
            CombatRound result = CombatSystem.ResolveRound(player, elite);
            Assert.IsTrue(result.Resurrected);
            Assert.IsFalse(elite.IsDead);
            Assert.AreEqual(100, elite.Hp);
            Assert.AreEqual(remaining, elite.ResurrectionsLeft);
            Assert.AreEqual(5, result.MonsterStrike!.Value.Damage);
            Assert.IsFalse(room.TryClear(player, out _));
            Assert.AreEqual(0, player.CurrentXp);
        }

        CombatRound final = CombatSystem.ResolveRound(player, elite);
        Assert.IsFalse(final.Resurrected);
        Assert.IsNull(final.MonsterStrike);
        Assert.IsTrue(elite.IsDead);
        Assert.IsTrue(room.TryClear(player, out Reward? earned));
        Assert.AreEqual(new Reward(RewardType.Experience, 50), earned!.Value);
        Assert.IsFalse(room.TryClear(player, out _));
        Assert.AreEqual(50, player.CurrentXp);
        Assert.AreEqual(103, player.Power);
        Assert.AreEqual(104, player.MaxHp);
    }
}

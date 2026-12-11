namespace DungeonCrawler.Tests;

[TestClass]
public sealed class ProgressionTests
{
    [TestMethod]
    public void DamageAndHealingRespectHealthAndShieldLimits()
    {
        var player = new Player();
        player.ApplyReward(new Reward(RewardType.Shield, 1));
        Assert.IsTrue(player.TakeHit(200).ShieldBlocked);
        Assert.AreEqual(100, player.Hp);

        player.TakeHit(17);
        player.ApplyReward(new Reward(RewardType.Heal, 35));
        Assert.AreEqual(100, player.Hp);

        player.TakeHit(200);
        Assert.AreEqual(0, player.Hp);
        Assert.AreEqual(0, player.Shields);
        Assert.IsTrue(player.IsDead);
    }

    [TestMethod]
    public void LevelingCarriesExtraXpAndMaxHealthLootRefillsTheNewCap()
    {
        var player = new Player();
        player.ApplyReward(new Reward(RewardType.Experience, 250));

        Assert.AreEqual(2, player.Level);
        Assert.AreEqual(50, player.CurrentXp);

        var loot = new LootSystem(new ScriptedRandom(39, 3, 15, 40));
        var drops = new List<Reward>();
        loot.LootGranted += player.ApplyReward;
        loot.LootGranted += drops.Add;
        player.TakeHit(20);

        loot.TryGenerateLoot();
        loot.TryGenerateLoot();

        Assert.AreEqual(new Reward(RewardType.MaxHealth, 15), drops.Single());
        Assert.AreEqual(115, player.MaxHp);
        Assert.AreEqual(115, player.Hp);
    }
}

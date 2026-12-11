namespace DungeonCrawler;

public readonly record struct CombatRound(Strike PlayerStrike, Strike? MonsterStrike, bool Resurrected, int RageIncrease);

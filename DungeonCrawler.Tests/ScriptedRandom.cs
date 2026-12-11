namespace DungeonCrawler.Tests;

internal sealed class ScriptedRandom(params int[] rolls) : Random
{
    private readonly Queue<int> _rolls = new(rolls);

    public override int Next(int minValue, int maxValue)
    {
        int value = _rolls.Dequeue();
        if (value < minValue || value >= maxValue)
            throw new InvalidOperationException($"Scripted roll {value} is outside [{minValue}, {maxValue}).");

        return value;
    }
}

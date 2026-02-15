namespace _03.ZooSimulator.Infrastructure;

public sealed class DeterministicRandomProvider(int fixedValue) : IRandomProvider
{
    public int Next(int minValue, int maxValue) => fixedValue;
}


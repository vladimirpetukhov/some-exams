namespace _03.ZooSimulator.Infrastructure;

public interface IRandomProvider
{
    int Next(int minValue, int maxValue);
}


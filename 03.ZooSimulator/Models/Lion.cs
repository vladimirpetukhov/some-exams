namespace _03.ZooSimulator.Models;

public sealed class Lion(string name) : Animal(name)
{
    private const int DeathThreshold = 50;

    protected override bool ShouldDieAfterHealthReduction(int newHealth) => newHealth < DeathThreshold;
}


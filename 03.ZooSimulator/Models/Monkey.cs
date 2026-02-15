namespace _03.ZooSimulator.Models;

public sealed class Monkey(string name) : Animal(name)
{
    private const int DeathThreshold = 40;

    protected override bool ShouldDieAfterHealthReduction(int newHealth) => newHealth < DeathThreshold;
}


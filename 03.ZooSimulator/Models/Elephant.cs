namespace _03.ZooSimulator.Models;

public sealed class Elephant(string name) : Animal(name)
{
    private const int CannotWalkThreshold = 70;

    private bool CanWalk => Health >= CannotWalkThreshold;

    protected override bool ShouldDieBeforeHealthReduction(int damageAmount) => !CanWalk && damageAmount > 0;

    protected override bool ShouldDieAfterHealthReduction(int newHealth) => false;
}


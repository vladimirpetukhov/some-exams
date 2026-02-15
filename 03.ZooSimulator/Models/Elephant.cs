namespace _03.ZooSimulator.Models;

public sealed class Elephant(string name) : Animal(name)
{
    private const int CannotWalkThreshold = 70;

    private bool CanWalk => Health >= CannotWalkThreshold;

    protected override bool ShouldDieBeforeHealthReduction(int damageAmount)
    {
        // Elephant dies if it cannot walk AND health needs to be reduced (any amount)
        return !CanWalk && damageAmount > 0;
    }

    protected override bool ShouldDieAfterHealthReduction()
    {
        // Elephant doesn't die from low health alone (only from the special rule above)
        return false;
    }
}


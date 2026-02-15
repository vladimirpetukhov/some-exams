namespace _03.ZooSimulator.Models;

public abstract class Animal(string name)
{
    public string Name { get; } = name;
    public int Health { get; private set; } = 100;
    public bool IsAlive { get; private set; } = true;

    public void ReduceHealth(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        
        if (!IsAlive) return;

        // Check if animal should die BEFORE reducing health (for elephants)
        if (ShouldDieBeforeHealthReduction(amount))
        {
            Die();
            return;
        }

        Health = Math.Max(0, Health - amount);

        // Check if animal should die AFTER reducing health
        if (ShouldDieAfterHealthReduction())
        {
            Die();
        }
    }

    public void IncreaseHealth(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        
        if (!IsAlive) return;

        Health = Math.Min(100, Health + amount);
    }

    protected virtual bool ShouldDieBeforeHealthReduction(int damageAmount) => false;

    protected abstract bool ShouldDieAfterHealthReduction();

    private void Die()
    {
        IsAlive = false;
        Health = 0;
    }
}


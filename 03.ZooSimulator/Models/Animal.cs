namespace _03.ZooSimulator.Models;

public abstract class Animal(string name)
{
    private const int MinHealth = 0;
    private const int MaxHealth = 100;

    public string Name { get; } = name;
    public int Health { get; private set; } = MaxHealth;
    public bool IsAlive { get; private set; } = true;

    public void ApplyHunger(int damage)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(damage);

        if (!IsAlive) return;

        if (ShouldDieBeforeHealthReduction(damage))
        {
            Die();
            return;
        }

        var newHealth = Math.Max(MinHealth, Health - damage);
        Health = newHealth;

        if (ShouldDieAfterHealthReduction(newHealth))
        {
            Die();
        }
    }

    public void ApplyFeeding(int healAmount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(healAmount);

        if (!IsAlive) return;

        Health = Math.Min(MaxHealth, Health + healAmount);
    }

    protected virtual bool ShouldDieBeforeHealthReduction(int damageAmount) => false;

    protected abstract bool ShouldDieAfterHealthReduction(int newHealth);

    private void Die()
    {
        IsAlive = false;
        Health = MinHealth;
    }
}


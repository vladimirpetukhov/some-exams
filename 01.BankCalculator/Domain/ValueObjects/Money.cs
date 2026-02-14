namespace _01.BankCalculator.Domain.ValueObjects;

public readonly struct Money : IEquatable<Money>, IComparable<Money>
{
    private const int MaxDecimalPlaces = 2;
    private const decimal MaxAmount = 999_999_999.99m;

    public decimal Amount { get; }

    public Money(decimal amount)
    {
        // Allow negative values for discounts, refunds, and debits
        // Only validate the absolute value doesn't exceed maximum
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Math.Abs(amount), MaxAmount);

        Amount = Math.Round(amount, MaxDecimalPlaces);
    }

    public static Money Zero => new(0);

    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);
    public static Money operator -(Money left, Money right) => new(left.Amount - right.Amount);
    public static Money operator *(Money money, decimal multiplier) => new(money.Amount * multiplier);
    public static Money operator /(Money money, decimal divisor) => new(money.Amount / divisor);

    public static bool operator >(Money left, Money right) => left.Amount > right.Amount;
    public static bool operator <(Money left, Money right) => left.Amount < right.Amount;
    public static bool operator >=(Money left, Money right) => left.Amount >= right.Amount;
    public static bool operator <=(Money left, Money right) => left.Amount <= right.Amount;
    public static bool operator ==(Money left, Money right) => left.Equals(right);
    public static bool operator !=(Money left, Money right) => !left.Equals(right);

    public bool Equals(Money other) => Amount == other.Amount;
    public override bool Equals(object? obj) => obj is Money other && Equals(other);
    public override int GetHashCode() => Amount.GetHashCode();
    public int CompareTo(Money other) => Amount.CompareTo(other.Amount);
    public override string ToString() => $"{Amount:F2}";
}


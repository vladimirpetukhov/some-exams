using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.DTOs;

public class FeeBreakdown
{
    private readonly Dictionary<string, Money> _fees = new();
    
    public Money FinalTotal { get; set; }

    public void AddFee(string feeName, Money amount)
    {
        _fees[feeName] = amount;
    }

    public Money GetTotal()
    {
        return _fees.Values.Aggregate(Money.Zero, (acc, fee) => acc + fee);
    }

    public IReadOnlyDictionary<string, Money> GetFees() => _fees;

    public void PrintBreakdown()
    {
        Console.WriteLine("\n=== Fee Breakdown ===");
        foreach (var (feeName, amount) in _fees.OrderBy(x => x.Key))
        {
            if (amount.Amount != 0)
            {
                Console.WriteLine($"{feeName,-30}: {amount.Amount,10:F2}");
            }
        }
        Console.WriteLine(new string('-', 45));
        Console.WriteLine($"{"TOTAL",-30}: {FinalTotal.Amount,10:F2}");
        Console.WriteLine(new string('=', 45));
    }
}


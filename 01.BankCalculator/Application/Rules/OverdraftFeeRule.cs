using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public class OverdraftFeeRule : IFeeRule
{
    private const decimal OverdraftFeePercentage = 0.05m; // 5%

    public Money Calculate(FeeCalculationContext context)
    {
        var overdraft = context.ClientProfile.UsedOverdraft;
        
        if (overdraft > Money.Zero)
            return overdraft * OverdraftFeePercentage;

        return Money.Zero;
    }
}


using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public class DiscountRule : IFeeRule
{
    public Money Calculate(FeeCalculationContext context)
    {
        // Discounts are subtracted, so return negative value
        return new Money(-context.ClientProfile.Discounts.Amount);
    }
}


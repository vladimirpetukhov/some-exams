using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public class MonthlyFeeRule : IFeeRule
{
    public Money Calculate(FeeCalculationContext context)
    {
        return context.PlanStrategy.GetMonthlyFee(context.ClientProfile.HasSalaryTransfer);
    }
}


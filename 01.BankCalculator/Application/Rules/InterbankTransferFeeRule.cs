using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public class InterbankTransferFeeRule : IFeeRule
{
    public Money Calculate(FeeCalculationContext context)
    {
        return context.PlanStrategy.GetInterbankTransferFee(
            context.ClientProfile.Transactions.InterbankTransfers);
    }
}


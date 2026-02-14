using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public class InternalTransferFeeRule : IFeeRule
{
    public Money Calculate(FeeCalculationContext context)
    {
        return context.PlanStrategy.GetInternalTransferFee(
            context.ClientProfile.Transactions.InternalTransfers);
    }
}


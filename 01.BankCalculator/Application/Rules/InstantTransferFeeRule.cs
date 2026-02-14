using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public class InstantTransferFeeRule : IFeeRule
{
    private const decimal InstantTransferFee = 2.50m;

    public Money Calculate(FeeCalculationContext context)
    {
        var count = context.ClientProfile.Transactions.InstantTransfers;
        return new Money(count * InstantTransferFee);
    }
}


using _01.BankCalculator.Domain.Interfaces;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Strategies;

public class StandardPlanStrategy : IClientPlanStrategy
{
    private const decimal MonthlyFeeAmount = 5.99m;
    private const int FreeInternalTransfers = 3;
    private const decimal InternalTransferFee = 0.20m;
    private const decimal InterbankTransferFee = 1.20m;
    private const decimal AtmOtherBankFee = 0.50m;
    private const decimal AtmAbroadFee = 3.00m;

    public Money GetMonthlyFee(bool hasSalaryTransfer)
    {
        return new Money(MonthlyFeeAmount);
    }

    public Money GetInternalTransferFee(int count)
    {
        if (count <= FreeInternalTransfers)
            return Money.Zero;

        var chargeableTransfers = count - FreeInternalTransfers;
        return new Money(chargeableTransfers * InternalTransferFee);
    }

    public Money GetInterbankTransferFee(int count)
    {
        return new Money(count * InterbankTransferFee);
    }

    public Money GetAtmWithdrawalFeeOtherBank(int count)
    {
        return new Money(count * AtmOtherBankFee);
    }

    public Money GetAtmWithdrawalFeeAbroad(int count)
    {
        return new Money(count * AtmAbroadFee);
    }

    public bool IsCardPaymentFeeApplicable()
    {
        return true;
    }
}


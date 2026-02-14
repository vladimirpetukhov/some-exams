using _01.BankCalculator.Domain.Interfaces;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Strategies;

public class GoldPlanStrategy : IClientPlanStrategy
{
    private const decimal MonthlyFeeAmount = 9.99m;
    private const decimal InterbankTransferFee = 0.80m;
    private const decimal AtmOtherBankFee = 0.20m;
    private const decimal AtmAbroadFee = 2.00m;

    public Money GetMonthlyFee(bool hasSalaryTransfer)
    {
        return hasSalaryTransfer ? Money.Zero : new Money(MonthlyFeeAmount);
    }

    public Money GetInternalTransferFee(int count)
    {
        return Money.Zero;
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


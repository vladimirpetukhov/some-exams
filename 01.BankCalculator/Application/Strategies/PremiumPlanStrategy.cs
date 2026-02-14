using _01.BankCalculator.Domain.Interfaces;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Strategies;

public class PremiumPlanStrategy : IClientPlanStrategy
{
    private const decimal MonthlyFeeAmount = 19.99m;

    public Money GetMonthlyFee(bool hasSalaryTransfer)
    {
        return new Money(MonthlyFeeAmount);
    }

    public Money GetInternalTransferFee(int count)
    {
        return Money.Zero;
    }

    public Money GetInterbankTransferFee(int count)
    {
        return Money.Zero;
    }

    public Money GetAtmWithdrawalFeeOtherBank(int count)
    {
        return Money.Zero;
    }

    public Money GetAtmWithdrawalFeeAbroad(int count)
    {
        return Money.Zero;
    }

    public bool IsCardPaymentFeeApplicable()
    {
        return false;
    }
}


using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public class CardPaymentFeeRule : IFeeRule
{
    private const int MinimumCardPayments = 5;
    private const decimal LowCardPaymentFee = 2.00m;

    public Money Calculate(FeeCalculationContext context)
    {
        // Premium plan is exempt from this fee
        if (!context.PlanStrategy.IsCardPaymentFeeApplicable())
            return Money.Zero;

        var cardPayments = context.ClientProfile.Transactions.CardPayments;
        
        if (cardPayments < MinimumCardPayments)
            return new Money(LowCardPaymentFee);

        return Money.Zero;
    }
}


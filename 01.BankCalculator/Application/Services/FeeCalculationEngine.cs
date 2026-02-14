using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Application.Rules;
using _01.BankCalculator.Application.Strategies;
using _01.BankCalculator.Domain.Entities;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Services;

public class FeeCalculationEngine
{
    private readonly IReadOnlyList<IFeeRule> _feeRules =
    [
        new MonthlyFeeRule(),
        new InternalTransferFeeRule(),
        new InterbankTransferFeeRule(),
        new InstantTransferFeeRule(),
        new ATMWithdrawalFeeRule(),
        new CardPaymentFeeRule(),
        new OverdraftFeeRule(),
        new OtherFeesRule(),
        new DiscountRule()
    ];
    
    private readonly StudentDiscountRule _studentDiscountRule = new();
    private readonly ClientPlanStrategyFactory _strategyFactory = new();

    public FeeBreakdown CalculateFeesWithBreakdown(ClientProfile clientProfile)
    {
        var strategy = _strategyFactory.CreateStrategy(clientProfile.PlanType);
        var context = new FeeCalculationContext(clientProfile, strategy);
        
        var breakdown = new FeeBreakdown();
        
        foreach (var rule in _feeRules)
        {
            var fee = rule.Calculate(context);
            breakdown.AddFee(rule.GetType().Name, fee);
        }
        
        var totalBeforeStudentDiscount = breakdown.GetTotal();
        var finalTotal = _studentDiscountRule.ApplyDiscount(
            totalBeforeStudentDiscount, 
            clientProfile.IsStudent);
        
        if (clientProfile.IsStudent)
        {
            var studentDiscount = totalBeforeStudentDiscount - finalTotal;
            breakdown.AddFee("StudentDiscount", new Money(-studentDiscount.Amount));
        }
        
        breakdown.FinalTotal = finalTotal;
        
        return breakdown;
    }
}


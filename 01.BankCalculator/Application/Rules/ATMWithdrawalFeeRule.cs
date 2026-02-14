using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public class ATMWithdrawalFeeRule : IFeeRule
{
    public Money Calculate(FeeCalculationContext context)
    {
        var transactions = context.ClientProfile.Transactions;
        
        // Same bank ATM withdrawals are always free
        var otherBankFee = context.PlanStrategy.GetAtmWithdrawalFeeOtherBank(
            transactions.AtmWithdrawalsOtherBank);
        
        var abroadFee = context.PlanStrategy.GetAtmWithdrawalFeeAbroad(
            transactions.AtmWithdrawalsAbroad);

        return otherBankFee + abroadFee;
    }
}


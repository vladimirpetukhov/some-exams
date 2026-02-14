using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Domain.Interfaces;

public interface IClientPlanStrategy
{
    Money GetMonthlyFee(bool hasSalaryTransfer);
    Money GetInternalTransferFee(int count);
    Money GetInterbankTransferFee(int count);
    Money GetAtmWithdrawalFeeOtherBank(int count);
    Money GetAtmWithdrawalFeeAbroad(int count);
    bool IsCardPaymentFeeApplicable();
}


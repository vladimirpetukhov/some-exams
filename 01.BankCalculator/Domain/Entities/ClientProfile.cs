using _01.BankCalculator.Domain.Enums;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Domain.Entities;

public class ClientProfile(
    ClientPlanType planType,
    bool hasSalaryTransfer,
    bool isStudent,
    TransactionCounts transactions,
    Money usedOverdraft,
    Money otherFees,
    Money discounts)
{
    public ClientPlanType PlanType { get; } = planType;
    public bool HasSalaryTransfer { get; } = hasSalaryTransfer;
    public bool IsStudent { get; } = isStudent;
    public TransactionCounts Transactions { get; } = transactions;
    public Money UsedOverdraft { get; } = usedOverdraft;
    public Money OtherFees { get; } = otherFees;
    public Money Discounts { get; } = discounts;
}


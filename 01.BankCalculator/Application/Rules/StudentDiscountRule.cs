using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public class StudentDiscountRule : IFeeRule
{
    private const decimal StudentDiscountPercentage = 0.20m; // 20%

    public Money Calculate(FeeCalculationContext context)
    {
        return Money.Zero;
    }

    public Money ApplyDiscount(Money totalBeforeStudentDiscount, bool isStudent)
    {
        if (!isStudent)
            return totalBeforeStudentDiscount;

        var discount = totalBeforeStudentDiscount * StudentDiscountPercentage;
        return totalBeforeStudentDiscount - discount;
    }
}


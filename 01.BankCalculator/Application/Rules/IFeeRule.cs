using _01.BankCalculator.Application.DTOs;
using _01.BankCalculator.Domain.ValueObjects;

namespace _01.BankCalculator.Application.Rules;

public interface IFeeRule
{
    Money Calculate(FeeCalculationContext context);
}


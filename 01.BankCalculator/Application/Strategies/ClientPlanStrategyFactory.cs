using _01.BankCalculator.Domain.Enums;
using _01.BankCalculator.Domain.Interfaces;

namespace _01.BankCalculator.Application.Strategies;

public class ClientPlanStrategyFactory
{
    public IClientPlanStrategy CreateStrategy(ClientPlanType planType)
    {
        return planType switch
        {
            ClientPlanType.Standard => new StandardPlanStrategy(),
            ClientPlanType.Gold => new GoldPlanStrategy(),
            ClientPlanType.Premium => new PremiumPlanStrategy(),
            _ => throw new ArgumentException($"Unknown plan type: {planType}", nameof(planType))
        };
    }
}


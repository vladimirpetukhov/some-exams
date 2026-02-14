using _01.BankCalculator.Domain.Entities;
using _01.BankCalculator.Domain.Interfaces;

namespace _01.BankCalculator.Application.DTOs;

public class FeeCalculationContext(ClientProfile clientProfile, IClientPlanStrategy planStrategy)
{
    public ClientProfile ClientProfile { get; } = clientProfile;
    public IClientPlanStrategy PlanStrategy { get; } = planStrategy;
}


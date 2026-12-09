using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>The balance at the horizon under one scenario.</summary>
public class PriorityScenarioBalanceDto
{
    public PriorityGrowthScenario Scenario { get; set; }
    public decimal RatePercent { get; set; }
    public decimal Balance { get; set; }
}

using System.Text.Json.Serialization;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.InvestmentScenarios;

/// <summary>
/// Saves an Investment Scenario: creates one, or replaces every field of an existing one (a rename sends the stored
/// inputs back with the new name). The currency, when given, must be supported; when missing, a new scenario is in
/// US dollars and an existing one keeps its currency.
/// </summary>
public class SaveInvestmentScenarioRequestDto : IInvestmentScenarioInputs
{
    public string Name { get; set; } = string.Empty;

    public string? Note { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public InvestmentScenarioMode Mode { get; set; } = InvestmentScenarioMode.Grow;

    public string? CurrencyCode { get; set; }

    public decimal InitialAmount { get; set; }

    public decimal MonthlyContribution { get; set; }

    public decimal AssumedReturn { get; set; }

    public int Years { get; set; }

    public decimal ContributionIncrease { get; set; }

    public decimal Inflation { get; set; }

    public decimal Fee { get; set; }

    public int DelayYears { get; set; }

    public int? StopAfterYear { get; set; }

    public decimal? GoalTarget { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public InvestmentGoalSolveFor? GoalSolveFor { get; set; }
}

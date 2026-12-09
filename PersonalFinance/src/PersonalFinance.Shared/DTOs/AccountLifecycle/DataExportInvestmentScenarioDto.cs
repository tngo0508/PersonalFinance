namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

/// <summary>An Investment Scenario: the inputs as saved, every amount in <see cref="CurrencyCode"/>.</summary>
public class DataExportInvestmentScenarioDto
{
    public string Name { get; set; } = string.Empty;

    public string? Note { get; set; }

    /// <summary><c>Grow</c> or <c>Goal</c>.</summary>
    public string Mode { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal InitialAmount { get; set; }

    public decimal MonthlyContribution { get; set; }

    /// <summary>Percent a year.</summary>
    public decimal AssumedReturn { get; set; }

    public int Years { get; set; }

    /// <summary>Percent a year.</summary>
    public decimal ContributionIncrease { get; set; }

    /// <summary>Percent a year.</summary>
    public decimal Inflation { get; set; }

    /// <summary>Percent a year.</summary>
    public decimal Fee { get; set; }

    public int DelayYears { get; set; }

    public int? StopAfterYear { get; set; }

    public decimal? GoalTarget { get; set; }

    /// <summary><c>Monthly</c> or <c>Years</c>; null without a goal.</summary>
    public string? GoalSolveFor { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}

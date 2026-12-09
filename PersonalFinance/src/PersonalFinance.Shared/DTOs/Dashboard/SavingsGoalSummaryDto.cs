namespace PersonalFinance.Shared.DTOs.Dashboard;

/// <summary>
/// Summary of a savings goal for the Dashboard.
/// </summary>
public class SavingsGoalSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>The ISO 4217 currency of the goal's amounts.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; }

    /// <summary><see cref="TargetAmount"/> in the Reporting Currency at the latest rate; null when no rate exists.</summary>
    public decimal? ReportingTargetAmount { get; set; }

    /// <summary><see cref="CurrentAmount"/> in the Reporting Currency at the latest rate; null when no rate exists.</summary>
    public decimal? ReportingCurrentAmount { get; set; }

    public double ProgressPercent { get; set; }
    public bool IsCompleted { get; set; }
}

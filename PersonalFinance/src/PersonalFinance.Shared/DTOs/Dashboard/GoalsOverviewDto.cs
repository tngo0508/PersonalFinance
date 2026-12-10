namespace PersonalFinance.Shared.DTOs.Dashboard;

/// <summary>
/// Savings goals totals aggregated across all of the user's goals (not just the five listed), in the Reporting
/// Currency: each goal converted at the latest rate, the sum rounded once (ADR 0016).
/// </summary>
public class GoalsOverviewDto
{
    public decimal TotalSaved { get; set; }
    public decimal TotalTarget { get; set; }

    /// <summary>
    /// Sum of each goal's saved amount capped at its target, divided by TotalTarget × 100 (so an over-funded goal
    /// cannot mask unfunded ones); null when TotalTarget is zero.
    /// </summary>
    public decimal? FundedPercent { get; set; }

    public int CompletedCount { get; set; }
    public int TotalCount { get; set; }
}

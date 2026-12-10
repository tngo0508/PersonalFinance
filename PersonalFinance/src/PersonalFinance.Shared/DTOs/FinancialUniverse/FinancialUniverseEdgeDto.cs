namespace PersonalFinance.Shared.DTOs.FinancialUniverse;

/// <summary>One edge of the Financial Universe, from <see cref="SourceId"/> to <see cref="TargetId"/>.</summary>
public sealed class FinancialUniverseEdgeDto
{
    public string SourceId { get; set; } = string.Empty;

    public string TargetId { get; set; } = string.Empty;

    /// <summary>
    /// The month's amount along the edge in the Reporting Currency (an actual, a contribution total, which may be 0);
    /// null for a relationship with no amount (Savings to Net Worth, Net Worth to a scenario, edges to a Placeholder).
    /// </summary>
    public decimal? Weight { get; set; }
}

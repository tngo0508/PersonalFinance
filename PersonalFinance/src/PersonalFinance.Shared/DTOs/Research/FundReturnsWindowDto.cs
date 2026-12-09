namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The figures for one window: each fund's over its latest months, and each pair's correlation.
/// </summary>
public sealed class FundReturnsWindowDto
{
    /// <summary>The window's length in years (1, 3 or 5).</summary>
    public int Years { get; set; }

    /// <summary>Each fund with a return for every month of its window, in the order of <see cref="FundReturnsSnapshotDto.Funds"/>.</summary>
    public List<FundWindowMetricsDto> Funds { get; set; } = [];

    /// <summary>Each pair of funds with returns for every month of their common window.</summary>
    public List<FundCorrelationDto> Correlations { get; set; } = [];
}

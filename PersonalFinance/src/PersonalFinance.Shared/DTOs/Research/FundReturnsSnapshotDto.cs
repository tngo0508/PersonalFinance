namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The Research page's fund returns dataset: each Tracked Fund's monthly NAV total returns from its public Form N-PORT
/// reports (Item B.5: percent, distributions reinvested, net of expenses; 1.5 is 1.5%), and, per 1-, 3- and 5-year
/// window, figures computed from them in the refresh so the browser only selects them. Returns are month-end NAV
/// returns, not market prices, and lag by about a quarter.
/// </summary>
public sealed class FundReturnsSnapshotDto
{
    /// <summary>The last day of the latest month any fund has a return for ("Data as of" on the page).</summary>
    public DateOnly AsOf { get; set; }

    /// <summary>Each fund's monthly returns, in the configured order of the Tracked Funds that have any.</summary>
    public List<FundReturnSeriesDto> Funds { get; set; } = [];

    /// <summary>The computed figures for each window, shortest first.</summary>
    public List<FundReturnsWindowDto> Windows { get; set; } = [];
}

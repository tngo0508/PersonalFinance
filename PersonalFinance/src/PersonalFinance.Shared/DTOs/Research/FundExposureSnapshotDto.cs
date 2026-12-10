namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The Research page's fund exposure dataset: for each Tracked Fund's latest Form N-PORT report, the share of its net
/// assets by issuer country (where each issuer is organized, as the fund reports it; not where companies earn revenue)
/// and by the currency each holding is priced in (ADRs count as US dollars). Totals come from every holding, not only
/// the largest, with securities-lending cash collateral left out; what has no country or currency is "unallocated".
/// </summary>
public sealed class FundExposureSnapshotDto
{
    /// <summary>The latest report date of any fund ("Data as of" on the page).</summary>
    public DateOnly AsOf { get; set; }

    /// <summary>Each fund with a readable latest report, in the configured order.</summary>
    public List<FundExposureDto> Funds { get; set; } = [];
}

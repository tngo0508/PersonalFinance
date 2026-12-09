namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The Research page's funds dataset: per calendar quarter, what each Tracked Fund (ETF or mutual fund) held, read from their
/// Form N-PORT reports. Each fund's holdings are grouped by N-PORT asset category, with the 25 largest holdings of
/// each category listed and the rest summed into "Other". Percentages are of the fund's net assets (7.5 is 7.5%).
/// </summary>
public sealed class FundsSnapshotDto : IResearchSnapshotDto<FundsPeriodDto>
{
    /// <summary>The latest report date of any fund ("Data as of" on the page).</summary>
    public DateOnly AsOf { get; set; }

    /// <summary>The quarter labels, oldest first, e.g. <c>2019 Q4</c>; <see cref="Values"/> follows this order.</summary>
    public List<string> Periods { get; set; } = [];

    /// <summary>The funds, in the configured order (the page opens on the first).</summary>
    public List<TrackedFundDto> Funds { get; set; } = [];

    /// <summary>One entry per quarter, in the order of <see cref="Periods"/>.</summary>
    public List<FundsPeriodDto> Values { get; set; } = [];
}

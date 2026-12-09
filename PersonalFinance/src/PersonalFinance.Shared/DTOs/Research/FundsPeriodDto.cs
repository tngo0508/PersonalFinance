namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One calendar quarter of the funds dataset: the report of each fund that filed one for the quarter.
/// </summary>
public sealed class FundsPeriodDto
{
    /// <summary>The quarter label, e.g. <c>2026 Q2</c>.</summary>
    public string Period { get; set; } = string.Empty;

    /// <summary>The funds with a report for the quarter, in the order of <see cref="FundsSnapshotDto.Funds"/>.</summary>
    public List<FundHoldingsDto> Funds { get; set; } = [];
}

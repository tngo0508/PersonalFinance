namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The Research page's fund overlap dataset: for every pair of Tracked Funds, how much of their money is in the same
/// securities, as of each fund's latest public Form N-PORT report. Overlap is by weight: the sum, over the securities
/// both funds hold, of the smaller of the two weights (percentages of each fund's net assets; 7.5 is 7.5%). Each pair
/// lists its largest shared holdings by name. No security identifier (CUSIP or ISIN) is ever part of it (ADR 0010):
/// securities are matched in memory during the refresh, and each shared holding is referred to by its index in
/// <see cref="Holdings"/>.
/// </summary>
public sealed class FundOverlapSnapshotDto
{
    /// <summary>The latest report date of any fund ("Data as of" on the page).</summary>
    public DateOnly AsOf { get; set; }

    /// <summary>The funds the overlap covers, in the configured order, each with the report it was computed from.</summary>
    public List<FundOverlapFundDto> Funds { get; set; } = [];

    /// <summary>The names of the shared holdings, each listed once and referred to by index.</summary>
    public List<string> Holdings { get; set; } = [];

    /// <summary>One entry per pair of <see cref="Funds"/> (first index lower than the second).</summary>
    public List<FundOverlapPairDto> Pairs { get; set; } = [];
}

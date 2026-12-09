namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The overlap of two funds.
/// </summary>
public sealed class FundOverlapPairDto
{
    /// <summary>The first fund: its index in <see cref="FundOverlapSnapshotDto.Funds"/>.</summary>
    public int A { get; set; }

    /// <summary>The second fund: its index in <see cref="FundOverlapSnapshotDto.Funds"/>.</summary>
    public int B { get; set; }

    /// <summary>The overlap by weight, in percent (0 to 100).</summary>
    public decimal Overlap { get; set; }

    /// <summary>
    /// The share of the first fund's net assets in securities the second fund also holds, in percent: how much of the
    /// first fund the second one covers.
    /// </summary>
    public decimal CoveredA { get; set; }

    /// <summary>The share of the second fund's net assets in securities the first fund also holds, in percent.</summary>
    public decimal CoveredB { get; set; }

    /// <summary>How many securities both funds hold.</summary>
    public int SharedCount { get; set; }

    /// <summary>The largest shared holdings, by the smaller of the two weights, largest first.</summary>
    public List<FundOverlapHoldingDto> Shared { get; set; } = [];
}

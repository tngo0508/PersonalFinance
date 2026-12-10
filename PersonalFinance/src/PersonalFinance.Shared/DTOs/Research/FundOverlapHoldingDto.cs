namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One security both funds of a pair hold.
/// </summary>
public sealed class FundOverlapHoldingDto
{
    /// <summary>The holding's name: its index in <see cref="FundOverlapSnapshotDto.Holdings"/>.</summary>
    public int Holding { get; set; }

    /// <summary>Its weight in the first fund (% of net assets).</summary>
    public decimal WeightA { get; set; }

    /// <summary>Its weight in the second fund (% of net assets).</summary>
    public decimal WeightB { get; set; }
}

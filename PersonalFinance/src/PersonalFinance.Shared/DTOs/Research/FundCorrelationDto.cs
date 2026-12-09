namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// How closely two funds' monthly returns moved together over a window.
/// </summary>
public sealed class FundCorrelationDto
{
    /// <summary>The first fund: its index in <see cref="FundReturnsSnapshotDto.Funds"/>.</summary>
    public int A { get; set; }

    /// <summary>The second fund: its index in <see cref="FundReturnsSnapshotDto.Funds"/> (higher than <see cref="A"/>).</summary>
    public int B { get; set; }

    /// <summary>The Pearson correlation of the two funds' monthly returns, from -1 to 1.</summary>
    public decimal Correlation { get; set; }

    /// <summary>The first day of the window's last month: the earlier of the two funds' latest months.</summary>
    public DateOnly End { get; set; }
}

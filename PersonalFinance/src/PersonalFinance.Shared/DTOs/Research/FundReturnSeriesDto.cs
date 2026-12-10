namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One fund's monthly returns, one per calendar month from <see cref="FirstMonth"/> to <see cref="LastMonth"/>.
/// </summary>
public sealed class FundReturnSeriesDto
{
    /// <summary>The fund's ticker, matching a Tracked Fund of the funds dataset.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The first day of the month of the first return.</summary>
    public DateOnly FirstMonth { get; set; }

    /// <summary>The first day of the month of the latest return.</summary>
    public DateOnly LastMonth { get; set; }

    /// <summary>The return of each month in turn, in percent; null for a month no report gives.</summary>
    public List<decimal?> Returns { get; set; } = [];
}

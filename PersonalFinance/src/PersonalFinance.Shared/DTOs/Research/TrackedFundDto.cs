namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One Tracked Fund of the funds dataset.
/// </summary>
public sealed class TrackedFundDto
{
    /// <summary>The fund's ticker, e.g. <c>SPY</c>.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The fund's name for display, e.g. <c>SPDR S&amp;P 500 ETF Trust</c>.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The fund's asset-class role, e.g. <c>US broad</c> or <c>Bonds</c>, or null when none is configured (and in a
    /// snapshot stored before roles existed).
    /// </summary>
    public string? Role { get; set; }
}

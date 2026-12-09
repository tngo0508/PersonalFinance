namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One country's figures in one year.
/// </summary>
public sealed class WorldCountryValueDto
{
    /// <summary>The country's index in <see cref="WorldSnapshotDto.Countries"/>.</summary>
    public int Country { get; set; }

    /// <summary>The market capitalisation of listed domestic companies (current US$, to the dollar).</summary>
    public decimal MarketCap { get; set; }

    /// <summary>The market cap as % of GDP, to one decimal place; null when the World Bank has no GDP for that year.</summary>
    public decimal? PercentOfGdp { get; set; }
}

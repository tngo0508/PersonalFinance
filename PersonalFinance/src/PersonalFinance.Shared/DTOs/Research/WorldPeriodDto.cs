namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One year of the World dataset: the countries with a market cap that year.
/// </summary>
public sealed class WorldPeriodDto
{
    /// <summary>The year, e.g. <c>2024</c>.</summary>
    public string Period { get; set; } = string.Empty;

    /// <summary>The countries with a market cap that year, largest first. A country without one is not listed.</summary>
    public List<WorldCountryValueDto> Countries { get; set; } = [];
}

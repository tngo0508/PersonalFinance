namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A country of the World dataset.
/// </summary>
public sealed class WorldCountryDto
{
    /// <summary>
    /// The ISO 3166-1 numeric code as three digits, e.g. <c>840</c> or <c>076</c>: the id of the country's shape in
    /// the world-atlas map.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>The ISO 3166-1 alpha-3 code the World Bank uses, e.g. <c>USA</c>.</summary>
    public string Iso3 { get; set; } = string.Empty;

    /// <summary>The World Bank's name for the country, e.g. <c>United States</c>.</summary>
    public string Name { get; set; } = string.Empty;
}

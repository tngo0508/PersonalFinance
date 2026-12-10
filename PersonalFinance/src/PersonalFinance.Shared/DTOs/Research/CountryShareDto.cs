namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One issuer country's share of a fund.
/// </summary>
public sealed class CountryShareDto
{
    /// <summary>The ISO 3166-1 alpha-2 code as the fund reports it, e.g. <c>HK</c>.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>The three-digit numeric code the world map's shapes use, e.g. <c>344</c>; null when not in the table.</summary>
    public string? MapId { get; set; }

    /// <summary>The region it counts toward: North America, Latin America, Europe, Asia Pacific, or Middle East &amp; Africa.</summary>
    public string Region { get; set; } = string.Empty;

    /// <summary>The share of the fund's net assets, in percent.</summary>
    public decimal Percent { get; set; }
}

namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A fund's stocks of one country that SEC does not classify.
/// </summary>
public sealed class FundUnclassifiedCountryDto
{
    /// <summary>The ISO alpha-2 code of the country where the issuers are organized, or null when the fund gives none.</summary>
    public string? Country { get; set; }

    /// <summary>The share of the fund's net assets, in percent.</summary>
    public decimal Percent { get; set; }

    /// <summary>How many issuers the fund holds from the country.</summary>
    public int IssuerCount { get; set; }

    /// <summary>The largest issuers (up to ten), largest first.</summary>
    public List<FundNamedShareDto> Issuers { get; set; } = [];
}

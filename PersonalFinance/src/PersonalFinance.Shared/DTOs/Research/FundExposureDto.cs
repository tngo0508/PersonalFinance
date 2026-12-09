namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One fund's exposure, from its latest report.
/// </summary>
public sealed class FundExposureDto
{
    /// <summary>The fund's ticker.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The date the report is as of.</summary>
    public DateOnly ReportDate { get; set; }

    /// <summary>The report's EDGAR accession number, so a refresh knows when a fund has filed a newer one.</summary>
    public string Accession { get; set; } = string.Empty;

    /// <summary>Each issuer country's share of net assets, largest first.</summary>
    public List<CountryShareDto> Countries { get; set; } = [];

    /// <summary>Each currency's share of net assets, largest first.</summary>
    public List<CurrencyShareDto> Currencies { get; set; } = [];

    /// <summary>The share with no country (cash not in the holdings, derivatives reported N/A), in percent.</summary>
    public decimal UnallocatedCountry { get; set; }

    /// <summary>The share with no currency, in percent.</summary>
    public decimal UnallocatedCurrency { get; set; }
}

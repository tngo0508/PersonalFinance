namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One fund's holdings from its latest report, as shares of its net assets in percent. The industry shares sum every
/// holding placed in the industry, so they stay exact although only each industry's largest companies are listed.
/// </summary>
public sealed class FundIndustriesDto
{
    /// <summary>The fund's ticker.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The date the report is as of.</summary>
    public DateOnly ReportDate { get; set; }

    /// <summary>The report's EDGAR accession number, so a refresh knows when a fund has filed a newer one.</summary>
    public string Accession { get; set; } = string.Empty;

    /// <summary>Each industry the fund holds stocks in, largest first.</summary>
    public List<FundIndustryShareDto> Industries { get; set; } = [];

    /// <summary>The largest companies of each industry (up to ten), largest first within each industry.</summary>
    public List<FundCompanyShareDto> Companies { get; set; } = [];

    /// <summary>The stocks SEC does not classify (no SEC filer, or a filer with no SIC code), by issuer country.</summary>
    public List<FundUnclassifiedCountryDto> Unclassified { get; set; } = [];

    /// <summary>Bonds and other debt, by issuer type, largest first.</summary>
    public List<FundNamedShareDto> Bonds { get; set; } = [];

    /// <summary>
    /// The rest of the fund in percent: money-market and other short-term investments, derivatives, funds, cash not
    /// reported as a holding, and anything else.
    /// </summary>
    public decimal CashAndOther { get; set; }
}

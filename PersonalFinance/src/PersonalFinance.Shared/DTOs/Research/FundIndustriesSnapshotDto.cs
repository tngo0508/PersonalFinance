namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The Research fund industries dataset, for the Sectors page's basket view: for each Tracked Fund's latest Form
/// N-PORT report, its share of net assets by SEC industry office and SIC industry (over every holding, before any
/// trim) with the largest companies of each industry; then the stocks SEC does not classify, by issuer country; then
/// bonds by issuer type; then cash and other. Holdings are matched to SEC filers by name only, and no security
/// identifier is stored (ADR 0010). Compact for the client: each office, industry and company is listed once and
/// referred to by its index.
/// </summary>
public sealed class FundIndustriesSnapshotDto
{
    /// <summary>The latest report date of any fund ("Data as of" on the page).</summary>
    public DateOnly AsOf { get; set; }

    /// <summary>
    /// What the dataset was built with (the matching rules and the override list), so a refresh rebuilds it when either
    /// changes even if no fund has filed a newer report. Not shown on the page.
    /// </summary>
    public string Signature { get; set; } = string.Empty;

    /// <summary>The SEC industry offices, in SEC office-number order, with offices SEC does not number last.</summary>
    public List<string> Offices { get; set; } = [];

    /// <summary>The SIC industries, each within one office, in office order and then SIC code order.</summary>
    public List<SectorsIndustryDto> Industries { get; set; } = [];

    /// <summary>Every company listed for any fund, in name order.</summary>
    public List<FundIndustryCompanyDto> Companies { get; set; } = [];

    /// <summary>Each fund with a readable latest report, in the configured order.</summary>
    public List<FundIndustriesDto> Funds { get; set; } = [];
}

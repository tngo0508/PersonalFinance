namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A Company Profile (GLOSSARY.md): the identity, reported annual financial statements and recent SEC filings of one
/// SEC-registered company, for information only. Every figure is as the company reported it in US dollars under US
/// GAAP; one it did not report in that form is null, never zero or converted.
/// </summary>
public sealed class CompanyProfileDto
{
    /// <summary>The company's SEC Central Index Key.</summary>
    public long Cik { get; set; }

    /// <summary>The company's name as SEC reports it.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The ticker the profile was looked up by.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The exchange of <see cref="Ticker"/>, or null when SEC reports none.</summary>
    public string? Exchange { get; set; }

    /// <summary>The four-digit SIC industry code, or null.</summary>
    public string? SicCode { get; set; }

    /// <summary>The SIC industry's description, e.g. <c>Services-Prepackaged Software</c>, or null.</summary>
    public string? SicDescription { get; set; }

    /// <summary>The SEC industry office that reviews the company's filings, e.g. <c>Technology</c>, or null.</summary>
    public string? IndustryOffice { get; set; }

    /// <summary>The state or country of incorporation as SEC describes it, e.g. <c>WA</c>, or null.</summary>
    public string? StateOfIncorporation { get; set; }

    /// <summary>The fiscal year end as a day and month, e.g. <c>30 June</c>, or null.</summary>
    public string? FiscalYearEnd { get; set; }

    /// <summary>
    /// True when the company reports figures under the IFRS taxonomy, which this profile does not read, so its
    /// financial figures may be missing.
    /// </summary>
    public bool ReportsUnderIfrs { get; set; }

    /// <summary>The filing date of the latest filing the profile is built from ("Data as of"), or null.</summary>
    public DateOnly? DataAsOf { get; set; }

    /// <summary>Up to ten fiscal years with any reported figure, oldest first.</summary>
    public List<CompanyFiscalYearDto> FiscalYears { get; set; } = [];

    /// <summary>The most recent periodic and current reports, newest first.</summary>
    public List<CompanyFilingDto> Filings { get; set; } = [];

    /// <summary>The company's page of every filing on EDGAR.</summary>
    public string AllFilingsUrl { get; set; } = string.Empty;
}

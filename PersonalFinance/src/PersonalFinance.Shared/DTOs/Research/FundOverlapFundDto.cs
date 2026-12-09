namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One fund of the overlap dataset, with the report its holdings were read from.
/// </summary>
public sealed class FundOverlapFundDto
{
    /// <summary>The fund's ticker, matching a Tracked Fund of the funds dataset.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The date the fund's holdings are as of (its latest report's period date).</summary>
    public DateOnly ReportDate { get; set; }

    /// <summary>The EDGAR accession number of that report, so a refresh knows when a fund has filed a newer one.</summary>
    public string Accession { get; set; } = string.Empty;
}

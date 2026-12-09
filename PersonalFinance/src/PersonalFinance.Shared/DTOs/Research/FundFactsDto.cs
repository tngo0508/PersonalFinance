namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One fund's facts; a fact the sources don't give is null.
/// </summary>
public sealed class FundFactsDto
{
    /// <summary>The fund's ticker.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The fund's net assets in US dollars, from its latest N-PORT report.</summary>
    public decimal? NetAssets { get; set; }

    /// <summary>The date the net assets are as of (that report's date).</summary>
    public DateOnly? NetAssetsAsOf { get; set; }

    /// <summary>The expense ratio of the share class matching the ticker, in percent (0.03 is 0.03%).</summary>
    public decimal? ExpenseRatio { get; set; }

    /// <summary>The last day of the period the expense ratio covers.</summary>
    public DateOnly? ExpenseRatioAsOf { get; set; }

    /// <summary>
    /// The EDGAR accession number of the newest shareholder report read for the fund, so a refresh reads only a newer
    /// one; null when the fund has none.
    /// </summary>
    public string? ShareholderReport { get; set; }
}

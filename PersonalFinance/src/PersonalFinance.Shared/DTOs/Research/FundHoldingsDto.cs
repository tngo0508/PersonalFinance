namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// What one fund held on one report date.
/// </summary>
public sealed class FundHoldingsDto
{
    /// <summary>The fund's ticker, matching an entry of <see cref="FundsSnapshotDto.Funds"/>.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The date the holdings are as of (the report's period date).</summary>
    public DateOnly ReportDate { get; set; }

    /// <summary>The fund's net assets (US$) on the report date.</summary>
    public decimal NetAssets { get; set; }

    /// <summary>How many holdings the report lists.</summary>
    public int HoldingCount { get; set; }

    /// <summary>The holdings by asset category, largest weight first.</summary>
    public List<FundCategoryDto> Categories { get; set; } = [];
}

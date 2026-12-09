namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A company in the fund industries dataset: an SEC filer some fund holds.
/// </summary>
public sealed class FundIndustryCompanyDto
{
    /// <summary>The company's name for display: SEC's name, title-cased when SEC has it in capitals.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The company's first ticker, or null when it has none (e.g. delisted since the report).</summary>
    public string? Ticker { get; set; }

    /// <summary>The company's industry: its index in <see cref="FundIndustriesSnapshotDto.Industries"/>.</summary>
    public int Industry { get; set; }
}

namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A fund's share in one SIC industry.
/// </summary>
public sealed class FundIndustryShareDto
{
    /// <summary>The industry's index in <see cref="FundIndustriesSnapshotDto.Industries"/>.</summary>
    public int Industry { get; set; }

    /// <summary>The share of the fund's net assets, in percent.</summary>
    public decimal Percent { get; set; }

    /// <summary>How many companies the fund holds in the industry.</summary>
    public int CompanyCount { get; set; }
}

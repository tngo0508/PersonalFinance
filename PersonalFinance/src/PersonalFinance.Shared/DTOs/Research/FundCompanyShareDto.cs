namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A fund's share in one company.
/// </summary>
public sealed class FundCompanyShareDto
{
    /// <summary>The company's index in <see cref="FundIndustriesSnapshotDto.Companies"/>.</summary>
    public int Company { get; set; }

    /// <summary>The share of the fund's net assets, in percent.</summary>
    public decimal Percent { get; set; }
}

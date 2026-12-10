namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One holding of a fund.
/// </summary>
public sealed class FundHoldingDto
{
    /// <summary>The issuer's name as the report gives it.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The holding's value as a % of the fund's net assets; negative for a short position.</summary>
    public decimal Percent { get; set; }
}

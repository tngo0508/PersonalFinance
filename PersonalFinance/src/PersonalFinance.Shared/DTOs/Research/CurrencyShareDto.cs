namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One currency's share of a fund.
/// </summary>
public sealed class CurrencyShareDto
{
    /// <summary>The ISO 4217 code, e.g. <c>USD</c>.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>The share of the fund's net assets, in percent.</summary>
    public decimal Percent { get; set; }
}

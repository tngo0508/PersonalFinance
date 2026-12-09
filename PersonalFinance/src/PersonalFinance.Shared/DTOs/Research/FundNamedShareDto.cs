namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A share of a fund with a name: an issuer, or a bond issuer type.
/// </summary>
public sealed class FundNamedShareDto
{
    /// <summary>The name for display.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The share of the fund's net assets, in percent.</summary>
    public decimal Percent { get; set; }
}

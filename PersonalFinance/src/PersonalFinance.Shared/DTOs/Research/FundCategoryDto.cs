namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One N-PORT asset category of a fund's report, with its largest holdings.
/// </summary>
public sealed class FundCategoryDto
{
    /// <summary>The N-PORT asset category code, e.g. <c>EC</c>.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>The category for display, e.g. <c>Common equity</c>.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The category's weight: the sum of <see cref="Top"/> and <see cref="OtherPercent"/>.</summary>
    public decimal Percent { get; set; }

    /// <summary>How many holdings the category has.</summary>
    public int HoldingCount { get; set; }

    /// <summary>The category's 25 largest holdings by % of net assets, largest first.</summary>
    public List<FundHoldingDto> Top { get; set; } = [];

    /// <summary>How many holdings are summed into "Other" (0 when the category has 25 or fewer).</summary>
    public int OtherCount { get; set; }

    /// <summary>The summed % of net assets of the holdings outside <see cref="Top"/>.</summary>
    public decimal OtherPercent { get; set; }
}

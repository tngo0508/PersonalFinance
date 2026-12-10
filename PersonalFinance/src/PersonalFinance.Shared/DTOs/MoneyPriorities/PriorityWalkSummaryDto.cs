namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>One row of Earlier results.</summary>
public class PriorityWalkSummaryDto
{
    public int WalkId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public decimal MonthlyAmount { get; set; }
    public string LeafId { get; set; } = string.Empty;
    public string LeafLabel { get; set; } = string.Empty;

    /// <summary>The ISO 4217 currency of the Walk's amounts and every figure worked out from them (ADR 0016).</summary>
    public string CurrencyCode { get; set; } = string.Empty;
}

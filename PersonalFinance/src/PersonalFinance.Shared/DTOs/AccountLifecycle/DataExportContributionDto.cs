namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportContributionDto
{
    public DateOnly Date { get; set; }

    /// <summary>Positive for a deposit, negative for a withdrawal.</summary>
    public decimal Amount { get; set; }

    /// <summary>Regular, Opening (the starting amount) or Adjustment (a balance correction).</summary>
    public string Kind { get; set; } = string.Empty;

    public string? Note { get; set; }
}

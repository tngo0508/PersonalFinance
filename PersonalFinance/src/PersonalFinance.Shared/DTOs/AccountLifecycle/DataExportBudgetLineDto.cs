namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportBudgetLineDto
{
    public int Year { get; set; }

    public int Month { get; set; }

    /// <summary>The Budget Category's name, kept even when the category was deleted later.</summary>
    public string Category { get; set; } = string.Empty;

    public decimal PlannedAmount { get; set; }

    public decimal? ActualOverride { get; set; }
}

namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportBudgetTransactionDto
{
    public DateOnly Date { get; set; }

    /// <summary>The Budget Category's name, kept even when the category was deleted later.</summary>
    public string Category { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Description { get; set; } = string.Empty;
}

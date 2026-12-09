namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportBudgetCategoryDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Expense or Income.</summary>
    public string Kind { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

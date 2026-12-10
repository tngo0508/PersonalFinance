namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportSpreadsheetMonthDto
{
    public string FileName { get; set; } = string.Empty;

    public int Year { get; set; }

    public int Month { get; set; }

    public decimal BudgetedIncome { get; set; }

    public decimal ActualIncome { get; set; }

    public decimal BudgetedExpenses { get; set; }

    public decimal ActualExpenses { get; set; }

    public decimal? StartingBalance { get; set; }

    public decimal? EndingBalance { get; set; }

    public DateTime SyncedAtUtc { get; set; }
}

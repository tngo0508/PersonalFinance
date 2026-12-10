using PersonalFinance.Shared.Helpers;

namespace PersonalFinance.ApiService.Infrastructure;

/// <summary>
/// A source's trend observation: one per synced snapshot for Google Sheet, one per available month for Budget Tracker.
/// </summary>
public sealed class BudgetTrendRecordData
{
    public int MonthNumber { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal Income { get; set; }
    public decimal Expenses { get; set; }
    public decimal NetSavings => Income - Expenses;

    /// <summary>Actual Savings Rate (see <see cref="FinanceMetrics.ActualSavingsRatePercent"/>).</summary>
    public decimal SavingsRate => FinanceMetrics.ActualSavingsRatePercent(Income, Expenses);
}

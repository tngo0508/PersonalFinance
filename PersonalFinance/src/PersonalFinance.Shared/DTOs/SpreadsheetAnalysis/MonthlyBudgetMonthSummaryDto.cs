using PersonalFinance.Shared.Helpers;

namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

/// <summary>
/// Summary metrics and category details for an individual month.
/// </summary>
public class MonthlyBudgetMonthSummaryDto
{
    public int MonthNumber { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal BudgetedIncome { get; set; }
    public decimal ActualIncome { get; set; }
    public decimal BudgetedExpenses { get; set; }
    public decimal ActualExpenses { get; set; }
    public decimal? StartingBalance { get; set; }
    public decimal? EndingBalance { get; set; }
    public decimal NetSavings => ActualIncome - ActualExpenses;
    public decimal BudgetedNetSavings => BudgetedIncome - BudgetedExpenses;
    /// <summary>Actual Savings Rate for the month.</summary>
    public decimal SavingsRate => FinanceMetrics.ActualSavingsRatePercent(ActualIncome, ActualExpenses);
    public decimal ExpenseVariance => BudgetedExpenses - ActualExpenses;
    public string Status
    {
        get
        {
            if (BudgetedExpenses > 0)
            {
                if (ActualExpenses <= BudgetedExpenses)
                {
                    return "Under Budget";
                }
                if (ActualExpenses <= BudgetedExpenses * 1.05m)
                {
                    return "On Track";
                }
                return "Over Budget";
            }
            return NetSavings >= 0 ? "Under Budget" : "Over Budget";
        }
    }
    public List<MonthlyBudgetCategoryItemDto> Categories { get; set; } = new();
}

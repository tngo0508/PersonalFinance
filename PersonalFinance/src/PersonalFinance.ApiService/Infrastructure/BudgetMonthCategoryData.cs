using PersonalFinance.Shared.Enums;

namespace PersonalFinance.ApiService.Infrastructure;

/// <summary>
/// Per-category normalized budget amount and actual spending/income, in the month's Reporting Currency.
/// </summary>
public sealed class BudgetMonthCategoryData
{
    public string Name { get; set; } = string.Empty;
    public decimal Budgeted { get; set; }
    public decimal Actual { get; set; }
    public BudgetCategoryKind Kind { get; set; } = BudgetCategoryKind.Expense;
}

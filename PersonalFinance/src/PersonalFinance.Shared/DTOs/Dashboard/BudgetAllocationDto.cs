namespace PersonalFinance.Shared.DTOs.Dashboard;

/// <summary>
/// One budget category's planned share of monthly income.
/// </summary>
public class BudgetAllocationDto
{
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Stable, CSS-friendly key for the category ("Debt Repayment" becomes "debt-repayment"), used by the view and
    /// the donut to pick the category's colour token so a category keeps its colour whichever categories are drawn.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    public decimal Percent { get; set; }
    public decimal Amount { get; set; }
}

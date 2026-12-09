namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

/// <summary>
/// Detailed breakdown for a single budget category within a month.
/// </summary>
public class MonthlyBudgetCategoryItemDto
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal BudgetedAmount { get; set; }
    public decimal ActualAmount { get; set; }
    public decimal Variance => BudgetedAmount - ActualAmount;
    public double PercentageUsed => BudgetedAmount > 0 ? (double)(ActualAmount / BudgetedAmount) * 100 : 0;
    public string ColorHex { get; set; } = "#3b82f6";

    public string Status
    {
        get
        {
            if (ActualAmount <= BudgetedAmount * 0.9m)
            {
                return "Within Budget";
            }
            if (ActualAmount <= BudgetedAmount)
            {
                return "Near Limit";
            }
            return "Over Budget";
        }
    }
}

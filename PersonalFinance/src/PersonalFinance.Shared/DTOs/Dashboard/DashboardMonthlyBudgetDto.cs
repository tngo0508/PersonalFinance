using PersonalFinance.Shared.DTOs.Currency;

namespace PersonalFinance.Shared.DTOs.Dashboard;

/// <summary>
/// Provider-backed monthly budget figures (Google Sheet snapshot or Budget Tracker monthly plan) for the most recent month.
/// </summary>
public class DashboardMonthlyBudgetDto
{
    /// <summary>The ISO 4217 currency of the figures: the Reporting Currency (ADR 0016).</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>The rates that brought the month's lines and transactions into the Reporting Currency.</summary>
    public ConversionDto? Conversion { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }
    public string Period { get; set; } = string.Empty;
    public decimal BudgetedIncome { get; set; }
    public decimal ActualIncome { get; set; }
    public decimal BudgetedExpenses { get; set; }
    public decimal ActualExpenses { get; set; }
}

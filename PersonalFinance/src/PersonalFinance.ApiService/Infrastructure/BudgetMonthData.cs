using PersonalFinance.Shared.DTOs.Currency;

namespace PersonalFinance.ApiService.Infrastructure;

/// <summary>
/// Normalized monthly budget data model returned by budget month readers. Every amount is in
/// <see cref="CurrencyCode"/>, the Account's Reporting Currency: the readers convert each stored line, transaction or
/// snapshot at its own month's rate (ADR 0016).
/// </summary>
public sealed class BudgetMonthData
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;

    /// <summary>The ISO 4217 code every amount is in: the Reporting Currency.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>The rates that brought the month's stored amounts into the Reporting Currency.</summary>
    public ConversionDto? Conversion { get; set; }

    /// <summary>Number of source records represented by this month: synced snapshots for Google Sheet, one available month for Budget Tracker.</summary>
    public int SourceRecordCount { get; set; }

    public decimal BudgetedIncome { get; set; }
    public decimal ActualIncome { get; set; }
    public decimal BudgetedExpenses { get; set; }
    public decimal ActualExpenses { get; set; }
    public decimal? StartingBalance { get; set; }
    public decimal? EndingBalance { get; set; }
    public List<BudgetMonthCategoryData> Categories { get; set; } = new();
}

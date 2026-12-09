using PersonalFinance.ApiService.Infrastructure;
using PersonalFinance.Shared.DTOs.Currency;
using PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

namespace PersonalFinance.ApiService.Features.Analysis;

/// <summary>
///     Result DTO for category insights of a specific month.
/// </summary>
public sealed class CategoryInsightsDto
{
    public int Year { get; set; }
    public int MonthNumber { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public List<CategoryBreakdownDto> Categories { get; set; } = new();
    public decimal TotalSpent { get; set; }
    public decimal TotalBudgeted { get; set; }

    /// <summary>The month's actual income, even when no month was requested (the summary then covers the year).</summary>
    public decimal ActualIncome { get; set; }

    /// <summary>The month's actual expenses, from the same month as <see cref="Categories"/>.</summary>
    public decimal ActualExpenses { get; set; }

    /// <summary>The ISO 4217 code every amount is in: the Reporting Currency (ADR 0016).</summary>
    public string ReportingCurrency { get; set; } = string.Empty;

    /// <summary>The rates that brought the month's figures into the Reporting Currency; null when none was needed.</summary>
    public ConversionDto? Conversion { get; set; }
}

using PersonalFinance.ApiService.Infrastructure;
using PersonalFinance.Shared.DTOs.Currency;
using PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

namespace PersonalFinance.ApiService.Features.Analysis;

/// <summary>
///     Result DTO for summary statistics of a specific month.
/// </summary>
public sealed class SummaryStatisticsDto
{
    public int Year { get; set; }
    public int MonthNumber { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetSavings { get; set; }
    public decimal SavingsRate { get; set; }
    public int SnapshotCount { get; set; }

    /// <summary>The ISO 4217 code the totals are in: the Reporting Currency (ADR 0016).</summary>
    public string ReportingCurrency { get; set; } = string.Empty;

    /// <summary>The rates that brought the months' figures into the Reporting Currency; null when none was needed.</summary>
    public ConversionDto? Conversion { get; set; }
}

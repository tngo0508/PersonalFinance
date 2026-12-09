using PersonalFinance.Shared.Contracts;
using PersonalFinance.Shared.Helpers;

namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

/// <summary>
/// Data Transfer Object representing a comprehensive monthly budget report generated for a spreadsheet.
/// </summary>
public class MonthlyBudgetReportDto
{
    public string FileName { get; set; } = string.Empty;
    public string? FileId { get; set; }
    public string Title { get; set; } = string.Empty;

    /// <summary>The ISO 4217 currency of every amount: the connection's, chosen when the folder was connected (ADR 0016).</summary>
    public string CurrencyCode { get; set; } = "USD";
    public int Year { get; set; } = DateTime.UtcNow.Year;
    public decimal TotalAnnualIncome { get; set; }
    public decimal TotalAnnualExpenses { get; set; }
    public decimal TotalAnnualBudgetedIncome => Months.Sum(m => m.BudgetedIncome);
    public decimal TotalAnnualBudgetedExpenses => Months.Sum(m => m.BudgetedExpenses);
    public decimal TotalAnnualSavings => TotalAnnualIncome - TotalAnnualExpenses;
    public decimal TotalAnnualBudgetedSavings => TotalAnnualBudgetedIncome - TotalAnnualBudgetedExpenses;
    /// <summary>Actual Savings Rate for the whole report.</summary>
    public decimal AverageSavingsRate => FinanceMetrics.ActualSavingsRatePercent(TotalAnnualIncome, TotalAnnualExpenses);
    public decimal? StartingBalance => Months.FirstOrDefault(m => m.StartingBalance.HasValue)?.StartingBalance;
    public decimal? EndingBalance => Months.LastOrDefault(m => m.EndingBalance.HasValue)?.EndingBalance;
    public string DataSource { get; set; } = "Google Drive Spreadsheet (Actual Data)";
    public bool IsLiveSpreadsheetData { get; set; } = true;

    /// <summary>
    /// Why the report could not be produced (file unreachable, no budget table, ...). Set only when <see cref="Months"/> is empty.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// <see cref="ErrorMessage"/> keyed, so the Web app can show it in the reader's language (#405). Null when
    /// <see cref="ErrorMessage"/> is null or has no key.
    /// </summary>
    public ApiErrorEntryDto? Error { get; set; }

    public int ParsedRowCount { get; set; }
    public bool IsSingleMonth => Months.Count == 1;
    public string? SingleMonthName => Months.Count == 1 ? Months[0].MonthName : null;
    public List<MonthlyBudgetMonthSummaryDto> Months { get; set; } = new();
}

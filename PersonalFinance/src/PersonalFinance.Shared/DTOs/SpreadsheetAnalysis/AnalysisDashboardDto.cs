using PersonalFinance.Shared.DTOs.BudgetTracker;
using PersonalFinance.Shared.DTOs.Currency;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

/// <summary>Everything the Analysis page shows for a period. Every amount is in <see cref="ReportingCurrency"/> (ADR 0016).</summary>
public class AnalysisDashboardDto
{
    /// <summary>The ISO 4217 code every amount is in: the Account's Reporting Currency.</summary>
    public string ReportingCurrency { get; set; } = string.Empty;

    /// <summary>The rates that brought the period's months into the Reporting Currency; null when none was needed.</summary>
    public ConversionDto? Conversion { get; set; }

    public bool HasData { get; set; }
    public int Year { get; set; }
    public int? Month { get; set; }
    public List<int> AvailableYears { get; set; } = new();
    public List<int> AvailableMonths { get; set; } = new();
    public BudgetDataSource ActiveSource { get; set; } = BudgetDataSource.GoogleSheet;

    /// <summary>How much data each Data Source holds, Google Sheet first; Analysis offers removal for those with data.</summary>
    public List<BudgetDataSourceSummaryDto> SourceSummaries { get; set; } = new();

    public SummaryStatisticsDto? Summary { get; set; }
    public SpendingVelocityDto? Velocity { get; set; }
    public TrendDataDto? Trends { get; set; }
    public CategoryInsightsDto? Categories { get; set; }
    public BudgetVarianceDto? Variance { get; set; }
}

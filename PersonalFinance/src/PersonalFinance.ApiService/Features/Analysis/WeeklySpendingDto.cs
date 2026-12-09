using PersonalFinance.ApiService.Infrastructure;
using PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

namespace PersonalFinance.ApiService.Features.Analysis;

/// <summary>
///     Weekly spending data point for trend analysis.
/// </summary>
public sealed class WeeklySpendingDto
{
    public string WeekLabel { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int WeekNumber { get; set; }
}

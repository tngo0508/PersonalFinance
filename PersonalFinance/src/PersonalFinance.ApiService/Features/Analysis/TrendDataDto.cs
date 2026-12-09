using PersonalFinance.ApiService.Infrastructure;
using PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

namespace PersonalFinance.ApiService.Features.Analysis;

/// <summary>
///     Result DTO for trend data across months in a year.
/// </summary>
public sealed class TrendDataDto
{
    public int Year { get; set; }
    public List<MonthlyTrendPointDto> TrendPoints { get; set; } = new();
}

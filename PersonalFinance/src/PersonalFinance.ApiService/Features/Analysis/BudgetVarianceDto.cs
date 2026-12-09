using PersonalFinance.ApiService.Infrastructure;
using PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

namespace PersonalFinance.ApiService.Features.Analysis;

/// <summary>
///     Result DTO for budget variance analysis ranked by category.
/// </summary>
public sealed class BudgetVarianceDto
{
    public int Year { get; set; }
    public int MonthNumber { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public List<VarianceRankingDto> Rankings { get; set; } = new();
}

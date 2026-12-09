namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

public class BudgetVarianceDto
{
    public int Year { get; set; }
    public int MonthNumber { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public List<VarianceRankingDto> Rankings { get; set; } = new();
}

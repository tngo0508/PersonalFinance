namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

public class TrendDataDto
{
    public int Year { get; set; }
    public List<MonthlyTrendPointDto> TrendPoints { get; set; } = new();
}

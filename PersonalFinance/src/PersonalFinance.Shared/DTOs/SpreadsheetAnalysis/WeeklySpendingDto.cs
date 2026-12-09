namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

public class WeeklySpendingDto
{
    public string WeekLabel { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int WeekNumber { get; set; }
}

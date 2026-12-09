namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

public class MonthlyTrendPointDto
{
    public int MonthNumber { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal Income { get; set; }
    public decimal Expenses { get; set; }
    public decimal NetSavings { get; set; }
    public decimal SavingsRate { get; set; }
}

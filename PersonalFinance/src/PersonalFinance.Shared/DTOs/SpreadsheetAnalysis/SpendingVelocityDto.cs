namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

public class SpendingVelocityDto
{
    public int Year { get; set; }
    public int MonthNumber { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal DailyBurnRate { get; set; }
    public decimal ProjectedMonthlySpend { get; set; }
    public decimal BudgetedExpenses { get; set; }
    public double DaysElapsed { get; set; }
    public double DaysRemaining { get; set; }
    public double BudgetConsumptionPercent { get; set; }
    public double TimeElapsedPercent { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<WeeklySpendingDto> WeeklyTrend { get; set; } = new();
    public List<CategoryVelocityDto> CategoryVelocities { get; set; } = new();
}

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>L2: closing the gap to a 3-month emergency fund, with no growth.</summary>
public class PriorityEmergencyFundFiguresDto
{
    public decimal TargetMonths { get; set; }
    public decimal MonthsCovered { get; set; }
    public decimal MonthlyExpenses { get; set; }
    public decimal TargetAmount { get; set; }
    public decimal Gap { get; set; }
    public int MonthsToClose { get; set; }
}

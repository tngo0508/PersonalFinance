namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>L3: "up to" this much employer match a year; the employer's cap may be lower.</summary>
public class PriorityEmployerMatchFiguresDto
{
    public decimal MatchPercent { get; set; }
    public decimal YearlyMatch { get; set; }
    public decimal AssumedReturnPercent { get; set; }
}

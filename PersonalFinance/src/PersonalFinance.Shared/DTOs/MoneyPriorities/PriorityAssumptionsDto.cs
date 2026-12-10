namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>The fixed, stated assumptions behind every Money Priorities figure. Rates are yearly percentages.</summary>
public class PriorityAssumptionsDto
{
    public decimal BaseReturnPercent { get; set; }
    public decimal ConservativeReturnPercent { get; set; }
    public decimal AggressiveReturnPercent { get; set; }
    public decimal CashYieldPercent { get; set; }
}

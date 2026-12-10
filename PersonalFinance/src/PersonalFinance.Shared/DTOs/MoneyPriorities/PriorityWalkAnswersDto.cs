using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>
/// The answers a Priority Walk stored, with every answer off its path null; the page refills its form from them.
/// </summary>
public class PriorityWalkAnswersDto
{
    public decimal MonthlyAmount { get; set; }
    public string? Purpose { get; set; }
    public decimal DebtApr { get; set; }
    public decimal? DebtBalance { get; set; }
    public decimal? EmergencyFundMonths { get; set; }
    public decimal? MonthlyExpenses { get; set; }
    public bool? HasFullEmployerMatch { get; set; }
    public decimal? EmployerMatchPercent { get; set; }
    public int? HorizonYears { get; set; }
    public RetirementAgeBand? AgeBand { get; set; }
    public bool? AtContributionLimit { get; set; }
}

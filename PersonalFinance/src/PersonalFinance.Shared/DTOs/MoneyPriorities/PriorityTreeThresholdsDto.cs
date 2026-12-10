namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>
/// The Priority Tree's thresholds, for showing and hiding the page's follow-up fields only: the ApiService alone
/// decides the path.
/// </summary>
public class PriorityTreeThresholdsDto
{
    /// <summary>A debt APR at or above this percentage is high-interest (asks for the balance).</summary>
    public decimal HighInterestAprPercent { get; set; }

    /// <summary>An emergency fund under this many months of expenses is short (asks for the monthly expenses).</summary>
    public decimal EmergencyFundTargetMonths { get; set; }

    /// <summary>A horizon over this many years is long (asks for the age range and the contribution limit).</summary>
    public int LongHorizonYears { get; set; }
}

using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>L6: the yearly amount fills the IRA limit, then the 401(k) limit, then a taxable account.</summary>
public class PriorityRetirementSplitDto
{
    /// <summary>The tax year of the IRS limits used (the latest year when the current one has no row yet).</summary>
    public int TaxYear { get; set; }

    public RetirementAgeBand AgeBand { get; set; }
    public decimal YearlyAmount { get; set; }
    public decimal IraLimit { get; set; }
    public decimal EmployeeDeferralLimit { get; set; }
    public decimal ToIra { get; set; }
    public decimal ToEmployeePlan { get; set; }
    public decimal ToTaxable { get; set; }

    /// <summary>The Roth IRA phase-out ranges of that tax year, for the footnote (the page does not ask income).</summary>
    public decimal RothPhaseOutSingleStart { get; set; }

    public decimal RothPhaseOutSingleEnd { get; set; }
    public decimal RothPhaseOutJointStart { get; set; }
    public decimal RothPhaseOutJointEnd { get; set; }
}

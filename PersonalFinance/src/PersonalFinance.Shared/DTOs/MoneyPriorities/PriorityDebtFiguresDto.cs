using PersonalFinance.Shared.Contracts;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>
/// L1: paying the whole monthly amount toward the debt. <see cref="Months"/>, <see cref="TotalInterest"/> and
/// <see cref="FinalPayment"/> are set only when <see cref="Outcome"/> is <see cref="PriorityDebtOutcome.PaidOff"/>;
/// otherwise the page explains the outcome instead of showing figures.
/// </summary>
public class PriorityDebtFiguresDto
{
    public decimal Balance { get; set; }
    public decimal AprPercent { get; set; }

    /// <summary>The assumed investment return the APR is compared against.</summary>
    public decimal AssumedReturnPercent { get; set; }

    public PriorityDebtOutcome Outcome { get; set; }

    /// <summary>The interest the debt accrues in its first month.</summary>
    public decimal FirstMonthInterest { get; set; }

    /// <summary>
    /// The most months a payoff is simulated for; <see cref="PriorityDebtOutcome.LongerThanMaximum"/> means it takes
    /// longer than this.
    /// </summary>
    public int MaximumMonths { get; set; }

    /// <summary><see cref="MaximumMonths"/> in whole years, for the page's sentence about a payoff that takes longer.</summary>
    public int MaximumYears { get; set; }

    public int? Months { get; set; }
    public decimal? TotalInterest { get; set; }

    /// <summary>The last payment, capped at what was owed.</summary>
    public decimal? FinalPayment { get; set; }
}

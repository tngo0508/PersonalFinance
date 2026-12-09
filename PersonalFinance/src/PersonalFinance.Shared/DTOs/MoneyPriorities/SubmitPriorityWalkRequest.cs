using System.Text.Json.Serialization;
using PersonalFinance.Shared.Contracts;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>
/// The answers a user submits for one Priority Walk. A follow-up is read only when its question is on the path the
/// answers lead to; off the path it is ignored (not validated, stored as null). Rates are percentages (22.99 is
/// 22.99%); money is in dollars.
/// </summary>
public class SubmitPriorityWalkRequest
{
    /// <summary>The extra amount each month: over 0, at most 1,000,000. Required.</summary>
    public decimal? MonthlyAmount { get; set; }

    /// <summary>
    /// The ISO 4217 currency of the monthly amount, the debt balance and the monthly expenses, one of
    /// <c>SupportedCurrencies</c>; null means US dollars.
    /// </summary>
    public string? CurrencyCode { get; set; }

    /// <summary>What the user wants the money to do, in their own words; optional, at most 300 characters.</summary>
    public string? Purpose { get; set; }

    /// <summary>Q1: the highest debt APR, 0 to 100; 0 means no debt. Required.</summary>
    public decimal? DebtApr { get; set; }

    /// <summary>Required when the APR is 7% or more: the balance of that debt.</summary>
    public decimal? DebtBalance { get; set; }

    /// <summary>Q2, asked when the APR is under 7%: months of expenses the emergency fund covers, 0 to 120.</summary>
    public decimal? EmergencyFundMonths { get; set; }

    /// <summary>Required when the fund covers under 3 months: monthly expenses.</summary>
    public decimal? MonthlyExpenses { get; set; }

    /// <summary>Q3, asked when the fund covers 3 months or more: getting the full employer match.</summary>
    public bool? HasFullEmployerMatch { get; set; }

    /// <summary>Required when the match is not full: the employer match in percent of pay, 0 to 100.</summary>
    public decimal? EmployerMatchPercent { get; set; }

    /// <summary>Q4, asked when the match is full: years until the money is needed, 1 to 50.</summary>
    public int? HorizonYears { get; set; }

    /// <summary>
    /// Required when the horizon is over 10 years: the age range that sets the IRS catch-up. Always a number on the
    /// wire (1, 2, 3); the attribute overrides Refit's default string enums, which the ApiService cannot bind.
    /// </summary>
    [JsonConverter(typeof(JsonNumberEnumConverter<RetirementAgeBand>))]
    public RetirementAgeBand? AgeBand { get; set; }

    /// <summary>Q5, asked when the horizon is over 10 years: already at the IRS limit for the age range.</summary>
    public bool? AtContributionLimit { get; set; }
}

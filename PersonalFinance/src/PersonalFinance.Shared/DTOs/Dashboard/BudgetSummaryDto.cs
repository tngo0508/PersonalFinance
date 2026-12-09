namespace PersonalFinance.Shared.DTOs.Dashboard;

/// <summary>
/// Summary of budget data for the Dashboard.
/// </summary>
public class BudgetSummaryDto
{
    /// <summary>The ISO 4217 currency of every amount here: the Reporting Currency, or the budget's own when no rate exists.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    public decimal MonthlyIncome { get; set; }
    public decimal? HousingPercent { get; set; }
    public decimal? FoodPercent { get; set; }
    public decimal? TransportationPercent { get; set; }
    public decimal? UtilitiesPercent { get; set; }
    public decimal? InsurancePercent { get; set; }
    public decimal? HealthcarePercent { get; set; }
    public decimal? SavingsPercent { get; set; }
    public decimal? DebtRepaymentPercent { get; set; }
    public decimal? EntertainmentPercent { get; set; }
    public decimal? MiscellaneousPercent { get; set; }
    public string? Period { get; set; }

    /// <summary>All ten budget categories in Budget-page order, each with its percent and dollar amount.</summary>
    public List<BudgetAllocationDto> Allocations { get; set; } = new();

    /// <summary>Sum of all category percentages.</summary>
    public decimal TotalAllocatedPercent { get; set; }

    /// <summary>Percent of monthly income not allocated; null when allocations total 100% or more.</summary>
    public decimal? UnallocatedPercent { get; set; }

    /// <summary>Dollar amount of monthly income not allocated; null when allocations total 100% or more.</summary>
    public decimal? UnallocatedAmount { get; set; }
}

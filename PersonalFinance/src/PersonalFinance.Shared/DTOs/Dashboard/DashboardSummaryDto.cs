using PersonalFinance.Shared.DTOs.Currency;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Dashboard;

/// <summary>
/// Full dashboard summary aggregating all features.
/// </summary>
public class DashboardSummaryDto
{
    public NetWorthSummaryDto? NetWorth { get; set; }
    public BudgetSummaryDto? Budget { get; set; }
    public DashboardMonthlyBudgetDto? MonthlyBudget { get; set; }
    public List<SavingsGoalSummaryDto> SavingsGoals { get; set; } = new();
    public GoalsOverviewDto GoalsOverview { get; set; } = new();
    public List<RecentActivityDto> RecentActivity { get; set; } = new();

    /// <summary>The user's active budget data source.</summary>
    public BudgetDataSource ActiveSource { get; set; } = BudgetDataSource.GoogleSheet;

    /// <summary>True when the user has a non-deleted Google Drive connection (valid or awaiting re-authentication).</summary>
    public bool HasGoogleDriveConnection { get; set; }

    /// <summary>The Account's Reporting Currency, which every total on the Dashboard is in (ADR 0016).</summary>
    public string ReportingCurrency { get; set; } = string.Empty;

    /// <summary>The latest rates that brought the Dashboard's "now" figures into the Reporting Currency.</summary>
    public ConversionDto? Conversion { get; set; }

    /// <summary>The quiet Atelier card (#523); null unless a Lesson is open mid-Journey and the card is not hidden.</summary>
    public DashboardAtelierDto? Atelier { get; set; }
}

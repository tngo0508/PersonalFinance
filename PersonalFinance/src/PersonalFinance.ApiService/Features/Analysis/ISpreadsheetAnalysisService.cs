using PersonalFinance.ApiService.Infrastructure;
using PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.ApiService.Features.Analysis;

/// <summary>
///     Service interface for analyzing spreadsheet budget data stored in the database.
/// </summary>
public interface ISpreadsheetAnalysisService
{
    /// <summary>
    ///     Gets summary statistics for a specific month, aggregating data from all snapshots.
    /// </summary>
    Task<SummaryStatisticsDto?> GetSummaryStatisticsAsync(string userId, int year, int? month = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets spending velocity analysis for a specific month including daily burn rate,
    ///     weekly trend, and per-category budget consumption rate.
    /// </summary>
    Task<SpendingVelocityDto?> GetSpendingVelocityAsync(string userId, int year, int? month = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets month-over-month trend data for a year, showing income, expenses, and savings rate.
    /// </summary>
    Task<TrendDataDto> GetTrendDataAsync(string userId, int year, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets category-level spending insights for a specific month with over/under budget highlights.
    /// </summary>
    Task<CategoryInsightsDto?> GetCategoryInsightsAsync(string userId, int year, int? month = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets budget vs actual variance ranked by category for a specific month.
    /// </summary>
    Task<BudgetVarianceDto?> GetBudgetVarianceAsync(string userId, int year, int? month = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets all available years that have synced data for the user.
    /// </summary>
    Task<List<int>> GetAvailableYearsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets all available months for a given year that have synced data for the user.
    /// </summary>
    Task<List<int>> GetAvailableMonthsAsync(string userId, int year, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets the most recent synced month for the user, or null if no data exists.
    /// </summary>
    Task<(int year, int month)?> GetMostRecentMonthAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets the active budget data source for the user.
    /// </summary>
    Task<BudgetDataSource> GetActiveSourceAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Syncs budget data from a Google Drive spreadsheet to the database.
    /// </summary>
    Task<SyncSpreadsheetBudgetResult> SyncSpreadsheetBudgetAsync(
        string userId,
        int connectionId,
        string fileId,
        string fileName,
        bool overwrite,
        CancellationToken cancellationToken = default);
}

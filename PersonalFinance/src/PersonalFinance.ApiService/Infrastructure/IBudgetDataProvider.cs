using PersonalFinance.Shared.Enums;

namespace PersonalFinance.ApiService.Infrastructure;

/// <summary>
/// Unified budget data provider that delegates to the appropriate reader according to user preference.
/// </summary>
public interface IBudgetDataProvider : IBudgetMonthReader
{
    /// <summary>
    /// Resolves and returns the user's currently active budget data source.
    /// </summary>
    Task<BudgetDataSource> GetActiveSourceAsync(string userId, CancellationToken ct = default);
}

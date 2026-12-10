namespace PersonalFinance.ApiService.Infrastructure;

/// <summary>
/// Common reader interface for retrieving budget months and transactions in a normalized format.
/// </summary>
public interface IBudgetMonthReader
{
    /// <summary>
    /// Gets all available budget months for a user in the given year.
    /// </summary>
    Task<List<BudgetMonthData>> GetMonthsAsync(string userId, int year, CancellationToken ct = default);

    /// <summary>
    /// Gets a specific budget month for a user, or null if no data exists.
    /// </summary>
    Task<BudgetMonthData?> GetMonthAsync(string userId, int year, int month, CancellationToken ct = default);

    /// <summary>
    /// Gets trend observations ordered by month. Sheet snapshots in the same month remain separate observations.
    /// </summary>
    Task<List<BudgetTrendRecordData>> GetTrendRecordsAsync(string userId, int year, CancellationToken ct = default);

    /// <summary>
    /// Gets transactions for a user within a specified date range.
    /// </summary>
    Task<List<BudgetTransactionData>> GetTransactionsAsync(string userId, DateOnly from, DateOnly to, int? take = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets all available years that have budget data for the user.
    /// </summary>
    Task<List<int>> GetAvailableYearsAsync(string userId, CancellationToken ct = default);
}

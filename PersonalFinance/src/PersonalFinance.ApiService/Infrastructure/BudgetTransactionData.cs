namespace PersonalFinance.ApiService.Infrastructure;

/// <summary>
/// Normalized budget transaction data model returned by budget month readers.
/// </summary>
public sealed class BudgetTransactionData
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    /// <summary>The stored amount, in <see cref="CurrencyCode"/>.</summary>
    public decimal Amount { get; set; }

    /// <summary>The ISO 4217 currency of <see cref="Amount"/>.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary><see cref="Amount"/> in the Reporting Currency at the transaction's own day; null when no rate exists.</summary>
    public decimal? ReportingAmount { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; } = "Expense"; // "Expense" or "Income"
}

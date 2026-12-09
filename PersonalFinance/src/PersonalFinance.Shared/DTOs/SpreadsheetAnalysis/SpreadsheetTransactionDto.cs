using PersonalFinance.Shared.Contracts;

namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

/// <summary>
/// A single transaction row from a spreadsheet's Transactions sheet.
/// </summary>
public class SpreadsheetTransactionDto
{
    public const string ExpenseType = "Expense";
    public const string IncomeType = "Income";

    public DateTime? Date { get; set; }

    /// <summary>
    /// Date exactly as written in the sheet, used when it could not be parsed into <see cref="Date"/>.
    /// </summary>
    public string DateText { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// "Expense" or "Income", taken from the section header above the table (defaults to Expense).
    /// </summary>
    public string Type { get; set; } = ExpenseType;
}

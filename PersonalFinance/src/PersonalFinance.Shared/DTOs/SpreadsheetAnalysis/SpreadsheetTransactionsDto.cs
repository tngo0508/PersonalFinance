using PersonalFinance.Shared.Contracts;

namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

/// <summary>
/// Data Transfer Object representing the transaction log read from a spreadsheet's Transactions sheet.
/// </summary>
public class SpreadsheetTransactionsDto
{
    public string FileName { get; set; } = string.Empty;
    public string? FileId { get; set; }
    public string? SheetName { get; set; }

    /// <summary>The ISO 4217 currency of every amount: the connection's, chosen when the folder was connected (ADR 0016).</summary>
    public string CurrencyCode { get; set; } = "USD";
    public string DataSource { get; set; } = "Google Drive Spreadsheet (Actual Data)";
    public bool IsLiveSpreadsheetData { get; set; } = true;
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// <see cref="ErrorMessage"/> keyed, so the Web app can show it in the reader's language (#405). Null when
    /// <see cref="ErrorMessage"/> is null or has no key.
    /// </summary>
    public ApiErrorEntryDto? Error { get; set; }

    public List<SpreadsheetTransactionDto> Transactions { get; set; } = new();
    public decimal TotalExpenses => Transactions.Where(t => t.Type == SpreadsheetTransactionDto.ExpenseType).Sum(t => t.Amount);
    public decimal TotalIncome => Transactions.Where(t => t.Type == SpreadsheetTransactionDto.IncomeType).Sum(t => t.Amount);
    public DateTime? FirstDate => Transactions.Where(t => t.Date.HasValue).Min(t => t.Date);
    public DateTime? LastDate => Transactions.Where(t => t.Date.HasValue).Max(t => t.Date);
}

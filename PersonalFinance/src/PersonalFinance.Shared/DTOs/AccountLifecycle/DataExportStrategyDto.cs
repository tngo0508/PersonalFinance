namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportStrategyDto
{
    public string Category { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Tried { get; set; } = string.Empty;

    public string Happened { get; set; } = string.Empty;

    public string Keeping { get; set; } = string.Empty;

    /// <summary>Pending, Approved or Rejected.</summary>
    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}

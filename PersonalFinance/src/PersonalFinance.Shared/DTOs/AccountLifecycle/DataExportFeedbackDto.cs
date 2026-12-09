namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportFeedbackDto
{
    public string Category { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string? PageUrl { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}

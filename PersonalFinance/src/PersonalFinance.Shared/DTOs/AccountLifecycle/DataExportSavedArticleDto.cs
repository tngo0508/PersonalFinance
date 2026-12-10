namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportSavedArticleDto
{
    public string Title { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string Source { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public DateTime SavedAtUtc { get; set; }
}

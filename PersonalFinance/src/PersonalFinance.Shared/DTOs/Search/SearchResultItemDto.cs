namespace PersonalFinance.Shared.DTOs.Search;

/// <summary>
/// A single Global Search result. <see cref="Date"/> and <see cref="Amount"/> are set for transactions only.
/// </summary>
public class SearchResultItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public DateTime? Date { get; set; }
    public decimal? Amount { get; set; }
}

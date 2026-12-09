namespace PersonalFinance.Shared.DTOs.Watchlist;

/// <summary>
/// A news source the feed reads, offered as a filter.
/// </summary>
public class NewsSourceDto
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

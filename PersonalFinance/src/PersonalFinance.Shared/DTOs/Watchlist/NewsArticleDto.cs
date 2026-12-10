namespace PersonalFinance.Shared.DTOs.Watchlist;

/// <summary>
/// One article from the finance news feed that articles are found in and saved to the Watchlist from.
/// </summary>
public class NewsArticleDto
{
    public string Title { get; set; } = string.Empty;

    /// <summary>The article description with HTML stripped, truncated to 250 characters.</summary>
    public string Description { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    /// <summary>The name of the news source (e.g., "CNN Business").</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// The publisher behind an aggregator's item ("Reuters" for a Google News item), shown beside the source; null
    /// when the source is the publisher.
    /// </summary>
    public string? Publisher { get; set; }

    public string? ImageUrl { get; set; }
    public DateTime PublishedAt { get; set; }

    /// <summary>The article category (e.g., "General", "Investing", "Retirement").</summary>
    public string Category { get; set; } = string.Empty;
}

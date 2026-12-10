using PersonalFinance.Shared.Contracts;

namespace PersonalFinance.Shared.DTOs.News;

/// <summary>
///     Request DTO for summarizing a news article.
/// </summary>
public class NewsArticleSummaryRequestDto
{
    /// <summary>
    ///     The title of the news article to summarize.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    ///     The description/body text of the news article to summarize.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    ///     The article's link. When it is an article of the news feed, the summary is written from the text the feed
    ///     provides for it (the article body where it can be read) rather than from <see cref="Description"/>.
    /// </summary>
    public string? Url { get; set; }
}

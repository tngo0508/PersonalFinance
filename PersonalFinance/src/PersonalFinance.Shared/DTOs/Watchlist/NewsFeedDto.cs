namespace PersonalFinance.Shared.DTOs.Watchlist;

/// <summary>
/// The news feed: the articles matching a <see cref="NewsQueryDto"/>, and the filter options. When the filters are
/// rejected, it is the body of the 400 response: no articles, the reasons in <see cref="Errors"/>, and the filter
/// options, so the page can still offer them.
/// </summary>
public class NewsFeedDto
{
    /// <summary>The articles matching the query, newest first.</summary>
    public List<NewsArticleDto> Articles { get; set; } = [];

    public List<NewsSourceDto> Sources { get; set; } = [];

    /// <summary>The topics some configured source covers, offered as the category filter, in source order.</summary>
    public List<string> Topics { get; set; } = [];

    /// <summary>Why the filters were rejected; empty when they were applied.</summary>
    public List<string> Errors { get; set; } = [];
}

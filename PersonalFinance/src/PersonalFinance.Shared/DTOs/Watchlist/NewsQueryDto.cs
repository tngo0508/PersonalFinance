namespace PersonalFinance.Shared.DTOs.Watchlist;

/// <summary>
/// Filters for the news feed. Every filter is optional and matched ignoring case.
/// </summary>
public class NewsQueryDto
{
    public string? Category { get; set; }
    public string? Source { get; set; }

    /// <summary>Free text matched against the title, description and source.</summary>
    public string? Search { get; set; }
}

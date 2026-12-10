using PersonalFinance.Shared.Contracts;

namespace PersonalFinance.Shared.DTOs.News;

/// <summary>
///     Response DTO containing the AI-generated summary of a news article.
/// </summary>
public class NewsArticleSummaryResponseDto
{
    public string? BudgetWarning { get; set; }
    public string? Disclaimer { get; set; }

    /// <summary>
    ///     The summary as plain text: the TL;DR, the key points as bullets and why it matters, one paragraph each; or
    ///     the fixed message when <see cref="FixedText"/> is set.
    /// </summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>The one-sentence TL;DR; null for a fixed server message.</summary>
    public string? Tldr { get; set; }

    /// <summary>Two to five short key points; empty when the model answered prose or for a fixed message.</summary>
    public List<string> KeyPoints { get; set; } = [];

    /// <summary>One sentence on what the news means for a household's money, with no advice; null when absent.</summary>
    public string? WhyItMatters { get; set; }

    /// <summary>
    ///     What the summary was written from, one of <see cref="NewsSummaryCoverage"/>; null for a fixed message.
    /// </summary>
    public string? Coverage { get; set; }

    /// <summary>
    ///     The keyed entry of <see cref="Summary"/> when it is a fixed server message rather than a model-written summary,
    ///     so the Web app can show it in the reader's language (#381); null for a model summary.
    /// </summary>
    public ApiErrorEntryDto? FixedText { get; set; }

    /// <summary>
    ///     The model used for the summary (e.g., "gpt-4o-mini").
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    ///     Timestamp of the summary generation in UTC.
    /// </summary>
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}

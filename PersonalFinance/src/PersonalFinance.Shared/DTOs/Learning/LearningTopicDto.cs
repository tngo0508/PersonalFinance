namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>One Topic's shelf.</summary>
public sealed class LearningTopicDto
{
    /// <summary>The Topic's slug (<c>borrowing-credit</c>); the Web names it through an i18n key.</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>The Topic's Term Entries, by Term.</summary>
    public List<TermSummaryDto> Terms { get; set; } = [];
}

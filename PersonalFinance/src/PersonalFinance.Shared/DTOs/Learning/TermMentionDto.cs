namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>A word or phrase in the text that names another Term Entry.</summary>
public sealed class TermMentionDto
{
    /// <summary>The words, matched whole and ignoring case.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>The slug of the entry they name.</summary>
    public string Slug { get; set; } = string.Empty;
}

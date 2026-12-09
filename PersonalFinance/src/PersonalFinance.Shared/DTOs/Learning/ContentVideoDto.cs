namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>A Term Entry's video embed.</summary>
public sealed class ContentVideoDto
{
    /// <summary>The video's title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The <c>youtube-nocookie.com/embed/</c> URL.</summary>
    public string Url { get; set; } = string.Empty;
}

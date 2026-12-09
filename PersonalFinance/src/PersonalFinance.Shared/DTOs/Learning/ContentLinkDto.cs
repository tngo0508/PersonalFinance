namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>A Further reading link.</summary>
public sealed class ContentLinkDto
{
    /// <summary>The page's name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The page.</summary>
    public string Url { get; set; } = string.Empty;
}

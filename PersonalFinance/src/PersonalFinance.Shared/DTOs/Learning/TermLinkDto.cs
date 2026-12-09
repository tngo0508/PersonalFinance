namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>A link to another Term Entry.</summary>
public sealed class TermLinkDto
{
    /// <summary>Its slug.</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Its Term in the Language asked for.</summary>
    public string Term { get; set; } = string.Empty;
}

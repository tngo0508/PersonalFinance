namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// An Admin's new Poll. It is stored closed, for the Admin to open when it is ready.
/// </summary>
public sealed class CommunityPollRequestDto
{
    public string Question { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>One of the board's categories (<c>CommunityStrategyLimits.Categories</c>).</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>The options' texts, in the order they are shown.</summary>
    public List<string> Options { get; set; } = new();
}

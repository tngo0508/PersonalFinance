namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// A Poll in the Admin list, open or closed. Unlike what users see, it carries the number of votes.
/// </summary>
public sealed class CommunityPollAdminItemDto
{
    public int Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool IsOpen { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>The options' texts, in the order they are shown.</summary>
    public List<string> Options { get; set; } = new();

    public int VoteCount { get; set; }
}

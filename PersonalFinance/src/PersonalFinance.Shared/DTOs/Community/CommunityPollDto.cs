namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// An open Poll as the viewing Account sees it. It carries no vote totals, so results inform without becoming a
/// scoreboard.
/// </summary>
public sealed class CommunityPollDto
{
    public string Id { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<CommunityPollOptionDto> Options { get; set; } = new();
    public bool IsActive { get; set; } = true;
    public bool HasVoted { get; set; }
    public int? VotedOptionId { get; set; }

    /// <summary>Its shown Comments, oldest first.</summary>
    public List<CommunityCommentDto> Comments { get; set; } = new();
}

namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// Request to add a Comment to a Poll (by its code) or an Approved Strategy (by its id).
/// </summary>
public sealed class CommunityCommentRequestDto
{
    public string Text { get; set; } = string.Empty;
    public string? PollCode { get; set; }
    public int? StrategyId { get; set; }
}

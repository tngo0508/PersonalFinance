using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// Request to give or take back a Reaction: its kind, and exactly one of a Strategy or a Comment.
/// </summary>
public sealed class CommunityReactionRequestDto
{
    public CommunityReactionKind Kind { get; set; }
    public int? StrategyId { get; set; }
    public int? CommentId { get; set; }
}

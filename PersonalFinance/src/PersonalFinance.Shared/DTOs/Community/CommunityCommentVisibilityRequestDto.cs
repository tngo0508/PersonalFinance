namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// An Admin's decision on a Comment: hide it, or show it again.
/// </summary>
public sealed class CommunityCommentVisibilityRequestDto
{
    public bool IsHidden { get; set; }
}

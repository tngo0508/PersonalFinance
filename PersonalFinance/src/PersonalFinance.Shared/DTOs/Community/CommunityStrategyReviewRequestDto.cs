using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// An Admin's decision on a Strategy: Approved or Rejected.
/// </summary>
public sealed class CommunityStrategyReviewRequestDto
{
    public CommunityStrategyStatus Status { get; set; }
}

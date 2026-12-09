using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// A Challenge in the Admin list, with how many Accounts joined it.
/// </summary>
public sealed class CommunityChallengeAdminItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Habit { get; set; } = string.Empty;
    public CommunityChallengePeriod Period { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int MemberCount { get; set; }
}

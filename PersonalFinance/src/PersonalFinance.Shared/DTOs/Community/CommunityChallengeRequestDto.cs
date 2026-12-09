using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// An Admin's new Challenge: a habit, never an amount of money (ADR 0018), over a span of local days.
/// </summary>
public sealed class CommunityChallengeRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Habit { get; set; } = string.Empty;
    public CommunityChallengePeriod Period { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}

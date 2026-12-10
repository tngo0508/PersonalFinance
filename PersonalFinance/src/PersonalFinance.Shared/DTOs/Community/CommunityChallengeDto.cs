using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// A Challenge as the viewing Account sees it: running or about to start. Its Check-ins are the viewer's own and stay
/// private (ADR 0018); of everyone else it shows only how many checked in this period, never who.
/// </summary>
public sealed class CommunityChallengeDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Habit { get; set; } = string.Empty;
    public CommunityChallengePeriod Period { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    /// <summary>
    /// The first day of the period the viewer is in, in its own time zone; null until the Challenge starts.
    /// </summary>
    public DateOnly? CurrentPeriodStart { get; set; }

    /// <summary>Whether the viewer has joined it.</summary>
    public bool IsMember { get; set; }

    /// <summary>Whether the viewer has checked in for the current period.</summary>
    public bool CheckedInThisPeriod { get; set; }

    /// <summary>How many periods in a row the viewer kept, up to the current one; only the viewer sees it.</summary>
    public int Streak { get; set; }

    /// <summary>How many Accounts checked in for the current period, the viewer included.</summary>
    public int CheckedInCount { get; set; }

    /// <summary>How many Accounts joined it, the viewer included.</summary>
    public int MemberCount { get; set; }
}

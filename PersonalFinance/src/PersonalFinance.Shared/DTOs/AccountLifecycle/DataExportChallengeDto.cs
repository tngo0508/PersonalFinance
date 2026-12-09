namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

/// <summary>A Challenge the Account joined and the periods it checked in for.</summary>
public class DataExportChallengeDto
{
    public string Title { get; set; } = string.Empty;

    public string Habit { get; set; } = string.Empty;

    /// <summary>Daily or Weekly.</summary>
    public string Period { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public DateTime JoinedAtUtc { get; set; }

    /// <summary>The IANA time zone its periods are counted in.</summary>
    public string TimeZone { get; set; } = string.Empty;

    /// <summary>The first day of each period the Account checked in for, oldest first.</summary>
    public List<DateOnly> CheckIns { get; set; } = [];
}

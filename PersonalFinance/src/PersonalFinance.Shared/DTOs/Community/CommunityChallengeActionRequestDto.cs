namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// Request to join a Challenge or check in to it, with the browser's time zone, which decides the viewer's local day.
/// </summary>
public sealed class CommunityChallengeActionRequestDto
{
    /// <summary>The IANA time zone (<c>Intl.DateTimeFormat().resolvedOptions().timeZone</c>); UTC when missing or unknown.</summary>
    public string? TimeZone { get; set; }
}

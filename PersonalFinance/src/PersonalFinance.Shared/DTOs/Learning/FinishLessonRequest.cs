namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>What the client posts once every Check question of the open Lesson is answered.</summary>
public sealed class FinishLessonRequest
{
    /// <summary>
    /// The browser's IANA time zone (<c>Asia/Ho_Chi_Minh</c>), which dates the next local midnight. Missing or
    /// unknown means UTC.
    /// </summary>
    public string? TimeZone { get; set; }
}

namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

/// <summary>A finished Lesson of the Journey.</summary>
public class DataExportLessonCompletionDto
{
    public string LessonSlug { get; set; } = string.Empty;

    public DateTime FinishedAtUtc { get; set; }

    /// <summary>The IANA time zone the finish was dated in.</summary>
    public string TimeZone { get; set; } = string.Empty;
}

namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>
/// An Account's Journey (GLOSSARY.md): every Published Lesson with its status, and the Dashboard preference. Titles
/// are in the Language asked for.
/// </summary>
public sealed class JourneyStateDto
{
    /// <summary>At least one Lesson is finished.</summary>
    public bool Started { get; set; }

    /// <summary>Every Lesson is finished: the Journey has ended.</summary>
    public bool Finished { get; set; }

    /// <summary>Whether the Dashboard shows the quiet Atelier card while a Lesson is open.</summary>
    public bool ShowOnDashboard { get; set; }

    /// <summary>Every Lesson, by day.</summary>
    public List<LessonProgressDto> Lessons { get; set; } = [];
}

using PersonalFinance.Shared.DTOs.Learning;

namespace PersonalFinance.Shared.DTOs.Dashboard;

/// <summary>
/// The quiet Atelier card: today's open Lesson, mid-Journey, with the keepsakes so far. Titles are in the Language
/// asked for.
/// </summary>
public class DashboardAtelierDto
{
    /// <summary>The open Lesson's permanent slug, for its Open link.</summary>
    public string LessonSlug { get; set; } = string.Empty;

    /// <summary>Its day on the Journey, from 1.</summary>
    public int Day { get; set; }

    /// <summary>Its title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The finished Lessons' keepsakes, by day.</summary>
    public List<KeepsakeDto> Keepsakes { get; set; } = [];
}

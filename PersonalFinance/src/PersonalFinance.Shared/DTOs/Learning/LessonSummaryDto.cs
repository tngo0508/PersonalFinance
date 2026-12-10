namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>
/// One Lesson of the Journey's outline (GLOSSARY.md), which guests see too: its day, title and keepsake, in the
/// Language asked for.
/// </summary>
public sealed class LessonSummaryDto
{
    /// <summary>The Lesson's permanent slug (<c>borrow-wisely</c>).</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Its day on the Journey, from 1.</summary>
    public int Day { get; set; }

    /// <summary>Its title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The keepsake it places on the desk.</summary>
    public KeepsakeDto Keepsake { get; set; } = new();
}

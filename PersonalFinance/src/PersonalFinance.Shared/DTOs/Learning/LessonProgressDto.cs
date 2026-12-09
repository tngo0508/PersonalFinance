using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>One Lesson's place on the road.</summary>
public sealed class LessonProgressDto
{
    /// <summary>The Lesson's permanent slug.</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Its day on the Journey, from 1.</summary>
    public int Day { get; set; }

    /// <summary>Its title in the Language asked for.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Locked, open or finished.</summary>
    public LessonStatus Status { get; set; }

    /// <summary>When its Check was answered (UTC); null unless finished.</summary>
    public DateTime? FinishedAtUtc { get; set; }

    /// <summary>
    /// When it opens (UTC): the local midnight after the previous Lesson's finish. Null when it is open or finished,
    /// or when the previous Lesson is still unfinished.
    /// </summary>
    public DateTime? OpensAtUtc { get; set; }

    /// <summary>The keepsake a finished Lesson places on the desk.</summary>
    public KeepsakeDto Keepsake { get; set; } = new();
}

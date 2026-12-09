namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>
/// A Published Lesson's content in one Language: the intro, one sheet per Term Entry, the Check, Try it and the
/// keepsake. Public like the Library; the Web shows it only to a signed-in Account whose Lesson is open or finished.
/// </summary>
public sealed class LessonDto
{
    /// <summary>The Lesson's permanent slug.</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Its day on the Journey, from 1.</summary>
    public int Day { get; set; }

    /// <summary>Its title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>A 2–3 sentence intro.</summary>
    public string Intro { get; set; } = string.Empty;

    /// <summary>Its Term Entries, in teaching order.</summary>
    public List<TermEntryDto> Terms { get; set; } = [];

    /// <summary>The Check: 2–3 questions.</summary>
    public List<CheckQuestionDto> Check { get; set; } = [];

    /// <summary>The Try it link into the app.</summary>
    public TryItDto TryIt { get; set; } = new();

    /// <summary>The keepsake a finished Lesson places on the desk.</summary>
    public KeepsakeDto Keepsake { get; set; } = new();
}

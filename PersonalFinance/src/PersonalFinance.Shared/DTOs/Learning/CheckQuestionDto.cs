namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>One question of a Lesson's Check.</summary>
public sealed class CheckQuestionDto
{
    /// <summary><c>myth-or-fact</c> or <c>what-happens-next</c>.</summary>
    public string Format { get; set; } = string.Empty;

    /// <summary>The prompt: 1–2 sentences.</summary>
    public string Prompt { get; set; } = string.Empty;

    /// <summary>The options, in order.</summary>
    public List<string> Options { get; set; } = [];

    /// <summary>The index of the correct option.</summary>
    public int CorrectOption { get; set; }

    /// <summary>Shown after the answer: at most 2 sentences.</summary>
    public string Explanation { get; set; } = string.Empty;
}

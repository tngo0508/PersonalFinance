namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>A Lesson's Try it link to the app feature that puts the idea to work.</summary>
public sealed class TryItDto
{
    /// <summary>The feature's name ("Budget").</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>The app-relative path ("/Budget").</summary>
    public string Url { get; set; } = string.Empty;
}

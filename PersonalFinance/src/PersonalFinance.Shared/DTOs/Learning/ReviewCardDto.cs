namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>One flash card: the Term on the front, its one-liner on the back.</summary>
public sealed class ReviewCardDto
{
    /// <summary>The Term Entry's permanent slug; marking the card posts it back.</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>The Term in the Language asked for.</summary>
    public string Term { get; set; } = string.Empty;

    /// <summary>
    /// The Term in English. A page in another Language shows it under the Term, tying the new word to the one on US
    /// forms; an English page shows nothing there.
    /// </summary>
    public string EnglishTerm { get; set; } = string.Empty;

    /// <summary>The one-liner on the back of the card.</summary>
    public string OneLine { get; set; } = string.Empty;

    /// <summary>The slug of the finished Lesson the Term was taught in.</summary>
    public string LessonSlug { get; set; } = string.Empty;
}

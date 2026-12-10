namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>
/// A Published Term Entry (GLOSSARY.md) in one Language, each text field falling back to English where the Language's
/// file leaves it out.
/// </summary>
public sealed class TermEntryDto
{
    /// <summary>The permanent slug (<c>apr</c>).</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>The Term.</summary>
    public string Term { get; set; } = string.Empty;

    /// <summary>
    /// The Term in English. A page in another Language shows it under the Term, tying the new word to the one on US
    /// forms; an English page shows nothing there.
    /// </summary>
    public string EnglishTerm { get; set; } = string.Empty;

    /// <summary>Abbreviations and synonyms.</summary>
    public List<string> AlsoKnownAs { get; set; } = [];

    /// <summary>The Topic's slug.</summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>In one line; also the page's meta description.</summary>
    public string OneLine { get; set; } = string.Empty;

    /// <summary>The explanation, one paragraph per item.</summary>
    public List<string> Explanation { get; set; } = [];

    /// <summary>Why it matters.</summary>
    public string WhyItMatters { get; set; } = string.Empty;

    /// <summary>A worked example.</summary>
    public string WorkedExample { get; set; } = string.Empty;

    /// <summary>The optional In the US note.</summary>
    public CountryNoteDto? InTheUs { get; set; }

    /// <summary>The optional In Vietnam note.</summary>
    public CountryNoteDto? InVietnam { get; set; }

    /// <summary>The related Term Entries, in the entry's order.</summary>
    public List<TermLinkDto> RelatedTerms { get; set; } = [];

    /// <summary>The cited sources.</summary>
    public List<ContentSourceDto> Sources { get; set; } = [];

    /// <summary>Further reading links.</summary>
    public List<ContentLinkDto> FurtherReading { get; set; } = [];

    /// <summary>The optional privacy-enhanced YouTube embed.</summary>
    public ContentVideoDto? Video { get; set; }

    /// <summary>When the facts were last checked against the sources.</summary>
    public DateOnly LastReviewed { get; set; }

    /// <summary>The Lesson that teaches this entry, or null when no Lesson does yet.</summary>
    public LessonSummaryDto? Lesson { get; set; }

    /// <summary>
    /// The words that name another Term Entry (its Term in this Language, its English Term and its aliases), longest
    /// first, so the page can link the ones its text mentions.
    /// </summary>
    public List<TermMentionDto> Mentions { get; set; } = [];
}

namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>What a book spine and the Library filter need of a Term Entry.</summary>
public sealed class TermSummaryDto
{
    /// <summary>The permanent slug (<c>apr</c>).</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>The Term in the Language asked for.</summary>
    public string Term { get; set; } = string.Empty;

    /// <summary>
    /// The Term in English, which the filter matches whatever the Language; a shelf in another Language shows it under
    /// the Term.
    /// </summary>
    public string EnglishTerm { get; set; } = string.Empty;

    /// <summary>The Term's Vietnamese name, which the filter matches; never shown.</summary>
    public string VietnameseName { get; set; } = string.Empty;

    /// <summary>Abbreviations and synonyms ("APR").</summary>
    public List<string> AlsoKnownAs { get; set; } = [];

    /// <summary>In one line.</summary>
    public string OneLine { get; set; } = string.Empty;
}

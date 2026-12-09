namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>An In the US or In Vietnam note.</summary>
public sealed class CountryNoteDto
{
    /// <summary>The note.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Rules as of this year.</summary>
    public int RulesAsOf { get; set; }

    /// <summary>
    /// The rules may have changed: the entry was reviewed more than 12 months ago, or this is a Tax note whose year is
    /// before the current year.
    /// </summary>
    public bool IsOverdue { get; set; }

    /// <summary>The note's citations.</summary>
    public List<ContentSourceDto> Sources { get; set; } = [];
}

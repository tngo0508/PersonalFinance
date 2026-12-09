namespace PersonalFinance.Shared.DTOs.AiAssistant;

/// <summary>
/// Everything the AI may see when writing a Purpose Note: the Purpose, the answers, the path's labels, the leaf and the
/// computed figures. Nothing else about the Account is sent. Dollar values arrive rounded to whole dollars.
/// </summary>
public class PurposeNoteRequestDto
{
    /// <summary>What the user wants their money to do, in their own words.</summary>
    public string Purpose { get; set; } = string.Empty;

    /// <summary>The answers on the Walk's path.</summary>
    public List<PurposeNoteFactDto> Answers { get; set; } = [];

    /// <summary>The "Your path" sentences, in path order.</summary>
    public List<string> PathLabels { get; set; } = [];

    /// <summary>The suggested priority (the leaf's label).</summary>
    public string LeafLabel { get; set; } = string.Empty;

    /// <summary>The leaf's computed figures.</summary>
    public List<PurposeNoteFactDto> Figures { get; set; } = [];
}

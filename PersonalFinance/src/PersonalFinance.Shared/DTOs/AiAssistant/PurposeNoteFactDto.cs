namespace PersonalFinance.Shared.DTOs.AiAssistant;

/// <summary>One fact handed to the AI for a Purpose Note, already worded for display (e.g. "Debt balance", "$5,000").</summary>
public class PurposeNoteFactDto
{
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

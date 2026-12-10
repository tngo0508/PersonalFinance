using PersonalFinance.Shared.Contracts;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.AiAssistant;

/// <summary>The AI Assistant's answer to a <see cref="PurposeNoteRequestDto"/>.</summary>
public class PurposeNoteResponseDto
{
    /// <summary><see cref="PurposeNoteState.Written"/> with <see cref="Note"/>, or why there is no note.</summary>
    public PurposeNoteState State { get; set; }

    /// <summary>The note, plain text of about 120 words at most; null unless written.</summary>
    public string? Note { get; set; }

    /// <summary>What to show instead of a note; null when written.</summary>
    public string? Message { get; set; }

    /// <summary>
    /// Why the quota refused the note, keyed (ADR 0017): the daily limit or the monthly budget. Set only when
    /// <see cref="State"/> is <see cref="PurposeNoteState.QuotaReached"/>.
    /// </summary>
    public ApiErrorEntryDto? Reason { get; set; }

    /// <summary>The AI disclaimer shown under the note.</summary>
    public string Disclaimer { get; set; } = string.Empty;
}

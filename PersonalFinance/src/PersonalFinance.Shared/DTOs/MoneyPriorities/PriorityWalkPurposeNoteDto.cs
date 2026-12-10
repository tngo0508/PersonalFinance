using PersonalFinance.Shared.Contracts;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>
/// A Priority Walk's Purpose Note, or why it has none (<see cref="State"/>). The note is plain text, shown as text and
/// never as HTML, with <see cref="Disclaimer"/> under it.
/// </summary>
public class PriorityWalkPurposeNoteDto
{
    public int WalkId { get; set; }
    public PurposeNoteState State { get; set; }

    /// <summary>The note; set only when <see cref="State"/> is <see cref="PurposeNoteState.Written"/>.</summary>
    public string? Note { get; set; }

    /// <summary>What to show instead of a note (the invitation, "not available right now", the quota message, the refusal).</summary>
    public string? Message { get; set; }

    /// <summary>
    /// Why the quota refused the note, keyed (ADR 0017): the daily limit or the monthly budget. Set only when
    /// <see cref="State"/> is <see cref="PurposeNoteState.QuotaReached"/>.
    /// </summary>
    public ApiErrorEntryDto? Reason { get; set; }

    /// <summary>The AI disclaimer shown under the note.</summary>
    public string Disclaimer { get; set; } = string.Empty;
}

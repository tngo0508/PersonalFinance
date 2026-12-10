using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// A Reaction toggle's outcome: whether the viewer now holds it, and, on a Strategy only, the kind's new count.
/// </summary>
public sealed class CommunityReactionResultDto
{
    public CommunityReactionKind Kind { get; set; }

    /// <summary>Whether the viewer holds the Reaction after the toggle.</summary>
    public bool ByViewer { get; set; }

    /// <summary>How many Accounts gave the kind to the Strategy; always null for a Comment, which shows no counts.</summary>
    public int? Count { get; set; }
}

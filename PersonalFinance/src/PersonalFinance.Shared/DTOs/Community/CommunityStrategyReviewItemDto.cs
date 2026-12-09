using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// A Strategy in the Admin review queue. <see cref="HasAmount"/> flags one that names a money amount (ADR 0018); the
/// flag never blocks it. Authors are Pseudonyms only, here too.
/// </summary>
public sealed class CommunityStrategyReviewItemDto
{
    public int Id { get; set; }

    /// <summary>The author's Pseudonym, or null once the author is a Former member.</summary>
    public string? AuthorPseudonym { get; set; }

    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Tried { get; set; } = string.Empty;
    public string Happened { get; set; } = string.Empty;
    public string Keeping { get; set; } = string.Empty;
    public CommunityStrategyStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }

    /// <summary>Whether the title or any of the texts holds a money amount by <c>MoneyAmountRule</c>.</summary>
    public bool HasAmount { get; set; }
}

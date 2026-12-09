namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

/// <summary>The state of one Review flash card.</summary>
public class DataExportReviewCardDto
{
    public string TermSlug { get; set; } = string.Empty;

    public bool KnewIt { get; set; }

    public int KnewItStreak { get; set; }

    public DateTime LastShownAtUtc { get; set; }
}

namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>What the client posts when a turned card is marked.</summary>
public sealed class MarkReviewCardRequest
{
    /// <summary><c>true</c> for "Knew it", <c>false</c> for "Not yet".</summary>
    public bool KnewIt { get; set; }
}

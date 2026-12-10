namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// Request to pin a Strategy. It is stored Pending, for an Admin to review.
/// </summary>
public sealed class CommunityStrategyRequestDto
{
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Tried { get; set; } = string.Empty;
    public string Happened { get; set; } = string.Empty;
    public string Keeping { get; set; } = string.Empty;
}

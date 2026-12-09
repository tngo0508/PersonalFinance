namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// An Admin's decision to open a Poll for voting or close it.
/// </summary>
public sealed class CommunityPollStatusRequestDto
{
    public bool IsOpen { get; set; }
}

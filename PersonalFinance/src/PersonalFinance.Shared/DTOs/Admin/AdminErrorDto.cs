namespace PersonalFinance.Shared.DTOs.Admin;

/// <summary>
/// Error payload returned by admin endpoints when an operation is refused.
/// </summary>
public class AdminErrorDto
{
    public string Error { get; set; } = string.Empty;
}

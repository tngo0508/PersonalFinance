namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

/// <summary>
/// Cancels a Deletion Request with the token from the confirmation email.
/// </summary>
public class CancelDeletionRequest
{
    public string Token { get; set; } = string.Empty;
}

namespace PersonalFinance.Shared.DTOs.AccountDeletion;

/// <summary>
/// Cancels a Deletion Request with the token from the confirmation email.
/// </summary>
public class CancelDeletionRequest
{
    public string Token { get; set; } = string.Empty;
}

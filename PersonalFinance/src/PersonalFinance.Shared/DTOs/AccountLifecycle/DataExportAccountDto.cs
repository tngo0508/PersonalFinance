namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

/// <summary>The Account's sign-in identity.</summary>
public class DataExportAccountDto
{
    public string Id { get; set; } = string.Empty;

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public bool EmailConfirmed { get; set; }

    public string? PhoneNumber { get; set; }

    public bool TwoFactorEnabled { get; set; }

    /// <summary>When the Account first accepted the policies at registration (UTC); null for older Accounts.</summary>
    public DateTime? RegisteredAtUtc { get; set; }

    public List<string> Roles { get; set; } = [];

    /// <summary>External sign-in providers linked to the Account, e.g. Google.</summary>
    public List<string> ExternalLogins { get; set; } = [];
}

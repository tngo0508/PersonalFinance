namespace PersonalFinance.Shared.DTOs.Admin;

/// <summary>
/// An account and the roles it holds, shown in the Admin user list. Contains no financial data.
/// </summary>
public class AdminUserDto
{
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool EmailConfirmed { get; set; }

    public List<string> Roles { get; set; } = new();
}

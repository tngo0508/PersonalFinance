namespace PersonalFinance.Shared.DTOs.Admin;

/// <summary>
/// Request body for creating a role.
/// </summary>
public class CreateRoleRequest
{
    public string Name { get; set; } = string.Empty;
}

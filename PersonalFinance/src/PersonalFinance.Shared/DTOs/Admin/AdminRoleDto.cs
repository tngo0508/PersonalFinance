namespace PersonalFinance.Shared.DTOs.Admin;

/// <summary>
/// A role and how many accounts hold it.
/// </summary>
public class AdminRoleDto
{
    public string Name { get; set; } = string.Empty;

    public int UserCount { get; set; }

    /// <summary>
    /// True for roles defined in code (cannot be deleted).
    /// </summary>
    public bool IsBuiltIn { get; set; }
}

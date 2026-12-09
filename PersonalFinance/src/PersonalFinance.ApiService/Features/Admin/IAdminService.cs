using PersonalFinance.Shared.DTOs.Admin;

namespace PersonalFinance.ApiService.Features.Admin;

/// <summary>
/// The Admin pages' account counts and Role management (ADR 0004). Every caller is an Admin: the controller carries
/// the <c>RequireAdmin</c> Policy. Changes return an <see cref="AdminOperationResult"/> (ok, rejected or not found)
/// instead of throwing, so the controller can map each outcome to a status code.
/// </summary>
public interface IAdminService
{
    /// <summary>Counts of Accounts: total, email-confirmed, unconfirmed, and per Role.</summary>
    Task<AdminSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);

    /// <summary>Every Account with its Roles, ordered by email.</summary>
    Task<List<AdminUserDto>> GetUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>Every Role with its member count and whether it is built in (built-in Roles cannot be deleted).</summary>
    Task<List<AdminRoleDto>> GetRolesAsync(CancellationToken cancellationToken = default);

    /// <summary>Creates a Role. Rejected when the name is invalid or already taken.</summary>
    Task<AdminOperationResult> CreateRoleAsync(string roleName);

    /// <summary>Deletes a Role. Rejected for a built-in Role or one that still has members.</summary>
    Task<AdminOperationResult> DeleteRoleAsync(string roleName);

    /// <summary>Gives an Account a Role. Succeeds without change when the Account already has it.</summary>
    Task<AdminOperationResult> AssignRoleAsync(string userId, string roleName);

    /// <summary>
    /// Takes a Role away from an Account. Rejected when it would remove the Admin Role from the acting Admin's own
    /// Account or from the last Admin, so the app can never be left without one.
    /// </summary>
    Task<AdminOperationResult> RemoveRoleAsync(string actingUserId, string userId, string roleName);
}

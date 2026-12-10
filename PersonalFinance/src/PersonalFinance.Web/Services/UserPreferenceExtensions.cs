using System.Security.Claims;
using PersonalFinance.Shared.Constants;

namespace PersonalFinance.Web.Services;

/// <summary>
/// Lookups on <see cref="IUserPreferenceService"/> that start from the signed-in user rather than from an Account id,
/// so controllers do not each repeat the "read the id claim, then ask" steps.
/// </summary>
internal static class UserPreferenceExtensions
{
    /// <summary>
    /// The Reporting Currency of the Account behind <paramref name="user"/> (a controller's <c>User</c>); US dollars
    /// when the request carries no Account id.
    /// </summary>
    public static async Task<string> GetReportingCurrencyForAsync(this IUserPreferenceService preferences,
        ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        string? userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return SupportedCurrencies.DefaultCode;
        }

        return await preferences.GetReportingCurrencyAsync(userId, cancellationToken);
    }
}

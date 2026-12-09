using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace PersonalFinance.ApiService.Infrastructure;

/// <summary>
///     Names used by <see cref="XUserIdAuthenticationHandler" />: the scheme, and the shared-secret header and setting.
/// </summary>
public static class XUserIdAuthenticationDefaults
{
    public const string Scheme = "XUserId";

    /// <summary>Header carrying the shared secret that proves the caller is the Web app.</summary>
    public const string InternalKeyHeader = "X-Internal-Key";

    /// <summary>Configuration key holding the shared secret (<c>Internal:ApiKey</c>).</summary>
    public const string InternalKeyConfig = "Internal:ApiKey";
}

/// <summary>
///     ApiService's only authentication scheme. Web signs the user in with a cookie, then calls ApiService with two
///     headers added by Web's <c>UserIdForwardingHandler</c>: <c>X-User-Id</c> (the Account id) and
///     <c>X-Internal-Key</c> (the shared secret that proves the caller is Web). This handler turns those headers into
///     the <see cref="ClaimsPrincipal" /> that <c>[Authorize]</c> and <c>User.GetUserId()</c> read.
/// </summary>
/// <remarks>
///     The three outcomes:
///     <list type="number">
///         <item>No <c>X-User-Id</c> header (a signed-out visitor): not authenticated, so <c>[Authorize]</c> answers 401.</item>
///         <item>A shared secret is configured and the request's <c>X-Internal-Key</c> does not match it: not
///         authenticated, and a warning is logged.</item>
///         <item>Otherwise: authenticated as that Account, with its Roles loaded from the Identity tables.</item>
///     </list>
///     See "Identity" in <c>docs/ARCHITECTURE.md</c> and ADR 0004.
/// </remarks>
public class XUserIdAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private const string UserIdHeader = "X-User-Id";

    private readonly ILogger<XUserIdAuthenticationHandler> _logger;

    public XUserIdAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory loggerFactory,
        UrlEncoder encoder,
        ILogger<XUserIdAuthenticationHandler> logger)
        : base(options, loggerFactory, encoder)
    {
        _logger = logger;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Outcome 1: no Account id was forwarded. NoResult means "not authenticated" (there is no other scheme to
        // try), so an [Authorize] endpoint answers 401 and an [AllowAnonymous] one still runs.
        if (!Request.Headers.TryGetValue(UserIdHeader, out StringValues userIdValues) ||
            string.IsNullOrEmpty(userIdValues))
        {
            return AuthenticateResult.NoResult();
        }

        // Outcome 2: the shared secret is checked whenever one is configured.
        // FixedTimeEquals compares in constant time, so response timing does not leak how much of the key matched.
        string? configuredKey = Context.RequestServices.GetService<IConfiguration>()?[XUserIdAuthenticationDefaults.InternalKeyConfig];
        bool keyConfigured = !string.IsNullOrEmpty(configuredKey);
        if (keyConfigured)
        {
            // A configured shared secret is mandatory: callers without it are not authenticated at all.
            string supplied = Request.Headers[XUserIdAuthenticationDefaults.InternalKeyHeader].FirstOrDefault() ?? string.Empty;
            if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(supplied), Encoding.UTF8.GetBytes(configuredKey!)))
            {
                _logger.LogWarning("Rejected X-User-Id request with a missing or invalid internal key.");
                return AuthenticateResult.NoResult();
            }
        }

        // Outcome 3: build the principal for this Account.
        string userId = userIdValues.First() ?? string.Empty;
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, userId)
        };

        // Roles are always read from the database on every request; a client-supplied roles header is never trusted.
        // They are only attached when the caller proved itself with the shared secret (or in Development),
        // because X-User-Id alone is spoofable when the API is reachable from outside.
        bool isDevelopment = Context.RequestServices.GetService<IHostEnvironment>()?.IsDevelopment() == true;
        UserManager<IdentityUser>? userManager = Context.RequestServices.GetService<UserManager<IdentityUser>>();
        if (userManager is not null && (keyConfigured || isDevelopment))
        {
            IdentityUser? user = await userManager.FindByIdAsync(userId);
            if (user is not null)
            {
                IList<string> roles = await userManager.GetRolesAsync(user);
                claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
            }
        }

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug("Authenticated user {UserId} via X-User-Id header.", userId);
        }
        return AuthenticateResult.Success(ticket);
    }
}

using System.Net.Http.Headers;
using System.Security.Claims;

namespace PersonalFinance.Web.Infrastructure;

/// <summary>
/// Runs on every call Web makes to ApiService (it is attached to each Refit client in
/// <see cref="InternalApiClientExtensions"/>) and adds the two headers ApiService authenticates with:
/// <list type="bullet">
/// <item><c>X-User-Id</c>: the signed-in Account's id, taken from the Identity cookie. Left out for signed-out
/// visitors.</item>
/// <item><c>X-Internal-Key</c>: the shared secret from <c>Internal:ApiKey</c>, which proves the call comes from Web
/// and not from someone who merely knows an Account id. Left out when the secret is not configured (local
/// development).</item>
/// </list>
/// The receiving side is <c>XUserIdAuthenticationHandler</c> in ApiService. See "Identity" in
/// <c>docs/ARCHITECTURE.md</c>.
/// </summary>
public sealed class UserIdForwardingHandler : DelegatingHandler
{
    private const string UserIdHeader = "X-User-Id";
    private const string InternalKeyHeader = "X-Internal-Key";
    private const string InternalKeyConfig = "Internal:ApiKey";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly string? _internalKey;

    public UserIdForwardingHandler(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        _internalKey = configuration[InternalKeyConfig];
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Signed-out visitors are not forwarded as an Account, so ApiService answers 401 instead of
        // serving data for a shared placeholder id.
        string? userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
        {
            request.Headers.Add(UserIdHeader, userId);
        }

        if (!string.IsNullOrEmpty(_internalKey))
        {
            request.Headers.Add(InternalKeyHeader, _internalKey);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}

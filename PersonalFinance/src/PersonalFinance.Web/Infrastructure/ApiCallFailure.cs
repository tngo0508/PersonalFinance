using Refit;

namespace PersonalFinance.Web.Infrastructure;

/// <summary>
/// Answers one question for a controller's <c>catch</c> block: "did the call to ApiService fail?" Use it as the
/// exception filter around a Refit call:
/// <code>
/// catch (Exception ex) when (ApiCallFailure.IsFailure(ex, cancellationToken))
/// {
///     // log, then show the page's own error message
/// }
/// </code>
/// </summary>
internal static class ApiCallFailure
{
    /// <summary>
    /// True when <paramref name="exception"/> is one of the ways a call to ApiService fails and the request is still
    /// wanted:
    /// <list type="bullet">
    /// <item><see cref="ApiException"/>: ApiService answered with an error status (4xx or 5xx).</item>
    /// <item><see cref="HttpRequestException"/>: ApiService could not be reached.</item>
    /// <item><see cref="TaskCanceledException"/>: the call timed out.</item>
    /// </list>
    /// False when <paramref name="cancellationToken"/> is cancelled, which means the browser went away: there is
    /// nobody to show an error to, so the exception is left to end the request quietly. Any other exception is a bug
    /// and is left to the global error handler.
    /// </summary>
    public static bool IsFailure(Exception exception, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return false;
        }

        return exception is ApiException or HttpRequestException or TaskCanceledException;
    }
}

using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PersonalFinance.Shared.Constants;
using PersonalFinance.Shared.Contracts;
using PersonalFinance.Shared.DTOs.Admin;
using PersonalFinance.Shared.DTOs.Community;
using PersonalFinance.Shared.DTOs.Feedback;
using PersonalFinance.Shared.Enums;
using PersonalFinance.Web.Infrastructure;
using PersonalFinance.Web.Models.Admin;
using ApiException = Refit.ApiException;

namespace PersonalFinance.Web.Controllers;

/// <summary>
/// MVC Controller for admin-only pages. Non-admins receive 404.
/// </summary>
[Authorize(Policy = AppPolicies.RequireAdmin)]
public class AdminController : Controller
{
    // TempData keys the Admin views read after a redirect: one success line, one error line.
    private const string MessageKey = "AdminMessage";
    private const string ErrorKey = "AdminError";

    private readonly IAdminApi _adminApi;
    private readonly ICommunityApi _communityApi;
    private readonly IFeedbackApi _feedbackApi;
    private readonly ILogger<AdminController> _logger;
    private readonly IStringLocalizer _localizer;

    /// <param name="localizer">
    /// Resolves ApiService's keyed error messages; the Admin pages themselves are not localized.
    /// </param>
    public AdminController(IAdminApi adminApi, IFeedbackApi feedbackApi, ICommunityApi communityApi,
        ILogger<AdminController> logger, IStringLocalizer localizer)
    {
        _adminApi = adminApi;
        _feedbackApi = feedbackApi;
        _communityApi = communityApi;
        _logger = logger;
        _localizer = localizer;
    }

    /// <summary>
    /// Displays the Admin Dashboard with system-level counts.
    /// </summary>
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var model = new AdminDashboardViewModel
        {
            AppVersion = AppVersion.Current,
            CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty
        };

        try
        {
            model.Summary = await _adminApi.GetSummaryAsync(cancellationToken);
            model.Users = await _adminApi.GetUsersAsync(cancellationToken);
            model.Roles = await _adminApi.GetRolesAsync(cancellationToken);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Failed to load the admin summary.");
            model.LoadFailed = true;
        }

        return View(model);
    }

    /// <summary>
    /// Displays the Feedback inbox, newest first, filtered to <paramref name="status"/> (by default New and
    /// Reviewed; Archived is hidden). A failed load shows the Unavailable State, never an empty inbox.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Feedback(FeedbackStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            List<FeedbackAdminItemDto> items = await _feedbackApi.ListAsync(status, cancellationToken);
            return View(new AdminFeedbackInboxViewModel { Items = items, Status = status });
        }
        catch (Exception ex) when (ApiCallFailure.IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Failed to load the Feedback inbox.");
            Dictionary<string, string> retryRouteValues = status is null
                ? new Dictionary<string, string>()
                : new Dictionary<string, string> { ["status"] = status.Value.ToString() };
            return this.UnavailableView("Feedback inbox", "We couldn't load the Feedback inbox", "Admin",
                nameof(Feedback), retryRouteValues);
        }
    }

    /// <summary>
    /// Sets the Feedback Status of one piece of Feedback, then returns to the inbox with the
    /// <paramref name="filter"/> the Admin was viewing.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeFeedbackStatus(int id, FeedbackStatus status, FeedbackStatus? filter,
        CancellationToken cancellationToken = default)
    {
        await ModerateAsync(
            () => _feedbackApi.ChangeStatusAsync(id, new ChangeFeedbackStatusRequest { Status = status },
                cancellationToken),
            operation: "change the Feedback Status",
            successMessage: $"Feedback marked {status}.",
            notFoundMessage: "That Feedback no longer exists.",
            failureMessage: "The status could not be changed. Try again later.",
            cancellationToken);

        return RedirectToAction(nameof(Feedback), new { status = filter });
    }

    /// <summary>
    /// Displays the Strategy review queue: the Guild Hall Strategies in <paramref name="status"/> (Pending by
    /// default), oldest first, each flagged when it names a money amount. A failed load shows the Unavailable State,
    /// never an empty queue.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Strategies(CommunityStrategyStatus status = CommunityStrategyStatus.Pending,
        CancellationToken cancellationToken = default)
    {
        try
        {
            List<CommunityStrategyReviewItemDto> items = await _communityApi.ListStrategiesForReviewAsync(status,
                cancellationToken);
            return View(new AdminStrategyQueueViewModel { Items = items, Status = status });
        }
        catch (Exception ex) when (ApiCallFailure.IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Failed to load the Strategy review queue.");
            return this.UnavailableView("Strategy review", "We couldn't load the Strategy review queue", "Admin",
                nameof(Strategies), new Dictionary<string, string> { ["status"] = status.ToString() });
        }
    }

    /// <summary>
    /// Approves or rejects one Strategy, then returns to the queue with the <paramref name="filter"/> the Admin was
    /// viewing.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewStrategy(int id, CommunityStrategyStatus status,
        CommunityStrategyStatus filter = CommunityStrategyStatus.Pending, CancellationToken cancellationToken = default)
    {
        await ModerateAsync(
            () => _communityApi.ReviewStrategyAsync(id, new CommunityStrategyReviewRequestDto { Status = status },
                cancellationToken),
            operation: "review a Strategy",
            successMessage: $"Strategy {status.ToString().ToLowerInvariant()}.",
            notFoundMessage: "That Strategy no longer exists.",
            failureMessage: "The Strategy could not be reviewed. Try again later.",
            cancellationToken);

        return RedirectToAction(nameof(Strategies), new { status = filter });
    }

    /// <summary>
    /// Displays the Comment moderation list: the newest Guild Hall Comments, hidden ones included, each flagged when
    /// it names a money amount. Comments go live at once, so this is where an Admin hides a harmful one afterwards.
    /// A failed load shows the Unavailable State, never an empty list.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Comments(CancellationToken cancellationToken = default)
    {
        try
        {
            List<CommunityCommentReviewItemDto> items = await _communityApi.ListCommentsForReviewAsync(cancellationToken);
            return View(new AdminCommentListViewModel { Items = items });
        }
        catch (Exception ex) when (ApiCallFailure.IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Failed to load the Comment moderation list.");
            return this.UnavailableView("Comment moderation", "We couldn't load the Comment moderation list", "Admin",
                nameof(Comments));
        }
    }

    /// <summary>
    /// Hides one Comment from everyone, or shows it again, then returns to the moderation list.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetCommentVisibility(int id, bool hidden, CancellationToken cancellationToken = default)
    {
        await ModerateAsync(
            () => _communityApi.SetCommentVisibilityAsync(id,
                new CommunityCommentVisibilityRequestDto { IsHidden = hidden }, cancellationToken),
            operation: "moderate a Comment",
            successMessage: hidden ? "Comment hidden." : "Comment shown again.",
            notFoundMessage: "That Comment no longer exists.",
            failureMessage: "The Comment could not be updated. Try again later.",
            cancellationToken);

        return RedirectToAction(nameof(Comments));
    }

    /// <summary>
    /// Displays every Guild Hall Poll, open and closed, with the form for writing a new one. A failed load shows the
    /// Unavailable State, never an empty list.
    /// </summary>
    [HttpGet]
    public Task<IActionResult> Polls(CancellationToken cancellationToken = default) =>
        PollsViewAsync(new AdminPollForm(), cancellationToken);

    /// <summary>
    /// Writes a new Poll, stored closed. A rejected form is shown again as typed, with the reason.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePoll(AdminPollForm form, CancellationToken cancellationToken = default)
    {
        List<string> options = form.FilledOptions();
        if (options.Count < CommunityPollLimits.MinOptions)
        {
            ModelState.AddModelError(nameof(AdminPollForm.Options),
                $"Give at least {CommunityPollLimits.MinOptions} options.");
        }

        if (!ModelState.IsValid)
        {
            return await PollsViewAsync(form, cancellationToken);
        }

        try
        {
            await _communityApi.CreatePollAsync(new CommunityPollRequestDto
            {
                Question = form.Question,
                Description = form.Description,
                Category = form.Category,
                Options = options,
            }, cancellationToken);
            TempData[MessageKey] = "Poll saved. It stays closed until you open it.";
            return RedirectToAction(nameof(Polls));
        }
        catch (Exception ex) when (ApiCallFailure.IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Failed to write a Poll.");
            ModelState.AddModelError(string.Empty,
                ApiErrorMessages.ForUser(_localizer, ex, "The Poll could not be saved. Try again later."));
            return await PollsViewAsync(form, cancellationToken);
        }
    }

    /// <summary>
    /// Opens a Poll for voting or closes it, then returns to the Poll list.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPollStatus(int id, bool open, CancellationToken cancellationToken = default)
    {
        await ModerateAsync(
            () => _communityApi.SetPollStatusAsync(id, new CommunityPollStatusRequestDto { IsOpen = open },
                cancellationToken),
            operation: "open or close a Poll",
            successMessage: open ? "Poll opened." : "Poll closed.",
            notFoundMessage: "That Poll no longer exists.",
            failureMessage: "The Poll could not be updated. Try again later.",
            cancellationToken);

        return RedirectToAction(nameof(Polls));
    }

    /// <summary>
    /// Displays every Guild Hall Challenge with the form for writing a new one. A failed load shows the Unavailable
    /// State, never an empty list.
    /// </summary>
    [HttpGet]
    public Task<IActionResult> Challenges(CancellationToken cancellationToken = default) =>
        ChallengesViewAsync(new AdminChallengeForm(), cancellationToken);

    /// <summary>
    /// Writes a new Challenge. A rejected form is shown again as typed, with the reason.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateChallenge(AdminChallengeForm form, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return await ChallengesViewAsync(form, cancellationToken);
        }

        try
        {
            await _communityApi.CreateChallengeAsync(new CommunityChallengeRequestDto
            {
                Title = form.Title,
                Habit = form.Habit,
                Period = form.Period,
                StartDate = form.StartDate!.Value,
                EndDate = form.EndDate!.Value,
            }, cancellationToken);
            TempData[MessageKey] = "Challenge saved.";
            return RedirectToAction(nameof(Challenges));
        }
        catch (Exception ex) when (ApiCallFailure.IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Failed to write a Challenge.");
            ModelState.AddModelError(string.Empty,
                ApiErrorMessages.ForUser(_localizer, ex, "The Challenge could not be saved. Try again later."));
            return await ChallengesViewAsync(form, cancellationToken);
        }
    }

    /// <summary>
    /// Assigns a role to an account.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> AssignRole(string userId, string roleName, CancellationToken cancellationToken = default)
    {
        return RunAsync(
            () => _adminApi.AssignRoleAsync(userId, roleName, cancellationToken),
            $"Role '{roleName}' assigned.");
    }

    /// <summary>
    /// Removes a role from an account.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> RemoveRole(string userId, string roleName, CancellationToken cancellationToken = default)
    {
        return RunAsync(
            () => _adminApi.RemoveRoleAsync(userId, roleName, cancellationToken),
            $"Role '{roleName}' removed.");
    }

    /// <summary>
    /// Creates a new role.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CreateRole(string roleName, CancellationToken cancellationToken = default)
    {
        return RunAsync(
            () => _adminApi.CreateRoleAsync(new CreateRoleRequest { Name = roleName ?? string.Empty }, cancellationToken),
            $"Role '{roleName?.Trim()}' created.");
    }

    /// <summary>
    /// Deletes a role that is not built in and has no members.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> DeleteRole(string roleName, CancellationToken cancellationToken = default)
    {
        return RunAsync(
            () => _adminApi.DeleteRoleAsync(roleName, cancellationToken),
            $"Role '{roleName}' deleted.");
    }

    private async Task<IActionResult> PollsViewAsync(AdminPollForm form, CancellationToken cancellationToken)
    {
        try
        {
            List<CommunityPollAdminItemDto> items = await _communityApi.ListPollsAsync(cancellationToken);
            return View(nameof(Polls), new AdminPollListViewModel { Items = items, Form = form });
        }
        catch (Exception ex) when (ApiCallFailure.IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Failed to load the Poll list.");
            return this.UnavailableView("Polls", "We couldn't load the Polls", "Admin", nameof(Polls));
        }
    }

    private async Task<IActionResult> ChallengesViewAsync(AdminChallengeForm form, CancellationToken cancellationToken)
    {
        try
        {
            List<CommunityChallengeAdminItemDto> items = await _communityApi.ListChallengesAsync(cancellationToken);
            return View(nameof(Challenges), new AdminChallengeListViewModel { Items = items, Form = form });
        }
        catch (Exception ex) when (ApiCallFailure.IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Failed to load the Challenge list.");
            return this.UnavailableView("Challenges", "We couldn't load the Challenges", "Admin", nameof(Challenges));
        }
    }

    /// <summary>
    /// Runs one moderation call (Feedback, Strategy, Comment or Poll) and stores its outcome in TempData for the page
    /// the action redirects to: the success message, "no longer exists" when ApiService answers 404, or a general
    /// failure message for any other failed call. The caller does the redirect.
    /// </summary>
    /// <param name="operation">What was attempted, for the log only, e.g. "review a Strategy".</param>
    private async Task ModerateAsync(Func<Task> action, string operation, string successMessage,
        string notFoundMessage, string failureMessage, CancellationToken cancellationToken)
    {
        try
        {
            await action();
            TempData[MessageKey] = successMessage;
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            TempData[ErrorKey] = notFoundMessage;
        }
        catch (Exception ex) when (ApiCallFailure.IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Admin action failed: {Operation}.", operation);
            TempData[ErrorKey] = ApiErrorMessages.ForUser(_localizer, ex, failureMessage);
        }
    }

    /// <summary>
    /// Runs one Role change and returns to the dashboard with its outcome. A rejection (for example "the last Admin
    /// cannot be removed") shows ApiService's own reason.
    /// </summary>
    private async Task<IActionResult> RunAsync(Func<Task> action, string successMessage)
    {
        try
        {
            await action();
            TempData[MessageKey] = successMessage;
        }
        catch (Exception ex) when (ex is ApiException or HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Admin role operation failed.");
            TempData[ErrorKey] = await AdminRejectionAsync(ex)
                                     ?? ApiErrorMessages.ForUser(_localizer, ex, "The operation failed. Try again later.");
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// The English reason of an Admin rejection (a 4xx <see cref="AdminErrorDto"/>), or null for any other failure.
    /// Admin is not localized (ADR 0017), so its own body is read here rather than by <see cref="ApiErrorMessages"/>.
    /// </summary>
    private static async Task<string?> AdminRejectionAsync(Exception ex)
    {
        if (ex is not ApiException { StatusCode: >= HttpStatusCode.BadRequest and < HttpStatusCode.InternalServerError } api)
        {
            return null;
        }

        try
        {
            AdminErrorDto? body = await api.GetContentAsAsync<AdminErrorDto>();
            return string.IsNullOrWhiteSpace(body?.Error) ? null : body.Error;
        }
        catch (Exception parse) when (parse is JsonException or InvalidOperationException)
        {
            return null;
        }
    }
}

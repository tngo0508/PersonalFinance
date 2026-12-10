using System.Reflection;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using PersonalFinance.ApiService.Infrastructure;
using PersonalFinance.Data;
using PersonalFinance.Data.Entities;
using PersonalFinance.Shared.Constants;

namespace PersonalFinance.ApiService.Features.AccountLifecycle;

/// <summary>
/// EF Core implementation of <see cref="IAccountDeletionService"/>. Works on the Identity tables directly through
/// <see cref="AppDbContext"/>, so hiding the data, locking the Account and storing the request are one save.
/// </summary>
internal sealed class AccountDeletionService : IAccountDeletionService
{
    /// <summary>How long a Deletion Request can be cancelled before the Purge.</summary>
    public static readonly TimeSpan GracePeriod = TimeSpan.FromDays(30);

    private const int CancelTokenBytes = 32;

    // Why reflection: a Deletion Request hides (and a cancellation restores) the Account's rows in every
    // AuditableEntity table. The list of those entity types is read from the EF model at run time, so a new entity
    // is covered without touching this class. But _db.Set<TEntity>() needs the type at compile time, so the generic
    // methods HideRowsAsync<TEntity> and RestoreRowsAsync<TEntity> are looked up once here and called through
    // InvokeAsync, once per entity type. "Find usages" on those two methods therefore shows no direct caller.
    private static readonly MethodInfo HideRowsMethod =
        typeof(AccountDeletionService).GetMethod(nameof(HideRowsAsync),
            BindingFlags.NonPublic | BindingFlags.Instance)!;

    private static readonly MethodInfo RestoreRowsMethod =
        typeof(AccountDeletionService).GetMethod(nameof(RestoreRowsAsync),
            BindingFlags.NonPublic | BindingFlags.Instance)!;

    private readonly AppDbContext _db;
    private readonly TimeProvider _timeProvider;

    public AccountDeletionService(AppDbContext db, TimeProvider timeProvider)
    {
        _db = db;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<DeletionRequestResult> RequestAsync(string userId, CancellationToken cancellationToken = default)
    {
        // The last-Admin check and the request must not interleave with another Admin leaving (ADR 0004).
        await AdminRoleLock.Instance.WaitAsync(cancellationToken);
        try
        {
            return await RequestCoreAsync(userId, cancellationToken);
        }
        finally
        {
            AdminRoleLock.Instance.Release();
        }
    }

    /// <inheritdoc />
    public async Task<bool> CancelAsync(string token, CancellationToken cancellationToken = default)
    {
        string tokenHash = HashToken(token);
        DateTime now = UtcNow();
        DeletionRequest? request = await _db.DeletionRequests.FirstOrDefaultAsync(r =>
            r.CancelTokenHash == tokenHash
            && r.Status == DeletionRequestStatus.Pending
            && r.PurgeAfter > now, cancellationToken);
        if (request is null)
        {
            return false;
        }

        foreach (Type type in HiddenEntityTypes())
        {
            await InvokeAsync(RestoreRowsMethod, type, request.UserId, request.RequestedAt, cancellationToken);
        }

        IdentityUser? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is not null)
        {
            user.LockoutEnd = null;
            RotateStamps(user);
        }

        request.Status = DeletionRequestStatus.Cancelled;
        request.CancelledAt = now;
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Status is a concurrency token: another cancel, or the Purge, changed this request first.
            return false;
        }

        return true;
    }

    /// <summary>
    /// The user-owned entity types a Deletion Request hides and a cancel restores: every <see cref="AuditableEntity"/>
    /// except <see cref="AiUsageRecord"/>, the AI spend ledger that is never soft-deleted and that the Purge handles.
    /// Internal so tests can check every new user-owned entity is covered.
    /// </summary>
    internal IReadOnlyList<Type> HiddenEntityTypes() =>
        _db.Model.GetEntityTypes()
            .Select(t => t.ClrType)
            .Where(t => typeof(AuditableEntity).IsAssignableFrom(t) && t != typeof(AiUsageRecord))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();

    private async Task<DeletionRequestResult> RequestCoreAsync(string userId, CancellationToken cancellationToken)
    {
        IdentityUser? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
        {
            return DeletionRequestResult.Refused(DeletionRequestOutcome.AccountNotFound);
        }

        if (await _db.DeletionRequests.AnyAsync(
                r => r.UserId == userId && r.Status == DeletionRequestStatus.Pending, cancellationToken))
        {
            return DeletionRequestResult.Refused(DeletionRequestOutcome.AlreadyPending);
        }

        if (await IsLastAdminAsync(userId, cancellationToken))
        {
            return DeletionRequestResult.Refused(DeletionRequestOutcome.LastAdmin);
        }

        // Whole milliseconds, so the stamp round-trips exactly through any datetime2 precision.
        DateTime now = UtcNow();
        var stamp = new DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerMillisecond, DateTimeKind.Utc);
        foreach (Type type in HiddenEntityTypes())
        {
            await InvokeAsync(HideRowsMethod, type, userId, stamp, cancellationToken);
        }

        // Lockout also stops external (Google) sign-in; the new security stamp ends other signed-in sessions at
        // their next validation.
        user.LockoutEnabled = true;
        user.LockoutEnd = DateTimeOffset.MaxValue;
        RotateStamps(user);

        string token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(CancelTokenBytes));
        DateTime purgeAfter = stamp + GracePeriod;
        _db.DeletionRequests.Add(new DeletionRequest
        {
            UserId = userId,
            RequestedAt = stamp,
            PurgeAfter = purgeAfter,
            CancelTokenHash = HashToken(token)
        });

        await _db.SaveChangesAsync(cancellationToken);
        return DeletionRequestResult.Accepted(token, purgeAfter);
    }

    /// <summary>
    /// True when <paramref name="userId"/> holds the Admin Role and no other Admin remains outside a pending
    /// Deletion Request.
    /// </summary>
    private async Task<bool> IsLastAdminAsync(string userId, CancellationToken cancellationToken) =>
        await AdminIdsQuery().AnyAsync(id => id == userId, cancellationToken)
        && !await OtherStayingAdminsQuery(userId).AnyAsync(cancellationToken);

    /// <summary>
    /// The other Admins who are not leaving (no pending Deletion Request). Internal so tests can check it translates
    /// to Azure SQL.
    /// </summary>
    internal IQueryable<string> OtherStayingAdminsQuery(string userId) =>
        AdminIdsQuery().Where(id => id != userId && !_db.DeletionRequests.Any(r =>
            r.UserId == id && r.Status == DeletionRequestStatus.Pending));

    private IQueryable<string> AdminIdsQuery() =>
        from userRole in _db.UserRoles.AsNoTracking()
        join role in _db.Roles.AsNoTracking() on userRole.RoleId equals role.Id
        where role.Name == AppRoles.Admin
        select userRole.UserId;

    /// <summary>
    /// Soft-deletes the Account's live rows of one entity type, all with the same <paramref name="stamp"/>, so a
    /// cancellation can find exactly these rows again. Called by reflection: see <see cref="HideRowsMethod"/>.
    /// </summary>
    private async Task HideRowsAsync<TEntity>(string userId, DateTime stamp, CancellationToken cancellationToken)
        where TEntity : AuditableEntity
    {
        List<TEntity> rows = await _db.Set<TEntity>()
            .Where(e => e.UserId == userId && !e.IsDeleted)
            .ToListAsync(cancellationToken);
        foreach (TEntity? row in rows)
        {
            row.IsDeleted = true;
            row.DeletedAt = stamp;
        }
    }

    /// <summary>
    /// Brings back the rows <see cref="HideRowsAsync{TEntity}"/> hid with this <paramref name="stamp"/>. Rows the
    /// user deleted earlier carry a different <c>DeletedAt</c> and stay deleted. Called by reflection.
    /// </summary>
    private async Task RestoreRowsAsync<TEntity>(string userId, DateTime stamp, CancellationToken cancellationToken)
        where TEntity : AuditableEntity
    {
        List<TEntity> rows = await _db.Set<TEntity>().IgnoreQueryFilters()
            .Where(e => e.UserId == userId && e.IsDeleted && e.DeletedAt == stamp)
            .ToListAsync(cancellationToken);
        foreach (TEntity? row in rows)
        {
            row.IsDeleted = false;
            row.DeletedAt = null;
        }
    }

    /// <summary>
    /// Calls <paramref name="method"/> (<see cref="HideRowsMethod"/> or <see cref="RestoreRowsMethod"/>) for one
    /// entity type. <c>MakeGenericMethod</c> fills in <c>TEntity</c>, <c>Invoke</c> runs it on this instance, and
    /// the result is the <see cref="Task"/> the generic method returned.
    /// </summary>
    private Task InvokeAsync(MethodInfo method, Type entityType, string userId, DateTime stamp,
        CancellationToken cancellationToken) =>
        (Task)method.MakeGenericMethod(entityType).Invoke(this, [userId, stamp, cancellationToken])!;

    private DateTime UtcNow() => _timeProvider.GetUtcNow().UtcDateTime;

    /// <summary>
    /// Identity's stamps, rotated with every direct write to the user row: the security stamp ends other sessions
    /// at their next validation, and the concurrency stamp makes a stale <c>UserManager</c> update fail instead of
    /// silently undoing the lockout.
    /// </summary>
    private static void RotateStamps(IdentityUser user)
    {
        user.SecurityStamp = Guid.NewGuid().ToString("N");
        user.ConcurrencyStamp = Guid.NewGuid().ToString();
    }

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token)));
}

using Microsoft.EntityFrameworkCore;
using PersonalFinance.Data;
using PersonalFinance.Shared.DTOs.AccountLifecycle;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.ApiService.Features.AccountLifecycle;

/// <summary>
/// EF Core implementation of <see cref="IDataExportService"/>. One read-only query per section, each filtered by
/// the Account and ordered deterministically; the global query filters leave out soft-deleted rows.
/// </summary>
internal sealed class DataExportService : IDataExportService
{
    private readonly AppDbContext _db;
    private readonly TimeProvider _timeProvider;

    public DataExportService(AppDbContext db, TimeProvider timeProvider)
    {
        _db = db;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<DataExportDto> ExportAsync(string userId, CancellationToken cancellationToken = default)
    {
        // Consents come first: the Account section dates the Account by its first consent.
        List<DataExportConsentDto> consents = await ConsentsAsync(userId, cancellationToken);

        var export = new DataExportDto
        {
            ExportedAtUtc = _timeProvider.GetUtcNow().UtcDateTime,
            Account = await AccountAsync(userId, consents, cancellationToken),
            Consents = consents
        };

        // One query per section, run one after another: a DbContext cannot run two queries at once.
        export.NetWorthParameters = await NetWorthParametersAsync(userId, cancellationToken);
        export.BudgetAllocations = await BudgetAllocationsAsync(userId, cancellationToken);
        await AddPreferencesAsync(export, userId, cancellationToken);
        export.BudgetCategories = await BudgetCategoriesAsync(userId, cancellationToken);
        export.BudgetMonthLines = await BudgetMonthLinesQuery(userId).ToListAsync(cancellationToken);
        export.BudgetTransactions = await BudgetTransactionsQuery(userId).ToListAsync(cancellationToken);
        export.GoogleDriveConnections = await GoogleDriveConnectionsAsync(userId, cancellationToken);
        export.SpreadsheetMonths = await SpreadsheetMonthsAsync(userId, cancellationToken);
        export.SpreadsheetTransactions = await SpreadsheetTransactionsAsync(userId, cancellationToken);
        export.SavingsGoals = await SavingsGoalsAsync(userId, cancellationToken);
        export.SavedArticles = await SavedArticlesAsync(userId, cancellationToken);
        export.PriorityWalks = await PriorityWalksAsync(userId, cancellationToken);
        export.InvestmentScenarios = await InvestmentScenariosAsync(userId, cancellationToken);
        export.Community = await CommunityAsync(userId, cancellationToken);
        export.Feedback = await FeedbackAsync(userId, cancellationToken);
        export.Notifications = await NotificationsAsync(userId, cancellationToken);
        export.AiUsage = await AiUsageAsync(userId, cancellationToken);
        export.LessonCompletions = await LessonCompletionsAsync(userId, cancellationToken);
        export.ReviewCards = await ReviewCardsAsync(userId, cancellationToken);

        return export;
    }

    /// <summary>Every consent the Account recorded, oldest first.</summary>
    private async Task<List<DataExportConsentDto>> ConsentsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.UserConsents.AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
            .Select(c => new DataExportConsentDto
            {
                PolicyVersion = c.PolicyVersion,
                AcceptedTerms = c.AcceptedTerms,
                AcceptedPrivacy = c.AcceptedPrivacy,
                IpAddress = c.IpAddress,
                CreatedAtUtc = c.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>The saved Net Worth calculator inputs.</summary>
    private async Task<List<DataExportNetWorthDto>> NetWorthParametersAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.NetWorthParameters.AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.Id)
            .Select(p => new DataExportNetWorthDto
            {
                StartingBalance = p.StartingBalance,
                AnnualIncome = p.AnnualIncome,
                AnnualSpending = p.AnnualSpending,
                AnnualSavings = p.AnnualSavings,
                AggressiveSavings = p.AggressiveSavings,
                CurrentAge = p.CurrentAge,
                RetirementAge = p.RetirementAge,
                BaseRoi = p.BaseRoi,
                ConservativeRoi = p.ConservativeRoi,
                AggressiveRoi = p.AggressiveRoi,
                UpdatedAtUtc = p.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>The Budget page's allocations, one row per period.</summary>
    private async Task<List<DataExportBudgetAllocationDto>> BudgetAllocationsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.UserBudgetAllocations.AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.Period).ThenBy(a => a.Id)
            .Select(a => new DataExportBudgetAllocationDto
            {
                Period = a.Period,
                MonthlyIncome = a.MonthlyIncome,
                HousingAmount = a.HousingAmount,
                FoodAmount = a.FoodAmount,
                TransportationAmount = a.TransportationAmount,
                UtilitiesAmount = a.UtilitiesAmount,
                InsuranceAmount = a.InsuranceAmount,
                HealthcareAmount = a.HealthcareAmount,
                SavingsAmount = a.SavingsAmount,
                DebtRepaymentAmount = a.DebtRepaymentAmount,
                EntertainmentAmount = a.EntertainmentAmount,
                MiscellaneousAmount = a.MiscellaneousAmount,
                UpdatedAtUtc = a.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// The Account's settings: its Budget data source, language and whether the dashboard shows the Journey. Each is
    /// left null when the Account never saved one.
    /// </summary>
    private async Task AddPreferencesAsync(DataExportDto export, string userId, CancellationToken cancellationToken)
    {
        BudgetDataSource? source = await _db.UserBudgetSourcePreferences.AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.Id)
            .Select(p => (Shared.Enums.BudgetDataSource?)p.Source)
            .FirstOrDefaultAsync(cancellationToken);
        export.BudgetDataSource = source?.ToString();

        var preference = await _db.UserPreferences.AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.Id)
            .Select(p => new { p.Language, p.ShowJourneyOnDashboard })
            .FirstOrDefaultAsync(cancellationToken);
        export.Language = preference?.Language;
        export.ShowJourneyOnDashboard = preference?.ShowJourneyOnDashboard;
    }

    /// <summary>Live Budget Tracker categories in display order. <c>Kind</c> is an enum, so its name is taken in memory after the query.</summary>
    private async Task<List<DataExportBudgetCategoryDto>> BudgetCategoriesAsync(string userId, CancellationToken cancellationToken)
    {
        return (await _db.BudgetCategories.AsNoTracking()
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.SortOrder).ThenBy(c => c.Id)
                .Select(c => new { c.Id, c.Name, c.Kind, c.SortOrder })
                .ToListAsync(cancellationToken))
            .Select(c => new DataExportBudgetCategoryDto
            { Id = c.Id, Name = c.Name, Kind = c.Kind.ToString(), SortOrder = c.SortOrder })
            .ToList();
    }

    /// <summary>Google Drive connections, without the API key.</summary>
    private async Task<List<DataExportDriveConnectionDto>> GoogleDriveConnectionsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.GoogleDriveConnections.AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.CreatedAtUtc).ThenBy(c => c.Id)
            .Select(c => new DataExportDriveConnectionDto
            {
                Name = c.Name,
                FolderUrl = c.FolderUrl,
                SyncStatus = c.SyncStatus,
                CreatedAtUtc = c.CreatedAtUtc,
                LastSyncedAtUtc = c.LastSyncedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Monthly totals read from the Account's budget spreadsheets.</summary>
    private async Task<List<DataExportSpreadsheetMonthDto>> SpreadsheetMonthsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.SpreadsheetBudgetSnapshots.AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.Year).ThenBy(s => s.MonthNumber).ThenBy(s => s.Id)
            .Select(s => new DataExportSpreadsheetMonthDto
            {
                FileName = s.FileName,
                Year = s.Year,
                Month = s.MonthNumber,
                BudgetedIncome = s.BudgetedIncome,
                ActualIncome = s.ActualIncome,
                BudgetedExpenses = s.BudgetedExpenses,
                ActualExpenses = s.ActualExpenses,
                StartingBalance = s.StartingBalance,
                EndingBalance = s.EndingBalance,
                SyncedAtUtc = s.SyncedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Transactions read from the Account's budget spreadsheets.</summary>
    private async Task<List<DataExportSpreadsheetTransactionDto>> SpreadsheetTransactionsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.SpreadsheetTransactionRecords.AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.Date).ThenBy(t => t.Id)
            .Select(t => new DataExportSpreadsheetTransactionDto
            {
                Date = t.Date,
                Amount = t.Amount,
                Description = t.Description,
                Category = t.Category,
                Type = t.Type
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Savings Goals, each with its Contributions in date order.</summary>
    private async Task<List<DataExportSavingsGoalDto>> SavingsGoalsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.SavingsGoals.AsNoTracking()
            .Where(g => g.UserId == userId)
            .OrderBy(g => g.CreatedAt).ThenBy(g => g.Id)
            .Select(g => new DataExportSavingsGoalDto
            {
                Name = g.Name,
                Description = g.Description,
                TargetAmount = g.TargetAmount,
                CurrentAmount = g.CurrentAmount,
                TargetDate = g.TargetDate,
                IsCompleted = g.IsCompleted,
                CreatedAtUtc = g.CreatedAt,
                Contributions = _db.Contributions
                    .Where(c => c.UserId == userId && c.SavingsGoalId == g.Id)
                    .OrderBy(c => c.Date).ThenBy(c => c.Id)
                    .Select(c => new DataExportContributionDto
                    {
                        Date = c.Date,
                        Amount = c.Amount,
                        Kind = c.Kind.ToString(),
                        Note = c.Note
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Saved Finance News articles, oldest first.</summary>
    private async Task<List<DataExportSavedArticleDto>> SavedArticlesAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.SavedArticles.AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.SavedAtUtc).ThenBy(a => a.Id)
            .Select(a => new DataExportSavedArticleDto
            {
                Title = a.Title,
                Url = a.Url,
                Source = a.Source,
                Category = a.Category,
                Notes = a.Notes,
                SavedAtUtc = a.SavedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Saved Money Priorities walks, oldest first.</summary>
    private async Task<List<DataExportPriorityWalkDto>> PriorityWalksAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.PriorityWalks.AsNoTracking()
            .Where(w => w.UserId == userId)
            .OrderBy(w => w.CreatedAt).ThenBy(w => w.Id)
            .Select(w => new DataExportPriorityWalkDto
            {
                MonthlyAmount = w.MonthlyAmount,
                Purpose = w.Purpose,
                DebtApr = w.DebtApr,
                DebtBalance = w.DebtBalance,
                EmergencyFundMonths = w.EmergencyFundMonths,
                MonthlyExpenses = w.MonthlyExpenses,
                HasFullEmployerMatch = w.HasFullEmployerMatch,
                EmployerMatchPercent = w.EmployerMatchPercent,
                HorizonYears = w.HorizonYears,
                AgeBand = w.AgeBand,
                AtContributionLimit = w.AtContributionLimit,
                TreeVersion = w.TreeVersion,
                LimitsTaxYear = w.LimitsTaxYear,
                Path = w.Path,
                LeafId = w.LeafId,
                PurposeNote = w.PurposeNote,
                CreatedAtUtc = w.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Saved Investment Calculator scenarios. The enums become their names in memory after the query.</summary>
    private async Task<List<DataExportInvestmentScenarioDto>> InvestmentScenariosAsync(string userId, CancellationToken cancellationToken)
    {
        return (await _db.InvestmentScenarios.AsNoTracking()
                .Where(s => s.UserId == userId)
                .OrderBy(s => s.CreatedAt).ThenBy(s => s.Id)
                .ToListAsync(cancellationToken))
            .Select(s => new DataExportInvestmentScenarioDto
            {
                Name = s.Name,
                Note = s.Note,
                Mode = s.Mode.ToString(),
                CurrencyCode = s.CurrencyCode,
                InitialAmount = s.InitialAmount,
                MonthlyContribution = s.MonthlyContribution,
                AssumedReturn = s.AssumedReturn,
                Years = s.Years,
                ContributionIncrease = s.ContributionIncrease,
                Inflation = s.Inflation,
                Fee = s.Fee,
                DelayYears = s.DelayYears,
                StopAfterYear = s.StopAfterYear,
                GoalTarget = s.GoalTarget,
                GoalSolveFor = s.GoalSolveFor?.ToString(),
                CreatedAtUtc = s.CreatedAt,
                UpdatedAtUtc = s.UpdatedAt
            })
            .ToList();
    }

    /// <summary>Feedback the Account sent. The enums become their names in memory after the query.</summary>
    private async Task<List<DataExportFeedbackDto>> FeedbackAsync(string userId, CancellationToken cancellationToken)
    {
        return (await _db.Feedback.AsNoTracking()
                .Where(f => f.UserId == userId)
                .OrderBy(f => f.CreatedAt).ThenBy(f => f.Id)
                .Select(f => new { f.Category, f.Message, f.PageUrl, f.Status, f.CreatedAt })
                .ToListAsync(cancellationToken))
            .Select(f => new DataExportFeedbackDto
            {
                Category = f.Category.ToString(),
                Message = f.Message,
                PageUrl = f.PageUrl,
                Status = f.Status.ToString(),
                CreatedAtUtc = f.CreatedAt
            })
            .ToList();
    }

    /// <summary>The Account's Notifications. <c>Type</c> becomes its name in memory after the query.</summary>
    private async Task<List<DataExportNotificationDto>> NotificationsAsync(string userId, CancellationToken cancellationToken)
    {
        return (await _db.Notifications.AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderBy(n => n.CreatedAt).ThenBy(n => n.Id)
                .Select(n => new { n.Type, n.Title, n.Message, n.IsRead, n.CreatedAt })
                .ToListAsync(cancellationToken))
            .Select(n => new DataExportNotificationDto
            {
                Type = n.Type.ToString(),
                Title = n.Title,
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAtUtc = n.CreatedAt
            })
            .ToList();
    }

    /// <summary>AI usage records. This entity has no global soft-delete filter, so deleted rows are excluded here.</summary>
    private async Task<List<DataExportAiUsageDto>> AiUsageAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.AiUsageRecords.AsNoTracking()
            .Where(r => r.UserId == userId && !r.IsDeleted)
            .OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
            .Select(r => new DataExportAiUsageDto
            {
                Endpoint = r.Endpoint,
                PromptTokens = r.PromptTokens,
                CompletionTokens = r.CompletionTokens,
                EstimatedCostUsd = r.EstimatedCostUsd,
                CreatedAtUtc = r.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>Atelier Lessons the Account finished, oldest first.</summary>
    private async Task<List<DataExportLessonCompletionDto>> LessonCompletionsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.LessonCompletions.AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.FinishedAt).ThenBy(c => c.Id)
            .Select(c => new DataExportLessonCompletionDto
            {
                LessonSlug = c.LessonSlug,
                FinishedAtUtc = c.FinishedAt,
                TimeZone = c.TimeZoneId
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>The Account's Review card states, by Term.</summary>
    private async Task<List<DataExportReviewCardDto>> ReviewCardsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _db.ReviewCardStates.AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.TermSlug).ThenBy(s => s.Id)
            .Select(s => new DataExportReviewCardDto
            {
                TermSlug = s.TermSlug,
                KnewIt = s.KnewIt,
                KnewItStreak = s.KnewItStreak,
                LastShownAtUtc = s.LastShownAt
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Budget Tracker transactions with their category's name, deleted categories included, because a deleted
    /// Budget Category stays visible in past months that used it. <c>IgnoreQueryFilters</c> switches off every
    /// filter in the query, so soft-deleted transactions are excluded explicitly.
    /// Internal so tests can check it translates to Azure SQL.
    /// </summary>
    internal IQueryable<DataExportBudgetTransactionDto> BudgetTransactionsQuery(string userId) =>
        from transaction in _db.BudgetTransactions.IgnoreQueryFilters().AsNoTracking()
        where transaction.UserId == userId && !transaction.IsDeleted
        join category in _db.BudgetCategories.AsNoTracking()
            on transaction.CategoryId equals category.Id into categories
        from category in categories.DefaultIfEmpty()
        orderby transaction.Date, transaction.Id
        select new DataExportBudgetTransactionDto
        {
            Date = transaction.Date,
            Category = category == null ? string.Empty : category.Name,
            Amount = transaction.Amount,
            Description = transaction.Description
        };

    /// <summary>
    /// Budget Tracker Planned amounts and Actual Overrides of live months, with the category's name (deleted
    /// categories included, as for transactions). Filters are off for the whole query, so soft-deleted lines and
    /// months are excluded explicitly. Internal so tests can check it translates to Azure SQL.
    /// </summary>
    internal IQueryable<DataExportBudgetLineDto> BudgetMonthLinesQuery(string userId) =>
        from line in _db.MonthlyBudgetLines.IgnoreQueryFilters().AsNoTracking()
        where line.UserId == userId && !line.IsDeleted
        join plan in _db.MonthlyBudgetPlans.AsNoTracking() on line.PlanId equals plan.Id
        where !plan.IsDeleted
        join category in _db.BudgetCategories.AsNoTracking()
            on line.CategoryId equals category.Id into categories
        from category in categories.DefaultIfEmpty()
        orderby plan.Year, plan.Month, line.Id
        select new DataExportBudgetLineDto
        {
            Year = plan.Year,
            Month = plan.Month,
            Category = category == null ? string.Empty : category.Name,
            PlannedAmount = line.PlannedAmount,
            ActualOverride = line.ActualOverride
        };

    /// <summary>
    /// The Account's poll votes with the poll's question and the chosen option's text.
    /// Internal so tests can check it translates to Azure SQL.
    /// </summary>
    internal IQueryable<DataExportPollVoteDto> PollVotesQuery(string userId) =>
        from vote in _db.CommunityPollVotes.AsNoTracking()
        where vote.UserId == userId
        join poll in _db.CommunityPolls.AsNoTracking() on vote.PollId equals (int?)poll.Id into polls
        from poll in polls.DefaultIfEmpty()
        join option in _db.CommunityPollOptions.AsNoTracking() on vote.OptionId equals (int?)option.Id into options
        from option in options.DefaultIfEmpty()
        orderby vote.CreatedAtUtc, vote.Id
        select new DataExportPollVoteDto
        {
            Question = poll == null ? null : poll.Question,
            Answer = option == null ? null : option.Text,
            CreatedAtUtc = vote.CreatedAtUtc
        };

    /// <summary>
    /// The names of the Account's Roles, in name order. Internal so tests can check it translates to Azure SQL.
    /// </summary>
    internal IQueryable<string> AccountRolesQuery(string userId) =>
        from userRole in _db.UserRoles.AsNoTracking()
        where userRole.UserId == userId
        join role in _db.Roles.AsNoTracking() on userRole.RoleId equals role.Id
        orderby role.Name
        select role.Name ?? string.Empty;

    private async Task<DataExportAccountDto> AccountAsync(string userId, List<DataExportConsentDto> consents,
        CancellationToken cancellationToken)
    {
        DataExportAccountDto account = await _db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new DataExportAccountDto
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email,
                EmailConfirmed = u.EmailConfirmed,
                PhoneNumber = u.PhoneNumber,
                TwoFactorEnabled = u.TwoFactorEnabled
            })
            .FirstOrDefaultAsync(cancellationToken) ?? new DataExportAccountDto { Id = userId };

        // Consent is recorded at registration, so the first consent dates the Account.
        account.RegisteredAtUtc = consents.Count == 0 ? null : consents[0].CreatedAtUtc;
        account.Roles = await AccountRolesQuery(userId).ToListAsync(cancellationToken);
        account.ExternalLogins = await _db.UserLogins.AsNoTracking()
            .Where(l => l.UserId == userId)
            .OrderBy(l => l.LoginProvider).ThenBy(l => l.ProviderKey)
            .Select(l => l.ProviderDisplayName ?? l.LoginProvider)
            .ToListAsync(cancellationToken);
        return account;
    }

    private async Task<DataExportCommunityDto> CommunityAsync(string userId, CancellationToken cancellationToken)
    {
        ILookup<int, DateOnly> checkIns = (await _db.CommunityCheckIns.AsNoTracking()
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.PeriodStart).ThenBy(c => c.Id)
                .Select(c => new { c.ChallengeId, c.PeriodStart })
                .ToListAsync(cancellationToken))
            .ToLookup(c => c.ChallengeId, c => c.PeriodStart);
        var memberships = await (
                from member in _db.CommunityChallengeMembers.AsNoTracking()
                where member.UserId == userId
                join challenge in _db.CommunityChallenges.AsNoTracking() on member.ChallengeId equals challenge.Id
                orderby member.CreatedAt, member.Id
                select new
                {
                    challenge.Id, challenge.Title, challenge.Habit, challenge.Period, challenge.StartDate,
                    challenge.EndDate, member.CreatedAt, member.TimeZoneId
                })
            .ToListAsync(cancellationToken);

        return new DataExportCommunityDto
        {
            Pseudonym = await _db.CommunityPseudonyms.AsNoTracking()
                .Where(p => p.UserId == userId)
                .Select(p => p.Name)
                .FirstOrDefaultAsync(cancellationToken),
            Strategies = (await _db.CommunityStrategies.AsNoTracking()
                    .Where(s => s.UserId == userId)
                    .OrderBy(s => s.CreatedAt).ThenBy(s => s.Id)
                    .Select(s => new { s.Category, s.Title, s.Tried, s.Happened, s.Keeping, s.Status, s.CreatedAt })
                    .ToListAsync(cancellationToken))
                .Select(s => new DataExportStrategyDto
                {
                    Category = s.Category,
                    Title = s.Title,
                    Tried = s.Tried,
                    Happened = s.Happened,
                    Keeping = s.Keeping,
                    Status = s.Status.ToString(),
                    CreatedAtUtc = s.CreatedAt
                })
                .ToList(),
            Comments = await _db.CommunityComments.AsNoTracking()
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.CreatedAtUtc).ThenBy(c => c.Id)
                .Select(c => new DataExportCommentDto
                {
                    Text = c.Text,
                    PollId = c.PollId,
                    StrategyId = c.StrategyId,
                    IsHidden = !c.IsVisible,
                    CreatedAtUtc = c.CreatedAtUtc
                })
                .ToListAsync(cancellationToken),
            Reactions = (await _db.CommunityReactions.AsNoTracking()
                    .Where(r => r.UserId == userId)
                    .OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
                    .Select(r => new { r.Kind, r.StrategyId, r.CommentId, r.CreatedAt })
                    .ToListAsync(cancellationToken))
                .Select(r => new DataExportReactionDto
                {
                    Kind = r.Kind.ToString(),
                    StrategyId = r.StrategyId,
                    CommentId = r.CommentId,
                    CreatedAtUtc = r.CreatedAt
                })
                .ToList(),
            PollVotes = await PollVotesQuery(userId).ToListAsync(cancellationToken),
            Challenges = memberships.Select(m => new DataExportChallengeDto
            {
                Title = m.Title,
                Habit = m.Habit,
                Period = m.Period.ToString(),
                StartDate = m.StartDate,
                EndDate = m.EndDate,
                JoinedAtUtc = m.CreatedAt,
                TimeZone = m.TimeZoneId,
                CheckIns = checkIns[m.Id].ToList()
            }).ToList()
        };
    }
}

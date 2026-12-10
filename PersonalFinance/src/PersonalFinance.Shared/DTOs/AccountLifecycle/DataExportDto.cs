namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

/// <summary>
/// A Data Export: every live record an Account holds in the app, one section per area. Soft-deleted records are
/// left out, and secrets (password hashes, security stamps, Google Drive API keys) are never included. Enum values
/// are written as their names so the downloaded file reads on its own.
/// </summary>
public class DataExportDto
{
    /// <summary>When the export was made (UTC).</summary>
    public DateTime ExportedAtUtc { get; set; }

    public DataExportAccountDto Account { get; set; } = new();

    /// <summary>The Account's policy consents, including the IP address recorded with each.</summary>
    public List<DataExportConsentDto> Consents { get; set; } = [];

    public List<DataExportNetWorthDto> NetWorthParameters { get; set; } = [];

    /// <summary>Budget Planner allocations.</summary>
    public List<DataExportBudgetAllocationDto> BudgetAllocations { get; set; } = [];

    /// <summary>Which Data Source Analysis and the Dashboard show.</summary>
    public string? BudgetDataSource { get; set; }

    /// <summary>The Account's chosen Language (<c>en</c>, <c>vi</c>), or null when it never chose one.</summary>
    public string? Language { get; set; }

    public List<DataExportBudgetCategoryDto> BudgetCategories { get; set; } = [];

    /// <summary>Budget Tracker Planned amounts and Actual Overrides, one row per category per month.</summary>
    public List<DataExportBudgetLineDto> BudgetMonthLines { get; set; } = [];

    public List<DataExportBudgetTransactionDto> BudgetTransactions { get; set; } = [];

    /// <summary>Google Drive connections, without API keys.</summary>
    public List<DataExportDriveConnectionDto> GoogleDriveConnections { get; set; } = [];

    /// <summary>Monthly summaries synced from Google Sheets.</summary>
    public List<DataExportSpreadsheetMonthDto> SpreadsheetMonths { get; set; } = [];

    /// <summary>Transactions synced from Google Sheets.</summary>
    public List<DataExportSpreadsheetTransactionDto> SpreadsheetTransactions { get; set; } = [];

    public List<DataExportSavingsGoalDto> SavingsGoals { get; set; } = [];

    public List<DataExportSavedArticleDto> SavedArticles { get; set; } = [];

    /// <summary>Money Priorities answers, path and Purpose Note; dollar figures are never stored, so none appear.</summary>
    public List<DataExportPriorityWalkDto> PriorityWalks { get; set; } = [];

    /// <summary>Saved Investment Calculator inputs, oldest first; results are never stored, so none appear.</summary>
    public List<DataExportInvestmentScenarioDto> InvestmentScenarios { get; set; } = [];

    public DataExportCommunityDto Community { get; set; } = new();

    public List<DataExportFeedbackDto> Feedback { get; set; } = [];

    public List<DataExportNotificationDto> Notifications { get; set; } = [];

    /// <summary>AI Assistant usage: tokens and estimated cost per request, never the messages.</summary>
    public List<DataExportAiUsageDto> AiUsage { get; set; } = [];

    /// <summary>The Lessons of the Journey the Account finished, oldest first; Check answers are never stored.</summary>
    public List<DataExportLessonCompletionDto> LessonCompletions { get; set; } = [];

    /// <summary>What the Account last said about each Review flash card.</summary>
    public List<DataExportReviewCardDto> ReviewCards { get; set; } = [];

    /// <summary>Whether the Dashboard shows the quiet Atelier card, or null when the Account has no preference row.</summary>
    public bool? ShowJourneyOnDashboard { get; set; }
}

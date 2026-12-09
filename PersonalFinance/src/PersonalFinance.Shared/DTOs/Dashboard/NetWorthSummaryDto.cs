namespace PersonalFinance.Shared.DTOs.Dashboard;

/// <summary>
/// Summary of net worth data for the Dashboard. Every amount is in <see cref="CurrencyCode"/>: the Reporting Currency,
/// the saved parameters converted once at the latest rate (ADR 0016), or the parameters' own currency when no rate
/// exists.
/// </summary>
public class NetWorthSummaryDto
{
    /// <summary>The ISO 4217 currency of every amount here.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    public decimal CurrentNetWorth { get; set; }
    public decimal AnnualSavings { get; set; }
    public decimal AnnualIncome { get; set; }
    public decimal AnnualSpending { get; set; }
    public double BaseRoi { get; set; }
    public int? FiYears { get; set; }

    /// <summary>FI Target: annual spending × 25 (the 4% rule).</summary>
    public decimal FiTarget { get; set; }

    /// <summary>Progress to FI: net worth as a percentage of the FI Target (uncapped); null when the FI Target is 0.</summary>
    public decimal? ProgressToFiPercent { get; set; }

    /// <summary>True when Progress to FI is at least 100%.</summary>
    public bool FiTargetReached { get; set; }

    /// <summary>Savings Rate: annual savings as a percentage of annual income; null when income is 0.</summary>
    public decimal? SavingsRatePercent { get; set; }

    /// <summary>The user's current age from Net Worth settings.</summary>
    public int CurrentAge { get; set; }

    /// <summary>The user's target retirement age from Net Worth settings.</summary>
    public int RetirementAge { get; set; }

    /// <summary>Age at which the Base scenario first reaches the FI Target; null when it never does or the FI Target is 0.</summary>
    public int? FiReachedAge { get; set; }

    /// <summary>
    /// Year-by-year projection from current age through retirement age, from the Net Worth projection calculation;
    /// empty when retirement age is at or below current age.
    /// </summary>
    public List<ProjectionPointDto> ProjectionPoints { get; set; } = new();
}

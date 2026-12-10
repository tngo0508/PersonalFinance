namespace PersonalFinance.Shared.DTOs.NetWorth;

/// <summary>
/// Complete net worth projection data including all scenarios and summary metrics.
/// </summary>
public sealed class NetWorthProjectionDto
{
    /// <summary>Current calendar year when the projection is computed.</summary>
    public int CurrentYear { get; set; }

    /// <summary>Current age of the person.</summary>
    public int CurrentAge { get; set; }

    /// <summary>Annual gross income.</summary>
    public decimal AnnualIncome { get; set; }

    /// <summary>Annual spending amount (used to compute FI target).</summary>
    public decimal AnnualSpending { get; set; }

    /// <summary>The assumed yearly inflation the today's-money figures take out, in percent.</summary>
    public decimal InflationPercent { get; set; }

    /// <summary>Financial independence target (annual spending × 25, using the 4% rule).</summary>
    public decimal FiTarget { get; set; }

    /// <summary>The user's net worth: the entered starting balance.</summary>
    public decimal StartingBalance { get; set; }

    /// <summary>Planned annual savings.</summary>
    public decimal AnnualSavings { get; set; }

    /// <summary>Age the projection runs to.</summary>
    public int RetirementAge { get; set; }

    /// <summary>Savings Rate: annual savings over annual income, one decimal; <c>null</c> without income.</summary>
    public decimal? SavingsRatePercent { get; set; }

    /// <summary>Progress to FI: starting balance over the FI Target, uncapped; <c>null</c> without an FI Target.</summary>
    public decimal? ProgressToFiPercent { get; set; }

    /// <summary>
    /// The ISO 4217 currency of every amount in the projection: the Account's Reporting Currency, the inputs converted
    /// once at the latest rate (ADR 0016), or the inputs' own currency when no rate exists.
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>How the inputs were converted, for the page's caption; null when they were already in the Reporting Currency.</summary>
    public Currency.ConversionDto? Conversion { get; set; }

    /// <summary>Base scenario projection.</summary>
    public NetWorthScenarioDto Base { get; set; } = new();

    /// <summary>Conservative scenario projection.</summary>
    public NetWorthScenarioDto Conservative { get; set; } = new();

    /// <summary>Aggressive scenario projection.</summary>
    public NetWorthScenarioDto Aggressive { get; set; } = new();

    /// <summary>What one change to the Base inputs does to the outcome, in <see cref="NetWorthLevers"/> order.</summary>
    public List<NetWorthLeverDto> Levers { get; set; } = new();
}

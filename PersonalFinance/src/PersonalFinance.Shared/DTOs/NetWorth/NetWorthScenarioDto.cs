namespace PersonalFinance.Shared.DTOs.NetWorth;

/// <summary>
/// Represents a scenario configuration (Base, Conservative, Aggressive).
/// </summary>
public sealed class NetWorthScenarioDto
{
    /// <summary>Name of the scenario (e.g., "Base").</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Annual return on investment percentage.</summary>
    public decimal RoiPercent { get; set; }

    /// <summary>Amount saved and invested each year.</summary>
    public decimal AnnualSavings { get; set; }

    /// <summary>Initial net worth balance.</summary>
    public decimal StartingBalance { get; set; }

    /// <summary>Age at the start of the projection.</summary>
    public int StartingAge { get; set; }

    /// <summary>Final net worth at retirement age.</summary>
    public decimal FinalNetWorth { get; set; }

    /// <summary>Total amount contributed (starting balance + all annual savings).</summary>
    public decimal TotalContributions { get; set; }

    /// <summary>Total interest earned (final net worth minus total contributions).</summary>
    public decimal TotalInterestEarned { get; set; }

    /// <summary>
    /// The first age at which the balance reaches the FI Target: the current age when the starting balance already
    /// does, else the <see cref="NetWorthYearDto.Age"/> of the first projected year whose ending balance does;
    /// <c>null</c> when it is not reached by retirement age, when there is no FI Target, or when retirement age is not
    /// after current age.
    /// </summary>
    public int? FiReachedAge { get; set; }

    /// <summary>Final net worth in today's money.</summary>
    public decimal RealFinalNetWorth { get; set; }

    /// <summary>
    /// Like <see cref="FiReachedAge"/>, with each year's balance in today's money, so the FI Target keeps pace with
    /// inflation.
    /// </summary>
    public int? RealFiReachedAge { get; set; }

    /// <summary>
    /// Year-by-year projection data, from the age after the current age to retirement age; empty when retirement age
    /// is not after the current age. Today's balance is <see cref="StartingBalance"/> at <see cref="StartingAge"/>.
    /// </summary>
    public List<NetWorthYearDto> Years { get; set; } = new();
}

namespace PersonalFinance.Shared.DTOs.NetWorth;

/// <summary>
/// The Base scenario re-run with one input changed, for the page's "what moves your date" levers.
/// </summary>
public sealed class NetWorthLeverDto
{
    /// <summary>Which input changed: one of <see cref="NetWorthLevers"/>.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The size of the change: an amount in the projection's currency, or percentage points of return.</summary>
    public decimal Change { get; set; }

    /// <summary>The age the FI Target is reached with the change; null when it is not reached by retirement.</summary>
    public int? FiReachedAge { get; set; }

    /// <summary>Like <see cref="FiReachedAge"/>, in today's money.</summary>
    public int? RealFiReachedAge { get; set; }

    /// <summary>Final net worth with the change.</summary>
    public decimal FinalNetWorth { get; set; }

    /// <summary>Final net worth with the change, in today's money.</summary>
    public decimal RealFinalNetWorth { get; set; }
}

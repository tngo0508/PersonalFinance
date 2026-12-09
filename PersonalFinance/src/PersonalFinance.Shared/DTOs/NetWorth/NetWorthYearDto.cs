namespace PersonalFinance.Shared.DTOs.NetWorth;

/// <summary>
/// One year of a net worth projection: a year of growth and saving that ends with the person at <see cref="Age"/>,
/// so <see cref="EndingBalance"/> is the balance held at that age.
/// </summary>
public sealed class NetWorthYearDto
{
    /// <summary>The calendar year the person turns <see cref="Age"/> in.</summary>
    public int Year { get; init; }

    /// <summary>The age at which <see cref="EndingBalance"/> is held: one year after the previous row, or after today.</summary>
    public int Age { get; init; }

    /// <summary>Balance the year starts with: today's for the first row, the previous row's ending balance after.</summary>
    public decimal StartingBalance { get; init; }

    /// <summary>Amount saved and contributed during the year, added at its end.</summary>
    public decimal Savings { get; init; }

    /// <summary>Return on investment earned during the year on <see cref="StartingBalance"/>.</summary>
    public decimal Roi { get; init; }

    /// <summary>Balance at <see cref="Age"/>: <see cref="StartingBalance"/> plus <see cref="Savings"/> and <see cref="Roi"/>.</summary>
    public decimal EndingBalance { get; init; }

    /// <summary>Everything put in by the end of the year: the starting balance plus each year's savings so far.</summary>
    public decimal TotalContributions { get; init; }

    /// <summary>How much prices have risen by the end of the year at the assumed inflation: 1.03 after one year at 3%.</summary>
    public decimal InflationFactor { get; init; }

    /// <summary>The ending balance in today's money: <see cref="EndingBalance"/> over <see cref="InflationFactor"/>.</summary>
    public decimal RealEndingBalance { get; init; }
}

namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One fund's figures over a window: the window's months ending with the fund's latest return.
/// </summary>
public sealed class FundWindowMetricsDto
{
    /// <summary>The fund's ticker.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The first day of the window's first month.</summary>
    public DateOnly Start { get; set; }

    /// <summary>The first day of the window's last month.</summary>
    public DateOnly End { get; set; }

    /// <summary>The growth over the window, in percent: the monthly returns compounded.</summary>
    public decimal TotalReturn { get; set; }

    /// <summary>The compound annual growth over the window, in percent a year.</summary>
    public decimal AnnualizedReturn { get; set; }

    /// <summary>The standard deviation of the monthly returns times √12, in percent a year.</summary>
    public decimal Volatility { get; set; }

    /// <summary>
    /// The annualized return less <see cref="TreasuryBill"/>, divided by <see cref="Volatility"/>; null when the
    /// Treasury bill rate is not known for the window or the volatility is zero.
    /// </summary>
    public decimal? Sharpe { get; set; }

    /// <summary>The average 3-month Treasury bill rate over the window, in percent a year; null when not known.</summary>
    public decimal? TreasuryBill { get; set; }

    /// <summary>The largest fall from a high within the window, at month ends, in percent (zero or negative).</summary>
    public decimal WorstFall { get; set; }
}

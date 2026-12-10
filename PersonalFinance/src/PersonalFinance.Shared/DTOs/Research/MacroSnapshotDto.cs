namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The Research page's macro dataset, monthly: consumer prices from the US Bureau of Labor Statistics (CPI-U) and two
/// interest rates from the Federal Reserve Board's H.15 release. The growth charts deflate fund returns by the CPI
/// and shows the rates beside them.
/// </summary>
public sealed class MacroSnapshotDto
{
    /// <summary>The last day of the latest month any series has a value for ("Data as of" on the page).</summary>
    public DateOnly AsOf { get; set; }

    /// <summary>Each month in turn, oldest first, with no month left out.</summary>
    public List<MacroMonthDto> Months { get; set; } = [];

    /// <summary>
    /// Where the Treasury bill rate came from: "H.15" (the Fed Board), or "Treasury" when the Fed's release could not
    /// be read and the Treasury's daily bill rates were averaged instead.
    /// </summary>
    public string TreasuryBillSource { get; set; } = "H.15";

    /// <summary>
    /// The Fed's hiking cycles, derived from month-on-month rises in the effective federal funds rate, oldest first.
    /// </summary>
    public List<MacroPeriodDto> HikingCycles { get; set; } = [];

    /// <summary>The recessions the chart shades, from configuration, oldest first.</summary>
    public List<MacroPeriodDto> Recessions { get; set; } = [];
}

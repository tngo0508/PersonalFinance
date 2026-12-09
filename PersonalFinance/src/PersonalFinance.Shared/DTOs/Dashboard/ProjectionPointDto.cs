namespace PersonalFinance.Shared.DTOs.Dashboard;

/// <summary>
/// One year of the Dashboard net worth projection: end-of-year balance for each scenario.
/// </summary>
public class ProjectionPointDto
{
    public int Year { get; set; }
    public int Age { get; set; }
    public decimal Base { get; set; }
    public decimal Conservative { get; set; }
    public decimal Aggressive { get; set; }
}

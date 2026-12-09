namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>Whether the Dashboard shows the quiet Atelier card.</summary>
public sealed class ShowOnDashboardRequest
{
    /// <summary><c>true</c> shows the card, <c>false</c> hides it.</summary>
    public bool Show { get; set; }
}

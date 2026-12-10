namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>The object a finished Lesson places on the desk.</summary>
public sealed class KeepsakeDto
{
    /// <summary>The emoji drawn on the desk.</summary>
    public string Symbol { get; set; } = string.Empty;

    /// <summary>Its name, for screen readers, in the Language asked for.</summary>
    public string Name { get; set; } = string.Empty;
}

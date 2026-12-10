namespace PersonalFinance.Web.Infrastructure;

/// <summary>
/// Settings for the Brevo email API, bound from the <c>Brevo</c> configuration section in <c>Program.cs</c>.
/// </summary>
public class BrevoOptions
{
    /// <summary>The Brevo API key (a secret). When it is missing, no email is sent.</summary>
    public string? ApiKey { get; set; }

    /// <summary>The "From" address, which must be a sender verified in Brevo. When it is missing, no email is sent.</summary>
    public string? SenderEmail { get; set; }

    /// <summary>The "From" display name.</summary>
    public string? SenderName { get; set; } = "PersonalFinance";
}

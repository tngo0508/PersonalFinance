namespace PersonalFinance.Web.Infrastructure;

/// <summary>
/// The names under which the Google sign-in's extra profile fields are stored as claims. <c>Program.cs</c> maps
/// Google's JSON fields to these when it registers Google sign-in, and the external-login page copies them onto the
/// Account so the layout can show the picture and name.
/// </summary>
internal static class GoogleClaimTypes
{
    /// <summary>The URL of the profile picture.</summary>
    public const string Picture = "urn:google:picture";

    /// <summary>The language Google has for the profile, for example <c>en</c> or <c>vi</c>.</summary>
    public const string Locale = "urn:google:locale";

    /// <summary>Whether Google has verified the email address.</summary>
    public const string VerifiedEmail = "urn:google:verified_email";
}

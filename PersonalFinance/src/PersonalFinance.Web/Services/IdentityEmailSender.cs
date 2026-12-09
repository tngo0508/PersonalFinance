using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using PersonalFinance.Web.Infrastructure;
using PersonalFinance.Web.Infrastructure.Localization;

namespace PersonalFinance.Web.Services;

/// <summary>
/// The <see cref="IEmailSender{TUser}"/> the Identity pages call (Forgot password), routed to
/// <see cref="IAccountEmailService"/> so those emails are branded and in the recipient's Language too. Replaces the
/// library's English-only default. Links arrive HTML-encoded, per the interface's contract, and are decoded here
/// because the templates encode them.
/// </summary>
internal sealed class IdentityEmailSender : IEmailSender<IdentityUser>
{
    private readonly IAccountEmailService _accountEmails;
    private readonly IEmailSender _emailSender;
    private readonly IStringLocalizer _localizer;

    public IdentityEmailSender(IAccountEmailService accountEmails, IEmailSender emailSender, IStringLocalizer localizer)
    {
        _accountEmails = accountEmails;
        _emailSender = emailSender;
        _localizer = localizer;
    }

    public Task SendConfirmationLinkAsync(IdentityUser user, string email, string confirmationLink) =>
        _accountEmails.SendConfirmationAsync(user, email, WebUtility.HtmlDecode(confirmationLink));

    public Task SendPasswordResetLinkAsync(IdentityUser user, string email, string resetLink) =>
        _accountEmails.SendPasswordResetAsync(user, email, WebUtility.HtmlDecode(resetLink));

    /// <summary>Only the Identity API endpoints send reset codes; this app does not map them.</summary>
    public Task SendPasswordResetCodeAsync(IdentityUser user, string email, string resetCode) =>
        _emailSender.SendEmailAsync(email, _localizer["Email.ResetPassword.Heading"],
            WebUtility.HtmlEncode(_localizer.Named("Email.ResetCode.Body", ("code", resetCode))));
}

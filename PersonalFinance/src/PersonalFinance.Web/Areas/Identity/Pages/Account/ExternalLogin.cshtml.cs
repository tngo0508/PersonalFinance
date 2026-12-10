using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Localization;
using PersonalFinance.Data;
using PersonalFinance.Shared.Constants;
using PersonalFinance.Web.Infrastructure.Localization;
using PersonalFinance.Web.Infrastructure;
using PersonalFinance.Web.Services;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;

namespace PersonalFinance.Web.Areas.Identity.Pages.Account;

/// <summary>
/// Signing in with an external provider (Google). The scaffolded Identity page, customised for consent, the stored
/// Language, lockout and account linking.
/// </summary>
/// <remarks>
/// The flow, in the order the handlers run:
/// <list type="number">
/// <item><see cref="OnPost"/> sends the visitor to the provider.</item>
/// <item>
/// <see cref="OnGetCallbackAsync"/> runs when the provider sends them back, and ends one of three ways:
/// the provider login is already linked to an Account, so they are signed in; the provider's email belongs to an
/// Account with a confirmed email, so the login is linked to it and they are signed in; or they are new, so the
/// page is shown to ask for the terms (and for an email, when the provider gave none).
/// </item>
/// <item><see cref="OnPostConfirmationAsync"/> creates the Account for a new visitor who accepted the terms.</item>
/// </list>
/// </remarks>
[AllowAnonymous]
public class ExternalLoginModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUserStore<IdentityUser> _userStore;
    private readonly IUserEmailStore<IdentityUser> _emailStore;
    private readonly ILogger<ExternalLoginModel> _logger;
    private readonly IAccountEmailService _accountEmails;
    private readonly IUserPreferenceService _preferences;
    private readonly IUserConsentService _consentService;
    private readonly IStringLocalizer _localizer;

    public ExternalLoginModel(
        SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager,
        IUserStore<IdentityUser> userStore,
        ILogger<ExternalLoginModel> logger,
        IAccountEmailService accountEmails,
        IUserPreferenceService preferences,
        IUserConsentService consentService,
        IStringLocalizer localizer)
    {
        _accountEmails = accountEmails;
        _preferences = preferences;
        _consentService = consentService;
        _signInManager = signInManager;
        _userManager = userManager;
        _userStore = userStore;
        _emailStore = GetEmailStore();
        _logger = logger;
        _localizer = localizer;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ProviderDisplayName { get; set; }

    /// <summary>Whether the provider supplied the email, so the form shows it read-only and asks only for consent.</summary>
    public bool EmailFromProvider { get; set; }

    /// <summary>Whether an Account the callback could not link already holds the provider's email.</summary>
    public bool ProviderEmailHasAccount { get; set; }

    public string? ReturnUrl { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Validation.Required")]
        [EmailAddress(ErrorMessage = "Validation.EmailAddress")]
        [Display(Name = "Identity.Field.Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Identity.Field.AcceptTerms")]
        public bool AcceptTerms { get; set; }
    }

    /// <summary>The page is never opened directly: a plain GET goes back to the sign-in page.</summary>
    public IActionResult OnGet() => RedirectToPage("./Login");

    /// <summary>Step 1: sends the visitor to the provider, which returns them to the Callback handler.</summary>
    public IActionResult OnPost(string provider, string? returnUrl = null)
    {
        // Request a redirect to the external login provider.
        string? redirectUrl = Url.Page("./ExternalLogin", pageHandler: "Callback", values: new { returnUrl });
        AuthenticationProperties properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        return new ChallengeResult(provider, properties);
    }

    /// <summary>
    /// Step 2: the provider has sent the visitor back. Signs in a known login, links a known email, or shows the
    /// confirmation form to a new visitor.
    /// </summary>
    public async Task<IActionResult> OnGetCallbackAsync(string? returnUrl = null, string? remoteError = null)
    {
        returnUrl ??= Url.Content("~/");

        if (remoteError != null)
        {
            ErrorMessage = _localizer.Named("Account.ExternalLogin.ProviderError", ("remoteError", remoteError));
            return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
        }

        ExternalLoginInfo? info = await _signInManager.GetExternalLoginInfoAsync();
        if (info == null)
        {
            ErrorMessage = _localizer["Account.ExternalLogin.LoadError"];
            return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
        }

        // Sign in the user with this external login provider if the user already has a login.
        Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
        if (result.Succeeded)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("{Name} logged in with {LoginProvider} provider.", info.Principal.Identity?.Name, info.LoginProvider);
            }
            IdentityUser? user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
            if (user != null)
            {
                await SynchronizeCustomClaimsAsync(user, info.Principal);
                await _signInManager.SignInAsync(user, isPersistent: false, info.LoginProvider);
            }
            return LocalRedirect(returnUrl);
        }

        if (result.IsLockedOut)
        {
            return RedirectToPage("./Lockout");
        }

        // If the user does not have an account or login linked, check if user exists with the provider email.
        ReturnUrl = returnUrl;
        ProviderDisplayName = info.ProviderDisplayName;

        string? email = info.Principal.FindFirstValue(ClaimTypes.Email);
        if (!string.IsNullOrEmpty(email))
        {
            IdentityUser? existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                return await LinkExistingAccountAsync(existingUser, info, email, returnUrl);
            }

            // A new Google user must agree to the terms before the Account exists, so the confirmation page asks
            // for that; the Account is created on its POST.
            EmailFromProvider = true;
            Input.Email = email;
            return Page();
        }

        // If email claim is not available from provider, prompt the user for email
        return Page();
    }

    /// <summary>
    /// The provider's email already belongs to <paramref name="existingUser"/>. When that Account's email is
    /// confirmed, the provider login is linked to it and the visitor is signed in. Otherwise the page is shown with
    /// the reason; an unconfirmed Account is never linked, because nobody has proved they own its address.
    /// </summary>
    private async Task<IActionResult> LinkExistingAccountAsync(IdentityUser existingUser, ExternalLoginInfo info,
        string email, string returnUrl)
    {
        // SignInAsync below skips the lockout check that ExternalLoginSignInAsync makes, so a locked-out
        // Account (e.g. one with a pending Deletion Request) must be stopped here, before a login is linked.
        if (await _userManager.IsLockedOutAsync(existingUser))
        {
            return RedirectToPage("./Lockout");
        }

        if (existingUser.EmailConfirmed)
        {
            IdentityResult addLoginResult = await _userManager.AddLoginAsync(existingUser, info);
            if (addLoginResult.Succeeded)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Linked {LoginProvider} login to existing user {Email}.", info.LoginProvider, email);
                }
                await SynchronizeCustomClaimsAsync(existingUser, info.Principal);
                await _signInManager.SignInAsync(existingUser, isPersistent: false, info.LoginProvider);
                return LocalRedirect(returnUrl);
            }

            AddErrors(addLoginResult);
        }
        else
        {
            ModelState.AddModelError(string.Empty, _localizer["Account.ExternalLogin.UnconfirmedAccountExists"]);
        }

        EmailFromProvider = true;
        ProviderEmailHasAccount = true;
        Input.Email = email;
        return Page();
    }

    /// <summary>
    /// Step 3: a new visitor posted the confirmation form. Creates the Account once the terms are accepted and the
    /// email is free.
    /// </summary>
    public async Task<IActionResult> OnPostConfirmationAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        // Get the information about the user from the external login provider
        ExternalLoginInfo? info = await _signInManager.GetExternalLoginInfoAsync();
        if (info == null)
        {
            ErrorMessage = _localizer["Account.ExternalLogin.LoadErrorConfirmation"];
            return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
        }

        ProviderDisplayName = info.ProviderDisplayName;
        ReturnUrl = returnUrl;

        // The trusted email comes only from the provider's sign-in, never from the posted form, so editing the
        // read-only field cannot confirm an address the visitor does not own.
        string? providerEmail = info.Principal.FindFirstValue(ClaimTypes.Email);
        EmailFromProvider = !string.IsNullOrEmpty(providerEmail);
        if (EmailFromProvider)
        {
            ModelState.Remove($"{nameof(Input)}.{nameof(Input.Email)}");
            Input.Email = providerEmail!;
        }

        // [Required] on a bool is always satisfied, so acceptance must be enforced explicitly.
        if (!Input.AcceptTerms)
        {
            ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.AcceptTerms)}", _localizer["Account.Register.AcceptTermsRequired"]);
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Linking happens only in the callback: an Account that appeared since then is refused, never linked.
        IdentityUser? existingUser = await _userManager.FindByEmailAsync(Input.Email);
        if (existingUser != null)
        {
            ProviderEmailHasAccount = EmailFromProvider;
            ModelState.AddModelError(string.Empty, _localizer["Account.ExternalLogin.AccountExists"]);
            return Page();
        }

        // A typed email is never trusted, so it stays unconfirmed until the visitor confirms it.
        var user = new IdentityUser();
        await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
        await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
        user.EmailConfirmed = EmailFromProvider;

        IdentityResult createResult = await _userManager.CreateAsync(user);
        if (!createResult.Succeeded)
        {
            AddErrors(createResult);
            return Page();
        }

        IdentityResult addLoginResult = await _userManager.AddLoginAsync(user, info);
        if (!addLoginResult.Succeeded)
        {
            AddErrors(addLoginResult);
            return Page();
        }

        return await FinishNewAccountAsync(user, info, returnUrl);
    }

    /// <summary>
    /// What follows a newly created Account: its default Role, the consent record and its Language. Then either
    /// sign in (the provider vouched for the email) or send the confirmation email (the visitor typed it).
    /// </summary>
    private async Task<IActionResult> FinishNewAccountAsync(IdentityUser user, ExternalLoginInfo info,
        string returnUrl)
    {
        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("User created an account using {LoginProvider} provider.", info.LoginProvider);
        }
        await _userManager.AssignDefaultRoleAsync(user, _logger);

        string userId = await _userManager.GetUserIdAsync(user);
        await _consentService.RecordConsentAsync(
            userId,
            AppVersion.Current,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        // The Language the visitor signed up in becomes the Account's (localization spec §2.3).
        await _preferences.SetLanguageAsync(userId, AppLanguages.Current().Code);

        if (EmailFromProvider)
        {
            await SynchronizeCustomClaimsAsync(user, info.Principal);
            await _signInManager.SignInAsync(user, isPersistent: false, info.LoginProvider);
            return LocalRedirect(returnUrl);
        }

        string code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        string? callbackUrl = Url.Page(
            "/Account/ConfirmEmail",
            pageHandler: null,
            values: new { area = "Identity", userId, code, returnUrl },
            protocol: Request.Scheme);

        await _accountEmails.SendConfirmationAsync(user, Input.Email, callbackUrl ?? string.Empty);

        return RedirectToPage("./RegisterConfirmation", new { email = Input.Email, returnUrl });
    }

    /// <summary>Shows each Identity error at the top of the form.</summary>
    private void AddErrors(IdentityResult result)
    {
        foreach (IdentityError error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }

    /// <summary>
    /// Copies the provider's picture, given name and locale onto the Account as claims, so the layout can show them.
    /// Runs at every external sign-in, so a changed picture or name is picked up.
    /// </summary>
    private async Task SynchronizeCustomClaimsAsync(IdentityUser user, ClaimsPrincipal externalPrincipal)
    {
        IList<Claim> existingClaims = await _userManager.GetClaimsAsync(user);
        var claimsToAdd = new List<Claim>();
        var claimsToRemove = new List<Claim>();

        // Each value is read under the name Program.cs maps it to, or else under the provider's own name.
        string? pictureUrl = externalPrincipal.FindFirstValue(GoogleClaimTypes.Picture)
                             ?? externalPrincipal.FindFirstValue("picture");
        SyncClaim(existingClaims, GoogleClaimTypes.Picture, pictureUrl, claimsToAdd, claimsToRemove);

        string? givenName = externalPrincipal.FindFirstValue(ClaimTypes.GivenName)
                            ?? externalPrincipal.FindFirstValue(ClaimTypes.Name);
        SyncClaim(existingClaims, ClaimTypes.GivenName, givenName, claimsToAdd, claimsToRemove);

        string? locale = externalPrincipal.FindFirstValue(GoogleClaimTypes.Locale)
                         ?? externalPrincipal.FindFirstValue("locale");
        SyncClaim(existingClaims, GoogleClaimTypes.Locale, locale, claimsToAdd, claimsToRemove);

        if (claimsToRemove.Count > 0)
        {
            await _userManager.RemoveClaimsAsync(user, claimsToRemove);
        }

        if (claimsToAdd.Count > 0)
        {
            await _userManager.AddClaimsAsync(user, claimsToAdd);
        }
    }

    /// <summary>
    /// Decides what to do with one claim: nothing when the provider sent no value or the Account already holds the
    /// same one; otherwise add the new value, removing the old one first when there is one.
    /// </summary>
    private static void SyncClaim(IList<Claim> existingClaims, string claimType, string? value,
        List<Claim> claimsToAdd, List<Claim> claimsToRemove)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        Claim? existing = existingClaims.FirstOrDefault(c => c.Type == claimType);
        if (existing != null && existing.Value == value)
        {
            return;
        }

        if (existing != null)
        {
            claimsToRemove.Add(existing);
        }

        claimsToAdd.Add(new Claim(claimType, value));
    }

    private IUserEmailStore<IdentityUser> GetEmailStore()
    {
        if (!_userManager.SupportsUserEmail)
        {
            throw new NotSupportedException("The default UI requires a user store with email support.");
        }
        return (IUserEmailStore<IdentityUser>)_userStore;
    }
}

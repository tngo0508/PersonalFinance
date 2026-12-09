using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace PersonalFinance.Web.Infrastructure;

/// <summary>
/// Sends the app's emails (confirm email, reset password, account deletion) through Brevo's transactional email
/// HTTP API. It is the <see cref="IEmailSender"/> the Identity pages and <c>AccountEmailService</c> use, registered
/// as a typed <see cref="HttpClient"/> in <c>Program.cs</c>.
/// </summary>
/// <remarks>
/// A failed or skipped send is logged and never thrown: a registration or password-reset page should not show an
/// error because the email provider is down or not configured.
/// </remarks>
public class BrevoEmailSender : IEmailSender
{
    private const string SendEmailUrl = "https://api.brevo.com/v3/smtp/email";

    private readonly BrevoOptions _options;
    private readonly ILogger<BrevoEmailSender> _logger;
    private readonly HttpClient _httpClient;

    public BrevoEmailSender(
        IOptions<BrevoOptions> optionsAccessor,
        ILogger<BrevoEmailSender> logger,
        HttpClient? httpClient = null)
    {
        _options = optionsAccessor.Value;
        _logger = logger;
        _httpClient = httpClient ?? new HttpClient();
    }

    /// <summary>Sends one HTML email to <paramref name="email"/>. Never throws; see the class remarks.</summary>
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            _logger.LogWarning("Brevo API key is not configured. Email to {ToEmail} skipped.", email);
            return;
        }

        if (string.IsNullOrWhiteSpace(_options.SenderEmail))
        {
            _logger.LogWarning("Sender email is not configured. Email to {ToEmail} skipped.", email);
            return;
        }

        var payload = new
        {
            sender = new { name = _options.SenderName ?? "PersonalFinance", email = _options.SenderEmail },
            to = new[] { new { email } },
            subject = subject,
            htmlContent = htmlMessage
        };

        string requestJson = JsonSerializer.Serialize(payload);
        using var request = new HttpRequestMessage(HttpMethod.Post, SendEmailUrl)
        {
            Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
        };

        request.Headers.Add("api-key", _options.ApiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        try
        {
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Email sent successfully to {ToEmail} via Brevo API.", email);
                }
            }
            else
            {
                string errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to send email to {ToEmail} via Brevo API. Status: {StatusCode}, Details: {Details}",
                    email, response.StatusCode, errorBody);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {ToEmail} via Brevo API.", email);
        }
    }
}

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FSH.WebApi.Application.Common.Notifications;
using FSH.WebApi.Application.Identity.Users;
using FSH.WebApi.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FSH.WebApi.Infrastructure.Notifications;

internal class WhatsAppNotificationService : IWhatsAppNotificationService
{
    private readonly WhatsAppSettings _settings;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<WhatsAppNotificationService> _logger;

    public WhatsAppNotificationService(
        IOptions<WhatsAppSettings> settings,
        IHttpClientFactory httpClientFactory,
        UserManager<ApplicationUser> userManager,
        ILogger<WhatsAppNotificationService> logger)
    {
        _settings = settings.Value;
        _httpClientFactory = httpClientFactory;
        _userManager = userManager;
        _logger = logger;
    }

    public bool IsConfigured =>
        _settings.Enabled &&
        !string.IsNullOrWhiteSpace(_settings.ApiUrl) &&
        !string.IsNullOrWhiteSpace(_settings.AccessToken) &&
        !string.IsNullOrWhiteSpace(_settings.PhoneNumberId);

    public async Task SendMessageAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber) || string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        string recipient = PhoneNumberHelper.ToE164Digits(phoneNumber, _settings.DefaultCountryCode);
        if (string.IsNullOrEmpty(recipient))
        {
            return;
        }

        if (!IsConfigured)
        {
            _logger.LogInformation(
                "WhatsApp notification skipped (not configured). To: {Recipient}, Message: {Message}",
                recipient,
                message);
            return;
        }

        try
        {
            var client = _httpClientFactory.CreateClient(nameof(WhatsAppNotificationService));
            string apiUrl = _settings.ApiUrl!.TrimEnd('/');

            if (string.Equals(_settings.Provider, "Twilio", StringComparison.OrdinalIgnoreCase))
            {
                await SendViaTwilioAsync(client, apiUrl, recipient, message, cancellationToken);
            }
            else
            {
                await SendViaMetaAsync(client, apiUrl, recipient, message, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            // Never break registration or live match scoring when WhatsApp delivery fails.
            _logger.LogWarning(ex, "Failed to send WhatsApp notification to {Recipient}", recipient);
        }
    }

    public Task SendWelcomeMessageAsync(string phoneNumber, string firstName, CancellationToken cancellationToken = default)
    {
        string displayName = string.IsNullOrWhiteSpace(firstName) ? "Player" : firstName.Trim();
        string message = $"Welcome to ScoreView, {displayName}! Your account is ready. You will receive live match updates here.";
        return SendMessageAsync(phoneNumber, message, cancellationToken);
    }

    public async Task SendMatchEventToOptInUsersAsync(string title, string message, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured)
        {
            _logger.LogInformation(
                "WhatsApp match event skipped (not configured). Event: {Title} | Message: {Message}",
                title,
                message);
            return;
        }

        try
        {
            var recipients = await _userManager.Users
                .AsNoTracking()
                .Where(u => u.IsActive && u.IsWhatsAppOptIn && u.PhoneNumber != null && u.PhoneNumber != string.Empty)
                .Select(u => u.PhoneNumber!)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (recipients.Count == 0)
            {
                return;
            }

            string fullMessage = string.IsNullOrWhiteSpace(title) ? message : $"{title}\n{message}";
            foreach (string phone in recipients)
            {
                await SendMessageAsync(phone, fullMessage, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to broadcast WhatsApp match event: {Title}", title);
        }
    }

    private async Task SendViaMetaAsync(
        HttpClient client,
        string apiUrl,
        string recipient,
        string message,
        CancellationToken cancellationToken)
    {
        string endpoint = apiUrl.EndsWith("/messages", StringComparison.OrdinalIgnoreCase)
            ? apiUrl
            : $"{apiUrl}/{_settings.PhoneNumberId}/messages";

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.AccessToken);

        var payload = new
        {
            messaging_product = "whatsapp",
            to = recipient,
            type = "text",
            text = new { body = message }
        };

        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            string body = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning(
                "Meta WhatsApp API returned {StatusCode} for {Recipient}: {Response}",
                (int)response.StatusCode,
                recipient,
                body);
        }
    }

    private async Task SendViaTwilioAsync(
        HttpClient client,
        string apiUrl,
        string recipient,
        string message,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
        string basicAuth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_settings.PhoneNumberId}:{_settings.AccessToken}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", basicAuth);

        var form = new Dictionary<string, string>
        {
            ["To"] = $"whatsapp:+{recipient}",
            ["Body"] = message
        };

        request.Content = new FormUrlEncodedContent(form);
        using var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            string body = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning(
                "Twilio WhatsApp API returned {StatusCode} for {Recipient}: {Response}",
                (int)response.StatusCode,
                recipient,
                body);
        }
    }
}

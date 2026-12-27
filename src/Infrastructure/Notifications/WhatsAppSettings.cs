namespace FSH.WebApi.Infrastructure.Notifications;

public class WhatsAppSettings
{
    public string? ApiUrl { get; set; }
    public string? AccessToken { get; set; }
    public string? PhoneNumberId { get; set; }
    public string? Provider { get; set; } = "Meta"; // "Meta" or "Twilio"
    public string DefaultCountryCode { get; set; } = "91";
    public bool Enabled { get; set; } = true;
}

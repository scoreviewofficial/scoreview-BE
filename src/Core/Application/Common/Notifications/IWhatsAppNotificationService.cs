namespace FSH.WebApi.Application.Common.Notifications;

public interface IWhatsAppNotificationService : ITransientService
{
    bool IsConfigured { get; }

    Task SendMessageAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);

    Task SendWelcomeMessageAsync(string phoneNumber, string firstName, CancellationToken cancellationToken = default);

    Task SendMatchEventToOptInUsersAsync(string title, string message, CancellationToken cancellationToken = default);
}

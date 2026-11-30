using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;

namespace EdgeWatchPlatform.API.Notifications.Application.OutboundServices;

/// <summary>E-mail channel of the alerts (US51). Implemented with Mailchimp Transactional.</summary>
public interface IAlertEmailService
{
    bool IsConfigured { get; }

    /// <summary>Sends the alert to the recipients; true when every message was accepted by the provider.</summary>
    Task<bool> SendAlert(Alert alert, IReadOnlyCollection<(string Email, string FullName)> recipients, CancellationToken cancellationToken = default);
}

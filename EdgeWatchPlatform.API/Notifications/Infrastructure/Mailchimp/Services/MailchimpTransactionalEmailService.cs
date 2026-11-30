using System.Net.Http.Json;
using EdgeWatchPlatform.API.Notifications.Application.OutboundServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Infrastructure.Mailchimp.Configuration;
using Microsoft.Extensions.Options;

namespace EdgeWatchPlatform.API.Notifications.Infrastructure.Mailchimp.Services;

/// <summary>Sends alert e-mails through the Mailchimp Transactional API (<c>POST /messages/send</c>).</summary>
public class MailchimpTransactionalEmailService(HttpClient httpClient, IOptions<MailchimpSettings> options, ILogger<MailchimpTransactionalEmailService> logger)
    : IAlertEmailService
{
    private readonly MailchimpSettings _settings = options.Value;

    public bool IsConfigured => _settings.HasValue(_settings.TransactionalApiKey) && _settings.HasValue(_settings.FromEmail);

    public async Task<bool> SendAlert(Alert alert, IReadOnlyCollection<(string Email, string FullName)> recipients, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            key = _settings.Resolve(_settings.TransactionalApiKey),
            message = new
            {
                subject = $"[EdgeWatch] {alert.Severity.ToString().ToUpperInvariant()} · {alert.Title}",
                text = $"{alert.Message}\n\nSource: {alert.SourceType} #{alert.SourceId}\nGenerated at: {alert.GeneratedAt:u}",
                from_email = _settings.Resolve(_settings.FromEmail),
                from_name = _settings.Resolve(_settings.FromName),
                to = recipients.Select(r => new { email = r.Email, name = r.FullName, type = "to" }).ToArray()
            }
        };
        using var response = await httpClient.PostAsJsonAsync("https://mandrillapp.com/api/1.0/messages/send", payload, cancellationToken);
        if (response.IsSuccessStatusCode) return true;
        logger.LogWarning("Mailchimp Transactional answered {StatusCode} for alert {Title}", (int)response.StatusCode, alert.Title);
        return false;
    }
}

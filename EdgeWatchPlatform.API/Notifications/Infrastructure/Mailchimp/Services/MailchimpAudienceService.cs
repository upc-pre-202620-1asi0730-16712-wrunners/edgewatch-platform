using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using EdgeWatchPlatform.API.Notifications.Application.OutboundServices;
using EdgeWatchPlatform.API.Notifications.Infrastructure.Mailchimp.Configuration;
using Microsoft.Extensions.Options;

namespace EdgeWatchPlatform.API.Notifications.Infrastructure.Mailchimp.Services;

/// <summary>Adds contacts to the newsletter audience through the Mailchimp Marketing API (<c>POST /3.0/lists/{id}/members</c>).</summary>
public class MailchimpAudienceService(HttpClient httpClient, IOptions<MailchimpSettings> options, ILogger<MailchimpAudienceService> logger)
    : INewsletterAudienceService
{
    private readonly MailchimpSettings _settings = options.Value;

    public bool IsConfigured => _settings.HasValue(_settings.ApiKey) && _settings.HasValue(_settings.ServerPrefix) && _settings.HasValue(_settings.AudienceId);

    public async Task<(AudienceResult Result, string? MemberId)> Subscribe(string email, string source, CancellationToken cancellationToken = default)
    {
        var url = $"https://{_settings.Resolve(_settings.ServerPrefix)}.api.mailchimp.com/3.0/lists/{_settings.Resolve(_settings.AudienceId)}/members";
        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.ASCII.GetBytes($"anystring:{_settings.Resolve(_settings.ApiKey)}")));
        request.Content = JsonContent.Create(new { email_address = email, status = "subscribed", tags = new[] { source } });
        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                using var document = JsonDocument.Parse(body);
                var memberId = document.RootElement.TryGetProperty("id", out var id) ? id.GetString() : null;
                return (AudienceResult.Subscribed, memberId);
            }
            if (response.StatusCode == HttpStatusCode.BadRequest && body.Contains("Member Exists", StringComparison.OrdinalIgnoreCase))
                return (AudienceResult.AlreadyPresent, null);
            logger.LogWarning("Mailchimp audience answered {StatusCode}: {Body}", (int)response.StatusCode, body);
            return response.StatusCode == HttpStatusCode.BadRequest ? (AudienceResult.Rejected, null) : (AudienceResult.Unavailable, null);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Mailchimp audience is not reachable");
            return (AudienceResult.Unavailable, null);
        }
    }
}

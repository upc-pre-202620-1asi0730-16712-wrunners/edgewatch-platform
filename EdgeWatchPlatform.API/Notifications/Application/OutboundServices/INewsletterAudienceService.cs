namespace EdgeWatchPlatform.API.Notifications.Application.OutboundServices;

/// <summary>Result of adding a contact to the newsletter audience.</summary>
public enum AudienceResult { Subscribed, AlreadyPresent, Rejected, Unavailable }

/// <summary>Newsletter audience of WebRunners (TS18). Implemented with the Mailchimp Marketing API.</summary>
public interface INewsletterAudienceService
{
    bool IsConfigured { get; }
    Task<(AudienceResult Result, string? MemberId)> Subscribe(string email, string source, CancellationToken cancellationToken = default);
}

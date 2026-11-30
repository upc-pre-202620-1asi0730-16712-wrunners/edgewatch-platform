using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Domain.Model.Aggregates.Internal;

namespace EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;

/// <summary>A visitor e-mail registered in the WebRunners newsletter audience through Mailchimp (US49, TS18).</summary>
public partial class NewsletterSubscription : AggregateRoot
{
    protected NewsletterSubscription()
    {
        Email = string.Empty;
        Source = string.Empty;
    }

    public NewsletterSubscription(string email, string? source) : this()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        Email = email.Trim().ToLowerInvariant();
        Source = string.IsNullOrWhiteSpace(source) ? "landing-page" : source.Trim();
        Status = NewsletterSubscriptionStatus.Pending;
        SubscribedAt = DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public string Email { get; private set; }
    public string Source { get; private set; }
    public NewsletterSubscriptionStatus Status { get; private set; }
    public DateTimeOffset SubscribedAt { get; private set; }
    public string? MailchimpMemberId { get; private set; }

    public void MarkSubscribed(string? mailchimpMemberId)
    {
        Status = NewsletterSubscriptionStatus.Subscribed;
        MailchimpMemberId = mailchimpMemberId;
    }

    public void MarkFailed() => Status = NewsletterSubscriptionStatus.Failed;
}

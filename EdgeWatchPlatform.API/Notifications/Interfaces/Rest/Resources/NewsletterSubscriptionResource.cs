namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;

public record NewsletterSubscriptionResource(int Id, string Email, string Source, string Status, DateTimeOffset SubscribedAt);

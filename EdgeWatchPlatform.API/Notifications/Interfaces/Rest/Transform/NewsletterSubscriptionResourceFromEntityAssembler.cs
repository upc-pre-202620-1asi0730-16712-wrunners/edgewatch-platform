using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Transform;

public static class NewsletterSubscriptionResourceFromEntityAssembler
{
    public static NewsletterSubscriptionResource ToResourceFromEntity(NewsletterSubscription s) =>
        new(s.Id, s.Email, s.Source, s.Status.ToUpperSnakeCase(), s.SubscribedAt);
}

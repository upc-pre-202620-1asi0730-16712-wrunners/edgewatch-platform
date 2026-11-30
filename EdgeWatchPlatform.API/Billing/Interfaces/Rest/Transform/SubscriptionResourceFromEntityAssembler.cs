using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Billing.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.Billing.Interfaces.Rest.Transform;

public static class SubscriptionResourceFromEntityAssembler
{
    public static SubscriptionResource ToResourceFromEntity(Subscription subscription) =>
        new(subscription.Id, subscription.OrganizationId, subscription.PlanId, subscription.StartDate, subscription.EndDate,
            subscription.Status.ToUpperSnakeCase(), subscription.DaysToExpiry(DateOnly.FromDateTime(DateTime.UtcNow)));
}

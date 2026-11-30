using EdgeWatchPlatform.API.Billing.Application.QueryServices;
using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Billing.Domain.Model.Queries;
using EdgeWatchPlatform.API.Billing.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Billing.Application.Internal.QueryServices;

public class SubscriptionQueryService(ISubscriptionRepository subscriptionRepository, IUnitOfWork unitOfWork) : ISubscriptionQueryService
{
    public async Task<IEnumerable<Subscription>> Handle(GetAllSubscriptionsByOrganizationIdQuery query, CancellationToken cancellationToken = default)
    {
        var subscriptions = (await subscriptionRepository.FindByOrganizationIdAsync(query.OrganizationId, cancellationToken)).ToList();
        await ExpireOverdue(subscriptions, cancellationToken);
        return subscriptions;
    }

    public async Task<Subscription?> Handle(GetSubscriptionByIdQuery query, CancellationToken cancellationToken = default)
    {
        var subscription = await subscriptionRepository.FindByIdAsync(query.SubscriptionId, cancellationToken);
        if (subscription is not null) await ExpireOverdue([subscription], cancellationToken);
        return subscription;
    }

    /// <summary>Marks ACTIVE subscriptions past their end date as EXPIRED on read (US06: vigencia de la suscripción).</summary>
    private async Task ExpireOverdue(IEnumerable<Subscription> subscriptions, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var changed = false;
        foreach (var subscription in subscriptions)
            if (subscription.TryExpire(today))
            {
                subscriptionRepository.Update(subscription);
                changed = true;
            }
        if (changed) await unitOfWork.CompleteAsync(cancellationToken);
    }
}

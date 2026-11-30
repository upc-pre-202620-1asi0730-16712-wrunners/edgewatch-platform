using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Billing.Domain.Model.Queries;

namespace EdgeWatchPlatform.API.Billing.Application.QueryServices;

public interface ISubscriptionQueryService
{
    /// <summary>Subscriptions of the organization, newest first; ACTIVE ones past their end date are reported EXPIRED.</summary>
    Task<IEnumerable<Subscription>> Handle(GetAllSubscriptionsByOrganizationIdQuery query, CancellationToken cancellationToken = default);
    Task<Subscription?> Handle(GetSubscriptionByIdQuery query, CancellationToken cancellationToken = default);
}

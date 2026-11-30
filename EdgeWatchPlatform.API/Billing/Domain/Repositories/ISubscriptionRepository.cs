using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Billing.Domain.Repositories;

public interface ISubscriptionRepository : IBaseRepository<Subscription>
{
    Task<IEnumerable<Subscription>> FindByOrganizationIdAsync(int organizationId, CancellationToken cancellationToken = default);
    Task<Subscription?> FindActiveByOrganizationIdAsync(int organizationId, CancellationToken cancellationToken = default);
}

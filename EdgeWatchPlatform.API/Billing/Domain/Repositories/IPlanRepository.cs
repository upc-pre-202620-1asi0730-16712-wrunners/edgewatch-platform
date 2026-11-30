using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Billing.Domain.Repositories;

public interface IPlanRepository : IBaseRepository<Plan>
{
    Task<bool> ExistsAnyAsync(CancellationToken cancellationToken = default);
}

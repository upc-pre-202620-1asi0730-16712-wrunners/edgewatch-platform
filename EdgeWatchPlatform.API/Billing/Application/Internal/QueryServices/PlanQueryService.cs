using EdgeWatchPlatform.API.Billing.Application.QueryServices;
using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Billing.Domain.Model.Queries;
using EdgeWatchPlatform.API.Billing.Domain.Repositories;

namespace EdgeWatchPlatform.API.Billing.Application.Internal.QueryServices;

public class PlanQueryService(IPlanRepository planRepository) : IPlanQueryService
{
    public async Task<IEnumerable<Plan>> Handle(GetAllPlansQuery query, CancellationToken cancellationToken = default) =>
        await planRepository.ListAsync(cancellationToken);

    public async Task<Plan?> Handle(GetPlanByIdQuery query, CancellationToken cancellationToken = default) =>
        await planRepository.FindByIdAsync(query.PlanId, cancellationToken);
}

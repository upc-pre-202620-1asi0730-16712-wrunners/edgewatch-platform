using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Billing.Domain.Model.Queries;

namespace EdgeWatchPlatform.API.Billing.Application.QueryServices;

public interface IPlanQueryService
{
    Task<IEnumerable<Plan>> Handle(GetAllPlansQuery query, CancellationToken cancellationToken = default);
    Task<Plan?> Handle(GetPlanByIdQuery query, CancellationToken cancellationToken = default);
}

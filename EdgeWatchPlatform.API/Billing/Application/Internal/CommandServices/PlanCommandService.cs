using EdgeWatchPlatform.API.Billing.Application.CommandServices;
using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Billing.Domain.Model.Commands;
using EdgeWatchPlatform.API.Billing.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Billing.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Billing.Application.Internal.CommandServices;

public class PlanCommandService(IPlanRepository planRepository, IUnitOfWork unitOfWork) : IPlanCommandService
{
    /// <summary>Seeds the four commercial plans (ids 1..4 match the web application) when the catalog is empty.</summary>
    public async Task Handle(SeedDefaultPlansCommand command, CancellationToken cancellationToken = default)
    {
        if (await planRepository.ExistsAnyAsync(cancellationToken)) return;
        Plan[] plans =
        [
            new("Operator", PlanType.Operator, 450m, "USD", 1, 0),
            new("Asset Owner", PlanType.AssetOwner, 900m, "USD", 0, 200),
            new("Operator Plus", PlanType.Operator, 1200m, "USD", 5, 0),
            new("Asset Owner Enterprise", PlanType.AssetOwner, 2100m, "USD", 0, 1000)
        ];
        foreach (var plan in plans) await planRepository.AddAsync(plan, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
    }
}

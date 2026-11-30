using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Billing.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.Billing.Interfaces.Rest.Transform;

public static class PlanResourceFromEntityAssembler
{
    public static PlanResource ToResourceFromEntity(Plan plan) =>
        new(plan.Id, plan.Name, plan.PlanType.ToUpperSnakeCase(), plan.MonthlyPriceAmount, plan.MonthlyPriceCurrency, plan.MaxMonitoredSystems, plan.MaxTrackedComponents);
}

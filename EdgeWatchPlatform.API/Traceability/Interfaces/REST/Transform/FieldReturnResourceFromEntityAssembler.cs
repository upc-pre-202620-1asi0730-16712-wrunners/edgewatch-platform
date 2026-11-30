using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Traceability.Interfaces.REST.Resources;

namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST.Transform;

public static class FieldReturnResourceFromEntityAssembler
{
    public static FieldReturnResource ToResourceFromEntity(FieldReturn f) =>
        new(f.Id, f.ComponentId, f.CustomerId, f.SupplierOrganizationId, f.OriginRecuperationId, f.RegisteredByUserId, f.HourmeterAtDelivery, f.HourmeterAtReturn,
            f.ReturnedAt, f.Reason, f.PcrTargetHours, f.ServiceLifeHours, f.Outcome.ToUpperSnakeCase(), f.OriginSessions.Select(s => s.SessionId).ToList());
}

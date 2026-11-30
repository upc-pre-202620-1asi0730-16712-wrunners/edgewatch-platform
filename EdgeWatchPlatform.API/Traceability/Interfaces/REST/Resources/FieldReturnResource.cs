namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST.Resources;

public record FieldReturnResource(int Id, int ComponentId, int CustomerId, int SupplierOrganizationId, int OriginRecuperationId, int RegisteredByUserId,
    int HourmeterAtDelivery, int HourmeterAtReturn, DateOnly ReturnedAt, string Reason, int PcrTargetHours, int ServiceLifeHours, string Outcome,
    IEnumerable<int> OriginSpraySessionIds);

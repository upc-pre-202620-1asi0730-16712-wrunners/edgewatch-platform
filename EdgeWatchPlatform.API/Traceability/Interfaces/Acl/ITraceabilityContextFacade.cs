namespace EdgeWatchPlatform.API.Traceability.Interfaces.Acl;

/// <summary>Anti-corruption layer of Traceability: what other bounded contexts may ask or request about recuperations.</summary>
public interface ITraceabilityContextFacade
{
    /// <summary>Supplier organization of a recuperation, or 0 when it does not exist.</summary>
    Task<int> FetchRecuperationSupplierOrganizationId(int recuperationId, CancellationToken cancellationToken = default);

    /// <summary>Links a monitoring session to a recuperation (RECEIVED moves to IN_PROGRESS). Returns false when the recuperation does not exist.</summary>
    Task<bool> LinkSessionToRecuperation(int recuperationId, int sessionId, CancellationToken cancellationToken = default);

    /// <summary>Recuperation data needed to issue its certificate, or null when it does not exist.</summary>
    Task<RecuperationSnapshot?> FetchRecuperationSnapshot(int recuperationId, CancellationToken cancellationToken = default);

    /// <summary>Ids of the recuperations of a component, newest first.</summary>
    Task<IReadOnlyCollection<int>> FetchRecuperationIdsByComponentId(int componentId, CancellationToken cancellationToken = default);

    /// <summary>True when the organization is the supplier of the component or the asset owner linked to its customer.</summary>
    Task<bool> IsComponentVisibleToOrganization(int componentId, int organizationId, CancellationToken cancellationToken = default);

    /// <summary>Field returns visible to the organization (as supplier or as linked asset owner) returned within the period, with the component data needed to group them.</summary>
    Task<IReadOnlyCollection<FieldReturnSnapshot>> FetchFieldReturnsVisibleToOrganization(int organizationId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken = default);
}

/// <summary>Recuperation data shared with other bounded contexts (primitives only).</summary>
public record RecuperationSnapshot(int Id, int SupplierOrganizationId, int ComponentId, string WorkOrderNumber, string Status, IReadOnlyCollection<int> LinkedSessionIds);

/// <summary>Field return data shared with other bounded contexts (primitives only).</summary>
public record FieldReturnSnapshot(int Id, int ComponentId, int SupplierOrganizationId, string MachineModel, string ComponentType, string Outcome, int ServiceLifeHours, DateOnly ReturnedAt);

using EdgeWatchPlatform.API.Traceability.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Reporting.Application.Internal.OutboundServices.Acl;

/// <summary>Outbound service that talks to Traceability only through its context facade.</summary>
public class ExternalTraceabilityService(ITraceabilityContextFacade traceabilityContextFacade)
{
    public Task<IReadOnlyCollection<FieldReturnSnapshot>> FetchFieldReturns(int organizationId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken = default) =>
        traceabilityContextFacade.FetchFieldReturnsVisibleToOrganization(organizationId, from, to, cancellationToken);

    public Task<RecuperationSnapshot?> FetchRecuperation(int recuperationId, CancellationToken cancellationToken = default) =>
        traceabilityContextFacade.FetchRecuperationSnapshot(recuperationId, cancellationToken);

    public Task<IReadOnlyCollection<int>> FetchRecuperationIdsByComponentId(int componentId, CancellationToken cancellationToken = default) =>
        traceabilityContextFacade.FetchRecuperationIdsByComponentId(componentId, cancellationToken);

    public Task<bool> IsComponentVisibleToOrganization(int componentId, int organizationId, CancellationToken cancellationToken = default) =>
        traceabilityContextFacade.IsComponentVisibleToOrganization(componentId, organizationId, cancellationToken);
}

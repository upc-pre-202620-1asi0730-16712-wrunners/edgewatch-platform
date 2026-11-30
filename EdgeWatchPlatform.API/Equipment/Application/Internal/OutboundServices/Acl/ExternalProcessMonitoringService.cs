using EdgeWatchPlatform.API.ProcessMonitoring.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Equipment.Application.Internal.OutboundServices.Acl;

/// <summary>Outbound service that talks to Process Monitoring only through its context facade.</summary>
public class ExternalProcessMonitoringService(IProcessMonitoringContextFacade processMonitoringContextFacade)
{
    public Task<bool> ExistsActiveSpraySessionOnHvofSystem(int hvofSystemId, CancellationToken cancellationToken = default) =>
        processMonitoringContextFacade.ExistsActiveSpraySessionByHvofSystemId(hvofSystemId, cancellationToken);
}

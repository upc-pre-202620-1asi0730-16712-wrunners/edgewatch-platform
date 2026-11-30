using EdgeWatchPlatform.API.ProcessMonitoring.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Reporting.Application.Internal.OutboundServices.Acl;

/// <summary>Outbound service that talks to Process Monitoring only through its context facade.</summary>
public class ExternalProcessMonitoringService(IProcessMonitoringContextFacade processMonitoringContextFacade)
{
    public Task<bool> AllSessionsEndedWithoutShutdown(IReadOnlyCollection<int> spraySessionIds, CancellationToken cancellationToken = default) =>
        processMonitoringContextFacade.AllSessionsEndedWithoutShutdown(spraySessionIds, cancellationToken);
}

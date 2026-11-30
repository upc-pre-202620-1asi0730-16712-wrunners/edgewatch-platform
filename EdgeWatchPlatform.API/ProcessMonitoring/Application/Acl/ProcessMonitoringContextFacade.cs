using EdgeWatchPlatform.API.ProcessMonitoring.Application.QueryServices;
using EdgeWatchPlatform.API.ProcessMonitoring.Domain.Model.Queries;
using EdgeWatchPlatform.API.ProcessMonitoring.Interfaces.Acl;

namespace EdgeWatchPlatform.API.ProcessMonitoring.Application.Acl;

public class ProcessMonitoringContextFacade(ISpraySessionQueryService spraySessionQueryService) : IProcessMonitoringContextFacade
{
    public Task<bool> ExistsActiveSpraySessionByHvofSystemId(int hvofSystemId, CancellationToken cancellationToken = default) =>
        spraySessionQueryService.Handle(new ExistsActiveSpraySessionByHvofSystemIdQuery(hvofSystemId), cancellationToken);
}

using EdgeWatchPlatform.API.ProcessMonitoring.Application.QueryServices;
using EdgeWatchPlatform.API.ProcessMonitoring.Domain.Model.Queries;
using EdgeWatchPlatform.API.ProcessMonitoring.Interfaces.Acl;

namespace EdgeWatchPlatform.API.ProcessMonitoring.Application.Acl;

public class ProcessMonitoringContextFacade(ISpraySessionQueryService spraySessionQueryService) : IProcessMonitoringContextFacade
{
    public Task<bool> ExistsActiveSpraySessionByHvofSystemId(int hvofSystemId, CancellationToken cancellationToken = default) =>
        spraySessionQueryService.Handle(new ExistsActiveSpraySessionByHvofSystemIdQuery(hvofSystemId), cancellationToken);

    public async Task<bool> AllSessionsEndedWithoutShutdown(IReadOnlyCollection<int> spraySessionIds, CancellationToken cancellationToken = default)
    {
        foreach (var sessionId in spraySessionIds)
        {
            var session = await spraySessionQueryService.Handle(new GetSpraySessionByIdQuery(sessionId), cancellationToken);
            if (session is null || session.IsActive) return false;
            var (_, shutdown) = await spraySessionQueryService.Handle(new GetDeviationCountBySpraySessionIdQuery(sessionId), cancellationToken);
            if (shutdown > 0) return false;
        }
        return true;
    }
}

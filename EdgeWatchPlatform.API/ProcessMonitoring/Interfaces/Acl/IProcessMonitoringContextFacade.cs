namespace EdgeWatchPlatform.API.ProcessMonitoring.Interfaces.Acl;

/// <summary>Anti-corruption layer of Process Monitoring: what other bounded contexts may ask about spray sessions.</summary>
public interface IProcessMonitoringContextFacade
{
    /// <summary>True when the HVOF system has a session in ACTIVE status.</summary>
    Task<bool> ExistsActiveSpraySessionByHvofSystemId(int hvofSystemId, CancellationToken cancellationToken = default);

    /// <summary>True when every session exists, is no longer ACTIVE and recorded no SHUTDOWN reading (quality certificate rule, US35).</summary>
    Task<bool> AllSessionsEndedWithoutShutdown(IReadOnlyCollection<int> spraySessionIds, CancellationToken cancellationToken = default);
}
